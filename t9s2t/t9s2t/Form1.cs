using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Win32;
using t9s2t.Engines;

namespace t9s2t
{
    public partial class Form1 : Form
    {
        private ISpeechEngine engine;
        private VadStreamProcessor vadProcessor;
        private WaveInEvent waveIn;
        private bool isRecording = false;
        // 模型目录固定到程序所在目录：用相对路径会随工作目录变化（如注册表自启动），
        // 导致已下好的模型检测不到、每次启动都重新下载 258MB。
        private readonly string modelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model");
        private NotifyIcon trayIcon;
        private EngineType currentEngineType = EngineType.None;

        // 录音浮动提示窗
        private Form recordingIndicator;
        // 录音前的目标窗口句柄（防止提示窗抢焦点后无法恢复）
        private IntPtr _lastTargetWindow = IntPtr.Zero;

        // ==================== 动态 UI 控件 ====================
        private CheckBox chkAutoStart;

        // 开机自启：沿用旧的 Run 值名 "t9s2t"；用户手动关过会单独记一个标记，
        // 免得引擎装好后又被自动勾上，跟用户的意愿打架
        private const string AutoStartRunValue = "t9s2t";
        private const string AutoStartOptOutSubKey = @"Software\XiaobaiT9\t9s2t";
        private const string AutoStartOptOutValue = "AutoStartUserDisabled";
        private bool _suppressAutoStartEvent;

        // ==================== 远程模型配置地址 ====================
        private readonly string remoteModelsJsonUrl = "https://t9.xiaobai.pro/models/models.json";
        private string _pendingVersion;   // 本次安装的模型版本号
        private string _backupModelDir;   // 升级时旧模型的暂存目录（新模型加载成功后再删）
        private volatile bool _switchSourceRequested;   // 用户点了「换源」
        private Button _btnSwitchSource;               // 下载过程中显示的换源按钮
        private List<ModelInfo> _lastModels;           // 最近一次拉到的模型清单（含备用源）
        private volatile int _requestedSourceIndex = -1;   // 用户在下载列表里点选的源
        private bool _upgrading;          // 防止升级流程递归
        // 引擎运行时 DLL  远程配置地址
        private readonly string remoteEngineJsonUrl = "https://t9.xiaobai.pro/models/engine.json";
        // 备用方案：如果网络请求失败，使用本地内置的默认列表
        private readonly string fallbackJson = @"
        [
            {
                ""name"": ""X-ASR 中文增强版 (推荐)"",
                ""description"": ""2026 新版模型, 自带标点, 中英混说更准, 松开快捷键后出字"",
                ""url"": ""https://wp.xiaobai.pro:1111/d/%E8%BE%93%E5%85%A5%E6%B3%95/models/x-asr-zh-en-punct-int8-2026-06-03.tar.bz2"",
                ""folder"": ""x-asr-zh-en-punct-2026-06"",
                ""size_hint"": ""128MB"",
                ""version"": ""2026-06-03"",
                ""published"": true
            },
            {
                ""name"": ""X-ASR 中文增强版 (备用)"",
                ""description"": ""2026 新版模型, 自带标点, 中英混说更准, 松开快捷键后出字"",
                ""url"": ""https://t9.xiaobai.pro/models/x-asr-zh-en-punct-int8-2026-06-03.tar.bz2"",
                ""folder"": ""x-asr-zh-en-punct-2026-06"",
                ""size_hint"": ""128MB"",
                ""version"": ""2026-06-03"",
                ""published"": true
            }
        ]";

        // 引擎运行时 DLL 备用配置
        // 注意：wp.xiaobai.pro:1111 是非标准端口，容易被企业网/防火墙拦截，
        // 因此每个组件都配 mirrors（走 443 的 t9.xiaobai.pro）。服务器上对应的
        // engine.json 也请同步补上 mirrors 字段。
        private readonly string fallbackEngineJson = @"
        {
            ""engine_runtimes"": [
                {
                    ""name"": ""onnxruntime.dll"",
                    ""url"": ""https://wp.xiaobai.pro:1111/d/%E8%BE%93%E5%85%A5%E6%B3%95/models/onnxruntime.dll"",
                    ""description"": ""ONNX 推理引擎 (15MB)"",
                    ""mirrors"": [ ""https://t9.xiaobai.pro/models/onnxruntime.dll"" ]
                },
                {
                    ""name"": ""sherpa-onnx-c-api.dll"",
                    ""url"": ""https://wp.xiaobai.pro:1111/d/%E8%BE%93%E5%85%A5%E6%B3%95/models/sherpa-onnx-c-api.dll"",
                    ""description"": ""sherpa-onnx C API (4MB)"",
                    ""mirrors"": [ ""https://t9.xiaobai.pro/models/sherpa-onnx-c-api.dll"" ]
                }
            ]
        }";

        // ==================== 键盘钩子 API ====================
        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, IntPtr dwExtraInfo);
        private const uint KEYEVENTF_KEYUP = 0x0002;  // keybd_event 标志：表示按键释放

        // ==================== 窗口控制与防多开 API ====================
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll")] private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);
        // UIPI 放行：本程序清单是 requireAdministrator（High 完整性），普通权限进程（如 t9keyboard，Medium）
        // 发来的自定义消息默认会被系统拦截（RegisterWindowMessage 的返回值 ≥ WM_USER）。
        // 必须显式放行这一条消息，"从 t9keyboard 唤起模型面板"才可能成功。
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ChangeWindowMessageFilterEx(IntPtr hwnd, uint message, uint action, IntPtr pChangeFilterStruct);
        private const uint MSGFLT_ALLOW = 1;   // ChangeWindowMessageFilterEx 的 action 取值

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;  // Alt 按住时的 KEYDOWN
        private const int WM_SYSKEYUP = 0x0105;    // Alt 按住时的 KEYUP
        private const int VK_D = 0x44;             // D 键（语音触发键）
        private const int VK_CONTROL = 0x11;
        private const int VK_MENU = 0x12;          // Alt 键
        private const int SW_RESTORE = 9;
        private const int SW_SHOW = 5;

        private static readonly int WM_SHOWAPP = RegisterWindowMessage("WM_SHOWAPP_T9S2T_UNIQUE");

        /// <summary>
        /// 打开「引擎 / 模型」面板的意图。跨进程唤起时放在 WM_SHOWAPP 的 wParam 里传送；
        /// 0 = ShowOnly 与旧版本兼容（旧版发出的消息 wParam 恒为 0）。
        /// </summary>
        internal enum ModelPanelIntent { ShowOnly = 0, Install = 1, Manage = 2 }

        /// <summary>由启动参数决定的意图（由 Program.Main 赋值）</summary>
        internal static ModelPanelIntent StartupIntent = ModelPanelIntent.ShowOnly;
        /// <summary>启动参数是否明确要求「立刻开始下载」（只有显式带 /install 才为 true）</summary>
        internal static bool StartupAutoDownload = false;
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int RegisterWindowMessage(string lpString);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        private IntPtr _hookID = IntPtr.Zero;
        private LowLevelKeyboardProc _proc;
        private Mutex _mutex;

        // 模型数据结构
        public class ModelInfo
        {
            public string name { get; set; }
            public string description { get; set; }
            public string url { get; set; }
            public string folder { get; set; }
            public string size_hint { get; set; }
            public string version { get; set; }
            public string md5 { get; set; }              // 可选：下载后校验，防止半截包被装上
            public bool published { get; set; } = true;  // 默认 true，兼容旧 JSON

            // 新增：用于自动显示的格式化属性
            public string DisplayText => $"[{size_hint}] {name} - {description}";
        }

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
        }


        /// <summary>
        /// 统一外观：浅灰底 + 白底细边按钮。只改配色和按钮样式，
        /// 不动任何控件的位置与尺寸，避免影响既有布局。
        /// </summary>
        private void ApplyVoiceTheme()
        {
            this.BackColor = Color.FromArgb(242, 243, 245);
            StyleVoiceControls(this);
        }

        private void StyleVoiceControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                Button btn = c as Button;
                if (btn != null && !string.IsNullOrEmpty(btn.Text) && btn.FlatStyle != FlatStyle.Flat)
                {
                    btn.UseVisualStyleBackColor = false;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(208, 213, 221);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 250);
                    if (btn.BackColor == SystemColors.Control) btn.BackColor = Color.White;
                    btn.ForeColor = Color.FromArgb(52, 64, 84);
                    btn.Cursor = Cursors.Hand;
                }
                if (c.HasChildren) StyleVoiceControls(c);
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            ApplyVoiceTheme();
            RecoverInterruptedUpgrade();   // 上次升级中途退出的话，先把旧模型找回来
            bool createdNew;
            _mutex = new Mutex(true, "Global\\t9s2t_single_instance_mutex_v3", out createdNew);

            if (!createdNew)
            {
                // 已有实例：把「要打开哪块面板」的意图转交给它（wParam = 意图枚举）
                IntPtr existingHandle = FindWindow(null, this.Text);
                if (existingHandle != IntPtr.Zero)
                    SendMessage(existingHandle, WM_SHOWAPP, (IntPtr)(int)StartupIntent, IntPtr.Zero);
                Environment.Exit(0);
                return;
            }

            // UIPI 放行：让普通权限的进程（t9keyboard）也能把本窗口唤到前台
            try { ChangeWindowMessageFilterEx(this.Handle, (uint)WM_SHOWAPP, MSGFLT_ALLOW, IntPtr.Zero); }
            catch { }

            trayIcon = new NotifyIcon { Icon = this.Icon, Visible = true, Text = "t9s2t 启动中..." };
            var menu = new ContextMenuStrip();
            menu.Items.Add("显示主界面", null, (s, ev) => ForceShowMainWindow());
            menu.Items.Add("管理语音模型…", null, (s, ev) => ShowModelPanel(ModelPanelIntent.Manage));
            menu.Items.Add("退出", null, (s, ev) => Application.Exit());
            trayIcon.ContextMenuStrip = menu;
            trayIcon.DoubleClick += (s, ev) => ForceShowMainWindow();

            chkAutoStart = new CheckBox
            {
                Text = "开机自动启动",
                Location = new Point(30, 162),
                Size = new Size(300, 24),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(80, 80, 80),
                Checked = ResolveAutoStartOnStartup()
            };
            chkAutoStart.CheckedChanged += ChkAutoStart_CheckedChanged;
            this.Controls.Add(chkAutoStart);
            chkAutoStart.BringToFront();

            // 尽早装好键盘钩子与麦克风：首启要下载 258MB 模型，如果等下载完再装钩子，
            // 整个下载过程 Ctrl+Alt+D 都不响应。StartRecording 内部已判空 engine，提前装是安全的。
            _proc = HookCallback;
            _hookID = SetHook(_proc);
            InitMicrophone();

            await Task.Delay(200);

            // 检查引擎 DLL 和模型是否就绪
            UpdateEngineButtonState();
            bool engineReady = AreEngineDllsReady();
            bool modelReady = false;

            if (engineReady)
            {
                currentEngineType = EngineDetector.Detect(modelPath);
                modelReady = (currentEngineType != EngineType.None);
            }

            // 把「引擎 / 模型到底能不能用」写到注册表，供 t9keyboard 判断（不再只看进程在不在）
            SyncModelStateToRegistry();

