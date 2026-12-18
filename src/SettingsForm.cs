using System;
using System.Drawing;
using System.Windows.Forms;

namespace RDP_Portal {
    /**
     * Application settings dialog: currently the interface language.
     */
    public class SettingsForm : Form {
        private readonly Config _config;
        private readonly ComboBox comboBoxLanguage;

        private sealed class LanguageOption {
            public string Code { get; }
            public string Label { get; }

            public LanguageOption(string code, string label) {
                Code = code;
                Label = label;
            }

            public override string ToString() => Label;
        }

        public SettingsForm(Config config) {
            _config = config;

            Text = Language.T("SettingsTitle");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(440, 216);
            BackColor = Theme.Background;
            Font = Theme.BaseFont;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Icon = rdp_portal.Properties.Resources.icon;

            var card = new CardPanel {
                Location = new Point(16, 16),
                Size = new Size(408, 132),
            };

            var labelLanguage = new Label {
                Text = Language.T("SettingsLanguage"),
                AutoSize = true,
                Location = new Point(20, 18),
                Font = Theme.SectionFont,
                ForeColor = Theme.TextPrimary,
                BackColor = Theme.Surface,
            };

            comboBoxLanguage = new ComboBox {
                Location = new Point(20, 50),
                Size = new Size(368, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.BaseFont,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextPrimary,
            };
            comboBoxLanguage.Items.Add(new LanguageOption(Language.English, "English"));
            comboBoxLanguage.Items.Add(new LanguageOption(Language.Chinese, "简体中文"));
            comboBoxLanguage.SelectedIndex = Language.Code == Language.Chinese ? 1 : 0;

            var labelHint = new Label {
                Text = Language.T("SettingsLanguageHint"),
                AutoSize = true,
                Location = new Point(20, 92),
                Font = Theme.SmallFont,
                ForeColor = Theme.TextSecondary,
                BackColor = Theme.Surface,
            };

            card.Controls.Add(labelLanguage);
            card.Controls.Add(comboBoxLanguage);
            card.Controls.Add(labelHint);

            var buttonSave = new ModernButton {
                Text = Language.T("BtnOk"),
                Location = new Point(332, 164),
                Size = new Size(92, 36),
            };
            Theme.StylePrimaryButton(buttonSave);
            buttonSave.Click += (s, e) => {
                if (comboBoxLanguage.SelectedItem is LanguageOption option) {
                    _config.Language = option.Code;
                    _config.Save();
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            var buttonCancel = new ModernButton {
                Text = Language.T("BtnCancel"),
                Location = new Point(232, 164),
                Size = new Size(92, 36),
                DialogResult = DialogResult.Cancel,
            };
            Theme.StyleSecondaryButton(buttonCancel);
            buttonCancel.Click += (s, e) => {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            AcceptButton = buttonSave;
            CancelButton = buttonCancel;

            Controls.Add(card);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
        }
    }
}
