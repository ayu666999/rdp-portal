using System;
using System.Drawing;
using System.Windows.Forms;

namespace RDP_Portal {
    public partial class About : Form {
        public About() {
            InitializeComponent();
            Text = Language.T("AboutTitle");
            BackColor = Theme.Background;
            Font = Theme.BaseFont;
            ClientSize = new Size(340, 164);

            labelName.Location = new Point(16, 16);
            labelName.Size = new Size(308, 32);
            labelName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelName.ForeColor = Theme.TextPrimary;

            label2.Location = new Point(16, 54);
            label2.Size = new Size(308, 22);
            label2.ForeColor = Theme.TextSecondary;
            label2.Text = Language.T("AboutBy");

            linkLabel1.Location = new Point(16, 80);
            linkLabel1.Size = new Size(308, 22);
            linkLabel1.Font = Theme.SmallFont;
            linkLabel1.LinkColor = Theme.Accent;

            buttonOK.Location = new Point(232, 114);
            buttonOK.Size = new Size(92, 34);
            buttonOK.Text = Language.T("BtnOk");
            Theme.StylePrimaryButton(buttonOK);
        }

        private void About_Load(object sender, EventArgs e) {

            Location = new Point(Owner.Location.X + Owner.Width / 2 - ClientSize.Width / 2,
                Owner.Location.Y + Owner.Height / 2 - ClientSize.Height / 2);

            // https://stackoverflow.com/questions/909555/how-can-i-get-the-assembly-file-version
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);
            string version = fvi.FileVersion;

            labelName.Text = "RDP Portal v" + version;
        }

        private void buttonOK_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            System.Diagnostics.Process.Start(((LinkLabel)sender).Text);
        }
    }
}