            if (engineReady && modelReady)
            {
                // 老用户强制升级：版本不一致就地换模型
                if (await TryUpgradeModelAsync()) return;

                // 一切就绪：下载按钮禁用（模型已安装，不允许重复下载），删除按钮可用
                SetModelReadyButtonState();

                if (StartupIntent == ModelPanelIntent.Manage)
                {
                    // 外部明确要求「管理模型」：即使已就绪也要把界面摆出来
                    ShowModelPanel(ModelPanelIntent.Manage);
                    await LoadEngine();
                }
                else
                {
                    // 隐藏到托盘后台运行
                    this.WindowState = FormWindowState.Minimized;
                    this.Hide();
                    this.ShowInTaskbar = false;
                    trayIcon.ShowBalloonTip(3000, "t9s2t 已就绪", "程序已在后台运行，按 Ctrl+Alt+D 说话", ToolTipIcon.Info);
                    await LoadEngine();
                }
            }
            else
            {
                // 三种情况要分开说：缺引擎 / 目录在但模型损坏 / 完全没装（具体文案由 RefreshInstallReasonText 决定）
                // 自动下载只在「用户主动启动」时发生；被外部唤起（/model）一律先展示，等用户点
                bool autoDownload = (StartupIntent == ModelPanelIntent.ShowOnly) || StartupAutoDownload;

                ShowModelPanel(ModelPanelIntent.Install);   // 先把界面摆好（内部会设置原因文案）

                if (autoDownload)
                {
                    if (engineReady && Directory.Exists(modelPath))
                    {   // 上次没装完 → 先把残骸挪走，避免「下了还是坏的」
                        lblStatus.Text = "⚠️ 检测到上次模型安装未完成，正在清理后重新下载...";
                        lblStatus.Refresh();
                        QuarantineBrokenModel();
                    }
                    // 自动下载引擎组件与模型（默认行为，手动按钮仍保留作为兜底）
                    await AutoSetupComponentsAsync();
                }
            }

