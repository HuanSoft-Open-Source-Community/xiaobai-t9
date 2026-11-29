; weasel installation script
!include FileFunc.nsh
!include LogicLib.nsh
!include MUI2.nsh
!include x64.nsh
!include winVer.nsh
!include nsProcess.nsh
Unicode true
;--------------------------------
; General
; 未指定版本号时用当天日期（YYYY.MM.DD）：
; 直接双击根目录的 package.bat 就能出包，不用再手改版本号
!ifndef WEASEL_VERSION
!define /date WEASEL_VERSION "%Y.%m.%d"
!endif
!ifndef WEASEL_BUILD
!define WEASEL_BUILD 0
!endif
!define WEASEL_ROOT $INSTDIR\xiaobait9-${WEASEL_VERSION}
!define REG_UNINST_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\Weasel"
; The name of the installer
Name "小白T9输入法 ${WEASEL_VERSION}"
; The file to write
OutFile "archives\xiaobait9-${WEASEL_VERSION}-installer.exe"
VIProductVersion "${WEASEL_VERSION}.${WEASEL_BUILD}"
VIAddVersionKey /LANG=2052 "ProductName" "小白T9输入法"
VIAddVersionKey /LANG=2052 "Comments" "Powered by RIME | 中州韻輸入法引擎"
VIAddVersionKey /LANG=2052 "CompanyName" "xiaobai.pro"
VIAddVersionKey /LANG=2052 "LegalCopyright" "Copyleft RIME Developers"
VIAddVersionKey /LANG=2052 "FileDescription" "小白T9输入法"
VIAddVersionKey /LANG=2052 "FileVersion" "${WEASEL_VERSION}"
!define MUI_ICON ..\resource\weasel.ico
SetCompressor lzma
; Request application privileges for Windows Vista
RequestExecutionLevel admin
;--------------------------------
; 安装成功标志：由 .onInstSuccess 置 "1"，.onGUIEnd 据此决定是否自动打开使用教程
Var HelpMeFlag
;--------------------------------
; Pages
!insertmacro MUI_PAGE_LICENSE "LICENSE.txt"
!insertmacro MUI_PAGE_INSTFILES
; 完成页：不加“运行”复选框，安装成功后由 .onGUIEnd 自动打开桌面上的 helpme 教程（零点击）
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH
;--------------------------------
; Languages
!insertmacro MUI_LANGUAGE "TradChinese"
LangString DISPLAYNAME ${LANG_TRADCHINESE} "小白T9输入法"
LangString LNKFORMANUAL ${LANG_TRADCHINESE} "說明書"
LangString LNKFORSETTING ${LANG_TRADCHINESE} "輸入法設定"
LangString LNKFORDICT ${LANG_TRADCHINESE} "用戶詞典管理"
LangString LNKFORSYNC ${LANG_TRADCHINESE} "用戶資料同步"
LangString LNKFORNUMKEYBOARD ${LANG_TRADCHINESE} "鍵盤驅動"
LangString LNKFORCONFIG ${LANG_TRADCHINESE} "設定"
LangString LNKFORT9SKIN ${LANG_TRADCHINESE} "皮肤编辑器"
LangString LNKFORT9keyboard ${LANG_TRADCHINESE} "软键盘"
LangString LNKFORDEPLOY ${LANG_TRADCHINESE} "重新部署"
LangString LNKFORSERVER ${LANG_TRADCHINESE} "啟動算法服務"
LangString LNKFORUSERFOLDER ${LANG_TRADCHINESE} "用戶文件夾"
LangString LNKFORAPPFOLDER ${LANG_TRADCHINESE} "程序文件夾"
LangString LNKFORUPDATER ${LANG_TRADCHINESE} "檢查新版本"
LangString LNKFORSETUP ${LANG_TRADCHINESE} "安裝選項"
LangString LNKFORHELPME ${LANG_TRADCHINESE} "新手教學"
LangString LNKFORTUTOR_DESK ${LANG_TRADCHINESE} "小白T9新手教學"
LangString LNKFORUNINSTALL ${LANG_TRADCHINESE} "卸載"
LangString CONFIRMATION ${LANG_TRADCHINESE} "安裝前，請先卸載舊版本的小白T9输入法。$\n$\n按下「確定」移除舊版本，按下「取消」放棄本次安裝。"
LangString SYSTEMVERSIONNOTOK ${LANG_TRADCHINESE} "您的系统不被支持，最低系統要求:Windows 8.1!"
!insertmacro MUI_LANGUAGE "SimpChinese"
LangString DISPLAYNAME ${LANG_SIMPCHINESE} "小白T9输入法"
LangString LNKFORMANUAL ${LANG_SIMPCHINESE} "说明书"
LangString LNKFORSETTING ${LANG_SIMPCHINESE} "输入法设定"
LangString LNKFORDICT ${LANG_SIMPCHINESE} "用户词典管理"
LangString LNKFORSYNC ${LANG_SIMPCHINESE} "用户资料同步"
LangString LNKFORNUMKEYBOARD ${LANG_SIMPCHINESE} "键盘驱动"
LangString LNKFORCONFIG ${LANG_SIMPCHINESE} "设置"
LangString LNKFORT9SKIN ${LANG_SIMPCHINESE} "皮肤编辑器"
LangString LNKFORT9keyboard ${LANG_SIMPCHINESE} "软键盘"
LangString LNKFORDEPLOY ${LANG_SIMPCHINESE} "重新部署"
LangString LNKFORSERVER ${LANG_SIMPCHINESE} "启动算法服务"
LangString LNKFORUSERFOLDER ${LANG_SIMPCHINESE} "用户文件夹"
LangString LNKFORAPPFOLDER ${LANG_SIMPCHINESE} "程序文件夹"
LangString LNKFORUPDATER ${LANG_SIMPCHINESE} "检查新版本"
LangString LNKFORSETUP ${LANG_SIMPCHINESE} "安装选项"
LangString LNKFORHELPME ${LANG_SIMPCHINESE} "新手教程"
LangString LNKFORTUTOR_DESK ${LANG_SIMPCHINESE} "小白T9新手教程"
LangString LNKFORUNINSTALL ${LANG_SIMPCHINESE} "卸载"
LangString CONFIRMATION ${LANG_SIMPCHINESE} '安装前，请先卸载旧版本的小白T9输入法。$\n$\n点击 "确定" 移除旧版本，或点击 "取消" 放弃本次安装。'
LangString SYSTEMVERSIONNOTOK ${LANG_SIMPCHINESE} "您的系統不被支持，最低系统要求:Windows 8.1!"



