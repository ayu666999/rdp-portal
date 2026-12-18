using System;
using System.Collections.Generic;
using System.Globalization;

namespace RDP_Portal {
    /**
     * Tiny two-language (English / Simplified Chinese) string table.
     */
    public static class Language {
        public const string English = "en";
        public const string Chinese = "zh";

        private static string _code = English;

        private static readonly Dictionary<string, string> En = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            { "Subtitle", "Fast, simple Remote Desktop connection manager" },
            { "ConnectionsTitle", "Connections" },
            { "ConnectionTitle", "Connection details" },
            { "LblName", "Display name" },
            { "LblComputer", "Computer:" },
            { "LblUsername", "User name:" },
            { "LblPassword", "Password:" },
            { "LblDomain", "Domain:" },
            { "NewProfilePlaceholder", "<New Profile>" },
            { "BtnNew", "New" },
            { "BtnDelete", "Delete" },
            { "BtnAccounts", "Accounts" },
            { "BtnConnect", "Connect" },
            { "BtnEdit", "Edit" },
            { "BtnSave", "Save" },
            { "BtnCancel", "Cancel" },
            { "BtnOptions", "Options" },
            { "BtnAbout", "About" },
            { "BtnSettings", "Settings" },
            { "ChkKeepOpening", "Keep opening RDP Portal" },
            { "HintSelect", "Double-click a server, or select one and click Connect." },
            { "PromptInvalid", "Please enter the computer address first." },
            { "ConfirmTitle", "Confirm" },
            { "DeleteProfileConfirm", "Are you sure to delete this profile?" },
            { "TrayOpen", "Open RDP Portal" },
            { "TrayExit", "Exit" },
            { "TrayBalloonText", "RDP Portal is still running in the notification area. Click the tray icon to open it again." },
            { "SettingsTitle", "Settings" },
            { "SettingsLanguage", "Interface language" },
            { "SettingsLanguageHint", "Choose the display language. Changes take effect immediately." },
            { "BtnOk", "Save" },
            { "AboutTitle", "About" },
            { "AboutBy", "By Louis Lam" },
            { "AccountsTitle", "Saved Accounts" },
            { "ColUsername", "User name" },
            { "ColPassword", "Password" },
            { "ColDomain", "Domain" },
            { "ChkShowPasswords", "Show passwords" },
            { "BtnCopyPassword", "Copy Password" },
            { "BtnClose", "Close" },
            { "NoAccounts", "(No saved accounts yet)" },
            { "EmptyCell", "(empty)" },
            { "DeleteAccountConfirm", "Delete saved account \"{0}\"?" },
        };

        private static readonly Dictionary<string, string> Zh = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            { "Subtitle", "快速、简洁的远程桌面连接管理工具" },
            { "ConnectionsTitle", "连接列表" },
            { "ConnectionTitle", "连接信息" },
            { "LblName", "显示名称" },
            { "LblComputer", "计算机：" },
            { "LblUsername", "用户名：" },
            { "LblPassword", "密码：" },
            { "LblDomain", "域：" },
            { "NewProfilePlaceholder", "<新建配置>" },
            { "BtnNew", "新建" },
            { "BtnDelete", "删除" },
            { "BtnAccounts", "账号管理" },
            { "BtnConnect", "连接" },
            { "BtnEdit", "编辑" },
            { "BtnSave", "保存" },
            { "BtnCancel", "取消" },
            { "BtnOptions", "选项" },
            { "BtnAbout", "关于" },
            { "BtnSettings", "设置" },
            { "ChkKeepOpening", "连接结束后保持程序打开" },
            { "HintSelect", "双击左侧服务器，或选中后点击“连接”。" },
            { "PromptInvalid", "请先填写计算机地址。" },
            { "ConfirmTitle", "确认" },
            { "DeleteProfileConfirm", "确定要删除这个连接配置吗？" },
            { "TrayOpen", "打开 RDP Portal" },
            { "TrayExit", "退出" },
            { "TrayBalloonText", "RDP Portal 已最小化到系统托盘，仍在后台运行。点击托盘图标可重新打开。" },
            { "SettingsTitle", "设置" },
            { "SettingsLanguage", "界面语言" },
            { "SettingsLanguageHint", "选择界面显示语言，保存后立即生效。" },
            { "BtnOk", "保存" },
            { "AboutTitle", "关于" },
            { "AboutBy", "作者：Louis Lam" },
            { "AccountsTitle", "账号管理" },
            { "ColUsername", "用户名" },
            { "ColPassword", "密码" },
            { "ColDomain", "域" },
            { "ChkShowPasswords", "显示密码" },
            { "BtnCopyPassword", "复制密码" },
            { "BtnClose", "关闭" },
            { "NoAccounts", "（暂无已保存的账号）" },
            { "EmptyCell", "（空）" },
            { "DeleteAccountConfirm", "确定删除已保存的账号“{0}”？" },
        };

        public static string Code => _code;

        public static bool IsChinese => _code == Chinese;

        public static void Apply(string? savedCode) {
            var code = (savedCode ?? "").Trim().ToLowerInvariant();
            if (code == Chinese || code.StartsWith("zh")) {
                _code = Chinese;
                return;
            }
            if (code == English || code.StartsWith("en")) {
                _code = English;
                return;
            }

            // No saved preference yet: follow the Windows display language.
            var ui = CultureInfo.CurrentUICulture.Name ?? "";
            _code = ui.StartsWith("zh", StringComparison.OrdinalIgnoreCase) ? Chinese : English;
        }

        public static string T(string key) {
            var table = _code == Chinese ? Zh : En;
            return table.TryGetValue(key, out var value) ? value : key;
        }

        public static string Format(string key, params object?[] args) {
            return string.Format(T(key), args);
        }
    }
}
