using System;
using System.Drawing;
using System.Windows.Forms;

namespace RDP_Portal {
    /**
     * Shows every saved user name / password / domain combination.
     */
    public class CredentialsForm : Form {
        private readonly Config _config;
        private readonly ListView listView;
        private readonly CheckBox checkBoxShow;
        private readonly ModernButton buttonCopy;
        private readonly ModernButton buttonDelete;
        private readonly ModernButton buttonClose;

        public CredentialsForm(Config config) {
            _config = config;

            Text = Language.T("AccountsTitle");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(660, 440);
            MinimumSize = new Size(560, 380);
            BackColor = Theme.Background;
            Font = Theme.BaseFont;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Icon = rdp_portal.Properties.Resources.icon;

            var card = new CardPanel {
                Location = new Point(16, 16),
                Size = new Size(628, 340),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            };

            listView = new ListView {
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                HideSelection = false,
                MultiSelect = false,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextPrimary,
                Font = Theme.BaseFont,
                Location = new Point(14, 14),
                Size = new Size(600, 312),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            };
            listView.Columns.Add(Language.T("ColUsername"), 190);
            listView.Columns.Add(Language.T("ColPassword"), 210);
            listView.Columns.Add(Language.T("ColDomain"), 140);
            listView.SelectedIndexChanged += (s, e) => UpdateButtons();
            listView.DoubleClick += (s, e) => CopySelected();
            card.Controls.Add(listView);

            checkBoxShow = new CheckBox {
                Text = Language.T("ChkShowPasswords"),
                AutoSize = true,
                Location = new Point(20, 376),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Font = Theme.BaseFont,
                ForeColor = Theme.TextSecondary,
                BackColor = Color.Transparent,
            };
            checkBoxShow.CheckedChanged += (s, e) => Populate();

            buttonCopy = new ModernButton {
                Text = Language.T("BtnCopyPassword"),
                Size = new Size(132, 36),
                Location = new Point(312, 372),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            };
            buttonCopy.Click += (s, e) => CopySelected();
            Theme.StyleSecondaryButton(buttonCopy);

            buttonDelete = new ModernButton {
                Text = Language.T("BtnDelete"),
                Size = new Size(92, 36),
                Location = new Point(452, 372),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            };
            buttonDelete.Click += buttonDelete_Click;
            Theme.StyleDangerButton(buttonDelete);

            buttonClose = new ModernButton {
                Text = Language.T("BtnClose"),
                Size = new Size(92, 36),
                Location = new Point(552, 372),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            };
            buttonClose.Click += (s, e) => Close();
            Theme.StylePrimaryButton(buttonClose);

            Controls.Add(card);
            Controls.Add(checkBoxShow);
            Controls.Add(buttonCopy);
            Controls.Add(buttonDelete);
            Controls.Add(buttonClose);

            AcceptButton = buttonClose;
            CancelButton = buttonClose;

            Populate();
        }

        private void Populate() {
            var selected = listView.SelectedItems.Count > 0 ? listView.SelectedItems[0].Tag as SavedCredential : null;

            listView.BeginUpdate();
            try {
                listView.Items.Clear();

                foreach (var credential in _config.Credentials) {
                    var userName = string.IsNullOrWhiteSpace(credential.Username)
                        ? Language.T("EmptyCell")
                        : credential.Username;
                    var item = new ListViewItem(userName);
                    item.SubItems.Add(checkBoxShow.Checked ? credential.Password : "••••••••");
                    item.SubItems.Add(credential.Domain ?? "");
                    item.Tag = credential;
                    listView.Items.Add(item);

                    if (selected != null && ReferenceEquals(selected, credential)) {
                        item.Selected = true;
                    }
                }

                if (listView.Items.Count == 0) {
                    var empty = new ListViewItem(Language.T("NoAccounts"));
                    empty.SubItems.Add("");
                    empty.SubItems.Add("");
                    empty.ForeColor = SystemColors.GrayText;
                    listView.Items.Add(empty);
                }
            } finally {
                listView.EndUpdate();
            }

            UpdateButtons();
        }

        private void UpdateButtons() {
            var hasCredential = listView.SelectedItems.Count > 0 && listView.SelectedItems[0].Tag is SavedCredential;
            buttonCopy.Enabled = hasCredential;
            buttonDelete.Enabled = hasCredential;
        }

        private void CopySelected() {
            if (listView.SelectedItems.Count == 0) {
                return;
            }

            if (listView.SelectedItems[0].Tag is SavedCredential credential) {
                try {
                    Clipboard.SetText(credential.Password ?? "");
                } catch (Exception) {
                    // Clipboard can be locked by another process; ignore.
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e) {
            if (listView.SelectedItems.Count == 0) {
                return;
            }

            if (!(listView.SelectedItems[0].Tag is SavedCredential credential)) {
                return;
            }

            var confirmResult = MessageBox.Show(
                this,
                Language.Format("DeleteAccountConfirm", credential.DisplayName),
                Language.T("ConfirmTitle"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes) {
                return;
            }

            _config.RemoveCredential(credential);
            _config.Save();
            Populate();
        }
    }
}