!insertmacro MUI_LANGUAGE "English"

LangString DISPLAYNAME ${LANG_ENGLISH} "xiaobaiT9"
LangString LNKFORMANUAL ${LANG_ENGLISH} "Manual"
LangString LNKFORSETTING ${LANG_ENGLISH} "Settings"
LangString LNKFORDICT ${LANG_ENGLISH} "Dictionary Manager"
LangString LNKFORSYNC ${LANG_ENGLISH} "Sync User Profile"
LangString LNKFORNUMKEYBOARD ${LANG_ENGLISH} "Keyboard driver"
LangString LNKFORCONFIG ${LANG_ENGLISH} "Settings"
LangString LNKFORT9SKIN ${LANG_ENGLISH} "T9 Skin"
LangString LNKFORT9keyboard ${LANG_ENGLISH} "T9 keyboard"
LangString LNKFORDEPLOY ${LANG_ENGLISH} "Deploy"
LangString LNKFORSERVER ${LANG_ENGLISH} "xiaobaiT9 Server"
LangString LNKFORUSERFOLDER ${LANG_ENGLISH} "User Folder"
LangString LNKFORAPPFOLDER ${LANG_ENGLISH} "App Folder"
LangString LNKFORUPDATER ${LANG_ENGLISH} "Check for Updates"
LangString LNKFORSETUP ${LANG_ENGLISH} "Installation Preference"
LangString LNKFORHELPME ${LANG_ENGLISH} "Getting Started"
LangString LNKFORTUTOR_DESK ${LANG_ENGLISH} "xiaobaiT9 Tutorial"
LangString LNKFORUNINSTALL ${LANG_ENGLISH} "Uninstall"
LangString CONFIRMATION ${LANG_ENGLISH} "Before installation, please uninstall the old version of Weasel.$\n$\nPress 'OK' to remove the old version, or 'Cancel' to abort installation."
LangString SYSTEMVERSIONNOTOK ${LANG_ENGLISH} "Your system not supported, minimium system required: Windows 8.1!"

; ==================== t9s2t 快捷方式名称 ====================
LangString LNKFORT9S2T ${LANG_TRADCHINESE} "语音输入工具"
LangString LNKFORT9S2T ${LANG_SIMPCHINESE} "语音输入工具"
LangString LNKFORT9S2T ${LANG_ENGLISH} "Voice Input Tool"
; ============================================================

;--------------------------------
Function .onInit
  ; if not version >= 8.1, quit and MessageBox(if not silent)
  ${IfNot} ${AtLeastWin8.1}
    IfSilent toquit
    MessageBox MB_OK '$(SYSTEMVERSIONNOTOK)'
  toquit:
    Quit
  ${EndIf}
  ; 强制设置安装目录，根据系统架构和 Windows 版本
  ${If} ${IsNativeARM64}
    StrCpy $INSTDIR "$PROGRAMFILES64\Rime"
  ${ElseIf} ${IsNativeAMD64}
    StrCpy $INSTDIR "$PROGRAMFILES64\Rime"
  ${Else}
    StrCpy $INSTDIR "$PROGRAMFILES\Rime"
  ${EndIf}
  ReadRegStr $R0 HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\Weasel" "UninstallString"
  StrCmp $R0 "" done
  StrCpy $0 "Upgrade"
  IfSilent uninst 0
  MessageBox MB_OKCANCEL|MB_ICONINFORMATION "$(CONFIRMATION)" IDOK uninst
  Abort
uninst:
  nsExec::ExecToLog 'taskkill /F /IM numkeyboard.exe'
  nsExec::ExecToLog 'taskkill /F /IM helpme.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9keyboard.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9configui.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9skin.exe'
  nsExec::ExecToLog 'taskkill /F /IM update.exe'
  nsExec::ExecToLog 'taskkill /F /IM WeaselServer.exe'
  nsExec::ExecToLog 'taskkill /F /IM WeaselDeployer.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9s2t.exe'
  ; 【防竞态】安装全程禁用看门狗任务，避免它在 File 覆盖间隙把旧 server 拉起来
  ; 重新锁文件；尾声统一启动新版 server 后再启用
  nsExec::ExecToLog '"$SYSDIR\schtasks.exe" /Change /TN "XiaoBaiT9\WeaselWatchdog" /Disable'
  Sleep 500
  ; Backup data directory from previous installation, user files may exist
  ReadRegStr $R1 HKLM "Software\Rime\Weasel" "WeaselRoot"
  StrCmp $R1 "" call_uninstaller
  IfFileExists $R1\data\*.* 0 call_uninstaller
  CreateDirectory $TEMP\weasel-backup
  CopyFiles $R1\data\*.* $TEMP\weasel-backup
call_uninstaller:
  ExecWait '"$R1\WeaselServer.exe" /quit'
  ExecWait '"$R1\ARM64\WeaselServer.exe" /quit'
  ExecWait '"$R1\WeaselSetup.exe" /u'
  ; Remove registry keys
  DeleteRegKey HKLM "Software\Rime"
  DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\Weasel"
  ; don't redirect on 64 bit system for auto run setting
  ${If} ${IsNativeARM64}
    SetRegView 64
  ${ElseIf} ${IsNativeAMD64}
    SetRegView 64
  ${EndIf}
  DeleteRegValue HKLM "Software\Microsoft\Windows\CurrentVersion\Run" "WeaselServer"
  ; recover back to 32bit view
  SetRegView 32
  ; Remove files and uninstaller
  Delete "$R1\data\opencc\*.*"
  Delete "$R1\data\preview\*.*"
  Delete "$R1\data\defaultbg\*.*"
  Delete "$R1\data\*.*"
  Delete "$R1\*.*"
  Delete "$R1\ARM64\*.*"
  RMDir "$R1\ARM64"
  RMDir "$R1\data\opencc"
  RMDir "$R1\data\preview"
  RMDir "$R1\data\defaultbg"
  RMDir "$R1\data"
  RMDir "$R1"
  SetShellVarContext all
  Delete "$DESKTOP\小白T9输入法HelpMe.lnk"
  RMDir /r "$SMPROGRAMS\$(DISPLAYNAME)"
  ; Prompt reboot
  SetRebootFlag true
  Sleep 800
