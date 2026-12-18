# Changelog / 更新日志

[简体中文](#简体中文) | [English](#english)

---

## 简体中文

本项目从 `louislam/rdp-portal` v1.0.4（commit `5e145a7`）分叉而来，以下是相对原作者版本的全部改动。

### [1.3.0] - 2026-12-18

#### 新增
- 新增「设置」按钮与设置窗口，支持在 `简体中文` / `English` 之间切换界面语言，保存后立即生效（写入 `config.json` 的 `Language` 字段，未设置时跟随系统语言）。
- 新增 `src/Localization.cs` 中英文文案表，覆盖主界面、设置窗口、账号管理、关于窗口、托盘菜单与提示信息。
- 新增 `src/Theme.cs`：统一配色、Segoe UI 字体、圆角卡片 `CardPanel`、渐变顶栏 `GradientHeaderPanel`，以及自绘圆角按钮 `ModernButton`。
- 新增 `docs/screenshots/` 界面截图（中文主界面、英文主界面、中文设置窗口、中文账号管理窗口，使用虚构演示数据）。
- 新增中英文双语 `README.md` 与本 `CHANGELOG.md`。

#### 变更
- 重构主界面布局与样式：渐变顶栏 + 版本号、左右圆角卡片、圆角列表选中高亮，列表中自定义名称下方显示服务器地址。
- 优化账号管理、设置、关于弹窗的视觉风格与中英文显示。
- 修复普通扁平按钮叠加圆角裁剪后边框显示不均的问题：所有按钮改为自绘 `ModernButton`，统一绘制圆角背景、边框、文字与交互状态。
- 关于窗口改为新的卡片化布局，版本号动态读取程序集版本。
- 版本号升至 `1.3.0.0`。

### [1.2.0] - 2026-12-18

#### 新增
- 关闭窗口（点击 X / Alt+F4）隐藏到系统托盘后台运行；左键单击或双击托盘图标恢复窗口，右键菜单提供「打开 RDP Portal / 退出」。
- 首次隐藏到托盘时显示气泡提示。
- 单实例机制（按程序所在路径生成实例键）：隐藏到托盘时再次启动程序会唤起已有窗口，不会重复启动；不同目录的副本可独立运行。

#### 修复
- 修复同一时间只能连接一台服务器的问题：不再同步等待 `mstsc.exe` 退出，主界面保持可操作，可连续连接多台服务器。
- 「Keep opening RDP Portal」逻辑调整为：未勾选时，等所有已打开的远程会话都退出后才自动退出程序。

### [1.1.0] - 2026-12-17

#### 新增
- 新建配置的名称默认跟随「计算机」地址，并在列表中实时预览；手动修改名称后不再被覆盖；旧配置中的 `<New Profile>` 占位名保存时自动替换为服务器地址。
- 用户名、密码、域改为可编辑下拉框，保存配置时自动记住账号组合；选择已保存的用户名或密码项可自动填充其余字段。
- 新增「账号管理」窗口：查看所有已保存账号、默认遮挡密码、勾选显示密码、复制密码、删除账号。
- 新增 `src/CredentialStore.cs`：连接前将当前配置的用户名/密码/域写入 Windows 凭据管理器 `TERMSRV/主机`。
- 新增 `src/PasswordComboBox.cs`：支持密码字符遮挡的可编辑下拉框。

#### 变更
- 连接方式由打开 `.rdp` 文件改为 `mstsc.exe /v:主机 /f`：
  - 默认全屏，并在生成 `.rdp` 配置时使用当前主屏分辨率与动态分辨率；
  - 不打开 `.rdp` 文件，避开 Windows 2026 年 4 月更新加入的「Caution: Unknown remote connection」安全警告弹窗。
- 「选项」按钮改为编辑 `Documents\Default.rdp`（`mstsc /v` 实际读取的默认配置）。
- `config.json` 新增 `Credentials` 账号列表与 `Language` 字段；旧配置自动兼容补全。
- 工程文件改为 SDK 风格 `net472`（`PackageReference` 引用 Newtonsoft.Json、System.Resources.Extensions 等），可直接使用 `dotnet build -c Release` 编译；版本号升至 `1.1.0.0`。
- `config.json` 加解密逻辑沿用原项目（DES + 固定密钥）；连接错误提示、删除确认等文案改为随语言切换。

---

## English

This project is forked from `louislam/rdp-portal` v1.0.4 (commit `5e145a7`). All changes relative to the upstream version are listed below.

### [1.3.0] - 2026-12-18

#### Added
- Added a **Settings** button and dialog allowing the UI language to be switched between English and Simplified Chinese; changes apply immediately (stored in the `Language` field of `config.json`; follows the system language when unset).
- Added `src/Localization.cs` with English / Chinese string tables covering the main window, settings, saved accounts, about dialog, tray menu and notifications.
- Added `src/Theme.cs`: unified palette, Segoe UI fonts, rounded `CardPanel`, gradient `GradientHeaderPanel` and owner-drawn rounded `ModernButton`.
- Added UI screenshots under `docs/screenshots/` (Chinese main window, English main window, Chinese settings dialog, Chinese saved accounts window — all captured with fictitious demo data).
- Added a bilingual Chinese / English `README.md` and this `CHANGELOG.md`.

#### Changed
- Reworked the main window layout and styling: gradient header with version number, left and right rounded cards, rounded list selection highlight, and the server address shown beneath custom profile names.
- Restyled the saved accounts, settings and about dialogs consistently, with localized text.
- Fixed uneven/clipped borders on standard flat buttons: all buttons now use the owner-drawn `ModernButton`, which paints rounded backgrounds, borders, labels and interaction states itself.
- Rebuilt the About dialog with a card layout; the displayed version is read dynamically from the assembly.
- Bumped the version to `1.3.0.0`.

### [1.2.0] - 2026-12-18

#### Added
- Closing the window (X button / Alt+F4) now hides it to the system tray. Click or double-click the tray icon to restore the window; the tray context menu provides **Open RDP Portal** and **Exit**.
- A balloon notification is shown the first time the window is hidden to the tray.
- Single-instance support (instance key derived from the executable path): launching the program again while hidden in the tray brings back the existing window; copies in different folders can run independently.

#### Fixed
- Fixed the limitation of connecting to only one server at a time: the UI no longer blocks waiting for `mstsc.exe` to exit, so multiple servers can be connected one after another.
- Adjusted **Keep opening RDP Portal**: when unchecked, the application exits only after all opened remote sessions have ended.

### [1.1.0] - 2026-12-17

#### Added
- New profiles now default their name to the **Computer** address and preview it live in the list; manually edited names are preserved; legacy `<New Profile>` placeholder names are replaced with the computer address on save.
- User name, password and domain are now editable drop-downs; credential combinations are remembered on save, and picking a saved user name or password fills the remaining fields.
- Added the **Saved Accounts** window: list all saved accounts, mask passwords by default, toggle password visibility, copy a password and delete entries.
- Added `src/CredentialStore.cs`: writes the current profile's user name / password / domain to Windows Credential Manager as `TERMSRV/host` before connecting.
- Added `src/PasswordComboBox.cs`: an editable combo box that masks typed password characters.

#### Changed
- Connection launch changed from opening a generated `.rdp` file to `mstsc.exe /v:host /f`:
  - Starts full screen by default and writes the current primary monitor resolution plus dynamic resolution into generated `.rdp` settings.
  - Does not open `.rdp` files, avoiding the **"Caution: Unknown remote connection"** security warning introduced by the April 2026 Windows update.
- The **Options** button now edits `Documents\Default.rdp` (the default configuration used by `mstsc /v`).
- Added `Credentials` and `Language` fields to `config.json`; older configuration files remain compatible and are completed automatically.
- Converted the project to an SDK-style `net472` project (`PackageReference` for Newtonsoft.Json, System.Resources.Extensions, etc.), buildable with `dotnet build -c Release`; bumped the version to `1.1.0.0`.
- `config.json` encryption keeps using the original project's logic (DES with a fixed key); connection prompts and confirmation messages are now localized.
