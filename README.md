# RDP Portal（个人增强版）

简洁、快速的 Windows 远程桌面连接管理器，基于 [louislam/rdp-portal](https://github.com/louislam/rdp-portal) v1.0.4 改造的增强版本。

支持保存并复用服务器、账号、密码和域，默认全屏直连，关闭后驻留系统托盘，并支持简体中文 / English 界面切换。

![中文主界面](docs/screenshots/main-zh.png)

## ✨ 功能特性

- **多语言界面**：主界面「设置」中可切换简体中文 / English，保存后立即生效。
- **系统托盘后台运行**：点击关闭按钮（或 Alt+F4）隐藏到通知区域继续运行；左键单击 / 双击托盘图标恢复窗口；右键菜单可退出。
- **单实例唤起**：程序隐藏在托盘时，再次双击 `RDP-Portal.exe` 会唤起已有窗口，不会重复启动。
- **多服务器并发连接**：启动远程桌面不再阻塞主界面，可以连续连接多台服务器，无需先断开上一台。
- **账号密码记忆与下拉复用**：用户名、密码、域保存为下拉列表；新增服务器时可从下拉中选择已用过的账号并自动填充。
- **账号管理清单**：主界面「账号管理」可查看所有已保存的账号 / 密码 / 域，默认遮挡密码，可勾选显示、复制密码或删除。
- **默认全屏自适应**：连接默认全屏并使用当前主屏分辨率，已保存的旧 `.rdp` 配置也会被自动刷新。
- **免 `.rdp` 安全弹窗**：连接时把登录信息写入 Windows 凭据管理器（`TERMSRV/主机`），通过 `mstsc /v:主机 /f` 直接连接，避开 Windows 2026 年 4 月更新加入的 `.rdp` 未知发布者安全警告。
- **默认名称自动跟随服务器**：配置名称默认与计算机地址保持一致，也可以手动改成自定义名称。
- **现代界面**：渐变顶栏、圆角卡片、统一字体与扁平化按钮，账号管理、设置和关于窗口风格一致。

| 设置窗口 | 账号管理 |
| --- | --- |
| ![设置窗口](docs/screenshots/settings-zh.png) | ![账号管理](docs/screenshots/accounts-zh.png) |

英文界面：

![English UI](docs/screenshots/main-en.png)

## 🔄 与原作者版本对比

对比基线：`louislam/rdp-portal` v1.0.4（commit `5e145a7`）。

| 功能 | 原作者版本 v1.0.4 | 本增强版 v1.3.0 |
| --- | --- | --- |
| 界面语言 | 仅英文 | 简体中文 / English，可在设置中即时切换 |
| 连接方式 | 打开生成的 `.rdp` 文件 | 通过 Windows 凭据管理器 + `mstsc /v:主机 /f` 直连 |
| Windows `.rdp` 安全警告弹窗 | 每次打开 `.rdp` 可能弹出 | 不再触发（不打开 `.rdp` 文件） |
| 默认连接显示 | 1280×720 小窗口 | 全屏并适配当前主屏分辨率，可动态调整 |
| 命名 | 新建项默认显示 `<New Profile>` | 新建项默认跟随计算机地址，可手动修改 |
| 同时连接多台服务器 | 主界面阻塞，需断开后才能操作 | 非阻塞，可连续发起多个会话 |
| 账号密码记忆 | 每个配置单独保存，无下拉复用 | 用户名 / 密码 / 域下拉列表，可复用已有账号 |
| 账号清单查看 / 复制 / 删除 | 无 | 提供「账号管理」窗口 |
| 关闭窗口 | 直接退出程序 | 隐藏到系统托盘后台运行，可从托盘恢复或退出 |
| 重复启动 | 可启动多个实例 | 单实例机制，重复启动会唤起已有窗口 |
| 界面风格 | 传统 WinForms 布局 | 渐变顶栏、圆角卡片、扁平化按钮、圆角列表选中态 |
| 构建方式 | 旧式 csproj + packages.config | SDK 风格 `net472` 工程，可直接 `dotnet build` |

完整版本记录见 [CHANGELOG.md](CHANGELOG.md)。

## 📦 下载与发布包

- GitHub Releases：<https://github.com/ayu666999/rdp-portal/releases>
- 发布包为绿色便携版压缩包，解压后直接运行 `RDP-Portal.exe`，无需安装。
- 运行环境：Windows 10 / 11（64 位），.NET Framework 4.7.2。

## 🚀 使用说明

1. 解压发布包到任意目录，运行 `RDP-Portal.exe`。
2. 点击「新建」填写计算机地址、用户名、密码和域，保存后左侧列表即可看到。
3. 双击服务器或选中后点击「连接」；首次连接时程序会把账号写入 Windows 凭据管理器。
4. 页面上方「设置」可选择界面语言；「账号管理」可查看和管理复用账号；「选项」可编辑 `mstsc` 默认配置（`Documents\Default.rdp`）。
5. 点击窗口关闭按钮只隐藏到系统托盘；需要彻底退出时右键托盘图标选择「退出」。

> 备份：程序为便携式，直接备份整个程序目录即可（包括 `config.json` 与 `rdp-files` 目录）。
>
> 注意：`config.json` 中保存了连接配置和本地加密后的密码，且连接过程会向 Windows 凭据管理器写入 `TERMSRV/主机` 凭据，请勿将个人 `config.json` 提交到公开仓库或发送给他人。

## 🛠️ 构建

环境要求：.NET SDK（可编译 `net472`）与 Windows。

```powershell
dotnet build -c Release
```

生成目录：`bin\Release\`（包含 `RDP-Portal.exe` 及依赖 DLL）。
正式发布时把 `bin\Release` 下的 exe、`RDP-Portal.exe.config` 和全部 DLL 打包即可，**不要**打包 `config.json`。

## 📁 项目结构

- `Program.cs`：入口、按路径区分的单实例控制
- `src/MainForm.cs` / `src/MainForm.Designer.cs`：主界面与交互逻辑
- `src/SettingsForm.cs`：设置窗口（界面语言）
- `src/CredentialsForm.cs`：账号管理窗口
- `src/Localization.cs`：中英文文案表
- `src/Theme.cs`：主题配色、圆角卡片、渐变顶栏
- `src/CredentialStore.cs`：写入 Windows 凭据管理器
- `src/SavedCredential.cs` / `src/PasswordComboBox.cs`：账号模型与密码遮挡下拉框
- `src/Profile.cs` / `src/Config.cs`：配置模型、凭据加密、RDP 文件生成
- `docs/screenshots/`：使用虚构演示数据截取的界面截图

## 🙏 致谢

- 原作者：[Louis Lam](https://github.com/louislam) 与 [louislam/rdp-portal](https://github.com/louislam/rdp-portal)
- 图标：<a href="https://www.flaticon.com/free-icons/computer" title="computer icons">Computer icons created by Freepik - Flaticon</a>
- 许可证沿用上游项目的 [LICENSE](LICENSE)。