done:
FunctionEnd
; Registry key to check for directory (so if you install again, it will
; overwrite the old one automatically)
InstallDirRegKey HKLM "Software\Rime\Weasel" "InstallDir"
; The stuff to install
Section "Weasel"
  SectionIn RO
  nsExec::ExecToLog 'taskkill /F /IM numkeyboard.exe'
  nsExec::ExecToLog 'taskkill /F /IM helpme.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9keyboard.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9configui.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9skin.exe'
  nsExec::ExecToLog 'taskkill /F /IM update.exe'
  nsExec::ExecToLog 'taskkill /F /IM WeaselServer.exe'
  nsExec::ExecToLog 'taskkill /F /IM WeaselDeployer.exe'
  Sleep 500

  ; Write the new installation path into the registry
  WriteRegStr HKLM SOFTWARE\Rime\Weasel "InstallDir" "$INSTDIR"
  ; Reset INSTDIR for the new version
  StrCpy $INSTDIR "${WEASEL_ROOT}"
  IfFileExists "$INSTDIR\WeaselServer.exe" 0 +2
  ExecWait '"$INSTDIR\WeaselServer.exe" /quit'
  ExecWait '"$INSTDIR\ARM64\WeaselServer.exe" /quit'
  SetOverwrite try
  ; Set output path to the installation directory.
  SetOutPath $INSTDIR
  IfFileExists $TEMP\weasel-backup\*.* 0 program_files
  CreateDirectory $INSTDIR\data
  CopyFiles $TEMP\weasel-backup\*.* $INSTDIR\data
  RMDir /r $TEMP\weasel-backup
