using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using SharpCompress.Archives;
using SharpCompress.Archives.Tar;
using SharpCompress.Common;
using SharpCompress.Compressors.BZip2;

namespace t9s2t.Engines
{
    /// <summary>
    /// 压缩文件解压工具
    /// 使用 SharpCompress 库原生支持 tar.bz2 / tar.gz / zip 等格式
    /// 无需外部工具（tar.exe / 7-Zip）
    /// </summary>
    public static class TarBz2Extractor
    {
        /// <summary>
        /// 解压压缩文件到指定目录（异步）
        /// </summary>
        public static Task ExtractAsync(string archivePath, string destinationDir)
        {
            return Task.Run(() => Extract(archivePath, destinationDir));
        }

        /// <summary>
        /// 解压压缩文件到指定目录
        /// </summary>
        public static void Extract(string archivePath, string destinationDir)
        {
            if (!File.Exists(archivePath))
                throw new FileNotFoundException("压缩文件不存在", archivePath);

            if (!Directory.Exists(destinationDir))
                Directory.CreateDirectory(destinationDir);

            Debug.WriteLine($"[t9s2t] 开始解压: {archivePath} -> {destinationDir}");

            // 优先用随包分发的 7z.exe：同样一个 300MB tar.bz2，
            // 7z 约 4 秒完成，SharpCompress 要一分多钟且偶发进程崩溃。
            string sevenZip = Find7z();
            if (sevenZip != null)
            {
                // .tar.bz2 / .tar.gz 是两层：7z 一次只剥掉外层，会留下一个 .tar，
                // 必须再解一次，否则目标目录里只有一个 tar 文件，找不到模型。
                bool twoLayer = IsTwoLayer(archivePath);
                if (!twoLayer)
                {
                    if (Run7z(sevenZip, archivePath, destinationDir))
                    {
                        Debug.WriteLine("[t9s2t] 7z 解压完成");
                        return;
                    }
                }
                else
                {
                    string tmp = Path.Combine(Path.GetTempPath(), "rz_" + Guid.NewGuid().ToString("N"));
                    try
                    {
                        Directory.CreateDirectory(tmp);
                        if (Run7z(sevenZip, archivePath, tmp))
                        {
                            string tar = null;
                            foreach (var f in Directory.GetFiles(tmp)) { tar = f; break; }
                            if (tar != null && Run7z(sevenZip, tar, destinationDir))
                            {
                                Debug.WriteLine("[t9s2t] 7z 两层解压完成");
                                return;
                            }
                        }
                    }
                    finally { try { Directory.Delete(tmp, true); } catch { } }
                }
                Debug.WriteLine("[t9s2t] 7z 解压失败，回退 SharpCompress");
            }

            bool isBz2 = IsTarBz2File(archivePath);

            if (isBz2)
            {
                // bzip2 需要两步：先解压 bzip2 得到 .tar，再解 tar
                string tempTar = Path.Combine(Path.GetTempPath(), "model_temp_" + Guid.NewGuid().ToString("N") + ".tar");
                try
                {
                    using (var inStream = File.OpenRead(archivePath))
                    using (var bz2Stream = new BZip2Stream(inStream, SharpCompress.Compressors.CompressionMode.Decompress, false))
                    using (var outStream = File.Create(tempTar))
                    {
                        bz2Stream.CopyTo(outStream);
                    }
                    Debug.WriteLine($"[t9s2t] bzip2 解压完成，临时 tar: {tempTar}");

                    using (var archive = TarArchive.Open(tempTar))
                    {
                        foreach (var entry in archive.Entries)
                        {
                            if (!entry.IsDirectory)
                            {
                                entry.WriteToDirectory(destinationDir, new ExtractionOptions
                                {
                                    ExtractFullPath = true,
                                    Overwrite = true
                                });
                            }
                        }
                    }
                }
                finally
                {
                    try { File.Delete(tempTar); } catch { }
                }
            }
            else
            {
                // 其他格式（zip, tar.gz 等）直接解压
                using (var archive = ArchiveFactory.Open(archivePath))
                {
                    foreach (var entry in archive.Entries)
                    {
                        if (!entry.IsDirectory)
                        {
                            entry.WriteToDirectory(destinationDir, new ExtractionOptions
                            {
                                ExtractFullPath = true,
                                Overwrite = true
                            });
                        }
                    }
                }
            }

            Debug.WriteLine("[t9s2t] 解压完成");
        }

