namespace ITRecoveryTool.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            
            _cancellationTokenSource?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUser = new Label();
            cmbUsers = new ComboBox();
            grpOutlook = new GroupBox();
            rbClassicOutlook = new RadioButton();
            rbNewOutlook = new RadioButton();
            btnFixOutlook = new Button();
            grpTeams = new GroupBox();
            lblTeamsDesc = new Label();
            btnFixTeams = new Button();
            grpAdvanced = new GroupBox();
            chkNetworkReset = new CheckBox();
            chkClearCredentials = new CheckBox();
            rtbLogs = new RichTextBox();
            btnOpenLogs = new Button();
            btnCancel = new Button();
            grpOutlook.SuspendLayout();
            grpTeams.SuspendLayout();
            grpAdvanced.SuspendLayout();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F);
            lblUser.Location = new Point(20, 20);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(196, 23);
            lblUser.TabIndex = 0;
            lblUser.Text = "İşlem Yapılacak Kullanıcı:";
            // 
            // cmbUsers
            // 
            cmbUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsers.Font = new Font("Segoe UI", 10F);
            cmbUsers.FormattingEnabled = true;
            cmbUsers.Location = new Point(230, 17);
            cmbUsers.Name = "cmbUsers";
            cmbUsers.Size = new Size(538, 31);
            cmbUsers.TabIndex = 1;
            // 
            // grpOutlook
            // 
            grpOutlook.Controls.Add(rbClassicOutlook);
            grpOutlook.Controls.Add(rbNewOutlook);
            grpOutlook.Controls.Add(btnFixOutlook);
            grpOutlook.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpOutlook.Location = new Point(20, 65);
            grpOutlook.Name = "grpOutlook";
            grpOutlook.Padding = new Padding(10);
            grpOutlook.Size = new Size(370, 145);
            grpOutlook.TabIndex = 2;
            grpOutlook.TabStop = false;
            grpOutlook.Text = "Outlook Onarımı";
            // 
            // rbClassicOutlook
            // 
            rbClassicOutlook.AutoSize = true;
            rbClassicOutlook.Font = new Font("Segoe UI", 9F);
            rbClassicOutlook.Location = new Point(150, 75);
            rbClassicOutlook.Name = "rbClassicOutlook";
            rbClassicOutlook.Size = new Size(223, 24);
            rbClassicOutlook.TabIndex = 2;
            rbClassicOutlook.Text = "Klasik Outlook (Güvenli Mod)";
            rbClassicOutlook.UseVisualStyleBackColor = true;
            // 
            // rbNewOutlook
            // 
            rbNewOutlook.AutoSize = true;
            rbNewOutlook.Checked = true;
            rbNewOutlook.Font = new Font("Segoe UI", 9F);
            rbNewOutlook.Location = new Point(150, 40);
            rbNewOutlook.Name = "rbNewOutlook";
            rbNewOutlook.Size = new Size(187, 24);
            rbNewOutlook.TabIndex = 1;
            rbNewOutlook.TabStop = true;
            rbNewOutlook.Text = "New Outlook (Önerilen)";
            rbNewOutlook.UseVisualStyleBackColor = true;
            // 
            // btnFixOutlook
            // 
            btnFixOutlook.BackColor = Color.FromArgb(0, 120, 215);
            btnFixOutlook.Cursor = Cursors.Hand;
            btnFixOutlook.FlatAppearance.BorderSize = 0;
            btnFixOutlook.FlatStyle = FlatStyle.Flat;
            btnFixOutlook.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFixOutlook.ForeColor = Color.White;
            btnFixOutlook.Location = new Point(15, 35);
            btnFixOutlook.Name = "btnFixOutlook";
            btnFixOutlook.Size = new Size(120, 90);
            btnFixOutlook.TabIndex = 0;
            btnFixOutlook.Text = "📧\r\nOutlook\r\nOnar";
            btnFixOutlook.UseVisualStyleBackColor = false;
            btnFixOutlook.Click += btnFixOutlook_Click;
            // 
            // grpTeams
            // 
            grpTeams.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpTeams.Controls.Add(lblTeamsDesc);
            grpTeams.Controls.Add(btnFixTeams);
            grpTeams.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpTeams.Location = new Point(400, 65);
            grpTeams.Name = "grpTeams";
            grpTeams.Padding = new Padding(10);
            grpTeams.Size = new Size(368, 145);
            grpTeams.TabIndex = 3;
            grpTeams.TabStop = false;
            grpTeams.Text = "Teams Onarımı";
            // 
            // lblTeamsDesc
            // 
            lblTeamsDesc.AutoSize = true;
            lblTeamsDesc.Font = new Font("Segoe UI", 9F);
            lblTeamsDesc.Location = new Point(150, 50);
            lblTeamsDesc.Name = "lblTeamsDesc";
            lblTeamsDesc.Size = new Size(143, 40);
            lblTeamsDesc.TabIndex = 1;
            lblTeamsDesc.Text = "Teams Önbellek ve\r\nWebView2 Temizliği";
            // 
            // btnFixTeams
            // 
            btnFixTeams.BackColor = Color.FromArgb(93, 49, 162);
            btnFixTeams.Cursor = Cursors.Hand;
            btnFixTeams.FlatAppearance.BorderSize = 0;
            btnFixTeams.FlatStyle = FlatStyle.Flat;
            btnFixTeams.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFixTeams.ForeColor = Color.White;
            btnFixTeams.Location = new Point(15, 35);
            btnFixTeams.Name = "btnFixTeams";
            btnFixTeams.Size = new Size(120, 90);
            btnFixTeams.TabIndex = 0;
            btnFixTeams.Text = "💬\r\nTeams\r\nOnar";
            btnFixTeams.UseVisualStyleBackColor = false;
            btnFixTeams.Click += btnFixTeams_Click;
            // 
            // grpAdvanced
            // 
            grpAdvanced.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpAdvanced.Controls.Add(chkNetworkReset);
            grpAdvanced.Controls.Add(chkClearCredentials);
            grpAdvanced.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpAdvanced.Location = new Point(20, 225);
            grpAdvanced.Name = "grpAdvanced";
            grpAdvanced.Padding = new Padding(10);
            grpAdvanced.Size = new Size(748, 90);
            grpAdvanced.TabIndex = 4;
            grpAdvanced.TabStop = false;
            grpAdvanced.Text = "Ekstra Onarımlar (Tüm Uygulamalar)";
            // 
            // chkNetworkReset
            // 
            chkNetworkReset.AutoSize = true;
            chkNetworkReset.Font = new Font("Segoe UI", 9F);
            chkNetworkReset.Location = new Point(20, 55);
            chkNetworkReset.Name = "chkNetworkReset";
            chkNetworkReset.Size = new Size(322, 24);
            chkNetworkReset.TabIndex = 1;
            chkNetworkReset.Text = "Ağ Bağlantısını Onar (DNS Önbelleği Sıfırla)";
            chkNetworkReset.UseVisualStyleBackColor = true;
            // 
            // chkClearCredentials
            // 
            chkClearCredentials.AutoSize = true;
            chkClearCredentials.Font = new Font("Segoe UI", 9F);
            chkClearCredentials.Location = new Point(20, 30);
            chkClearCredentials.Name = "chkClearCredentials";
            chkClearCredentials.Size = new Size(352, 24);
            chkClearCredentials.TabIndex = 0;
            chkClearCredentials.Text = "Giriş Sorunlarını Gider (Kimlik Bilgilerini Temizle)";
            chkClearCredentials.UseVisualStyleBackColor = true;
            // 
            // rtbLogs
            // 
            rtbLogs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbLogs.BackColor = Color.WhiteSmoke;
            rtbLogs.BorderStyle = BorderStyle.FixedSingle;
            rtbLogs.Font = new Font("Consolas", 9F);
            rtbLogs.Location = new Point(20, 330);
            rtbLogs.Name = "rtbLogs";
            rtbLogs.ReadOnly = true;
            rtbLogs.Size = new Size(748, 150);
            rtbLogs.TabIndex = 5;
            rtbLogs.Text = "";
            // 
            // btnOpenLogs
            // 
            btnOpenLogs.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOpenLogs.Cursor = Cursors.Hand;
            btnOpenLogs.Font = new Font("Segoe UI", 9F);
            btnOpenLogs.Location = new Point(600, 490);
            btnOpenLogs.Name = "btnOpenLogs";
            btnOpenLogs.Size = new Size(170, 35);
            btnOpenLogs.TabIndex = 6;
            btnOpenLogs.Text = "📂 Log Klasörünü Aç";
            btnOpenLogs.UseVisualStyleBackColor = true;
            btnOpenLogs.Click += btnOpenLogs_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.Firebrick;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Enabled = false;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(415, 489);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 35);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "⛔ İptal";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Visible = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(788, 540);
            Controls.Add(btnCancel);
            Controls.Add(btnOpenLogs);
            Controls.Add(rtbLogs);
            Controls.Add(grpAdvanced);
            Controls.Add(grpTeams);
            Controls.Add(grpOutlook);
            Controls.Add(cmbUsers);
            Controls.Add(lblUser);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(600, 500);
            Name = "MainForm";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IT Recovery Tool v1.0";
            Load += MainForm_Load;
            grpOutlook.ResumeLayout(false);
            grpOutlook.PerformLayout();
            grpTeams.ResumeLayout(false);
            grpTeams.PerformLayout();
            grpAdvanced.ResumeLayout(false);
            grpAdvanced.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUser;
        private ComboBox cmbUsers;
        private GroupBox grpOutlook;
        private RadioButton rbClassicOutlook;
        private RadioButton rbNewOutlook;
        private Button btnFixOutlook;
        private GroupBox grpTeams;
        private Label lblTeamsDesc;
        private Button btnFixTeams;
        private GroupBox grpAdvanced;
        private CheckBox chkNetworkReset;
        private CheckBox chkClearCredentials;
        private RichTextBox rtbLogs;
        private Button btnOpenLogs;
        private Button btnCancel;
    }
}