program_files:
  File "update.exe"
  File "helpme.exe"
  File "Newtonsoft.Json.xml"
  File "Newtonsoft.Json.dll"
  File "numkeyboard.exe"
  File "t9keyboard.exe"
  File "t9configui.exe"
  File "t9skin.exe"
  File "Cyotek.Windows.Forms.ColorPicker.dll"
  ; t9skin 动图背景：WebP 解码用（libwebp 原生 dll，x64+ARM64 都投）
  File "Imazen.WebP.dll"
  SetOutPath $INSTDIR\runtimes\win-x64\native
  File "runtimes\win-x64\native\*.dll"
  SetOutPath $INSTDIR\runtimes\win-arm64\native
  File "runtimes\win-arm64\native\*.dll"
  SetOutPath $INSTDIR
  File "LICENSE.txt"
  File "README.txt"
  File "7-zip-license.txt"
  File "7z.dll"
  File "7z.exe"
  ; curl.exe 已不再使用（下载都走 .NET），不再投放
  File "rime-install.bat"
  File "rime-install-config.bat"
  File "start_service.bat"
  File "stop_service.bat"
  File "weasel.dll"
  ${If} ${RunningX64}
    File "weaselx64.dll"
  ${EndIf}
  ; ========== ARM64 支持：追加投递 ARM64 / ARM32 输入法组件 ==========
  ; 说明：这些文件由 WeaselSetup.exe 在 ARM64 系统上复制到系统目录（无需手工注册）：
  ;   weaselARM64X.dll  ARM64X 重定向器（ARM64 进程转向 weaselARM64.dll / x64 进程转向 weaselx64.dll）
  ;   weaselARM64.dll   ARM64 原生版本
  ;   weaselARM.dll     ARM32 版本（仅当系统支持 ARM32 WOW，即 Windows 11 24H2 之前）
  ; /nonfatal：ARM64 产物缺失（未安装 ARM64 工具链构建）时仅警告，不阻断安装包编译。
  ${If} ${IsNativeARM64}
    File /nonfatal "weaselARM.dll"
    File /nonfatal "weaselARM64.dll"
    File /nonfatal "weaselARM64X.dll"
  ${EndIf}
  File "weasel.ime"
  ${If} ${RunningX64}
    File "weaselx64.ime"
  ${EndIf}
  ${If} ${IsNativeARM64}
    File /nonfatal "weaselARM.ime"
    File /nonfatal "weaselARM64.ime"
    File /nonfatal "weaselARM64X.ime"
  ${EndIf}
  ; Always install 32-bit core components (x64 rime.dll has STATUS_STACK_BUFFER_OVERRUN crash bug)
  ; 注意：ARM64 系统会在下方用原生（ARM64）版本覆盖 WeaselServer/rime.dll/WinSparkle.dll
  ; 【覆盖加固】Windows 允许 rename 正在运行的 exe，但 File 覆盖被锁文件时
  ; SetOverwrite try 会静默跳过。先 Rename 挪开旧文件（运行中的进程继续持有
  ; 旧名字直至退出），新文件才写得进去。看门狗每 1 分钟拉起一次 Server，
  ; taskkill 之后单靠删/覆盖都可能被它重新锁住。
  ClearErrors
  Rename "$INSTDIR\WeaselServer.exe" "$INSTDIR\WeaselServer.exe.old"
  IfErrors 0 +2
  Delete "$INSTDIR\WeaselServer.exe"
  ClearErrors
  Rename "$INSTDIR\WeaselDeployer.exe" "$INSTDIR\WeaselDeployer.exe.old"
  IfErrors 0 +2
  Delete "$INSTDIR\WeaselDeployer.exe"
  ClearErrors
  Rename "$INSTDIR\rime.dll" "$INSTDIR\rime.dll.old"
  IfErrors 0 +2
  Delete "$INSTDIR\rime.dll"
  ClearErrors
  Rename "$INSTDIR\WinSparkle.dll" "$INSTDIR\WinSparkle.dll.old"
  IfErrors 0 +2
  Delete "$INSTDIR\WinSparkle.dll"
  ClearErrors
  File "Win32\WeaselDeployer.exe"
  File "Win32\WeaselServer.exe"
  File "Win32\rime.dll"
  File "Win32\WinSparkle.dll"
  ; ===== ARM64 系统：原生（ARM64）核心组件 → ARM64 子目录 =====
  ; 【严禁覆盖根目录】根目录的 WeaselDeployer.exe / WeaselSetup.exe 是 x86 程序，
  ; 启动时加载同目录的 rime.dll；若根目录 rime.dll 被换成 ARM64 版，x86 进程会
  ; 立即报 0xc000007b（STATUS_INVALID_IMAGE_FORMAT）。Deployer 失败 → 配置与词库
  ; 不部署 → 安装完成后无法打字。
  ; ARM64 的 WeaselServer.exe 在自己所在目录加载同目录的 rime.dll / WinSparkle.dll。
  ; 产物由 `build.bat arm64` 生成；/nonfatal：缺失时退回根目录 32 位服务端。
  ${If} ${IsNativeARM64}
    SetOutPath $INSTDIR\ARM64
  ; 【覆盖加固】Windows 允许 rename 正在运行的 exe，但 File 覆盖被锁文件时
  ; SetOverwrite try 会静默跳过。先 Rename 挪开旧文件（运行中的进程继续持有
  ; 旧名字直至退出），新文件才写得进去。看门狗每 1 分钟拉起一次 Server，
  ; taskkill 之后单靠删/覆盖都可能被它重新锁住。
    ClearErrors
    Rename "$INSTDIR\ARM64\WeaselServer.exe" "$INSTDIR\ARM64\WeaselServer.exe.old"
    IfErrors 0 +2
    Delete "$INSTDIR\ARM64\WeaselServer.exe"
    ClearErrors
    Rename "$INSTDIR\ARM64\rime.dll" "$INSTDIR\ARM64\rime.dll.old"
    IfErrors 0 +2
    Delete "$INSTDIR\ARM64\rime.dll"
    ClearErrors
    Rename "$INSTDIR\ARM64\WinSparkle.dll" "$INSTDIR\ARM64\WinSparkle.dll.old"
    IfErrors 0 +2
    Delete "$INSTDIR\ARM64\WinSparkle.dll"
    ClearErrors
    File /nonfatal "ARM64\WeaselServer.exe"
    File /nonfatal "ARM64\rime.dll"
    File /nonfatal "ARM64\WinSparkle.dll"
    SetOutPath $INSTDIR
  ${EndIf}
  ; 解析原生服务端实际路径（$R8 供 Exec / 计划任务 / 快捷方式 / VBS 共用）
  StrCpy $R8 "$INSTDIR\WeaselServer.exe"
  ${If} ${IsNativeARM64}
    StrCpy $R9 "$INSTDIR\ARM64\WeaselServer.exe"
    ${If} ${FileExists} "$R9"
      StrCpy $R8 "$R9"
    ${EndIf}
  ${EndIf}
  ${If} ${RunningX64}
    ; x64: also install 32-bit components to Win32 subdir (backup)
    SetOutPath $INSTDIR\Win32
    File "Win32\WeaselDeployer.exe"
    File "Win32\WeaselServer.exe"
    File "Win32\rime.dll"
    File "Win32\WinSparkle.dll"
    SetOutPath $INSTDIR
  ${EndIf}
  File "WeaselSetup.exe"

  ; ==================== 新增：复制 t9s2t 文件夹 ====================
  SetOutPath $INSTDIR
  ; 只复制「语音转文字本体」：t9s2t.exe + 它的托管依赖 DLL（合计约 3.8MB）
  ; 下面三项是【运行时按需下载】的，绝不能进安装包，否则包体积会从 ~45MB 暴涨到 300MB+：
  ;   model\                  ~290MB  语音模型（首启自动下载并解压到该目录）
  ;   onnxruntime.dll         ~15MB   推理引擎（由 engine.json 在线分发）
  ;   sherpa-onnx-c-api.dll   ~4MB    sherpa C API（同上）
  File /r /x "model" /x "onnxruntime.dll" /x "sherpa-onnx-c-api.dll" "t9s2t"
  ; ============================================================

  ; shared data files
  ; ===== 联想数据包：压缩存放，安装时解压到用户目录（predict 插件按用户目录查找）=====
  SetOutPath $INSTDIR
  File "predict.db.7z"
  nsExec::ExecToLog '"$INSTDIR\7z.exe" x -y -o"$APPDATA\Rime" "$INSTDIR\predict.db.7z"'
  Delete "$INSTDIR\predict.db.7z"
  SetOutPath $INSTDIR\data
  File /x stroke.dict.yaml /x stroke.schema.yaml "data\*.yaml"
  File /nonfatal "data\*.txt"
  ; 语法模型（wanxiang-lts-zh-hans.gram，约 400MB）不随包分发：
  ; 由 update.exe 的可选下载按需放进 data 目录。包里没有 .gram，
  ; 而 File 的空通配符会让 makensis 直接失败，所以这里不写 File 行。

  ; opencc data files
  SetOutPath $INSTDIR\data\dicts
  File "data\dicts\*.yaml"
  ; Lua 脚本（选词记忆 / 改词记忆 / 短语组合）；引擎无 Lua 插件时这些组件会被自动跳过
  SetOutPath $INSTDIR\data\lua
  File /nonfatal "data\lua\*.lua"
