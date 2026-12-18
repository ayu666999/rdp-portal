using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RDP_Portal {
    public partial class MainForm : Form {

        private Config _config;
        private bool _editMode = false;
        private Profile? selectedProfile = null;

        // True while the profile name still follows the Computer field automatically.
        private bool _autoName = true;
        // Guard to avoid reacting to our own text assignments.
        private bool _syncingName = false;

        private NotifyIcon? _notifyIcon;
        private ContextMenuStrip? _trayMenu;
        private ToolStripMenuItem? _trayOpenItem;
        private ToolStripMenuItem? _trayExitItem;
        private Icon? _listIcon;
        private bool _allowExit = false;
        private bool _trayHintShown = false;
        private readonly List<Process> _activeSessions = new List<Process>();

        public MainForm() {
            InitializeComponent();
            _config = Config.GetConfig();
            Language.Apply(_config.Language);
            ApplyTheme();
            ApplyLanguage();
        }

        private void ApplyTheme() {
            BackColor = Theme.Background;
            Font = Theme.BaseFont;

            // Header
            labelTitle.Font = Theme.TitleFont;
            labelTitle.ForeColor = Color.White;
            labelSubtitle.Font = Theme.SubtitleFont;
            labelSubtitle.ForeColor = Color.FromArgb(191, 219, 254);
            labelVersion.Font = Theme.SmallFont;
            labelVersion.ForeColor = Color.FromArgb(147, 197, 253);
            var version = System.Diagnostics.FileVersionInfo
                .GetVersionInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).FileVersion ?? "1.3.0.0";
            if (version.EndsWith(".0", StringComparison.Ordinal)) {
                version = version.Substring(0, version.Length - 2);
            }
            labelVersion.Text = "v" + version;

            // Cards & section titles
            labelListTitle.Font = Theme.SectionFont;
            labelListTitle.ForeColor = Theme.TextPrimary;
            labelListTitle.BackColor = Theme.Surface;
            labelConnectionTitle.Font = Theme.SectionFont;
            labelConnectionTitle.ForeColor = Theme.TextPrimary;
            labelConnectionTitle.BackColor = Theme.Surface;

            // Field labels
            foreach (var label in new[] { labelName, label1, label2, label3, label4 }) {
                label.Font = Theme.SmallFont;
                label.ForeColor = Theme.TextSecondary;
                label.BackColor = Theme.Surface;
            }

            labelHint.Font = Theme.SmallFont;
            labelHint.ForeColor = Theme.TextSecondary;
            labelHint.BackColor = Color.Transparent;

            // Inputs
            Theme.StyleTextBox(textBoxName);
            Theme.StyleTextBox(textBoxComputer);
            Theme.StyleComboBox(comboBoxUsername);
            Theme.StyleComboBox(comboBoxPassword);
            Theme.StyleComboBox(comboBoxDomain);

            listBox.BackColor = Theme.Surface;
            listBox.ForeColor = Theme.TextPrimary;
            listBox.Font = Theme.ListTitleFont;
            _listIcon = new Icon(rdp_portal.Properties.Resources.icon, 20, 20);

            // Buttons
            Theme.StylePrimaryButton(buttonConnect);
            Theme.StylePrimaryButton(buttonSave);
            Theme.StyleSecondaryButton(buttonNew);
            Theme.StyleDangerButton(buttonDelete);
            Theme.StyleSecondaryButton(buttonAccounts);
            Theme.StyleSecondaryButton(buttonEdit);
            Theme.StyleSecondaryButton(buttonCancel);
            Theme.StyleSecondaryButton(buttonSettings);
            Theme.StyleSecondaryButton(buttonOptions);
            Theme.StyleSecondaryButton(buttonAbout);

            checkBoxKeepOpening.Font = Theme.SmallFont;
            checkBoxKeepOpening.ForeColor = Theme.TextSecondary;
            checkBoxKeepOpening.BackColor = Theme.Surface;
        }

        private void ApplyLanguage() {
            labelSubtitle.Text = Language.T("Subtitle");
            labelListTitle.Text = Language.T("ConnectionsTitle");
            labelConnectionTitle.Text = Language.T("ConnectionTitle");
            labelName.Text = Language.T("LblName");
            label1.Text = Language.T("LblComputer");
            label2.Text = Language.T("LblUsername");
            label3.Text = Language.T("LblPassword");
            label4.Text = Language.T("LblDomain");
            labelHint.Text = Language.T("HintSelect");
            checkBoxKeepOpening.Text = Language.T("ChkKeepOpening");
            buttonNew.Text = Language.T("BtnNew");
            buttonDelete.Text = Language.T("BtnDelete");
            buttonAccounts.Text = Language.T("BtnAccounts");
            buttonConnect.Text = Language.T("BtnConnect");
            buttonEdit.Text = Language.T("BtnEdit");
            buttonSave.Text = Language.T("BtnSave");
            buttonCancel.Text = Language.T("BtnCancel");
            buttonOptions.Text = Language.T("BtnOptions");
            buttonAbout.Text = Language.T("BtnAbout");
            buttonSettings.Text = Language.T("BtnSettings");

            if (_trayOpenItem != null) {
                _trayOpenItem.Text = Language.T("TrayOpen");
            }
            if (_trayExitItem != null) {
                _trayExitItem.Text = Language.T("TrayExit");
            }

            listBox.Refresh();
        }
        
        private void MainForm_Load(object sender, EventArgs e) {
            listBox.DataSource = _config.Profiles;

            if (_config.Profiles.Count == 0) {
                AddNewProfile();
            }

            checkBoxKeepOpening.Checked = _config.KeepOpening;
            InitializeTrayIcon();
            RefreshCredentialSuggestions();
        }

        public bool EditMode {
            get => _editMode;
            set {
                _editMode = value;
                buttonEdit.Visible = !value;
                buttonSave.Visible = value;
                buttonCancel.Visible = value;
                buttonOptions.Enabled = !value;

                buttonConnect.Enabled = !value;

                textBoxName.Enabled = value;
                textBoxComputer.Enabled = value;
                comboBoxUsername.Enabled = value;
                comboBoxPassword.Enabled = value;
                comboBoxDomain.Enabled = value;
            }
        }

        private void AddNewProfile() {
            var profile = new Profile();
            profile.JustAdded = true;
            _config.Profiles.Add(profile);
            listBox.SelectedIndex = _config.Profiles.Count - 1;
        }

        private void buttonMoreOptions_Click(object sender, EventArgs e) {
            // Connections are started with "mstsc /v:<host> /f", which uses the
            // user's Default.rdp for extra options, so edit that file.
            var defaultRdp = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Default.rdp");
            var targetRdp = File.Exists(defaultRdp) ? defaultRdp : GetSelectedProfile().Filename;

            ProcessStartInfo startInfo = new ProcessStartInfo {
                CreateNoWindow = false,
                UseShellExecute = false,
                FileName = "mstsc.exe",
                Arguments = "/edit \"" + targetRdp + "\"",
            };

            try {
                var exeProcess = Process.Start(startInfo) ?? throw new InvalidOperationException();
                exeProcess.WaitForExit();
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }


        private void buttonConnect_Click(object sender, EventArgs e) {
            var profile = GetSelectedProfile();

            if (String.IsNullOrWhiteSpace(profile.Computer)) {
                MessageBox.Show(Language.T("PromptInvalid"));
                return;
            }

            profile.PrepareRdpFile();

            // Store the login in Windows Credential Manager and connect with
            // "mstsc /v:<host> /f" so no .rdp security warning is shown and the
            // session starts full screen.
            CredentialStore.SaveCredential(profile.Computer, profile.Username, profile.Password, profile.Domain);

            var computer = (profile.Computer ?? "").Trim();
            var arguments = (computer.Contains(" ") ? "/v:\"" + computer + "\"" : "/v:" + computer) + " /f";

            ProcessStartInfo startInfo = new ProcessStartInfo {
                CreateNoWindow = false,
                UseShellExecute = false,
                FileName = "mstsc.exe",
                Arguments = arguments,
            };

            try {
                var exeProcess = Process.Start(startInfo) ?? throw new InvalidOperationException();

                // Do not wait for mstsc: keep the window responsive so several
                // remote sessions can be opened one after another.
                _activeSessions.Add(exeProcess);
                exeProcess.EnableRaisingEvents = true;
                exeProcess.Exited += OnSessionExited;
                if (exeProcess.HasExited) {
                    OnSessionExited(exeProcess, EventArgs.Empty);
                }
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }

        private void OnSessionExited(object? sender, EventArgs e) {
            if (IsDisposed) {
                return;
            }

            if (InvokeRequired) {
                try {
                    BeginInvoke(new Action<object?, EventArgs>(OnSessionExited), sender, e);
                } catch (ObjectDisposedException) {
                } catch (InvalidOperationException) {
                }
                return;
            }

            if (!(sender is Process process)) {
                return;
            }

            if (!_activeSessions.Remove(process)) {
                return;
            }

            try {
                process.Dispose();
            } catch (Exception) {
            }

            if (_activeSessions.Count == 0 && !_config.KeepOpening) {
                ExitApplication();
            }
        }

        private void listBox_SelectedValueChanged(object sender, EventArgs e) {
            SelectProfile();
        }

        private Profile GetSelectedProfile() {
            return (Profile)listBox.SelectedItem;
        }

        private void SelectProfile(bool force = false) {
            var profile = listBox.SelectedItem as Profile;
            if (profile == null) {
                return;
            }

            // Avoid click empty area reset value
            if (profile == selectedProfile && !force) {
                return;
            }

            selectedProfile = profile;

            _editMode = profile.JustAdded;
            EditMode = _editMode;

            var storedName = profile.StoredName ?? "";
            _autoName = profile.JustAdded ||
                        IsDefaultProfileName(storedName) ||
                        string.Equals(storedName.Trim(), (profile.Computer ?? "").Trim(), StringComparison.OrdinalIgnoreCase);

            _syncingName = true;
            textBoxName.Text = IsDefaultProfileName(storedName) ? "" : storedName;
            textBoxComputer.Text = profile.Computer ?? "";
            comboBoxUsername.Text = profile.Username ?? "";
            comboBoxPassword.Text = profile.Password;
            comboBoxDomain.Text = profile.Domain ?? "";
            _syncingName = false;
            comboBoxPassword.ApplyPasswordChar();

            listBox.Refresh();
        }

        private void buttonEdit_Click(object sender, EventArgs e) {
            EditMode = true;
            _autoName = IsDefaultProfileName(textBoxName.Text) ||
                        string.Equals(textBoxName.Text.Trim(), textBoxComputer.Text.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsDefaultProfileName(string? name) {
            if (string.IsNullOrWhiteSpace(name)) {
                return true;
            }
            var trimmed = name.Trim();
            return string.Equals(trimmed, "<New Profile>", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(trimmed, "<新建配置>", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(trimmed, Language.T("NewProfilePlaceholder"), StringComparison.OrdinalIgnoreCase);
        }

        private void buttonCancel_Click(object sender, EventArgs e) {
            EditMode = false;

            var profile = GetSelectedProfile();

            if (profile.JustAdded && _config.Profiles.Count > 1) {
                // Unsaved new profile: remove it quietly.
                profile.Delete();
                _config.Profiles.Remove(profile);
                _config.Save();
                selectedProfile = null;
                if (_config.Profiles.Count > 0) {
                    listBox.SelectedIndex = _config.Profiles.Count - 1;
                }
                SelectProfile(true);
            } else {
                SelectProfile(true);
            }
        }

        private void buttonNew_Click(object sender, EventArgs e) {
            AddNewProfile();
        }

        private void buttonDelete_Click(object sender, EventArgs e) {
            // show confirm dialog
            var confirmResult = MessageBox.Show(
                Language.T("DeleteProfileConfirm"),
                Language.T("ConfirmTitle"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // if confirm delete
            if (confirmResult == DialogResult.Yes) {
                var selectedItems = (Profile)listBox.SelectedItem;
                selectedItems.Delete();
                _config.Profiles.Remove(selectedItems);
                _config.Save();
                selectedProfile = null;

                if (_config.Profiles.Count == 0) {
                    AddNewProfile();
                    SelectProfile(true);
                } else {
                    SelectProfile(true);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e) {
            var profile = GetSelectedProfile();

            var computer = textBoxComputer.Text.Trim();
            var name = textBoxName.Text.Trim();

            // Keep the profile name in sync with the computer name unless the user typed a custom one.
            if (name.Length == 0 || _autoName) {
                name = computer;
            }

            profile.JustAdded = false;

            profile.Name = name;
            profile.Computer = computer;
            profile.Username = comboBoxUsername.Text.Trim();
            profile.Password = comboBoxPassword.Text;
            profile.Domain = comboBoxDomain.Text.Trim();

            profile.PrepareRdpFile();

            _config.RememberCredential(profile.Username, profile.Password, profile.Domain);
            _config.Save();

            _autoName = string.Equals(profile.StoredName, profile.Computer, StringComparison.OrdinalIgnoreCase);

            EditMode = false;

            // Refresh the list
            listBox.DisplayMember = null;
            listBox.DisplayMember = "Name";
            listBox.Refresh();
            RefreshCredentialSuggestions();
        }

        private void checkBoxKeepOpening_CheckedChanged(object sender, EventArgs e) {
            _config.KeepOpening = checkBoxKeepOpening.Checked;
            _config.Save();
        }

        private void buttonAbout_Click(object sender, EventArgs e) {
            About about = new About();
            about.ShowDialog(this);
        }

        private void buttonSettings_Click(object sender, EventArgs e) {
            using (var form = new SettingsForm(_config)) {
                if (form.ShowDialog(this) == DialogResult.OK) {
                    Language.Apply(_config.Language);
                    ApplyLanguage();
                }
            }
        }

        private void listBox_MouseDoubleClick(object sender, MouseEventArgs e) {
            if (EditMode) {
                return;
            }
            buttonConnect_Click(sender, e);
        }

        private void textBoxComputer_TextChanged(object sender, EventArgs e) {
            if (_syncingName) {
                return;
            }

            if (_editMode && _autoName) {
                _syncingName = true;
                textBoxName.Text = textBoxComputer.Text;
                _syncingName = false;
            }

            if (_editMode) {
                listBox.Refresh();
            }
        }

        private void textBoxName_TextChanged(object sender, EventArgs e) {
            if (_syncingName) {
                return;
            }

            if (_editMode) {
                _autoName = string.IsNullOrWhiteSpace(textBoxName.Text);
                listBox.Refresh();
            }
        }

        private void comboBoxUsername_SelectionChangeCommitted(object sender, EventArgs e) {
            var username = comboBoxUsername.SelectedItem?.ToString() ?? comboBoxUsername.Text;
            var credential = _config.FindCredentialByUsername(username, comboBoxDomain.Text);
            if (credential == null) {
                return;
            }

            comboBoxPassword.Text = credential.Password;
            comboBoxDomain.Text = credential.Domain ?? "";
            comboBoxPassword.ApplyPasswordChar();
        }

        private void comboBoxPassword_SelectionChangeCommitted(object sender, EventArgs e) {
            if (comboBoxPassword.SelectedItem is PasswordChoice choice) {
                comboBoxUsername.Text = choice.Credential.Username ?? "";
                comboBoxPassword.Text = choice.Password;
                comboBoxDomain.Text = choice.Credential.Domain ?? "";
                comboBoxPassword.ApplyPasswordChar();
            }
        }

        private void buttonAccounts_Click(object sender, EventArgs e) {
            using (var form = new CredentialsForm(_config)) {
                form.ShowDialog(this);
            }
            RefreshCredentialSuggestions();
        }

        /**
         * Rebuild the dropdown list of previously used user names, passwords and domains.
         */
        private void RefreshCredentialSuggestions() {
            var currentUsername = comboBoxUsername.Text;
            var currentPassword = comboBoxPassword.Text;
            var currentDomain = comboBoxDomain.Text;

            var usernames = new List<string>();
            var domains = new List<string>();
            for (var i = _config.Credentials.Count - 1; i >= 0; i--) {
                var credential = _config.Credentials[i];
                var username = (credential.Username ?? "").Trim();
                var domain = (credential.Domain ?? "").Trim();

                if (username.Length > 0 && !usernames.Any(x => x.Equals(username, StringComparison.OrdinalIgnoreCase))) {
                    usernames.Add(username);
                }
                if (domain.Length > 0 && !domains.Any(x => x.Equals(domain, StringComparison.OrdinalIgnoreCase))) {
                    domains.Add(domain);
                }
            }

            comboBoxUsername.BeginUpdate();
            comboBoxUsername.Items.Clear();
            foreach (var username in usernames) {
                comboBoxUsername.Items.Add(username);
            }
            comboBoxUsername.EndUpdate();
            comboBoxUsername.Text = currentUsername;

            comboBoxDomain.BeginUpdate();
            comboBoxDomain.Items.Clear();
            foreach (var domain in domains) {
                comboBoxDomain.Items.Add(domain);
            }
            comboBoxDomain.EndUpdate();
            comboBoxDomain.Text = currentDomain;

            comboBoxPassword.BeginUpdate();
            comboBoxPassword.Items.Clear();
            for (var i = _config.Credentials.Count - 1; i >= 0; i--) {
                var credential = _config.Credentials[i];
                comboBoxPassword.Items.Add(new PasswordChoice(credential));
            }
            comboBoxPassword.EndUpdate();
            comboBoxPassword.Text = currentPassword;
            comboBoxPassword.ApplyPasswordChar();
        }

        private void InitializeTrayIcon() {
            if (_notifyIcon != null) {
                return;
            }

            _trayMenu = new ContextMenuStrip();

            _trayOpenItem = new ToolStripMenuItem(Language.T("TrayOpen"));
            _trayOpenItem.Font = new Font(_trayOpenItem.Font, FontStyle.Bold);
            _trayOpenItem.Click += (s, e) => ShowFromTray();

            _trayExitItem = new ToolStripMenuItem(Language.T("TrayExit"));
            _trayExitItem.Click += (s, e) => ExitApplication();

            _trayMenu.Items.Add(_trayOpenItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayExitItem);

            _notifyIcon = new NotifyIcon {
                Icon = rdp_portal.Properties.Resources.icon,
                Text = "RDP Portal",
                Visible = true,
                ContextMenuStrip = _trayMenu,
            };
            _notifyIcon.MouseClick += (s, e) => {
                if (e.Button == MouseButtons.Left) {
                    ShowFromTray();
                }
            };
            _notifyIcon.DoubleClick += (s, e) => ShowFromTray();
        }

        public void ShowFromTray() {
            if (IsDisposed) {
                return;
            }

            if (InvokeRequired) {
                try {
                    BeginInvoke(new Action(ShowFromTray));
                } catch (ObjectDisposedException) {
                } catch (InvalidOperationException) {
                }
                return;
            }

            if (!Visible) {
                Show();
            }
            if (WindowState == FormWindowState.Minimized) {
                WindowState = FormWindowState.Normal;
            }
            Activate();
            BringToFront();
        }

        private void HideToTray() {
            Hide();

            if (!_trayHintShown && _notifyIcon != null) {
                _trayHintShown = true;
                _notifyIcon.ShowBalloonTip(
                    3000,
                    "RDP Portal",
                    Language.T("TrayBalloonText"),
                    ToolTipIcon.Info);
            }
        }

        public void ExitApplication() {
            if (IsDisposed) {
                return;
            }

            if (InvokeRequired) {
                try {
                    BeginInvoke(new Action(ExitApplication));
                } catch (ObjectDisposedException) {
                } catch (InvalidOperationException) {
                }
                return;
            }

            _allowExit = true;
            if (_notifyIcon != null) {
                _notifyIcon.Visible = false;
            }
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e) {
            var mustClose =
                _allowExit ||
                e.CloseReason == CloseReason.WindowsShutDown ||
                e.CloseReason == CloseReason.TaskManagerClosing ||
                e.CloseReason == CloseReason.ApplicationExitCall;

            if (!mustClose) {
                // Closing the window (X button, Alt+F4, external WM_CLOSE)
                // only hides it; the app keeps running in the notification area.
                e.Cancel = true;
                HideToTray();
                return;
            }

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e) {
            if (_notifyIcon != null) {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
                _notifyIcon = null;
            }
            if (_trayMenu != null) {
                _trayMenu.Dispose();
                _trayMenu = null;
                _trayOpenItem = null;
                _trayExitItem = null;
            }
            if (_listIcon != null) {
                _listIcon.Dispose();
                _listIcon = null;
            }

            base.OnFormClosed(e);
        }

        /**
         * From https://stackoverflow.com/questions/8333282/how-can-i-include-icons-in-my-listbox
         */
        private void listBox_DrawItem(object sender, DrawItemEventArgs e) {
            if (e.Index < 0) {
                return;
            }

            var profile = listBox.Items[e.Index] as Profile;
            if (profile == null) {
                return;
            }

            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var backBrush = new SolidBrush(Theme.Surface)) {
                g.FillRectangle(backBrush, e.Bounds);
            }

            var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var itemRect = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + 3, e.Bounds.Width - 8, e.Bounds.Height - 6);

            if (selected) {
                using (var path = Theme.RoundRect(itemRect, 10))
                using (var brush = new SolidBrush(Theme.AccentSoft)) {
                    g.FillPath(brush, path);
                }
            }

            const int iconSize = 20;
            var iconX = itemRect.X + 12;
            var iconY = itemRect.Y + (itemRect.Height - iconSize) / 2;
            if (_listIcon != null) {
                g.DrawIcon(_listIcon, new Rectangle(iconX, iconY, iconSize, iconSize));
            }

            // Live preview of the name while editing (defaults to the computer name).
            var displayName = profile.Name;
            var showSubtitle = true;
            var previewComputer = profile.Computer ?? "";

            if (_editMode && ReferenceEquals(profile, selectedProfile)) {
                var typedName = textBoxName.Text.Trim();
                var typedComputer = textBoxComputer.Text.Trim();
                previewComputer = typedComputer;
                if (typedName.Length > 0) {
                    displayName = typedName;
                } else if (typedComputer.Length > 0) {
                    displayName = typedComputer;
                } else if (profile.JustAdded) {
                    displayName = Language.T("NewProfilePlaceholder");
                }
            }

            if (IsDefaultProfileName(displayName)) {
                displayName = Language.T("NewProfilePlaceholder");
            }

            previewComputer = previewComputer.Trim();
            var hasSubtitle = showSubtitle && previewComputer.Length > 0 &&
                              !string.Equals(previewComputer, displayName, StringComparison.OrdinalIgnoreCase);

            var textX = iconX + iconSize + 12;
            var textWidth = Math.Max(10, itemRect.Right - textX - 8);
            var titleColor = selected ? Theme.AccentDark : Theme.TextPrimary;

            if (hasSubtitle) {
                var titleRect = new Rectangle(textX, itemRect.Y + 4, textWidth, 19);
                var subRect = new Rectangle(textX, itemRect.Y + 22, textWidth, 16);
                TextRenderer.DrawText(g, displayName, Theme.ListTitleFont, titleRect, titleColor,
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(g, previewComputer, Theme.ListSubFont, subRect, Theme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            } else {
                var titleRect = new Rectangle(textX, itemRect.Y, textWidth, itemRect.Height);
                TextRenderer.DrawText(g, displayName, Theme.ListTitleFont, titleRect, titleColor,
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

    }
}