        /// <summary>
        /// 根据文件扩展名判断是否为 tar.bz2
        /// </summary>
        public static bool IsTarBz2(string filePath)
        {
            return filePath != null &&
                   (filePath.EndsWith(".tar.bz2", StringComparison.OrdinalIgnoreCase) ||
                    filePath.EndsWith(".tbz2", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 通过读取文件头部魔数判断是否为 bzip2 压缩文件
        /// bzip2 魔数: 'B' 'Z' 'h' (0x42 0x5A 0x68)
        /// </summary>
        public static bool IsTarBz2File(string filePath)
        {
            try
            {
                using (var fs = File.OpenRead(filePath))
                {
                    byte[] header = new byte[3];
                    if (fs.Read(header, 0, 3) == 3)
                    {
                        return header[0] == 0x42 && header[1] == 0x5A && header[2] == 0x68;
                    }
                }
            }
            catch { }
            return false;
        }

        /// <summary>
        /// 根据文件扩展名判断是否为支持的压缩格式
        /// </summary>
        public static bool IsSupportedArchive(string filePath)
        {
            return filePath != null &&
                   (filePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) ||
                    filePath.EndsWith(".tar.bz2", StringComparison.OrdinalIgnoreCase) ||
                    filePath.EndsWith(".tbz2", StringComparison.OrdinalIgnoreCase) ||
                    filePath.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase) ||
                    filePath.EndsWith(".tgz", StringComparison.OrdinalIgnoreCase));
        }


        /// <summary>是不是 .tar.bz2 / .tar.gz 这种需要解两次的格式</summary>
        private static bool IsTwoLayer(string path)
        {
            string n = (path ?? "").ToLowerInvariant();
            if (n.EndsWith(".tar.bz2") || n.EndsWith(".tbz2") || n.EndsWith(".tbz")
                || n.EndsWith(".tar.gz") || n.EndsWith(".tgz")) return true;

            // 下载下来的临时文件叫 model_temp_xxx.bin，扩展名不可靠，改看魔数：
            // bzip2 = "BZh"，gzip = 1F 8B —— 这两种都是"压缩流里还包着一个 tar"
            try
            {
                using (var fs = File.OpenRead(path))
                {
                    int a = fs.ReadByte(), b2 = fs.ReadByte(), c = fs.ReadByte();
                    if (a == 'B' && b2 == 'Z' && c == 'h') return true;
                    if (a == 0x1F && b2 == 0x8B) return true;
                }
            }
            catch { }
            return false;
        }

        /// <summary>找随包的 7z.exe（程序目录 / 上一级 / 上两级）</summary>
        private static string Find7z()
        {
            try
            {
                var dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
                for (int i = 0; i < 3 && !string.IsNullOrEmpty(dir); i++)
                {
                    string p = Path.Combine(dir, "7z.exe");
                    if (File.Exists(p)) return p;
                    var parent = Directory.GetParent(dir);
                    if (parent == null) break;
                    dir = parent.FullName;
                }
            }
            catch { }
            return null;
        }

        private static bool Run7z(string exe, string archive, string dest)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = "x -y -o\"" + dest + "\" \"" + archive + "\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using (var p = Process.Start(psi))
                {
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    if (!p.WaitForExit(10 * 60 * 1000)) { try { p.Kill(); } catch { } return false; }
                    return p.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[t9s2t] 7z 调用失败: " + ex.Message);
                return false;
            }
        }
    }
}