; 1. 极其重要：强制将上下文切回当前用户，确保 $APPDATA 指向 AppData\Roaming
  SetShellVarContext current

  ; 2. 显式创建 lua 文件夹
  CreateDirectory "$APPDATA\Rime\lua"

  ; 3. 设置输出路径并写入 t9_preedit.lua
  SetOutPath $APPDATA\Rime\lua
  File "t9_preedit.lua"

  ; 4. 回到外层 Rime 目录，写入其他 lua 文件
  SetOutPath $APPDATA\Rime
  File "rime.lua"
  File "data\weasel.custom.yaml"
  SetOutPath $APPDATA\Rime\opencc
  File "data\opencc\emoji*"
  SetOutPath $INSTDIR\data\opencc
  File "data\opencc\*.json"
  File "data\opencc\*.ocd*"
  ; images
  SetOutPath $INSTDIR\data\preview
  File "data\preview\*.png"
  SetOutPath $INSTDIR\data\defaultbg
  File "data\defaultbg\*.*"
  SetOutPath $INSTDIR
  SetOutPath $INSTDIR
  ; test /T flag for zh_TW locale
  StrCpy $R2 "/i"
  ${GetParameters} $R0
  ClearErrors
  ${GetOptions} $R0 "/S" $R1
  IfErrors +2 0
  StrCpy $R2 "/s"
  ${GetOptions} $R0 "/T" $R1
  IfErrors +2 0
  StrCpy $R2 "/t"
  ExecWait '"$INSTDIR\WeaselSetup.exe" $R2'
  ; Write the uninstall keys for Windows
  WriteRegStr HKLM "${REG_UNINST_KEY}" "DisplayName" "$(DISPLAYNAME)"
  WriteRegStr HKLM "${REG_UNINST_KEY}" "DisplayIcon" '"$INSTDIR\WeaselServer.exe"'
  WriteRegStr HKLM "${REG_UNINST_KEY}" "DisplayVersion" "${WEASEL_VERSION}.${WEASEL_BUILD}"
  WriteRegStr HKLM "${REG_UNINST_KEY}" "UninstallString" '"$INSTDIR\uninstall.exe"'
  WriteRegStr HKLM "${REG_UNINST_KEY}" "Publisher" "小白T9输入法"
  WriteRegStr HKLM "${REG_UNINST_KEY}" "URLInfoAbout" "https://xiaobai.pro/"
  WriteRegStr HKLM "${REG_UNINST_KEY}" "HelpLink" "https://t9.xiaobai.pro/?p=254"
  WriteRegDWORD HKLM "${REG_UNINST_KEY}" "NoModify" 1
  WriteRegDWORD HKLM "${REG_UNINST_KEY}" "NoRepair" 1
  WriteUninstaller "$INSTDIR\uninstall.exe"

  ; 添加开机自启：WeaselServer.exe
  ${If} ${IsNativeARM64}
    SetRegView 64
  ${ElseIf} ${IsNativeAMD64}
    SetRegView 64
  ${Else}
    SetRegView 32
  ${EndIf}
  ; 算法服务开机自启：注册计划任务，并把原 Run 启动项改为触发同一个任务
  ; （直接启 exe 会与任务抢进程，详见 RegisterWeaselServerTask 的说明）
  Call RegisterWeaselServerTask

  ; ===== 新增：自动勾选“以管理员身份运行此程序”兼容性选项 =====
  ; 处理 64/32 位注册表视图
  ${If} ${IsNativeARM64}
    SetRegView 64
  ${ElseIf} ${IsNativeAMD64}
    SetRegView 64
  ${Else}
    SetRegView 32
  ${EndIf}
  ; WeaselServer.exe（位于根目录）
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\Win32\WeaselServer.exe" "RUNASADMIN"
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\WeaselServer.exe" "RUNASADMIN"
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\ARM64\WeaselServer.exe" "RUNASADMIN"
  ; WeaselDeployer.exe（位于 Win32 子目录）
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\Win32\WeaselDeployer.exe" "RUNASADMIN"
  WriteRegStr HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\WeaselDeployer.exe" "RUNASADMIN"
  SetRegView lastused  ; 恢复默认视图
  ; ===== 新增结束 =====

  IfSilent deploy_silently
  ExecWait "$INSTDIR\WeaselDeployer.exe /install"
  GoTo deploy_done
  deploy_silently:
  ExecWait "$INSTDIR\WeaselDeployer.exe /deploy"
  deploy_done:
  ; 清理被 rename 挪开的旧文件（进程未退会删失败，ClearErrors 容错，下次安装再清）
  nsExec::ExecToLog 'taskkill /F /IM WeaselServer.exe'
  Sleep 1500
  ClearErrors
  Delete "$INSTDIR\*.old"
  Delete "$INSTDIR\ARM64\*.old"
  ClearErrors

  ; Start WeaselServer (后台运行)
  Exec "$R8"
  ; 恢复看门狗
  nsExec::ExecToLog '"$SYSDIR\schtasks.exe" /Change /TN "XiaoBaiT9\WeaselWatchdog" /Enable' 
  ; 安装完成后强制检查一次更新
Sleep 1500
; 不等待：update.exe 带 /installer 会自己退出，卡住也不影响安装
Exec '"$INSTDIR\update.exe" /installer'
  WriteRegStr HKCU "Software\Rime\Weasel\Updates" "CheckForUpdates" "0"
  ; 升级时提示重启
  StrCmp $0 "Upgrade" 0 +2
  SetRebootFlag true
; ===== 桌面保留「小白T9新手教程」入口（主段，不受可选组件影响）=====
SetShellVarContext all
CreateShortCut "$DESKTOP\$(LNKFORTUTOR_DESK).lnk" "$INSTDIR\helpme.exe" "" "$INSTDIR\helpme.exe" 0

SectionEnd