            // 键盘钩子与麦克风已在上面提前初始化，这里只恢复界面资源
            SetupDynamicResources();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SHOWAPP)
            {
                // wParam = 意图（0 = 旧版本的「只显示」）
                ModelPanelIntent intent = ModelPanelIntent.ShowOnly;
                try { intent = (ModelPanelIntent)m.WParam.ToInt32(); } catch { }
                ShowModelPanel(intent);
            }
            base.WndProc(ref m);
        }

        /// <summary>状态框宽度跟随窗口，别把「按 Ctrl+Alt+D 说话」这种长提示截掉</summary>
        private void FitStatusPanel()
        {
            try
            {
                if (statusPanel == null) return;
                int w = ClientSize.Width - statusPanel.Left - 29;
                if (w > 120) statusPanel.Width = w;
            }
            catch { }
        }

        private void ForceShowMainWindow()
        {
            if (this.InvokeRequired) { this.Invoke(new Action(ForceShowMainWindow)); return; }
            // 确保尺寸正确（最小化/隐藏时 ClientSize.Height 可能被置 0）
            int correctWidth = _adCollapsed ? AdCollapsedWidth : AdExpandedWidth;
            if (this.ClientSize.Width != correctWidth || this.ClientSize.Height != FormHeight)
                this.ClientSize = new Size(correctWidth, FormHeight);
            FitStatusPanel();
            IntPtr foreHandle = GetForegroundWindow();
            uint foreThreadId = GetWindowThreadProcessId(foreHandle, out _);
            uint thisThreadId = GetWindowThreadProcessId(this.Handle, out _);
            if (foreThreadId != thisThreadId) AttachThreadInput(foreThreadId, thisThreadId, true);
            if (IsIconic(this.Handle)) ShowWindow(this.Handle, SW_RESTORE); else ShowWindow(this.Handle, SW_SHOW);
            this.ShowInTaskbar = true; this.Visible = true; this.BringToFront();
            SetForegroundWindow(this.Handle); this.Activate();
            if (foreThreadId != thisThreadId) AttachThreadInput(foreThreadId, thisThreadId, false);
        }

        private void ChkAutoStart_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressAutoStartEvent) return;
            try
            {
                EnableAutoStart(chkAutoStart.Checked);
                SetAutoStartOptOut(!chkAutoStart.Checked);   // 记住用户关过，别自动帮他打开
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置开机自启失败: " + ex.Message);
                _suppressAutoStartEvent = true;
                chkAutoStart.Checked = !chkAutoStart.Checked;
                _suppressAutoStartEvent = false;
            }
        }

        private bool IsAutoStartEnabled()
        {
            try { using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false)) return key.GetValue("t9s2t") != null; }
            catch { return false; }
        }
        /// <summary>写/删 HKCU\...\Run 里的自启项（不改复选框）</summary>
        private void EnableAutoStart(bool enable)
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (key == null) throw new InvalidOperationException("无法打开启动项注册表");
                // 必须加引号：安装目录形如 C://Program Files (x86)\...，含空格时
                // 不加引号的 Run 值会被系统错误解析，自启动直接失效
                if (enable) key.SetValue(AutoStartRunValue, "\"" + Application.ExecutablePath + "\"");
                else key.DeleteValue(AutoStartRunValue, false);
            }
        }

        private bool IsAutoStartOptOut()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(AutoStartOptOutSubKey, false))
                    return key != null && Convert.ToInt32(key.GetValue(AutoStartOptOutValue) ?? 0) == 1;
            }
            catch { return false; }
        }

        private void SetAutoStartOptOut(bool value)
        {
            try
            {
                using (var key = Registry.CurrentUser.CreateSubKey(AutoStartOptOutSubKey))
                    if (key != null) key.SetValue(AutoStartOptOutValue, value ? 1 : 0, RegistryValueKind.DWord);
            }
            catch { }
        }

        /// <summary>引擎 DLL + 模型都在 = 语音功能可用</summary>
        private bool IsVoiceReady()
        {
            try { return AreEngineDllsReady() && IsModelInstalled(); }
            catch { return false; }
        }

        /// <summary>
        /// 启动时复选框初值：已启用→勾；用户手动关过→不勾；
        /// 没关过且引擎与模型都就绪→默认勾上
        /// </summary>
        private bool ResolveAutoStartOnStartup()
        {
            if (IsAutoStartEnabled()) return true;
            if (IsAutoStartOptOut()) return false;
            if (!IsVoiceReady()) return false;
            try { EnableAutoStart(true); return true; } catch { return false; }
        }

        /// <summary>模型刚装好时调用：用户没主动关过就默认打开开机自启</summary>
        private void EnsureAutoStartDefault()
        {
            if (IsAutoStartEnabled() || IsAutoStartOptOut()) return;
            try
            {
                EnableAutoStart(true);
                if (chkAutoStart != null && !chkAutoStart.Checked)
                {
                    _suppressAutoStartEvent = true;
                    chkAutoStart.Checked = true;
                    _suppressAutoStartEvent = false;
                }
            }
            catch { }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; this.Hide(); this.ShowInTaskbar = false;
                trayIcon.ShowBalloonTip(2000, "t9s2t", "程序已最小化到系统托盘", ToolTipIcon.Info); return;
            }
            if (_hookID != IntPtr.Zero) UnhookWindowsHookEx(_hookID);
            _mutex?.ReleaseMutex(); waveIn?.Dispose(); engine?.Dispose(); trayIcon?.Dispose();
        }

        private void SetupDynamicResources()
        {
            if (DesignMode) return;
            try { string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mic_icon.png"); if (File.Exists(p)) appIcon.Image = Image.FromFile(p); } catch { }

            // 加载二维码图片
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            try { string p = Path.Combine(appDir, "wechat_qr.png"); if (File.Exists(p)) qrWechat.Image = Image.FromFile(p); } catch { }
            try { string p = Path.Combine(appDir, "alipay_qr.png"); if (File.Exists(p)) qrAlipay.Image = Image.FromFile(p); } catch { }
            try { string p = Path.Combine(appDir, "taobao_qrcode.png"); if (File.Exists(p)) qrTaobao.Image = Image.FromFile(p); } catch { }

            // 恢复广告面板折叠状态
            RestoreAdPanelState();
        }

        private void adPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            // 标题 - 居中
            using (var titleFont = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(200, 80, 40)))
            {
                g.DrawString("支持小白", titleFont, titleBrush, 210, 8);
            }

            // 二维码下方标签
            using (var labelFont = new Font("Microsoft YaHei UI", 8.5F))
            using (var smallFont = new Font("Microsoft YaHei UI", 7.5F))
            using (var grayBrush = new SolidBrush(Color.FromArgb(80, 80, 80)))
            using (var darkBrush = new SolidBrush(Color.FromArgb(50, 50, 50)))
            using (var redBrush = new SolidBrush(Color.FromArgb(210, 50, 20)))
            using (var pen = new Pen(Color.FromArgb(220, 200, 180), 1))
            {
                // 分割线
                g.DrawLine(pen, 175, 40, 175, 240);
                g.DrawLine(pen, 350, 40, 350, 240);

                // 微信打赏
                g.DrawString("微信打赏", labelFont, darkBrush, 42, 160);
                g.DrawString("感谢支持小白输入法", smallFont, grayBrush, 18, 178);

                // 支付宝打赏
                g.DrawString("支付宝打赏", labelFont, darkBrush, 213, 160);
                g.DrawString("感谢支持小白输入法", smallFont, grayBrush, 193, 178);

                // 淘宝店铺
                g.DrawString("淘宝店铺", labelFont, darkBrush, 388, 160);
                g.DrawString("捐助98元可赠送", smallFont, grayBrush, 393, 178);
                g.DrawString("小白T9无线键盘一台!", smallFont, redBrush, 380, 194);

                // 分隔线上方小标题
                using (var tipFont = new Font("Microsoft YaHei UI", 7F))
                using (var tipBrush = new SolidBrush(Color.FromArgb(150, 120, 90)))
                {
                    g.DrawString("扫码打赏", tipFont, tipBrush, 48, 30);
                    g.DrawString("扫码打赏", tipFont, tipBrush, 223, 30);
                    g.DrawString("扫码进店", tipFont, tipBrush, 398, 30);
                }
            }
        }

        #region 广告面板折叠

        private bool _adCollapsed = false;
        private const int AdExpandedWidth = 900;
        private const int AdCollapsedWidth = 365;
        private const int FormHeight = 232;  // 与 Designer 中的 ClientSize.Height 保持一致

        private void btnToggleAd_Click(object sender, EventArgs e)
        {
            _adCollapsed = !_adCollapsed;
            SetAdPanelCollapsed(_adCollapsed);
            SaveAdPanelState();
        }

        private void SetAdPanelCollapsed(bool collapsed)
        {
            if (collapsed)
            {
                adPanel.Visible = false;
                btnToggleAd.Text = ">";
                btnToggleAd.Location = new Point(340, 110);
                this.ClientSize = new Size(AdCollapsedWidth, FormHeight);
                FitStatusPanel();
            }
            else
            {
                adPanel.Visible = true;
                btnToggleAd.Text = "<";
                btnToggleAd.Location = new Point(340, 110);
                this.ClientSize = new Size(AdExpandedWidth, FormHeight);
                FitStatusPanel();
            }
        }

        private void SaveAdPanelState()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ad_state.txt");
                File.WriteAllText(path, _adCollapsed ? "collapsed" : "expanded");
            }
            catch { }
        }

        private void RestoreAdPanelState()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ad_state.txt");
                if (File.Exists(path))
                {
                    string state = File.ReadAllText(path).Trim();
                    _adCollapsed = (state == "collapsed");
                }
            }
            catch { }

            // 默认展开
            if (!_adCollapsed) return;
            SetAdPanelCollapsed(true);
        }

        #endregion

        private IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                if (vkCode == VK_D)
                {
                    // Alt 按住时 Windows 发送 WM_SYSKEYDOWN/WM_SYSKEYUP 而非 WM_KEYDOWN/WM_KEYUP
                    bool isKeyDown = wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN;
                    bool isKeyUp   = wParam == (IntPtr)WM_KEYUP   || wParam == (IntPtr)WM_SYSKEYUP;

                    if (isKeyDown)
                    {
                        bool isCtrlDown = (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
                        bool isAltDown  = (GetAsyncKeyState(VK_MENU)    & 0x8000) != 0;

                        if (isCtrlDown && isAltDown && !isRecording)
                        {
                            // Ctrl+Alt+D：开始录音，拦截按键
                            StartRecording();
                            return (IntPtr)1;
                        }
                        if (isRecording)
                        {
                            // 录音中：拦截 D 键防止字符输入
                            return (IntPtr)1;
                        }
                        // 非 Ctrl+Alt+D 且非录音中：放行，正常打字
                    }
                    else if (isKeyUp && isRecording)
                    {
                        // D 键松开：停止录音（不检查修饰键，因为松开顺序不确定）
                        StopRecording();
                        return (IntPtr)1;
                    }
                }
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        // ==================== 引擎 DLL 按需下载 ====================
        private static readonly string[] RequiredEngineDlls = { "onnxruntime.dll", "sherpa-onnx-c-api.dll" };

        /// <summary>
        /// 检查引擎 DLL 是否已存在且有效（大小 > 0）
        /// </summary>
        private bool AreEngineDllsReady()
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            foreach (var dll in RequiredEngineDlls)
            {
                string dllPath = Path.Combine(appDir, dll);
                if (!File.Exists(dllPath) || new FileInfo(dllPath).Length == 0)
                {
                    if (File.Exists(dllPath)) try { File.Delete(dllPath); } catch { }
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 根据引擎 DLL 是否存在，设置按钮文字和颜色
        /// </summary>
        private void UpdateEngineButtonState()
        {
            if (AreEngineDllsReady())
            {
                // 引擎就绪：恢复正常的下载模型按钮
                btnDownloadModel.Text = "⬇️ 下载模型";
                btnDownloadModel.BackColor = SystemColors.Control;
                btnDownloadModel.ForeColor = SystemColors.ControlText;
            }
            else
            {
                // 引擎缺失：按钮变为“下载组件”，橙色警示
                btnDownloadModel.Text = "⚙️ 下载引擎组件";
                btnDownloadModel.BackColor = Color.FromArgb(255, 152, 0);  // 橙色
                btnDownloadModel.ForeColor = Color.White;
                btnDownloadModel.Enabled = true;
                lblStatus.Text = "⚠️ 缺少引擎组件，请先点击上方按钮下载";
                lblStatus.ForeColor = Color.FromArgb(200, 100, 0);
            }
        }

        /// <summary>
        /// 从服务器下载引擎 DLL 文件。silent 模式下成功后不刷新按钮状态（由自动下载流程接管）。
        /// </summary>
        private async Task<bool> DownloadEngineDllsAsync(bool silent = false)
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            btnDownloadModel.Enabled = false;
            lblStatus.Text = "⚙️ 正在下载引擎组件..."; lblStatus.Refresh();

            // 先清掉损坏 / 位数不对的旧文件，否则会被下面的 "已存在则跳过" 逻辑漏过而永远修不好
            foreach (var dll in RequiredEngineDlls)
            {
                string p = Path.Combine(appDir, dll);
                string why;
                if (File.Exists(p) && !IsX64NativePe(p, out why))
                {
                    Debug.WriteLine($"[t9s2t] 删除无效引擎组件 {dll}（{why}）");
                    try { File.Delete(p); } catch { }
                }
            }

            List<EngineDllInfo> engineDlls = await FetchEngineDllsAsync();
            if (engineDlls == null || engineDlls.Count == 0)
            {
                lblStatus.Text = "❌ 无法获取引擎组件下载地址"; lblStatus.Refresh();
                if (!silent) btnDownloadModel.Enabled = true;
                return false;
            }

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                int total = engineDlls.Count;
                var errors = new List<string>();

                for (int i = 0; i < engineDlls.Count; i++)
                {
                    var dll = engineDlls[i];
                    string dllPath = Path.Combine(appDir, dll.name);
                    if (File.Exists(dllPath) && new FileInfo(dllPath).Length > 0) continue;

                    // 组装候选地址：主地址 + 所有镜像（wp.xiaobai.pro:1111 是单点，必须能切备用源）
                    var urls = new List<string>();
                    if (!string.IsNullOrWhiteSpace(dll.url)) urls.Add(dll.url);
                    if (dll.mirrors != null)
                        foreach (var m in dll.mirrors)
                            if (!string.IsNullOrWhiteSpace(m)) urls.Add(m);

                    if (urls.Count == 0) { errors.Add(dll.name + ": 无可用下载地址"); continue; }

                    bool ok = false;
                    for (int u = 0; u < urls.Count && !ok; u++)
                    {
                        try
                        {
                            lblStatus.Text = $"⬇️ 正在下载引擎组件 ({i + 1}/{total}): {dll.description}"
                                             + (u > 0 ? $"（备用源 {u}）" : "");
                            lblStatus.Refresh();
                            Debug.WriteLine($"[t9s2t] 下载引擎组件 {dll.name} <- {urls[u]}");
                            await DownloadFileAsync(urls[u], dllPath);

                            // 每个源下完立即校验，避免把错误页 / 32 位库当成合法文件
                            string why;
                            if (IsX64NativePe(dllPath, out why))
                            {
                                ok = true;
                            }
                            else
                            {
                                Debug.WriteLine($"[t9s2t] {dll.name} 校验失败（{why}），改试下一个源");
                                try { File.Delete(dllPath); } catch { }
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"[t9s2t] {dll.name} 从 {urls[u]} 下载失败: {ex.Message}");
                            errors.Add($"{dll.name}@{u}: {ex.Message}");
                            try { if (File.Exists(dllPath)) File.Delete(dllPath); } catch { }
                        }
                    }
                    if (!ok) errors.Add($"{dll.name}: 所有下载源均失败");
                }

                if (AreEngineDllsReady() && VerifyEngineDllsIntegrity())
                {
                    lblStatus.Text = "✅ 引擎组件下载完成"; lblStatus.Refresh();
                    if (!silent) UpdateEngineButtonState(); // 自动下载流程由 AutoSetupComponentsAsync 接管后续状态
                    return true;
                }

                lblStatus.Text = "❌ 引擎组件下载失败"
                                 + (errors.Count > 0 ? "：" + errors[0] : "（文件不完整）");
                lblStatus.Refresh();
                if (!silent) btnDownloadModel.Enabled = true;
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[t9s2t] 引擎 DLL 下载失败: {ex.Message}");
                foreach (var dll in RequiredEngineDlls)
                {
                    string dllPath = Path.Combine(appDir, dll);
                    if (File.Exists(dllPath) && new FileInfo(dllPath).Length == 0)
                        try { File.Delete(dllPath); } catch { }
                }
                lblStatus.Text = $"❌ 下载失败: {ex.Message}"; lblStatus.Refresh();
                if (!silent) btnDownloadModel.Enabled = true;
                return false;
            }
        }

        /// <summary>
        /// 带断点续传与超时的文件下载器。
        /// WebClient 不支持续传（258MB 模型中途断网就得从头下），这里改用 HttpWebRequest：
        /// 每次失败重试时带上 Range 头，从已下好的字节处继续。
        /// </summary>
        /// <param name="onProgress">进度回调 (已下载字节, 总字节)；总字节未知时传 0</param>
        private static Task DownloadFileAsync(string url, string destPath, Action<long, long> onProgress = null, int retries = 3)
        {
            return Task.Run(() =>
            {
                // 先试多线程分片：公司/校园网常按单连接限速，多连接能成倍提速
                if (TryDownloadParallel(url, destPath, onProgress))
                    return;
                DownloadFileCore(url, destPath, onProgress, retries);
            });
        }

        /// <summary>
        /// 多连接分段下载。返回 true 表示已经完整下好；false 则交回单线程逻辑处理。
        /// </summary>
        private static bool TryDownloadParallel(string url, string destPath, Action<long, long> onProgress, int parts = 4)
        {
            try
            {
                long total = GetRemoteLength(url);
                if (total <= 0 || total < 4 * 1024 * 1024) return false;   // 小文件没必要

                long partSize = total / parts;
                var tasks = new System.Threading.Tasks.Task[parts];
                var done = new long[parts];
                string[] partFiles = new string[parts];

                for (int i = 0; i < parts; i++)
                {
                    int idx = i;
                    long start = idx * partSize;
                    long end = (idx == parts - 1) ? total - 1 : start + partSize - 1;
                    partFiles[idx] = destPath + ".part" + idx;

                    tasks[idx] = System.Threading.Tasks.Task.Run(() =>
                    {
                        var req = (HttpWebRequest)WebRequest.Create(url);
                        req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                        req.Accept = "*/*";
                        req.AllowAutoRedirect = true;
                        req.Timeout = 30000;
                        req.ReadWriteTimeout = 60000;
                        req.AddRange(start, end);

                        using (var resp = (HttpWebResponse)req.GetResponse())
                        {
                            if (resp.StatusCode != HttpStatusCode.PartialContent)
                                throw new IOException("服务端不支持分段下载");
                            using (var src = resp.GetResponseStream())
                            using (var fs = new FileStream(partFiles[idx], FileMode.Create, FileAccess.Write, FileShare.None))
                            {
                                var buf = new byte[81920];
                                int n;
                                while ((n = src.Read(buf, 0, buf.Length)) > 0)
                                {
                                    fs.Write(buf, 0, n);
                                    done[idx] += n;
                                    if (onProgress != null)
                                    {
                                        long sum = 0;
                                        for (int k = 0; k < parts; k++) sum += done[k];
                                        onProgress(sum, total);
                                    }
                                }
                            }
                        }
                    });
                }

                System.Threading.Tasks.Task.WaitAll(tasks, 30 * 60 * 1000);

                // 拼文件
                using (var dst = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    for (int i = 0; i < parts; i++)
                    {
                        using (var src = new FileStream(partFiles[i], FileMode.Open, FileAccess.Read))
                            src.CopyTo(dst);
                    }
                }

                long size = new FileInfo(destPath).Length;
                if (size != total) throw new IOException($"分片合并后长度不符（{size}/{total}）");

                for (int i = 0; i < parts; i++) { try { File.Delete(partFiles[i]); } catch { } }
                Debug.WriteLine($"[t9s2t] 分段下载完成，{parts} 线程，{total / 1048576.0:F1} MB");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[t9s2t] 分段下载不可用，回退单线程: {ex.Message}");
                for (int i = 0; i < parts; i++) { try { File.Delete(destPath + ".part" + i); } catch { } }
                return false;
            }
        }

        /// <summary>探测文件大小与是否支持 Range，不支持返回 -1</summary>
        private static long GetRemoteLength(string url)
        {
            try
            {
                var head = (HttpWebRequest)WebRequest.Create(url);
                head.Method = "HEAD";
                head.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                head.Timeout = 20000;
                using (var r = (HttpWebResponse)head.GetResponse())
                {
                    if (!string.Equals(r.Headers["Accept-Ranges"], "bytes", StringComparison.OrdinalIgnoreCase))
                        return -1;
                    return r.ContentLength;
                }
            }
            catch { return -1; }
        }

        private static void DownloadFileCore(string url, string destPath, Action<long, long> onProgress, int retries)
        {
            for (int attempt = 1; ; attempt++)
            {
                long existing = File.Exists(destPath) ? new FileInfo(destPath).Length : 0;
                bool resuming = false;
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create(url);
                    req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                    req.Accept = "*/*";
                    req.AllowAutoRedirect = true;
                    req.Timeout = 30000;          // 建立连接 / 等待响应超时
                    req.ReadWriteTimeout = 60000; // 单次读写超时（防止连上后卡死不动）
                    if (existing > 0) req.AddRange(existing);

                    using (var resp = (HttpWebResponse)req.GetResponse())
                    {
                        // 只有服务器返回 206 Partial Content 才说明支持续传
                        resuming = existing > 0 && resp.StatusCode == HttpStatusCode.PartialContent;
                        long total = resuming ? existing + resp.ContentLength : resp.ContentLength;
                        long got = resuming ? existing : 0;
                        if (!resuming) existing = 0;

                        using (var src = resp.GetResponseStream())
                        using (var fs = new FileStream(destPath,
                                   resuming ? FileMode.Append : FileMode.Create,
                                   FileAccess.Write, FileShare.None))
                        {
                            var buffer = new byte[81920];
                            int n;
                            while ((n = src.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                fs.Write(buffer, 0, n);
                                got += n;
                                if (onProgress != null) onProgress(got, total);
                            }
                        }

                        // 服务端给了长度就核对一遍，防止静默截断
                        if (total > 0 && got < total)
                            throw new IOException($"下载不完整（{got}/{total} 字节）");
                        return;
                    }
                }
                catch (Exception)
                {
                    if (attempt > retries) throw;
                    Debug.WriteLine($"[t9s2t] 下载中断，第 {attempt + 1}/{retries + 1} 次尝试续传: {url}");
                    System.Threading.Thread.Sleep(1500 * attempt);
                }
            }
        }

        private async Task<List<EngineDllInfo>> FetchEngineDllsAsync()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                using (var client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "Mozilla/5.0");
                    string json = await client.DownloadStringTaskAsync(remoteEngineJsonUrl);
                    var obj = JObject.Parse(json);
                    var arr = obj["engine_runtimes"] as JArray;
                    if (arr != null)
                        return arr.ToObject<List<EngineDllInfo>>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[t9s2t] 远程引擎配置加载失败: {ex.Message}");
            }

            // 使用内置备用配置
            try
            {
                var obj = JObject.Parse(fallbackEngineJson);
                var arr = obj["engine_runtimes"] as JArray;
                if (arr != null)
                    return arr.ToObject<List<EngineDllInfo>>();
            }
            catch { }
            return null;
        }

        public class EngineDllInfo
        {
            public string name { get; set; }
            public string url { get; set; }
            public string description { get; set; }
            /// <summary>备用下载地址（可选）。主地址失败时按顺序尝试，用于规避 1111 端口被拦。</summary>
            public List<string> mirrors { get; set; }
        }

        // ==================== 首次启动自动下载 ====================
        private bool _autoSetupInProgress = false;   // 防止自动下载流程被重复触发
        private const int AutoDownloadMaxRetries = 3; // 自动下载最大重试次数
        private const int AutoDownloadRetryDelayMs = 3000; // 重试间隔

        /// <summary>
        /// 首次启动时自动补齐缺失组件：先下载引擎 DLL，再自动下载推荐模型。
        /// 每一步带重试；全部失败时回退到手动按钮。
        /// </summary>
        private async Task AutoSetupComponentsAsync()
        {
            if (_autoSetupInProgress) return;
            _autoSetupInProgress = true;
            btnDownloadModel.Enabled = false;
            try
            {
                // 第一步：引擎 DLL 缺失则自动下载（带重试）
                if (!AreEngineDllsReady())
                {
                    bool engineOk = false;
                    for (int attempt = 1; attempt <= AutoDownloadMaxRetries && !engineOk; attempt++)
                    {
                        if (attempt > 1)
                        {
                            lblStatus.Text = $"⏳ 引擎组件下载失败，{AutoDownloadRetryDelayMs / 1000} 秒后第 {attempt}/{AutoDownloadMaxRetries} 次重试...";
                            lblStatus.Refresh();
                            await Task.Delay(AutoDownloadRetryDelayMs);
                        }
                        engineOk = await DownloadEngineDllsAsync(silent: true) && VerifyEngineDllsIntegrity();
                    }
                    if (!engineOk)
                    {
                        lblStatus.Text = "❌ 引擎组件自动下载失败，请检查网络后点击上方按钮手动重试";
                        lblStatus.ForeColor = Color.FromArgb(200, 100, 0);
                        UpdateEngineButtonState();
                        return; // 回退到手动下载
                    }
                }

                // 第二步：模型缺失则获取列表，依次尝试每个候选（主源失败自动切备用源）
                currentEngineType = EngineDetector.Detect(modelPath);
                if (currentEngineType != EngineType.None)
                {
                    await AutoCheckModel();
                    return;
                }

                for (int attempt = 1; attempt <= AutoDownloadMaxRetries; attempt++)
                {
                    lblStatus.Text = "🔄 正在获取最新模型列表..."; lblStatus.Refresh();
                    List<ModelInfo> models = await FetchModelsAsync();
                    if (models == null || models.Count == 0)
                    {
                        lblStatus.Text = $"❌ 获取模型列表失败，{AutoDownloadRetryDelayMs / 1000} 秒后第 {attempt}/{AutoDownloadMaxRetries} 次重试...";
                        lblStatus.Refresh();
                        await Task.Delay(AutoDownloadRetryDelayMs);
                        continue;
                    }

                    bool ok = false;
                    for (int mi = 0; mi < models.Count && !ok; mi++)
                    {
                        ModelInfo cand = models[mi];
                        if (string.IsNullOrWhiteSpace(cand?.url) || string.IsNullOrWhiteSpace(cand.folder))
                        {
                            Debug.WriteLine($"[t9s2t] 跳过无效模型配置: {cand?.name}");
                            continue;
                        }

                        lblStatus.Text = $"⬇️ 首次运行，正在自动下载 {cand.name}（{cand.size_hint}），请耐心等待...";
                        lblStatus.Refresh();
                        ok = await StartDownloadProcess(cand, silent: true)
                             && EngineDetector.Detect(modelPath) != EngineType.None;

                        if (!ok && mi < models.Count - 1)
                        {
                            lblStatus.Text = $"⏳ {cand.name} 下载失败，正在尝试备用源...";
                            lblStatus.Refresh();
                        }
                    }
                    if (ok) return; // 下载并安装成功，AutoCheckModel 已完成引擎加载

                    if (attempt < AutoDownloadMaxRetries)
                    {
                        lblStatus.Text = $"⏳ 模型下载失败，{AutoDownloadRetryDelayMs / 1000} 秒后第 {attempt + 1}/{AutoDownloadMaxRetries} 次重试...";
                        lblStatus.Refresh();
                        await Task.Delay(AutoDownloadRetryDelayMs);
                    }
                }

                // 全部重试失败：回退到手动下载
                lblStatus.Text = "❌ 模型自动下载失败，请检查网络后点击下方按钮手动重试";
                lblStatus.ForeColor = Color.FromArgb(200, 100, 0);
                btnDownloadModel.Enabled = true;
                btnDownloadModel.Text = "⬇️ 下载模型";
                btnDownloadModel.BackColor = SystemColors.Control;
                btnDownloadModel.ForeColor = SystemColors.ControlText;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[t9s2t] 自动下载流程异常: {ex.Message}");
                lblStatus.Text = "❌ 自动下载异常: " + ex.Message;
                btnDownloadModel.Enabled = true;
            }
            finally
            {
                _autoSetupInProgress = false;
            }
        }

        /// <summary>
        /// 校验已下载的引擎 DLL：文件非空、有 MZ/PE 头，且必须是 64 位（AMD64）原生库。
        /// 与宿主进程位数不匹配的库会导致 "试图加载格式不正确的程序"，必须在下完就拦掉。
        /// </summary>
        private bool VerifyEngineDllsIntegrity()
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            foreach (var dll in RequiredEngineDlls)
            {
                string dllPath = Path.Combine(appDir, dll);
                string reason;
                if (!IsX64NativePe(dllPath, out reason))
                {
                    Debug.WriteLine($"[t9s2t] {dll} 校验失败（{reason}），删除后重新下载");
                    try { File.Delete(dllPath); } catch { }
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 判断文件是否为 64 位（AMD64, machine 0x8664）原生 PE 模块。
        /// 用于在下载阶段就发现 32 位库 / 错误页 / 损坏文件，避免运行时抛 BadImageFormatException。
        /// </summary>
        private static bool IsX64NativePe(string path, out string reason)
        {
            reason = null;
            try
            {
                if (!File.Exists(path)) { reason = "文件不存在"; return false; }
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    if (fs.Length < 0x40) { reason = "文件过小"; return false; }
                    var br = new BinaryReader(fs);
                    if (br.ReadUInt16() != 0x5A4D) { reason = "缺少 MZ 头（可能是错误页）"; return false; }
                    fs.Position = 0x3C;
                    int peOff = br.ReadInt32();
                    if (peOff <= 0 || peOff + 6 > fs.Length) { reason = "PE 偏移非法"; return false; }
                    fs.Position = peOff;
                    if (br.ReadUInt32() != 0x00004550) { reason = "缺少 PE 签名"; return false; }
                    ushort machine = br.ReadUInt16();
                    if (machine != 0x8664)
                    {
                        reason = (machine == 0x014C) ? "是 32 位 DLL" : $"架构不匹配 (0x{machine:X4})";
                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex) { reason = ex.Message; return false; }
        }

        /// <summary>
        /// 宿主进程位数自检。引擎组件只有 64 位版本，32 位进程无法加载，
        /// 提前给出明确提示，代替晦涩的 "试图加载格式不正确的程序"。
        /// </summary>
        private bool EnsureHostIs64Bit()
        {
            if (Environment.Is64BitProcess) return true;
            try
            {
                this.Invoke((MethodInvoker)delegate {
                    lblStatus.Text = "❌ 当前程序以 32 位运行，引擎组件需要 64 位（请使用 x64 版本）";
                    lblStatus.ForeColor = Color.FromArgb(200, 60, 60);
                    lblEngine.Text = "引擎: 位数不匹配";
                });
            }
            catch (Exception ex) { Debug.WriteLine($"[t9s2t] 位数提示刷新失败: {ex.Message}"); }
            Debug.WriteLine("[t9s2t] 宿主进程为 32 位，无法加载 x64 引擎组件");
            return false;
        }

        /// <summary>
        /// 模型已就绪时的统一按钮状态：下载按钮禁用（不允许再次下载），删除按钮可用
        /// </summary>
        private void SetModelReadyButtonState()
        {
            EnsureAutoStartDefault();     // 引擎与模型都就绪时，默认打开开机自启
            btnDownloadModel.Enabled = false;
            btnDownloadModel.Text = "✅ 模型已就绪";
            btnDownloadModel.BackColor = SystemColors.Control;
            btnDownloadModel.ForeColor = SystemColors.ControlText;
            btnDeleteModel.Enabled = true;
            SyncModelStateToRegistry();   // 就绪状态变了，同步给外部
        }

        /// <summary>
        /// 判断本地模型目录是否已安装有效模型
        /// </summary>
        private bool IsModelInstalled()
        {
            return EngineDetector.Detect(modelPath) != EngineType.None;
        }

        // ==================== 模型面板的统一入口（2026-10-10 新增）====================

        /// <summary>
        /// 把「引擎 / 模型」面板摆到用户面前。所有唤起路径（启动参数 / 单实例转发 / 托盘菜单）都走这里，
        /// 避免每个入口各写一套显示逻辑。
        /// </summary>
        private void ShowModelPanel(ModelPanelIntent intent)
        {
            ForceShowMainWindow();

            switch (intent)
            {
                case ModelPanelIntent.Manage:
                    if (IsModelInstalled())
                        lblStatus.Text = "模型已就绪。如需更换或释放空间，可点「删除模型」后重新下载。";
                    else
                        RefreshInstallReasonText();
                    try { btnDeleteModel.Focus(); } catch { }
                    break;

                case ModelPanelIntent.Install:
                default:
                    RefreshInstallReasonText();   // 按实际状态说明「为什么需要装」
                    try { btnDownloadModel.Focus(); } catch { }
                    break;
            }
        }

        /// <summary>按当前状态设置「需要安装」的原因文案（区分缺引擎 / 上次没装完 / 完全没装）</summary>
        private void RefreshInstallReasonText()
        {
            if (!AreEngineDllsReady())
                lblStatus.Text = "⚠️ 缺少引擎组件（onnxruntime.dll / sherpa-onnx-c-api.dll），请先点「下载引擎组件」";
            else if (Directory.Exists(modelPath))
                lblStatus.Text = "⚠️ 检测到上次模型安装未完成（模型目录不完整），建议点下方按钮重新下载";
            else
                lblStatus.Text = "📦 未检测到语音模型，点下方按钮即可下载（约 258MB）";
            lblStatus.ForeColor = Color.FromArgb(200, 100, 0);
        }

        /// <summary>
        /// 把「引擎 / 模型到底能不能用」写到注册表，供外部（t9keyboard）判断，
        /// 而不是只判断进程在不在。只写 HKCU，不需要管理员权限；失败一律忽略。
        /// </summary>
        private void SyncModelStateToRegistry()
        {
            try
            {
                bool engineReady = AreEngineDllsReady();
                bool modelReady = engineReady && EngineDetector.Detect(modelPath) != EngineType.None;
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Rime\Weasel\T9S2T"))
                {
                    if (k == null) return;
                    k.SetValue("EngineReady", engineReady ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("ModelReady", modelReady ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("ModelDir", modelPath, RegistryValueKind.String);
                    k.SetValue("UpdatedAt", (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds, RegistryValueKind.DWord);
                }
            }
            catch { }
        }

        /// <summary>
        /// 把「上次没装完」的模型目录改名挪走（不直接删，避免误伤用户手动放进来的文件）。
        /// 只在准备自动重新下载时调用。
        /// </summary>
        private void QuarantineBrokenModel()
        {
            try
            {
                if (!Directory.Exists(modelPath)) return;
                if (EngineDetector.Detect(modelPath) != EngineType.None) return;
                string brokenDir = modelPath + ".broken";
                try { if (Directory.Exists(brokenDir)) Directory.Delete(brokenDir, true); } catch { }
                Directory.Move(modelPath, brokenDir);
                Debug.WriteLine("[t9s2t] 未完成的模型目录已移到: " + brokenDir);
            }
            catch (Exception ex) { Debug.WriteLine("[t9s2t] 挪走未完成的模型目录失败: " + ex.Message); }
        }

        /// <summary>
        /// 老用户强制升级：本地记录的版本和服务端推荐版本不一致就直接换掉。
        /// 返回 true 表示完成升级（调用方应直接结束当前流程，引擎已在下载流程里重新加载）。
        /// </summary>
        /// <summary>
        /// 安全升级：先下到临时文件、解压到 staging，验证通过才替换旧模型。
        /// 任何一步失败都保持旧模型不动。
        /// </summary>
        private async Task<bool> UpgradeModelAsync(ModelInfo target)
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string staging = Path.Combine(appDir, "model_new");
            string oldDir = Path.Combine(appDir, "model_old");
            string tmp = Path.Combine(Path.GetTempPath(), "upgrade_" + Guid.NewGuid().ToString("N") + ".bin");
            try
            {
                if (Directory.Exists(staging)) Directory.Delete(staging, true);
                Directory.CreateDirectory(staging);

                await DownloadFileAsync(target.url, tmp, (got, total) =>
                {
                    if (total <= 0) return;
                    // 回调在后台线程，必须切回 UI 线程，否则会抛跨线程异常
                    try
                    {
                        if (IsHandleCreated && !IsDisposed)
                            BeginInvoke(new Action(() =>
                                lblStatus.Text = $"⬆️ 正在下载新模型 {got * 100 / total}%（请勿关闭）"));
                    }
                    catch { }
                });

                // 可选：校验 md5，防止网络中断导致的半截包
                if (!string.IsNullOrEmpty(target.md5) && !VerifyMd5(tmp, target.md5))
                {
                    Debug.WriteLine("[t9s2t] 升级失败：md5 不匹配");
                    return false;
                }

                lblStatus.Text = "⬆️ 正在解压新模型…";
                if (TarBz2Extractor.IsTarBz2File(tmp))
                    await TarBz2Extractor.ExtractAsync(tmp, staging);
                else
                    ZipFile.ExtractToDirectory(tmp, staging);

                string found = File.Exists(Path.Combine(staging, "tokens.txt")) ? staging : null;
                if (found == null)
                {
                    foreach (var d in Directory.GetDirectories(staging))
                        if (File.Exists(Path.Combine(d, "tokens.txt"))) { found = d; break; }
                }
                if (found == null)
                {
                    Debug.WriteLine("[t9s2t] 升级失败：解压后找不到模型目录");
                    return false;
                }

                if (Directory.Exists(oldDir)) Directory.Delete(oldDir, true);
                if (Directory.Exists(modelPath)) Directory.Move(modelPath, oldDir);
                try
                {
                    Directory.Move(found, modelPath);
                }
                catch
                {
                    if (Directory.Exists(oldDir)) Directory.Move(oldDir, modelPath);
                    return false;
                }

                WriteLocalModelVersion(target.version);
                _backupModelDir = oldDir;   // 先留着，等新模型真正加载成功再删
                try { if (Directory.Exists(staging)) Directory.Delete(staging, true); } catch { }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[t9s2t] 升级异常: {ex.Message}");
                return false;
            }
            finally
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
            }
        }

        private static bool VerifyMd5(string path, string expect)
        {
            try
            {
                using (var md5 = System.Security.Cryptography.MD5.Create())
                using (var fs = File.OpenRead(path))
                {
                    var hash = BitConverter.ToString(md5.ComputeHash(fs)).Replace("-", "").ToLowerInvariant();
                    return string.Equals(hash, expect.Replace("-", "").Trim().ToLowerInvariant(), StringComparison.Ordinal);
                }
            }
            catch { return false; }
        }

        /// <summary>新模型加载失败时把旧模型换回来</summary>
        private void RollbackModelUpgrade()
        {
            try
            {
                if (string.IsNullOrEmpty(_backupModelDir) || !Directory.Exists(_backupModelDir)) return;
                if (Directory.Exists(modelPath)) Directory.Delete(modelPath, true);
                Directory.Move(_backupModelDir, modelPath);
                _backupModelDir = null;
                Debug.WriteLine("[t9s2t] 已回滚到旧模型");
            }
            catch (Exception ex) { Debug.WriteLine($"[t9s2t] 回滚失败: {ex.Message}"); }
        }

        /// <summary>新模型确认可用后，删掉备份</summary>
        private void CleanupModelBackup()
        {
            try
            {
                if (!string.IsNullOrEmpty(_backupModelDir) && Directory.Exists(_backupModelDir))
                    Directory.Delete(_backupModelDir, true);
                _backupModelDir = null;
            }
            catch { }
        }

        /// <summary>上次升级中途退出（model 没了但 model_old 还在）→ 恢复旧模型</summary>
        private void RecoverInterruptedUpgrade()
        {
            try
            {
                string oldDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model_old");
                if (!Directory.Exists(modelPath) && Directory.Exists(oldDir))
                {
                    Directory.Move(oldDir, modelPath);
                    Debug.WriteLine("[t9s2t] 检测到上次升级中断，已恢复旧模型");
                }
            }
            catch { }
        }

        private async Task<bool> TryUpgradeModelAsync()
        {
            if (_upgrading) return false;
            try
            {
                var remote = await FetchModelsAsync();
                if (remote == null || remote.Count == 0) return false;

                string localVer = ReadLocalModelVersion();

                // 只认「比本地新」的版本，避免服务端清单回退时把用户降级
                ModelInfo target = null;
                foreach (var m in remote)
                {
                    if (string.IsNullOrEmpty(m.version) || !m.published) continue;
                    if (string.CompareOrdinal(m.version, localVer) <= 0) continue;
                    if (target == null || string.CompareOrdinal(m.version, target.version) > 0) target = m;
                }
                if (target == null) return false;

                _upgrading = true;
                lblStatus.ForeColor = SystemColors.ControlText;
                lblStatus.Text = $"⬆️ 发现新模型（{target.version}），正在自动升级，请稍候…";
                lblEngine.Text = "引擎: 升级中";
                lblStatus.Refresh();

                bool ok = await UpgradeModelAsync(target);
                _upgrading = false;
                if (!ok)
                {
                    lblStatus.Text = "⚠️ 新模型下载失败，先继续使用旧模型";
                    return false;
                }

                // 加载新模型；加载失败就回滚，绝不让用户两头落空
                currentEngineType = EngineDetector.Detect(modelPath);
                lblEngine.Text = $"引擎: {EngineDetector.GetDisplayName(currentEngineType)}";
                await LoadEngine();

                if (!IsLoadedOk())
                {
                    RollbackModelUpgrade();
                    currentEngineType = EngineDetector.Detect(modelPath);
                    lblStatus.Text = "⚠️ 新模型加载失败，已回滚到旧模型";
                    await LoadEngine();
                    return false;
                }

                CleanupModelBackup();
                lblStatus.Text = "✅ 模型已升级到 " + target.version + "，可以说话了";
                SyncModelStateToRegistry();
                return true;
            }
            catch (Exception ex)
            {
                _upgrading = false;
                Debug.WriteLine($"[t9s2t] 模型升级失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>引擎是否真的加载成功</summary>
        private bool IsLoadedOk()
        {
            try { return currentEngineType != EngineType.None && Directory.Exists(modelPath); }
            catch { return false; }
        }

        private async Task AutoCheckModel()
        {
            // 先确认宿主进程为 64 位（引擎组件只有 x64 版本）
            if (!EnsureHostIs64Bit()) return;

            // 再检查引擎 DLL
            if (!AreEngineDllsReady())
            {
                UpdateEngineButtonState();
                lblEngine.Text = "引擎: 未就绪";
                return;
            }

            lblStatus.Text = "🔍 正在检测模型..."; lblStatus.Refresh();

            currentEngineType = EngineDetector.Detect(modelPath);

            if (await TryUpgradeModelAsync()) return;

            if (currentEngineType != EngineType.None)
            {
                SetModelReadyButtonState();
                lblEngine.Text = $"引擎: {EngineDetector.GetDisplayName(currentEngineType)}";
                lblStatus.Text = $"✅ {EngineDetector.GetDisplayName(currentEngineType)} 模型已存在，正在加载..."; lblStatus.Refresh();
                await LoadEngine();
            }
            else
            {
                btnDownloadModel.Enabled = true; btnDownloadModel.Text = "⬇️ 下载模型";
                btnDownloadModel.BackColor = SystemColors.Control;
                btnDownloadModel.ForeColor = SystemColors.ControlText;
                btnDeleteModel.Enabled = false;
                lblEngine.Text = "引擎: 未加载";
                lblStatus.Text = "❌ 模型未找到，请点击下方按钮下载";
                lblStatus.ForeColor = SystemColors.ControlText;
                SyncModelStateToRegistry();   // 就绪状态变了，同步给外部
            }
        }


        private async Task LoadEngine()
        {
            try
            {
                // 位数自检：32 位进程加载 64 位原生库必然失败，提前给出明确原因
                if (!EnsureHostIs64Bit()) return;

                engine?.Dispose();
                engine = EngineDetector.DetectAndCreate(modelPath);

                if (engine == null)
                {
                    this.Invoke((MethodInvoker)delegate {
                        lblStatus.Text = "❌ 无法识别模型类型";
                        btnDownloadModel.Enabled = true;
                        btnDownloadModel.Text = "⬇️ 重新下载模型";
                    });
                    return;
                }

                await engine.LoadAsync(modelPath);

                // ==================== 流式处理设置 ====================
                if (engine.SupportsStreaming)
                {
                    if (engine is SherpaEngine) // 1GB Paraformer 走原生流式
                    {
                        vadProcessor = null; // 不使用 VAD
                    }
                    else // SenseVoice 等走 VAD 模拟流式
                    {
                        vadProcessor = new VadStreamProcessor(
                            engine,
                            onResult: (text) => SimulateKeyboardInput(text, isFinal: false), // 实时出字
                            onPartial: (partial) => {
                                try
                                {
                                    this.Invoke((MethodInvoker)delegate {
                                        lblStatus.Text = $"🎤 {partial}";
                                    });
                                }
                                catch { }
                            }
                        );
                    }
                }
                else
                {
                    vadProcessor = null;
                }

                string streamingHint = engine.SupportsStreaming ? " (流式识别)" : "";

                this.Invoke((MethodInvoker)delegate {
                    var sherpa = engine as SherpaEngine;
                    string extraHint = "";
                    if (sherpa != null)
                    {
                        if (sherpa.HasPunctuation) extraHint += " +标点";
                        if (sherpa.HasVad) extraHint += " +VAD";
                    }
                    lblEngine.Text = $"引擎: {engine.EngineName}{streamingHint}{extraHint}";
                    lblEngine.ForeColor = Color.FromArgb(40, 140, 80);
                    lblStatus.Text = "✅ 已就绪 · 按 Ctrl+Alt+D 说话";
                    lblStatus.ForeColor = Color.FromArgb(40, 53, 147);
                    trayIcon.Text = $"t9s2t ({engine.EngineName})";
                });

                Debug.WriteLine($"[LoadEngine] Success: {engine.EngineName}, Streaming={engine.SupportsStreaming}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LoadEngine Error] {ex}");
                // 加载失败：释放引擎实例，允许用户通过"重新下载模型"按钮修复
                try { engine?.Dispose(); } catch { }
                engine = null;

                // 把底层晦涩异常翻译成可操作的提示
                string friendly = "❌ 加载失败: " + ex.Message;
                bool isBitness = ex is BadImageFormatException
                    || (ex.InnerException is BadImageFormatException)
                    || (ex.Message != null && ex.Message.Contains("格式不正确"));
                bool isMissing = ex is DllNotFoundException
                    || (ex.InnerException is DllNotFoundException);

                if (isBitness)
                {
                    friendly = Environment.Is64BitProcess
                        ? "❌ 引擎组件与当前程序位数不匹配（组件需 64 位），请点击按钮重新下载引擎组件"
                        : "❌ 当前程序以 32 位运行，引擎组件需要 64 位，请使用 x64 版本";
                }
                else if (isMissing)
                {
                    friendly = "❌ 缺少系统依赖（引擎组件需 Windows 8 及以上），请升级系统后重试";
                }

                this.Invoke((MethodInvoker)delegate {
                    lblStatus.Text = friendly;
                    btnDownloadModel.Enabled = true;
                    btnDownloadModel.Text = "⬇️ 重新下载模型";
                });
            }
        }

        // ==================== 核心：动态获取模型列表并弹窗选择 ====================
        private async void btnDownloadModel_Click(object sender, EventArgs e)
        {
            // 纵深防御：模型已安装且引擎加载成功时，禁止再次下载（正常情况按钮已禁用）
            if (engine != null && IsModelInstalled())
            {
                SetModelReadyButtonState();
                lblStatus.Text = "✅ 模型已就绪，无需重复下载。如需更换请先删除模型";
                return;
            }

            // 如果引擎组件未就绪，先下载引擎组件
            if (!AreEngineDllsReady())
            {
                bool success = await DownloadEngineDllsAsync();
                if (success)
                {
                    // 引擎就绪后，自动继续模型检测
                    await AutoCheckModel();
                }
                return;
            }

            btnDownloadModel.Enabled = false;
            lblStatus.Text = "🔄 正在获取最新模型列表..."; lblStatus.Refresh();

            List<ModelInfo> models = await FetchModelsAsync();
            if (models == null || models.Count == 0)
            {
                MessageBox.Show("无法获取模型列表，请检查网络连接。", "错误");
                btnDownloadModel.Enabled = true;
                lblStatus.Text = "❌ 获取模型列表失败";
                return;
            }

            // 动态创建模型选择窗口
            using (Form selectForm = new Form())
            {
                selectForm.Text = "请选择要下载的语音模型";
                selectForm.Size = new Size(720, 400);
                selectForm.StartPosition = FormStartPosition.CenterParent;
                selectForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                selectForm.MaximizeBox = false; selectForm.MinimizeBox = false;

                Label lblTip = new Label
                {
                    Text = "官方更新了模型？这里会自动显示最新列表：",
                    Location = new Point(12, 10),
                    Size = new Size(680, 20),
                    Font = new Font("Segoe UI", 9F)
                };

                ListView lvModels = new ListView
                {
                    Location = new Point(12, 36),
                    Size = new Size(680, 270),
                    Font = new Font("Segoe UI", 9.5F),
                    View = View.Details,
                    FullRowSelect = true,
                    GridLines = true,
                    MultiSelect = false,
                    HideSelection = false
                };
                lvModels.Columns.Add("大小", 70, HorizontalAlignment.Left);
                lvModels.Columns.Add("名称", 180, HorizontalAlignment.Left);
                lvModels.Columns.Add("说明", 410, HorizontalAlignment.Left);

                foreach (var m in models)
                {
                    var item = new ListViewItem(m.size_hint ?? "");
                    item.SubItems.Add(m.name ?? "");
                    item.SubItems.Add(m.description ?? "");
                    item.Tag = m; // 保存原始对象用于后续取值
                    lvModels.Items.Add(item);
                }
                if (lvModels.Items.Count > 0) lvModels.Items[0].Selected = true;

                Button btnOK = new Button
                {
                    Text = "开始下载选中模型",
                    Location = new Point(270, 316),
                    Size = new Size(160, 34),
                    DialogResult = DialogResult.OK
                };

                selectForm.Controls.AddRange(new Control[] { lblTip, lvModels, btnOK });
                selectForm.AcceptButton = btnOK;

                if (selectForm.ShowDialog(this) == DialogResult.OK)
                {
                    ModelInfo selected = null;
                    if (lvModels.SelectedItems.Count > 0)
                        selected = (ModelInfo)lvModels.SelectedItems[0].Tag;
                    if (selected != null)
                    {
                        await StartDownloadProcess(selected);
                        return; // AutoCheckModel 已设置好按钮状态
                    }
                }
                // 用户取消或未选择，恢复按钮
                btnDownloadModel.Enabled = true;
            }
        }
        private async Task<List<ModelInfo>> FetchModelsAsync()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                using (var client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) t9s2t-client");
                    client.Encoding = System.Text.Encoding.UTF8;
                    // 尝试从远程获取最新列表
                    string json = await client.DownloadStringTaskAsync(remoteModelsJsonUrl);

                    // 清理 BOM（字节顺序标记）和其他不可见字符
                    if (json.Length > 0 && json[0] == '\uFEFF')
                        json = json.Substring(1);
                    json = json.Trim();

                    Debug.WriteLine($"[t9s2t] 原始 JSON 前 100 字符: {json.Substring(0, Math.Min(100, json.Length))}");

                    var models = JsonConvert.DeserializeObject<List<ModelInfo>>(json);
                _lastModels = models;
                    // 只保留 published=true 的模型，过滤掉测试/占位条目
                    models = models?.FindAll(m => m.published);
                    Debug.WriteLine($"[t9s2t] 远程模型列表获取成功，共 {models?.Count ?? 0} 个已发布模型");
                    return models;
                }
            }
            catch (Exception ex)
            {
                // 如果网络不通或链接失效，使用内置的备用列表
                Debug.WriteLine($"[t9s2t] 远程模型列表获取失败，使用本地备用列表: {ex.Message}");
                var models = JsonConvert.DeserializeObject<List<ModelInfo>>(fallbackJson);
                _lastModels = models;
                return models?.FindAll(m => m.published);
            }
        }

        /// <summary>模型目录里记录的版本号（老用户没有这个文件 → 返回空，会触发升级）</summary>
        private string ReadLocalModelVersion()
        {
            try
            {
                string p = Path.Combine(modelPath, ".version");
                return File.Exists(p) ? File.ReadAllText(p).Trim() : "";
            }
            catch { return ""; }
        }

        private void WriteLocalModelVersion(string version)
        {
            try
            {
                if (string.IsNullOrEmpty(version)) return;
                Directory.CreateDirectory(modelPath);
                File.WriteAllText(Path.Combine(modelPath, ".version"), version);
            }
            catch { }
        }

        private async Task<bool> StartDownloadProcess(ModelInfo selectedModel, bool silent = false)
        {
            btnDownloadModel.Enabled = false;
            btnDeleteModel.Enabled = false;

            ProgressBar progressBar = new ProgressBar
            {
                Location = new Point(29, 90),
                Size = new Size(300, 16),
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Blocks
            };
            this.Controls.Add(progressBar);
            progressBar.BringToFront();

            // 同一个模型的其它镜像，允许下载中途换源
            var sources = new List<string> { selectedModel.url };
            if (_lastModels != null)
            {
                foreach (var m in _lastModels)
                {
                    if (m == null || !m.published) continue;
                    if (!string.Equals(m.version, selectedModel.version, StringComparison.Ordinal)) continue;
                    if (string.IsNullOrEmpty(m.url) || sources.Contains(m.url)) continue;
                    sources.Add(m.url);
                }
            }

            // 默认源固定为家里 NAS：不管清单顺序怎么变，wp.xiaobai.pro 永远排第一
            sources = sources
                .OrderBy(u => new Uri(u).Host.Equals("wp.xiaobai.pro", StringComparison.OrdinalIgnoreCase) ? 0
                            : new Uri(u).Host.Contains("baiyanting.com") ? 1
                            : new Uri(u).Host.Contains("t9.xiaobai.pro") ? 2 : 3)
                .ToList();

            if (sources.Count > 1)
            {
                _switchSourceRequested = false;
                _btnSwitchSource = new Button
                {
                    Text = "下载源",
                    Location = new Point(330, 86),
                    Size = new Size(64, 24),
                    FlatStyle = FlatStyle.System
                };
                _btnSwitchSource.Click += (s2, e2) => ShowSourcePicker(sources);
                this.Controls.Add(_btnSwitchSource);
                _btnSwitchSource.BringToFront();
            }

            lblStatus.Text = $"⬇️ 正在下载 {selectedModel.name}...";
            _pendingVersion = selectedModel.version;
            bool success = await DownloadWithProgress(progressBar, sources, selectedModel.folder, silent);
            if (_btnSwitchSource != null) { this.Controls.Remove(_btnSwitchSource); _btnSwitchSource.Dispose(); _btnSwitchSource = null; }
            if (success) WriteLocalModelVersion(_pendingVersion);

            this.Controls.Remove(progressBar);
            await AutoCheckModel();
            return success;
        }

        /// <summary>下载源列表：点一个就切过去，已下完的分段照旧复用</summary>
        private void ShowSourcePicker(List<string> sources)
        {
            try
            {
                var dlg = new Form
                {
                    Text = "选择下载源",
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    ClientSize = new Size(360, 40 + Math.Min(6, sources.Count) * 26 + 40),
                    BackColor = Color.FromArgb(250, 250, 252),
                    TopMost = true
                };

                var list = new ListBox
                {
                    Location = new Point(16, 14),
                    Size = new Size(328, Math.Min(6, sources.Count) * 26),
                    Font = new Font("Microsoft YaHei UI", 9F),
                    BorderStyle = BorderStyle.FixedSingle
                };
                for (int i = 0; i < sources.Count; i++)
                {
                    string host = new Uri(sources[i]).Host;
                    string tag = (i == 0) ? "（默认）" : "";
                    if (host == _activeSourceHost) tag += "  ← 当前";
                    list.Items.Add($"{i + 1}. {host} {tag}");
                }
                list.SelectedIndex = 0;
                dlg.Controls.Add(list);

                var ok = new Button { Text = "切换到该源", DialogResult = DialogResult.OK, Location = new Point(170, dlg.ClientSize.Height - 34), Size = new Size(100, 26) };
                var cancel = new Button { Text = "取消", DialogResult = DialogResult.Cancel, Location = new Point(276, dlg.ClientSize.Height - 34), Size = new Size(70, 26) };
                dlg.Controls.Add(ok);
                dlg.Controls.Add(cancel);
                dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;

                if (dlg.ShowDialog(this) == DialogResult.OK && list.SelectedIndex >= 0)
                {
                    _requestedSourceIndex = list.SelectedIndex;
                    _switchSourceRequested = true;
                    lblStatus.Text = "🔁 正在切换到 " + new Uri(sources[list.SelectedIndex]).Host + " ...";
                }
            }
            catch (Exception ex) { Debug.WriteLine("[t9s2t] 打开下载源列表失败: " + ex.Message); }
        }

        /// <summary>当前显示中的下载源主机名，便于用户看清换到了哪</summary>
        private string _activeSourceHost = "";

        /// <summary>下载/解压过程日志，排查用户现场问题用（%TEMP%\t9s2t_dl.log）</summary>
        internal static void DLog(string msg)
        {
            try
            {
                File.AppendAllText(Path.Combine(Path.GetTempPath(), "t9s2t_dl.log"),
                    DateTime.Now.ToString("HH:mm:ss.fff") + "  " + msg + "\r\n");
            }
            catch { }
        }

        private void ReportProgress(ProgressBar progressBar, long got, long total)
        {
            try
            {
                this.BeginInvoke((MethodInvoker)delegate
                {
                    if (total > 0)
                    {
                        progressBar.Style = ProgressBarStyle.Blocks;
                        int pct = (int)Math.Min(100, got * 100 / total);
                        progressBar.Value = pct;
                        lblStatus.Text = $"⬇️ [{_activeSourceHost}] {pct}%  ({got / 1048576}MB / {total / 1048576}MB)  卡住可点「换源」";
                    }
                    else
                    {
                        progressBar.Style = ProgressBarStyle.Marquee;
                        lblStatus.Text = $"⬇️ [{_activeSourceHost}] 已下载 {got / 1048576} MB";
                    }
                });
            }
            catch { }
        }

        /// <summary>
        /// 多源下载：4 线程分段，切换源时已下完的分段直接复用，只需补下没完的。
        /// 用户点「换源」或者某个源彻底失败，就自动换到下一个。
        /// </summary>
        private async Task DownloadFromSourcesAsync(string archivePath, List<string> urls, ProgressBar progressBar)
        {
            if (urls == null || urls.Count == 0) throw new IOException("没有可用的下载源");

            long total = 0;
            foreach (var u in urls) { total = GetRemoteLength(u); DLog($"HEAD {new Uri(u).Host} -> {total}"); if (total > 0) break; }

            // 小文件或探不到长度：走原来的单线程逻辑，失败也能换源
            if (total <= 0 || total < 4 * 1024 * 1024)
            {
                Exception last = null;
                foreach (var u in urls)
                {
                    _activeSourceHost = new Uri(u).Host;
                    try { await DownloadFileAsync(u, archivePath, (g, t) => ReportProgress(progressBar, g, t), 1); return; }
                    catch (Exception ex) { last = ex; }
                }
                throw last ?? new IOException("所有下载源都失败了");
            }

            const int PARTS = 4;
            long partSize = total / PARTS;
            var expected = new long[PARTS];
            var partFiles = new string[PARTS];
            for (int i = 0; i < PARTS; i++)
            {
                expected[i] = (i == PARTS - 1) ? total - partSize * (PARTS - 1) : partSize;
                partFiles[i] = archivePath + ".part" + i;
            }

            int src = 0, guard = 0;
            _requestedSourceIndex = -1;
            while (true)
            {
                _switchSourceRequested = false;
                if (_requestedSourceIndex >= 0 && _requestedSourceIndex < urls.Count)
                {
                    src = _requestedSourceIndex;
                    _requestedSourceIndex = -1;
                }
                string url = urls[src % urls.Count];
                _activeSourceHost = new Uri(url).Host;

                DLog($"开始从 {_activeSourceHost} 下载 total={total}");
                bool ok = await DownloadPartsAsync(url, partFiles, expected, total, progressBar);
                DLog($"源 {_activeSourceHost} 结果={ok}");
                if (ok) break;

                if (++guard > urls.Count * 2) throw new IOException("所有下载源都失败了，请检查网络后重试");
                src++;
                Debug.WriteLine($"[t9s2t] 切换下载源 → {urls[src % urls.Count]}");
            }

            using (var dst = new FileStream(archivePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                for (int i = 0; i < PARTS; i++)
                {
                    using (var srcFs = new FileStream(partFiles[i], FileMode.Open, FileAccess.Read))
                        srcFs.CopyTo(dst);
                }
            }
            for (int i = 0; i < PARTS; i++) { try { File.Delete(partFiles[i]); } catch { } }
            if (new FileInfo(archivePath).Length != total) throw new IOException("分片合并后长度不符");
        }

        /// <summary>从单个源下载尚未完成的分段；返回 false 表示被打断或失败（外层换源）</summary>
        private async Task<bool> DownloadPartsAsync(string url, string[] partFiles, long[] expected, long total, ProgressBar progressBar)
        {
            var tasks = new List<Task>();
            var done = new long[partFiles.Length];
            long baseOffset = 0;

            for (int i = 0; i < partFiles.Length; i++)
            {
                int idx = i;
                long start = baseOffset;
                long end = baseOffset + expected[idx] - 1;
                baseOffset += expected[idx];

                if (File.Exists(partFiles[idx]) && new FileInfo(partFiles[idx]).Length == expected[idx])
                {
                    done[idx] = expected[idx];   // 上次（或上一个源）已经下完
                    continue;
                }

                tasks.Add(Task.Run(() =>
                {
                    var req = (HttpWebRequest)WebRequest.Create(url);
                    req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                    req.Accept = "*/*";
                    req.AllowAutoRedirect = true;
                    req.Timeout = 30000;
                    req.ReadWriteTimeout = 20000;   // 卡住就尽快失败换源
                    req.AddRange(start, end);

                    using (var resp = (HttpWebResponse)req.GetResponse())
                    {
                        if (resp.StatusCode != HttpStatusCode.PartialContent)
                            throw new IOException("该源不支持分段下载");
                        using (var st = resp.GetResponseStream())
                        using (var fs = new FileStream(partFiles[idx], FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            var buf = new byte[65536];
                            int n;
                            while ((n = st.Read(buf, 0, buf.Length)) > 0)
                            {
                                if (_switchSourceRequested) throw new OperationCanceledException();
                                fs.Write(buf, 0, n);
                                done[idx] += n;
                                long sum = 0;
                                for (int k = 0; k < done.Length; k++) sum += done[k];
                                ReportProgress(progressBar, sum, total);
                            }
                        }
                    }
                }));
            }

            try
            {
                await Task.WhenAll(tasks);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> DownloadWithProgress(ProgressBar progressBar, List<string> urls, string targetFolder, bool silent = false)
        {
            string archivePath = null;
            // 解压目标固定到程序目录，不能用 "."（工作目录在自启动时会变成 system32 之类）
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string targetDir = Path.Combine(appDir, targetFolder);
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                // 1. 清理可能存在的旧模型文件夹
                if (Directory.Exists(modelPath)) Directory.Delete(modelPath, true);
                if (Directory.Exists(targetDir)) Directory.Delete(targetDir, true);

                // 2. 下载文件（带超时 + 断点续传，中途断网可续，不必重下 258MB）
                archivePath = Path.Combine(Path.GetTempPath(), "model_temp_" + Guid.NewGuid().ToString("N") + ".bin");
                await DownloadFromSourcesAsync(archivePath, urls, progressBar);

                // 完整性校验：文件过小（<1MB）说明下载到的是错误页而不是模型压缩包
                long archiveSize = new FileInfo(archivePath).Length;
                if (archiveSize < 1048576)
                    throw new InvalidDataException($"下载的文件异常（仅 {archiveSize} 字节），可能是错误页面而非模型文件。");

                progressBar.Style = ProgressBarStyle.Blocks;
                progressBar.Value = 100;
                lblStatus.Text = "📦 下载完成，正在解压...";
                lblStatus.Refresh();

                // 3. 根据文件内容（魔数）判断压缩格式
                bool isTarBz2File = TarBz2Extractor.IsTarBz2File(archivePath);
                DLog($"开始解压 {isTarBz2File} size={archiveSize}");
                if (isTarBz2File)
                {
                    await TarBz2Extractor.ExtractAsync(archivePath, appDir);
                }
                else
                {
                    ZipFile.ExtractToDirectory(archivePath, appDir);
                }
                File.Delete(archivePath);
                archivePath = null;

                DLog("解压完成");
                // 4. 智能查找解压后的模型目录
                string extractedFolder = null;

                // 情况 A：解压出了 JSON 中指定的 folder 目录
                if (Directory.Exists(targetDir))
                {
                    extractedFolder = targetDir;
                }
                // 情况 B：寻找任何包含已知模型文件的目录
                foreach (var dir in Directory.GetDirectories(appDir))
                {
                    // SenseVoice / Paraformer 模型
                    if (File.Exists(Path.Combine(dir, "model.int8.onnx")) ||
                        File.Exists(Path.Combine(dir, "encoder.int8.onnx")) ||
                        File.Exists(Path.Combine(dir, "tokens.txt")))
                    { extractedFolder = dir; break; }
                }

                // 5. 将找到的目录重命名为 "model"（已经是 model 则无需移动）
                if (extractedFolder != null && Directory.Exists(extractedFolder))
                {
                    if (!string.Equals(
                            Path.GetFullPath(extractedFolder).TrimEnd('\\'),
                            Path.GetFullPath(modelPath).TrimEnd('\\'),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        Directory.Move(extractedFolder, modelPath);
                    }
                    lblStatus.Text = "✅ 模型安装完成！";
                    return true;
                }
                else
                {
                    DLog("解压后没找到模型目录，appDir 下的目录: " + string.Join(",", Directory.GetDirectories(appDir)));
                    throw new DirectoryNotFoundException("解压后未找到有效的模型目录结构。\n请检查压缩包是否正确。");
                }
            }
            catch (Exception ex)
            {
                // 清理未完成的临时下载文件
                if (archivePath != null && File.Exists(archivePath))
                    try { File.Delete(archivePath); } catch { }

                if (silent)
                {
                    // 自动下载模式：不弹窗打断重试流程，仅在状态栏提示，按钮状态由调用方控制
                    Debug.WriteLine($"[t9s2t] 自动下载失败: {ex.Message}");
                    lblStatus.Text = "❌ 下载失败: " + ex.Message;
                }
                else
                {
                    MessageBox.Show($"下载或解压失败: {ex.Message}\n\n排查建议：\n1. 检查链接是否已过期\n2. 检查网络是否可访问下载地址", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "❌ 下载失败";
                    btnDownloadModel.Enabled = true;
                    btnDownloadModel.Text = "⬇️ 重新下载模型";
                }
                return false;
            }
        }




        private void btnDeleteModel_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(modelPath))
            {
                lblStatus.Text = "❌ 未找到模型目录，无需删除";
                _ = AutoCheckModel();
                return;
            }

            // 先算占用空间，让用户在点「确定」之前知道自己在删什么
            long sizeMB = 0;
            try
            {
                foreach (var f in new DirectoryInfo(modelPath).EnumerateFiles("*", SearchOption.AllDirectories))
                    sizeMB += f.Length;
                sizeMB = sizeMB / 1024 / 1024;
            }
            catch { }

            DialogResult r = MessageBox.Show(
                $"将删除语音模型（约 {sizeMB} MB）：\n{modelPath}\n\n" +
                "删除后「按住 Ctrl+Alt+D 语音输入」将不可用，可随时重新下载。\n\n确定删除吗？",
                "删除语音模型", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (r != DialogResult.Yes) return;

            // ★ 顺序很重要：必须先把引擎和 VAD 释放掉再删文件。
            // ONNX Runtime 会持有 model.onnx 等文件的句柄，先删会抛 IOException（原来的顺序正好是反的）。
            try { engine?.Dispose(); } catch { }
            engine = null;
            vadProcessor = null;
            currentEngineType = EngineType.None;

            string delErr = null;
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try { Directory.Delete(modelPath, true); delErr = null; break; }
                catch (Exception ex)
                {
                    delErr = ex.Message;
                    Thread.Sleep(300);   // 文件句柄释放有延迟，稍等再试
                }
            }

            if (delErr != null)
                MessageBox.Show("删除失败：" + delErr + "\n\n请关闭其他正在占用模型的程序后重试。",
                                "删除失败", MessageBoxButtons.OK, MessageBoxIcon.Error);

            lblEngine.Text = "引擎: 未加载";
            lblEngine.ForeColor = Color.FromArgb(120, 120, 120);
            _ = AutoCheckModel();          // 无论成功与否都刷新按钮状态
            SyncModelStateToRegistry();
        }



        private readonly object _inputLock = new object();  // 保护键盘/剪贴板/引擎操作的线程安全锁
        private DateTime _lastPartialTime = DateTime.MinValue;  // partial 更新时间戳（节流用）
        private const int PartialThrottleMs = 200;  // partial 更新最小间隔（毫秒）
        private string _lastDisplayedPartial = "";  // 上次显示的 partial 文本（去重用）

        private void SimulateKeyboardInput(string text, bool isFinal = false)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            if (!isFinal)
            {
                // partial：不模拟到目标窗口（避免"BACKSPACE删除-粘贴"肉眼可见的闪烁）
                // 实时进度只在托盘图标 tooltip 上显示，让用户能看到识别中但不会出现闪烁
                try
                {
                    this.BeginInvoke((MethodInvoker)delegate {
                        trayIcon.Text = $"🎤 {text}";
                    });
                }
                catch { }
                return;
            }

            // final：原子化粘贴最终结果到目标窗口（一次性出现，不闪烁）
            lock (_inputLock)
            {
                try
                {
                    ForceForegroundWindow();

                    // 关键修复：如果 Alt 仍按着，先临时释放，避免 Alt+Space 触发系统菜单
                    // 场景：用户松开 D 时钩子拦截了 D 的 KEYUP，但 Ctrl/Alt 可能仍按着
                    // 此时发送 Space 会被系统识别为 Alt+Space，弹出窗口控制菜单
                    bool altDown = (GetAsyncKeyState(VK_MENU) & 0x8000) != 0;
                    if (altDown)
                    {
                        keybd_event((byte)Keys.Menu, 0, KEYEVENTF_KEYUP, IntPtr.Zero);
                        Thread.Sleep(20);
                    }

                    Clipboard.SetText(text);
                    Thread.Sleep(50);  // 增加等待时间，避免剪贴板未就绪就发送 ^v
                    SendKeys.SendWait("^v");
                    SendKeys.SendWait(" ");  // 最终结果加空格

                    // 不主动恢复 Alt：让用户自己控制 Alt 状态，避免干扰用户的实际输入
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[SimulateKeyboardInput Error] {ex.Message}");
                    try { FallbackTypeText(text); } catch { }
                }
            }

            // UI 更新在 lock 外
            try
            {
                this.BeginInvoke((MethodInvoker)delegate {
                    lblStatus.Text = $"✅ 已输入: {text}";
                    trayIcon.Text = $"✅ 已输入: {text}";
                });
            }
            catch { }
        }

        // DeletePreviousPartial 已废弃：partial 不再模拟到目标窗口，无需删除中间结果



        private void InitMicrophone()
        {
            if (WaveInEvent.DeviceCount < 1) { lblStatus.Text = "❌ 未检测到麦克风！"; return; }
            waveIn = new WaveInEvent { DeviceNumber = 0, WaveFormat = new WaveFormat(16000, 1) };
            waveIn.DataAvailable += WaveIn_DataAvailable;
        }

        private void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
        {
            if (!isRecording || engine == null) return;

            lock (_inputLock)
            {
                if (!isRecording) return;  // double-check：获取锁后可能已停止录音

                if (engine.SupportsStreaming && engine is SherpaEngine sherpaEngine)
                {
                    // 1GB Paraformer 流式处理
                    sherpaEngine.AcceptAudio(e.Buffer, e.BytesRecorded);

                    if (sherpaEngine.IsEndpoint())
                    {
                        // 端点检测（停顿分句）：获取结果并重置 stream（不调用 InputFinished）
                        string finalText = sherpaEngine.GetResultAndReset();
                        if (!string.IsNullOrWhiteSpace(finalText))
                            SimulateKeyboardInput(finalText, isFinal: true);
                    }
                    else
                    {
                        string partial = sherpaEngine.GetPartialResult();
                        // 节流+去重：仅当文本变化且距上次更新超过 200ms 时才更新
                        if (!string.IsNullOrEmpty(partial) && partial != _lastDisplayedPartial)
                        {
                            var now = DateTime.Now;
                            if ((now - _lastPartialTime).TotalMilliseconds >= PartialThrottleMs)
                            {
                                _lastPartialTime = now;
                                _lastDisplayedPartial = partial;
                                SimulateKeyboardInput(partial, isFinal: false);
                            }
                        }
                    }
                }
                else if (vadProcessor != null)
                {
                    // SenseVoice 等使用 VAD
                    vadProcessor.ProcessAudio(e.Buffer, e.BytesRecorded);
                }
                else if (engine != null && !engine.SupportsStreaming)
                {
                    // 离线模式（Paraformer-large 等）：积累音频，松开后一次性识别
                    engine.AcceptAudio(e.Buffer, e.BytesRecorded);
                }
            }
        }


        private void ForceForegroundWindow()
        {
            try
            {
                IntPtr targetWnd = GetForegroundWindow();

                // 如果前台窗口是自己的窗口（主窗体或录音提示窗），回退到录音前保存的目标窗口
                if (targetWnd == this.Handle ||
                    (recordingIndicator != null && targetWnd == recordingIndicator.Handle))
                {
                    targetWnd = _lastTargetWindow;
                }

                if (targetWnd == IntPtr.Zero || targetWnd == this.Handle) return;

                uint foreThread = GetWindowThreadProcessId(targetWnd, out _);
                uint thisThread = GetWindowThreadProcessId(this.Handle, out _);

                if (foreThread != thisThread)
                    AttachThreadInput(foreThread, thisThread, true);

                SetForegroundWindow(targetWnd);

                if (foreThread != thisThread)
                    AttachThreadInput(foreThread, thisThread, false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ForceForegroundWindow] {ex.Message}");
            }
        }

        public void StartRecording()
        {
            if (isRecording || engine == null || waveIn == null) return;

            lock (_inputLock)
            {
                if (isRecording) return;  // double-check
                isRecording = true;
                engine.Reset();
                vadProcessor?.Reset();
                waveIn.StartRecording();
            }

            // 在显示录音提示窗之前，保存当前目标窗口句柄（防止提示窗抢焦点）
            _lastTargetWindow = GetForegroundWindow();

            string modeHint = engine.SupportsStreaming ? " (流式)" : "";
            try
            {
                this.BeginInvoke((MethodInvoker)delegate {
                    lblStatus.Text = $"🎤 {engine.EngineName} 正在录音{modeHint}... (松开 Ctrl+Alt+D 结束)";
                    lblStatus.ForeColor = Color.FromArgb(200, 50, 50);
                    trayIcon.Text = $"🎤 {engine.EngineName} 录音中...";
                    ShowRecordingIndicator();
                });
            }
            catch { }
        }

        // ==================== 录音浮动提示 ====================

        private void ShowRecordingIndicator()
        {
            if (recordingIndicator == null)
            {
                recordingIndicator = new NonActivatingForm
                {
                    FormBorderStyle = FormBorderStyle.None,
                    StartPosition = FormStartPosition.Manual,
                    ShowInTaskbar = false,
                    TopMost = true,
                    Width = 180,
                    Height = 44,
                    BackColor = Color.FromArgb(230, 57, 70),
                    Opacity = 0.92,
                    ControlBox = false,
                    Text = ""
                };

                var lbl = new Label
                {
                    Text = "● 正在识别...(松开结束)",
                    ForeColor = Color.White,
                    Font = new Font("Microsoft YaHei UI", 11, FontStyle.Bold),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                recordingIndicator.Controls.Add(lbl);

                // 圆角
                recordingIndicator.Region = System.Drawing.Region.FromHrgn(
                    CreateRoundRectRgn(0, 0, recordingIndicator.Width, recordingIndicator.Height, 16, 16));
            }

            // 定位到屏幕底部居中
            var screen = Screen.PrimaryScreen.WorkingArea;
            recordingIndicator.Location = new Point(
                screen.X + (screen.Width - recordingIndicator.Width) / 2,
                screen.Y + screen.Height - recordingIndicator.Height - 80);

            recordingIndicator.Show();
        }

        private void HideRecordingIndicator()
        {
            if (recordingIndicator != null && recordingIndicator.Visible)
                recordingIndicator.Hide();
        }

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int x1, int y1, int x2, int y2, int cx, int cy);

        public void StopRecording()
        {
            if (!isRecording) return;

            // 先停止录音设备（会触发最后的 DataAvailable），再在锁内设置 isRecording=false
            // 这样最后几帧音频不会被丢弃
            waveIn.StopRecording();

            // 获取 lock，确保录音线程的 DataAvailable 已完成
            lock (_inputLock)
            {
                isRecording = false;

                if (engine.SupportsStreaming && engine is SherpaEngine sherpaEngine)
                {
                    string text = sherpaEngine.GetFinalResult();
                    if (!string.IsNullOrWhiteSpace(text))
                        SimulateKeyboardInput(text, isFinal: true);  // reentrant lock，一次性粘贴
                }
                else if (vadProcessor != null && engine.SupportsStreaming)
                {
                    vadProcessor.Flush();
                }
                else if (engine != null && !engine.SupportsStreaming && vadProcessor == null)
                {
                    // 离线模型（Paraformer-large）：录音结束后一次性识别整段音频
                    string text = engine.GetFinalResult();
                    if (!string.IsNullOrWhiteSpace(text))
                        SimulateKeyboardInput(text, isFinal: true);
                }
            }

            _lastDisplayedPartial = "";  // 重置去重状态

            // UI 更新用 BeginInvoke 避免阻塞
            try
            {
                this.BeginInvoke((MethodInvoker)delegate {
                    lblStatus.Text = $"✅ {engine.EngineName} 识别完成，等待下次输入";
                    lblStatus.ForeColor = Color.FromArgb(40, 53, 147);
                    trayIcon.Text = $"t9s2t ({engine.EngineName}) 按住Ctrl+Alt+D";
                    HideRecordingIndicator();
                });
            }
            catch { }
        }




        // 最终保底方案：逐字符模拟输入（最慢但最稳）
        private void FallbackTypeText(string text)
        {
            try
            {
                foreach (char c in text)
                {
                    SendKeys.SendWait(c.ToString());
                    Thread.Sleep(8); // 适当延时
                }
            }
            catch { }
        }

        // ==================== 非激活窗体（录音提示用） ====================
        /// <summary>
        /// 不会抢夺焦点的窗体，用于录音提示悬浮窗。
        /// ShowWithoutActivate=true 阻止 Show() 激活窗口；
        /// WS_EX_NOACTIVATE(0x08000000) 阻止鼠标点击激活窗口。
        /// </summary>
        private class NonActivatingForm : Form
        {
            protected override CreateParams CreateParams
            {
                get
                {
                    var cp = base.CreateParams;
                    cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE：阻止窗口被激活
                    return cp;
                }
            }
        }






    }
}
