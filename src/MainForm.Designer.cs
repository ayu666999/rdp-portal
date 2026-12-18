namespace RDP_Portal {
    partial class MainForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.headerPanel = new RDP_Portal.GradientHeaderPanel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.labelVersion = new System.Windows.Forms.Label();
            this.panelList = new RDP_Portal.CardPanel();
            this.labelListTitle = new System.Windows.Forms.Label();
            this.listBox = new System.Windows.Forms.ListBox();
            this.buttonNew = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonAccounts = new System.Windows.Forms.Button();
            this.checkBoxKeepOpening = new System.Windows.Forms.CheckBox();
            this.panelConnection = new RDP_Portal.CardPanel();
            this.labelConnectionTitle = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxComputer = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxUsername = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBoxPassword = new RDP_Portal.PasswordComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBoxDomain = new System.Windows.Forms.ComboBox();
            this.labelHint = new System.Windows.Forms.Label();
            this.buttonEdit = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonOptions = new System.Windows.Forms.Button();
            this.buttonAbout = new System.Windows.Forms.Button();
            this.buttonConnect = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.panelList.SuspendLayout();
            this.panelConnection.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.labelVersion);
            this.headerPanel.Controls.Add(this.labelSubtitle);
            this.headerPanel.Controls.Add(this.labelTitle);
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(760, 96);
            this.headerPanel.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelTitle.Location = new System.Drawing.Point(28, 18);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Text = "RDP Portal";
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.AutoSize = true;
            this.labelSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.labelSubtitle.Location = new System.Drawing.Point(31, 60);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Text = "Fast, simple Remote Desktop connection manager";
            // 
            // labelVersion
            // 
            this.labelVersion.BackColor = System.Drawing.Color.Transparent;
            this.labelVersion.Location = new System.Drawing.Point(664, 34);
            this.labelVersion.Name = "labelVersion";
            this.labelVersion.Size = new System.Drawing.Size(72, 22);
            this.labelVersion.TabIndex = 2;
            this.labelVersion.Text = "v1.2.0";
            this.labelVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelList
            // 
            this.panelList.Controls.Add(this.labelListTitle);
            this.panelList.Controls.Add(this.listBox);
            this.panelList.Controls.Add(this.buttonNew);
            this.panelList.Controls.Add(this.buttonDelete);
            this.panelList.Controls.Add(this.buttonAccounts);
            this.panelList.Controls.Add(this.checkBoxKeepOpening);
            this.panelList.Location = new System.Drawing.Point(24, 116);
            this.panelList.Name = "panelList";
            this.panelList.Size = new System.Drawing.Size(296, 408);
            this.panelList.TabIndex = 1;
            // 
            // labelListTitle
            // 
            this.labelListTitle.AutoSize = true;
            this.labelListTitle.Location = new System.Drawing.Point(18, 15);
            this.labelListTitle.Name = "labelListTitle";
            this.labelListTitle.TabIndex = 0;
            this.labelListTitle.Text = "Connections";
            // 
            // listBox
            // 
            this.listBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBox.DisplayMember = "Name";
            this.listBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listBox.FormattingEnabled = true;
            this.listBox.IntegralHeight = false;
            this.listBox.ItemHeight = 44;
            this.listBox.Location = new System.Drawing.Point(10, 46);
            this.listBox.Name = "listBox";
            this.listBox.Size = new System.Drawing.Size(276, 256);
            this.listBox.TabIndex = 1;
            this.listBox.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listBox_DrawItem);
            this.listBox.SelectedValueChanged += new System.EventHandler(this.listBox_SelectedValueChanged);
            this.listBox.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listBox_MouseDoubleClick);
            // 
            // buttonNew
            // 
            this.buttonNew.Location = new System.Drawing.Point(14, 318);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(82, 34);
            this.buttonNew.TabIndex = 2;
            this.buttonNew.Text = "New";
            this.buttonNew.UseVisualStyleBackColor = false;
            this.buttonNew.Click += new System.EventHandler(this.buttonNew_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(104, 318);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(82, 34);
            this.buttonDelete.TabIndex = 3;
            this.buttonDelete.Text = "Delete";
            this.buttonDelete.UseVisualStyleBackColor = false;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonAccounts
            // 
            this.buttonAccounts.Location = new System.Drawing.Point(194, 318);
            this.buttonAccounts.Name = "buttonAccounts";
            this.buttonAccounts.Size = new System.Drawing.Size(86, 34);
            this.buttonAccounts.TabIndex = 4;
            this.buttonAccounts.Text = "Accounts";
            this.buttonAccounts.UseVisualStyleBackColor = false;
            this.buttonAccounts.Click += new System.EventHandler(this.buttonAccounts_Click);
            // 
            // checkBoxKeepOpening
            // 
            this.checkBoxKeepOpening.AutoSize = false;
            this.checkBoxKeepOpening.Location = new System.Drawing.Point(14, 368);
            this.checkBoxKeepOpening.Name = "checkBoxKeepOpening";
            this.checkBoxKeepOpening.Size = new System.Drawing.Size(268, 24);
            this.checkBoxKeepOpening.TabIndex = 5;
            this.checkBoxKeepOpening.Text = "Keep opening RDP Portal";
            this.checkBoxKeepOpening.UseVisualStyleBackColor = false;
            this.checkBoxKeepOpening.CheckedChanged += new System.EventHandler(this.checkBoxKeepOpening_CheckedChanged);
            // 
            // panelConnection
            // 
            this.panelConnection.Controls.Add(this.labelConnectionTitle);
            this.panelConnection.Controls.Add(this.labelName);
            this.panelConnection.Controls.Add(this.textBoxName);
            this.panelConnection.Controls.Add(this.label1);
            this.panelConnection.Controls.Add(this.textBoxComputer);
            this.panelConnection.Controls.Add(this.label2);
            this.panelConnection.Controls.Add(this.comboBoxUsername);
            this.panelConnection.Controls.Add(this.label3);
            this.panelConnection.Controls.Add(this.comboBoxPassword);
            this.panelConnection.Controls.Add(this.label4);
            this.panelConnection.Controls.Add(this.comboBoxDomain);
            this.panelConnection.Location = new System.Drawing.Point(336, 116);
            this.panelConnection.Name = "panelConnection";
            this.panelConnection.Size = new System.Drawing.Size(400, 268);
            this.panelConnection.TabIndex = 2;
            // 
            // labelConnectionTitle
            // 
            this.labelConnectionTitle.AutoSize = true;
            this.labelConnectionTitle.Location = new System.Drawing.Point(20, 15);
            this.labelConnectionTitle.Name = "labelConnectionTitle";
            this.labelConnectionTitle.TabIndex = 0;
            this.labelConnectionTitle.Text = "Connection details";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(20, 60);
            this.labelName.Name = "labelName";
            this.labelName.Text = "Display name";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(112, 54);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(268, 28);
            this.textBoxName.TabIndex = 1;
            this.textBoxName.TextChanged += new System.EventHandler(this.textBoxName_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 102);
            this.label1.Name = "label1";
            this.label1.Text = "Computer:";
            // 
            // textBoxComputer
            // 
            this.textBoxComputer.Location = new System.Drawing.Point(112, 96);
            this.textBoxComputer.Name = "textBoxComputer";
            this.textBoxComputer.Size = new System.Drawing.Size(268, 28);
            this.textBoxComputer.TabIndex = 2;
            this.textBoxComputer.TextChanged += new System.EventHandler(this.textBoxComputer_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 144);
            this.label2.Name = "label2";
            this.label2.Text = "User name:";
            // 
            // comboBoxUsername
            // 
            this.comboBoxUsername.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxUsername.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxUsername.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.comboBoxUsername.IntegralHeight = false;
            this.comboBoxUsername.Location = new System.Drawing.Point(112, 139);
            this.comboBoxUsername.MaxDropDownItems = 12;
            this.comboBoxUsername.Name = "comboBoxUsername";
            this.comboBoxUsername.Size = new System.Drawing.Size(268, 26);
            this.comboBoxUsername.TabIndex = 3;
            this.comboBoxUsername.SelectionChangeCommitted += new System.EventHandler(this.comboBoxUsername_SelectionChangeCommitted);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 186);
            this.label3.Name = "label3";
            this.label3.Text = "Password:";
            // 
            // comboBoxPassword
            // 
            this.comboBoxPassword.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.comboBoxPassword.IntegralHeight = false;
            this.comboBoxPassword.Location = new System.Drawing.Point(112, 181);
            this.comboBoxPassword.MaxDropDownItems = 12;
            this.comboBoxPassword.Name = "comboBoxPassword";
            this.comboBoxPassword.Size = new System.Drawing.Size(268, 26);
            this.comboBoxPassword.TabIndex = 4;
            this.comboBoxPassword.SelectionChangeCommitted += new System.EventHandler(this.comboBoxPassword_SelectionChangeCommitted);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 228);
            this.label4.Name = "label4";
            this.label4.Text = "Domain:";
            // 
            // comboBoxDomain
            // 
            this.comboBoxDomain.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxDomain.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxDomain.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.comboBoxDomain.IntegralHeight = false;
            this.comboBoxDomain.Location = new System.Drawing.Point(112, 223);
            this.comboBoxDomain.MaxDropDownItems = 12;
            this.comboBoxDomain.Name = "comboBoxDomain";
            this.comboBoxDomain.Size = new System.Drawing.Size(268, 26);
            this.comboBoxDomain.TabIndex = 5;
            // 
            // labelHint
            // 
            this.labelHint.AutoSize = true;
            this.labelHint.Location = new System.Drawing.Point(340, 398);
            this.labelHint.Name = "labelHint";
            this.labelHint.TabIndex = 3;
            this.labelHint.Text = "Double-click a server, or select one and click Connect.";
            // 
            // buttonEdit
            // 
            this.buttonEdit.Location = new System.Drawing.Point(340, 436);
            this.buttonEdit.Name = "buttonEdit";
            this.buttonEdit.Size = new System.Drawing.Size(96, 34);
            this.buttonEdit.TabIndex = 4;
            this.buttonEdit.Text = "Edit";
            this.buttonEdit.UseVisualStyleBackColor = false;
            this.buttonEdit.Click += new System.EventHandler(this.buttonEdit_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(340, 436);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(96, 34);
            this.buttonSave.TabIndex = 5;
            this.buttonSave.Text = "Save";
            this.buttonSave.UseVisualStyleBackColor = false;
            this.buttonSave.Visible = false;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(444, 436);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(96, 34);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = false;
            this.buttonCancel.Visible = false;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonSettings
            // 
            this.buttonSettings.Location = new System.Drawing.Point(340, 488);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(84, 36);
            this.buttonSettings.TabIndex = 7;
            this.buttonSettings.Text = "Settings";
            this.buttonSettings.UseVisualStyleBackColor = false;
            this.buttonSettings.Click += new System.EventHandler(this.buttonSettings_Click);
            // 
            // buttonOptions
            // 
            this.buttonOptions.Location = new System.Drawing.Point(432, 488);
            this.buttonOptions.Name = "buttonOptions";
            this.buttonOptions.Size = new System.Drawing.Size(84, 36);
            this.buttonOptions.TabIndex = 8;
            this.buttonOptions.Text = "Options";
            this.buttonOptions.UseVisualStyleBackColor = false;
            this.buttonOptions.Click += new System.EventHandler(this.buttonMoreOptions_Click);
            // 
            // buttonAbout
            // 
            this.buttonAbout.Location = new System.Drawing.Point(524, 488);
            this.buttonAbout.Name = "buttonAbout";
            this.buttonAbout.Size = new System.Drawing.Size(76, 36);
            this.buttonAbout.TabIndex = 9;
            this.buttonAbout.Text = "About";
            this.buttonAbout.UseVisualStyleBackColor = false;
            this.buttonAbout.Click += new System.EventHandler(this.buttonAbout_Click);
            // 
            // buttonConnect
            // 
            this.buttonConnect.Location = new System.Drawing.Point(608, 488);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(128, 36);
            this.buttonConnect.TabIndex = 10;
            this.buttonConnect.Text = "Connect";
            this.buttonConnect.UseVisualStyleBackColor = false;
            this.buttonConnect.Click += new System.EventHandler(this.buttonConnect_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.buttonConnect);
            this.Controls.Add(this.buttonAbout);
            this.Controls.Add(this.buttonOptions);
            this.Controls.Add(this.buttonSettings);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonEdit);
            this.Controls.Add(this.labelHint);
            this.Controls.Add(this.panelConnection);
            this.Controls.Add(this.panelList);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RDP Portal";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.panelList.ResumeLayout(false);
            this.panelList.PerformLayout();
            this.panelConnection.ResumeLayout(false);
            this.panelConnection.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private RDP_Portal.GradientHeaderPanel headerPanel;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Label labelVersion;
        private RDP_Portal.CardPanel panelList;
        private System.Windows.Forms.Label labelListTitle;
        private System.Windows.Forms.ListBox listBox;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonAccounts;
        private System.Windows.Forms.CheckBox checkBoxKeepOpening;
        private RDP_Portal.CardPanel panelConnection;
        private System.Windows.Forms.Label labelConnectionTitle;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxComputer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxUsername;
        private RDP_Portal.PasswordComboBox comboBoxPassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxDomain;
        private System.Windows.Forms.Label labelHint;
        private System.Windows.Forms.Button buttonEdit;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonOptions;
        private System.Windows.Forms.Button buttonAbout;
        private System.Windows.Forms.Button buttonConnect;

        #endregion
    }
}