; Optional section (can be disabled by the user)
Section "Start Menu Shortcuts"
  SetShellVarContext all
  CreateDirectory "$SMPROGRAMS\$(DISPLAYNAME)"

  ; ===== 顶层只留 4 项：设置 / 使用说明 / 新手教程 / 卸载 =====
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\$(LNKFORCONFIG).lnk" "$INSTDIR\t9configui.exe" "" "$INSTDIR\t9configui.exe"
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\$(LNKFORMANUAL).lnk" "$INSTDIR\README.txt"
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\$(LNKFORHELPME).lnk" "$INSTDIR\helpme.exe" "" "$INSTDIR\helpme.exe" 0

  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\$(LNKFORUNINSTALL).lnk" "$INSTDIR\uninstall.exe" "" "$INSTDIR\uninstall.exe" 0

  ; ===== 维护类统一收进「高级工具」，普通用户不需要看见 =====
  CreateDirectory "$SMPROGRAMS\$(DISPLAYNAME)\高级工具"
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORSETTING).lnk" "$INSTDIR\WeaselDeployer.exe" "" "$SYSDIR\shell32.dll" 21
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORDICT).lnk" "$INSTDIR\WeaselDeployer.exe" "/dict" "$SYSDIR\shell32.dll" 6
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORSYNC).lnk" "$INSTDIR\WeaselDeployer.exe" "/sync" "$SYSDIR\shell32.dll" 26
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORDEPLOY).lnk" "$INSTDIR\WeaselDeployer.exe" "/deploy" "$SYSDIR\shell32.dll" 144
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORSERVER).lnk" "$SYSDIR\schtasks.exe" `/run /tn "XiaoBaiT9\WeaselServer"` "$R8" 0 SW_SHOWMINIMIZED
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORNUMKEYBOARD).lnk" "$INSTDIR\numkeyboard.exe" "" "$INSTDIR\numkeyboard.exe"
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORT9SKIN).lnk" "$INSTDIR\t9skin.exe" "" "$INSTDIR\t9skin.exe"
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORt9keyboard).lnk" "$INSTDIR\t9keyboard.exe" "" "$INSTDIR\t9keyboard.exe"
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORT9S2T).lnk" "$INSTDIR\t9s2t\t9s2t.exe" "" "$INSTDIR\t9s2t\t9s2t.exe" 0
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORSETUP).lnk" "$INSTDIR\WeaselSetup.exe" "" "$SYSDIR\shell32.dll" 162
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORUSERFOLDER).lnk" "$R8" "/userdir" "$SYSDIR\shell32.dll" 126
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORAPPFOLDER).lnk" "$R8" "/weaseldir" "$SYSDIR\shell32.dll" 19
  CreateShortCut "$SMPROGRAMS\$(DISPLAYNAME)\高级工具\$(LNKFORUPDATER).lnk" "$R8" "/update" "$SYSDIR\shell32.dll" 13

  ; 桌面不再放 HelpMe：首次安装会自动弹教程，之后从「新手教程」进
SectionEnd

;--------------------------------
; 安装成功（用户未取消）时置标志，供 .onGUIEnd 判断
Function .onInstSuccess
  StrCpy $HelpMeFlag "1"
FunctionEnd

;--------------------------------
; 安装结束、GUI 关闭时：安装成功则自动打开桌面上的 helpme 使用教程（零点击）
; 注意：.onGUIEnd 在「完成」和「取消」时都会被调用，所以必须用 $HelpMeFlag 区分
Function .onGUIEnd
  ; 静默安装不弹教程
  IfSilent helpme_done
  ; 只有安装真正成功（.onInstSuccess 已执行）才弹
  StrCmp $HelpMeFlag "1" 0 helpme_done
  ; 直接启动安装目录里的 helpme.exe：桌面快捷方式已取消，
  ; 不能再依赖 .lnk 是否存在来判断
  IfFileExists "$INSTDIR\helpme.exe" 0 helpme_done
  Exec "$INSTDIR\helpme.exe"
helpme_done:
FunctionEnd

;--------------------------------
; 算法服务（WeaselServer）开机自启：计划任务方案
;
; 背景：WeaselServer.exe 自身清单是 asInvoker，但本安装程序给它写了 RUNASADMIN
;       兼容标记（见上面 AppCompatFlags\Layers 段），因此它需要管理员令牌。
;       放在 Run 键里由外壳启动时，登录阶段弹不出 UAC 同意窗口，会被静默阻止
;       （只有 UAC 关闭的机器才碰巧能起）。
;
; 方案：1) 注册计划任务 XiaoBaiT9\WeaselServer：
;          登录时触发 + 延迟 30 秒 + 最高权限 HighestAvailable（静默提权，不弹 UAC）
;          + 失败重启 3 次 + 执行时长不限（默认 3 天会把常驻服务杀掉）；
;       2) 原 Run 启动项保留为兜底保险丝，但改为触发同一个任务；
;       3) 开始菜单里的"算法服务"快捷方式同样改为触发该任务。
;
;       两个入口都指向同一个任务，任务自带 IgnoreNew，绝不会启动出第二份服务。
;       （WeaselServer 检测到已有实例时会先关掉旧实例再接管，直接双入口启动
;         会造成服务中断，极端情况下两个进程都退出。）
;
; 注意：任务 XML 必须写成 UTF-16LE 且带 BOM，否则 schtasks 会报
;       "任务 XML 格式不正确"。（BOM 用 FileWriteByte 255/254 写入，已实测）
;       路径若含 & < > 等 XML 特殊字符，需要另行转义（默认安装路径不含）。
;--------------------------------
Function TrimTail
  Exch $R0
  Push $R1
tt_loop:
  StrCmp $R0 "" tt_end
  StrCpy $R1 $R0 1 -1
  StrCmp $R1 "$\r" tt_strip
  StrCmp $R1 "$\n" tt_strip
  StrCmp $R1 " " tt_strip
  StrCmp $R1 "$\t" tt_strip
  Goto tt_end
tt_strip:
  StrCpy $R0 $R0 -1
  Goto tt_loop
tt_end:
  Pop $R1
  Exch $R0
FunctionEnd

Function RegisterWeaselServerTask
  Push $R0
  Push $R1
  Push $R2
  Push $R3
  Push $R4

  ; 1) 取“计算机名\用户名”，作为任务 XML 里的 UserId
  nsExec::ExecToStack '"$SYSDIR\whoami.exe"'
  Pop $R0
  Pop $R1
  Push $R1
  Call TrimTail
  Pop $R2
  StrCmp $R2 "" wst_end

  ; 2) 生成任务 XML（UTF-16LE + BOM）
  StrCpy $R3 "$TEMP\xiaobait9-weaselserver.task.xml"
  ClearErrors
  FileOpen $R4 $R3 w
  IfErrors wst_end
  FileWriteByte $R4 "255"
  FileWriteByte $R4 "254"
  FileWriteUTF16LE $R4 '<?xml version="1.0" encoding="UTF-16"?>$\r$\n'
  FileWriteUTF16LE $R4 '<Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">$\r$\n'
  FileWriteUTF16LE $R4 '  <RegistrationInfo><Author>xiaobai.pro</Author><Description>小白T9输入法 - 算法服务开机自启：登录后延迟 30 秒，以最高权限静默启动</Description></RegistrationInfo>$\r$\n'
  FileWriteUTF16LE $R4 '  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>$R2</UserId><Delay>PT30S</Delay></LogonTrigger></Triggers>$\r$\n'
  FileWriteUTF16LE $R4 '  <Principals><Principal id="Author"><UserId>$R2</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>$\r$\n'
  FileWriteUTF16LE $R4 '  <Settings>$\r$\n'
  FileWriteUTF16LE $R4 '    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>$\r$\n'
  FileWriteUTF16LE $R4 '    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>$\r$\n'
  FileWriteUTF16LE $R4 '    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>$\r$\n'
  FileWriteUTF16LE $R4 '    <AllowHardTerminate>true</AllowHardTerminate>$\r$\n'
  FileWriteUTF16LE $R4 '    <StartWhenAvailable>true</StartWhenAvailable>$\r$\n'
  FileWriteUTF16LE $R4 '    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>$\r$\n'
  FileWriteUTF16LE $R4 '    <IdleSettings><StopOnIdleEnd>false</StopOnIdleEnd><RestartOnIdle>false</RestartOnIdle></IdleSettings>$\r$\n'
  FileWriteUTF16LE $R4 '    <AllowStartOnDemand>true</AllowStartOnDemand>$\r$\n'
  FileWriteUTF16LE $R4 '    <Enabled>true</Enabled><Hidden>false</Hidden><RunOnlyIfIdle>false</RunOnlyIfIdle><WakeToRun>false</WakeToRun>$\r$\n'
  FileWriteUTF16LE $R4 '    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>$\r$\n'
  FileWriteUTF16LE $R4 '    <Priority>7</Priority>$\r$\n'
  FileWriteUTF16LE $R4 '    <RestartOnFailure><Interval>PT1M</Interval><Count>3</Count></RestartOnFailure>$\r$\n'
  FileWriteUTF16LE $R4 '  </Settings>$\r$\n'
  FileWriteUTF16LE $R4 '  <Actions Context="Author"><Exec><Command>$R8</Command><WorkingDirectory>$INSTDIR</WorkingDirectory></Exec></Actions>$\r$\n'
  FileWriteUTF16LE $R4 '</Task>$\r$\n'
  FileClose $R4

  ; 3) 注册任务（/F 覆盖：升级换安装目录后路径自动同步刷新）
  nsExec::ExecToLog '"$SYSDIR\schtasks.exe" /Create /TN "XiaoBaiT9\WeaselServer" /XML "$R3" /F'
  Pop $R0
  Delete "$R3"
  ; 3.5) 看门狗任务：登录后每分钟检查算法服务是否存活，掉线自动拉起。
  ;      RestartOnFailure 只重试 3 次，且对「进程被杀 / 唤醒后拉起失败」无效，
  ;      看门狗补上这个缺口（每分钟一次只跑一条 tasklist，感知不到占用）。
  ;      拉起走主任务，IgnoreNew 幂等，不会与服务互抢造成中断。
  ;      副作用：托盘「退出」后 1 分钟内会被自动拉回——对输入法是期望行为。
  StrCpy $R3 "$TEMP\xiaobait9-weaselwatchdog.task.xml"
  ClearErrors
  FileOpen $R4 $R3 w
  IfErrors wd_done
  FileWriteByte $R4 "255"
  FileWriteByte $R4 "254"
  FileWriteUTF16LE $R4 '<?xml version="1.0" encoding="UTF-16"?>$\r$\n'
  FileWriteUTF16LE $R4 '<Task version="1.2" xmlns="http://schemas.microsoft.com/windows/2004/02/mit/task">$\r$\n'
  FileWriteUTF16LE $R4 '  <RegistrationInfo><Author>xiaobai.pro</Author><Description>小白T9输入法 - 算法服务看门狗：每分钟检查 WeaselServer 存活，掉线自动拉起</Description></RegistrationInfo>$\r$\n'
  FileWriteUTF16LE $R4 '  <Triggers><TimeTrigger><Enabled>true</Enabled><StartBoundary>2000-01-01T00:00:00</StartBoundary><Repetition><Interval>PT1M</Interval><Duration>P9999D</Duration><StopAtDurationEnd>false</StopAtDurationEnd></Repetition></TimeTrigger><LogonTrigger><Enabled>true</Enabled><UserId>$R2</UserId></LogonTrigger></Triggers>$\r$\n'
  FileWriteUTF16LE $R4 '  <Principals><Principal id="Author"><UserId>$R2</UserId><LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>$\r$\n'
  FileWriteUTF16LE $R4 '  <Settings>$\r$\n'
  FileWriteUTF16LE $R4 '    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>$\r$\n'
  FileWriteUTF16LE $R4 '    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>$\r$\n'
  FileWriteUTF16LE $R4 '    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>$\r$\n'
  FileWriteUTF16LE $R4 '    <AllowHardTerminate>true</AllowHardTerminate>$\r$\n'
  FileWriteUTF16LE $R4 '    <StartWhenAvailable>true</StartWhenAvailable>$\r$\n'
  FileWriteUTF16LE $R4 '    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>$\r$\n'
  FileWriteUTF16LE $R4 '    <IdleSettings><StopOnIdleEnd>false</StopOnIdleEnd><RestartOnIdle>false</RestartOnIdle></IdleSettings>$\r$\n'
  FileWriteUTF16LE $R4 '    <AllowStartOnDemand>true</AllowStartOnDemand>$\r$\n'
  FileWriteUTF16LE $R4 '    <Enabled>true</Enabled><Hidden>true</Hidden><RunOnlyIfIdle>false</RunOnlyIfIdle><WakeToRun>false</WakeToRun>$\r$\n'
  FileWriteUTF16LE $R4 '    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>$\r$\n'
  FileWriteUTF16LE $R4 '    <Priority>7</Priority>$\r$\n'
  FileWriteUTF16LE $R4 '  </Settings>$\r$\n'
  FileWriteUTF16LE $R4 '  <Actions Context="Author"><Exec><Command>$SYSDIR\wscript.exe</Command><Arguments>//B "$INSTDIR\weasel-watchdog.vbs"</Arguments><WorkingDirectory>$INSTDIR</WorkingDirectory></Exec></Actions>$\r$\n'
  FileWriteUTF16LE $R4 '</Task>$\r$\n'
  FileClose $R4
  nsExec::ExecToLog '"$SYSDIR\schtasks.exe" /Create /TN "XiaoBaiT9\WeaselWatchdog" /XML "$R3" /F'
  Pop $R0
  Delete "$R3"

  ; 看门狗脚本本体：服务不在 → 先触发主任务，主任务不可用再直接拉起 exe
  ClearErrors
  FileOpen $R4 "$INSTDIR\weasel-watchdog.vbs" w
  IfErrors wd_done
  FileWrite $R4 'Set sh = CreateObject("WScript.Shell")$\r$\n'
  FileWrite $R4 'If sh.Run("cmd /c tasklist /FI ""IMAGENAME eq WeaselServer.exe"" | find /I ""WeaselServer.exe""", 0, True) <> 0 Then$\r$\n'
  FileWrite $R4 '  If sh.Run("schtasks.exe /run /tn ""XiaoBaiT9\WeaselServer""", 0, True) <> 0 Then$\r$\n'
  FileWrite $R4 '    sh.Run """$R8""", 0, False$\r$\n'
  FileWrite $R4 '  End If$\r$\n'
  FileWrite $R4 'End If$\r$\n'
  FileClose $R4
wd_done:

  ; 4) 兜底脚本：Run 启动项到点后触发同一个任务；任务不可用时直接拉起 exe
  ClearErrors
  FileOpen $R4 "$INSTDIR\weasel-autostart.vbs" w
  IfErrors wst_run
  FileWrite $R4 'WScript.Sleep 60000$\r$\n'
  FileWrite $R4 'Set sh = CreateObject("WScript.Shell")$\r$\n'
  FileWrite $R4 'If sh.Run("cmd /c tasklist /FI ""IMAGENAME eq WeaselServer.exe"" | find /I ""WeaselServer.exe""", 0, True) <> 0 Then$\r$\n'
  FileWrite $R4 '  If sh.Run("schtasks.exe /run /tn ""XiaoBaiT9\WeaselServer""", 0, True) <> 0 Then$\r$\n'
  FileWrite $R4 '    sh.Run """$R8""", 0, False$\r$\n'
  FileWrite $R4 '  End If$\r$\n'
  FileWrite $R4 'End If$\r$\n'
  FileClose $R4

wst_run:
  ; 5) Run 键：保留原启动项，但改为触发上面的任务（避免与任务抢进程）
  ${If} ${IsNativeARM64}
    SetRegView 64
  ${ElseIf} ${IsNativeAMD64}
    SetRegView 64
  ${Else}
    SetRegView 32
  ${EndIf}
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Run" "WeaselServer" '"$SYSDIR\wscript.exe" //B "$INSTDIR\weasel-autostart.vbs"'
  SetRegView lastused

wst_end:
  Pop $R4
  Pop $R3
  Pop $R2
  Pop $R1
  Pop $R0
FunctionEnd


;--------------------------------
; Uninstaller
Section "Uninstall"
  ; ===== 修改一：先注销输入法服务，解决语言栏残留问题 =====
  IfFileExists "$INSTDIR\WeaselSetup.exe" 0 +2
  ExecWait '"$INSTDIR\WeaselSetup.exe" /u'

  ; 尝试结束相关进程
  nsExec::ExecToLog 'taskkill /F /IM numkeyboard.exe'
  nsExec::ExecToLog 'taskkill /F /IM helpme.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9keyboard.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9configui.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9skin.exe'
  nsExec::ExecToLog 'taskkill /F /IM update.exe'
  nsExec::ExecToLog 'taskkill /F /IM WeaselServer.exe'
  nsExec::ExecToLog 'taskkill /F /IM t9s2t.exe'
  Sleep 1000 ; 稍微增加等待时间，确保进程完全释放文件句柄

  ; 卸载时清理“以管理员身份运行”兼容性设置
  ${If} ${IsNativeARM64}
    SetRegView 64
  ${ElseIf} ${IsNativeAMD64}
    SetRegView 64
  ${Else}
    SetRegView 32
  ${EndIf}
  DeleteRegValue HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\WeaselServer.exe"
  DeleteRegValue HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\WeaselDeployer.exe"
  DeleteRegValue HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\Win32\WeaselServer.exe"
  DeleteRegValue HKLM "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers" "$INSTDIR\Win32\WeaselDeployer.exe"
  SetRegView lastused

  ; 删除注册表
  DeleteRegKey HKLM "SOFTWARE\Rime"
  DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\Weasel"
  ${If} ${IsNativeARM64}
    SetRegView 64
  ${ElseIf} ${IsNativeAMD64}
    SetRegView 64
  ${EndIf}
  DeleteRegValue HKLM "Software\Microsoft\Windows\CurrentVersion\Run" "WeaselServer"
  ; 删除算法服务的开机自启计划任务
  nsExec::ExecToLog '"$SYSDIR\schtasks.exe" /Delete /TN "XiaoBaiT9\WeaselServer" /F'
  ; 删除算法服务看门狗计划任务
  nsExec::ExecToLog '"$SYSDIR\schtasks.exe" /Delete /TN "XiaoBaiT9\WeaselWatchdog" /F'
  nsExec::ExecToLog '"$SYSDIR\schtasks.exe" /Delete /TN "XiaoBaiT9\UpdateCheck" /F'
  SetRegView 32

  ; ===== 修改二：清理文件逻辑优化，避免硬编码路径 =====
  ; 清除安装目录及其内部所有文件的系统/只读/隐藏属性
  nsExec::ExecToLog 'attrib -S -H -R "$INSTDIR\*.*" /D /S'
  ; 强制递归删除安装目录
  RMDir /r /REBOOTOK "$INSTDIR"

  ; 安全清理父级 Rime 目录（只有当 Rime 文件夹内没有其他文件时才会删除成功）
  StrCpy $0 "$INSTDIR"
  GetFullPathName $1 "$0\.."
  RMDir "$1"

  ; 删除开始菜单快捷方式
  SetShellVarContext all
  Delete "$DESKTOP\小白T9输入法HelpMe.lnk"
  Delete "$DESKTOP\$(LNKFORTUTOR_DESK).lnk"
  RMDir /r "$SMPROGRAMS\$(DISPLAYNAME)"

  ; 删除桌面快捷方式
  Delete "$DESKTOP\$(LNKFORSERVER).lnk"
  Delete "$DESKTOP\小白T9输入法HelpMe.lnk"

  ; 设置重启标记
  SetRebootFlag true
SectionEnd
