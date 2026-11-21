namespace SaFeTP.Forms
{
    partial class FormConnection
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblProtocol = new System.Windows.Forms.Label();
            this.lblNickname = new System.Windows.Forms.Label();
            this.lblHost = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblAuth = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblKeyFile = new System.Windows.Forms.Label();
            this.lblPath = new System.Windows.Forms.Label();
            this.lblEncoding = new System.Windows.Forms.Label();
            this.cboProtocol = new System.Windows.Forms.ComboBox();
            this.txtNickname = new System.Windows.Forms.TextBox();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.cboAuth = new System.Windows.Forms.ComboBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtKeyFile = new System.Windows.Forms.TextBox();
            this.btnBrowseKey = new System.Windows.Forms.Button();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.cboEncoding = new System.Windows.Forms.ComboBox();
            this.chkSavePassword = new System.Windows.Forms.CheckBox();
            this.chkAddBookmark = new System.Windows.Forms.CheckBox();
            this.lblUrl = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // 
            // lblProtocol
            // 
            this.lblProtocol.Location = new System.Drawing.Point(12, 18);
            this.lblProtocol.Name = "lblProtocol";
            this.lblProtocol.Size = new System.Drawing.Size(110, 13);
            this.lblProtocol.TabIndex = 0;
            this.lblProtocol.Text = "Giao thức:";
            // 
            // lblNickname
            // 
            this.lblNickname.Location = new System.Drawing.Point(12, 48);
            this.lblNickname.Name = "lblNickname";
            this.lblNickname.Size = new System.Drawing.Size(110, 13);
            this.lblNickname.TabIndex = 1;
            this.lblNickname.Text = "Tên gợi nhớ:";
            // 
            // lblHost
            // 
            this.lblHost.Location = new System.Drawing.Point(12, 78);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(110, 13);
            this.lblHost.TabIndex = 2;
            this.lblHost.Text = "Server:";
            // 
            // lblUser
            // 
            this.lblUser.Location = new System.Drawing.Point(12, 108);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(110, 13);
            this.lblUser.TabIndex = 3;
            this.lblUser.Text = "Tài khoản:";
            // 
            // lblAuth
            // 
            this.lblAuth.Location = new System.Drawing.Point(12, 138);
            this.lblAuth.Name = "lblAuth";
            this.lblAuth.Size = new System.Drawing.Size(110, 13);
            this.lblAuth.TabIndex = 4;
            this.lblAuth.Text = "Xác thực:";
            // 
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(12, 168);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(110, 13);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // lblKeyFile
            // 
            this.lblKeyFile.Location = new System.Drawing.Point(12, 198);
            this.lblKeyFile.Name = "lblKeyFile";
            this.lblKeyFile.Size = new System.Drawing.Size(110, 13);
            this.lblKeyFile.TabIndex = 6;
            this.lblKeyFile.Text = "Private key:";
            // 
            // lblPath
            // 
            this.lblPath.Location = new System.Drawing.Point(12, 228);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(110, 13);
            this.lblPath.TabIndex = 7;
            this.lblPath.Text = "Thư mục:";
            // 
            // lblEncoding
            // 
            this.lblEncoding.Location = new System.Drawing.Point(12, 258);
            this.lblEncoding.Name = "lblEncoding";
            this.lblEncoding.Size = new System.Drawing.Size(110, 13);
            this.lblEncoding.TabIndex = 8;
            this.lblEncoding.Text = "Mã ký tự:";
            // 
            // cboProtocol
            // 
            this.cboProtocol.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboProtocol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProtocol.FormattingEnabled = true;
            this.cboProtocol.Location = new System.Drawing.Point(130, 15);
            this.cboProtocol.Name = "cboProtocol";
            this.cboProtocol.Size = new System.Drawing.Size(330, 21);
            this.cboProtocol.TabIndex = 9;
            this.cboProtocol.SelectedIndexChanged += new System.EventHandler(this.cboProtocol_SelectedIndexChanged);
            // 
            // txtNickname
            // 
            this.txtNickname.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNickname.Location = new System.Drawing.Point(130, 45);
            this.txtNickname.Name = "txtNickname";
            this.txtNickname.Size = new System.Drawing.Size(330, 20);
            this.txtNickname.TabIndex = 10;
            // 
            // txtHost
            // 
            this.txtHost.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHost.Location = new System.Drawing.Point(130, 75);
            this.txtHost.Name = "txtHost";
            this.txtHost.Size = new System.Drawing.Size(220, 20);
            this.txtHost.TabIndex = 11;
            this.txtHost.TextChanged += new System.EventHandler(this.Input_Changed);
            // 
            // lblPort
            // 
            this.lblPort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPort.Location = new System.Drawing.Point(358, 78);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(35, 13);
            this.lblPort.TabIndex = 12;
            this.lblPort.Text = "Cổng:";
            // 
            // numPort
            // 
            this.numPort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPort.Value = new decimal(new int[] {
            22,
            0,
            0,
            0});
            this.numPort.Location = new System.Drawing.Point(395, 75);
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(65, 20);
            this.numPort.TabIndex = 13;
            this.numPort.ValueChanged += new System.EventHandler(this.Input_Changed);
            // 
            // txtUser
            // 
            this.txtUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUser.Location = new System.Drawing.Point(130, 105);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(330, 20);
            this.txtUser.TabIndex = 14;
            this.txtUser.TextChanged += new System.EventHandler(this.Input_Changed);
            // 
            // cboAuth
            // 
            this.cboAuth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboAuth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAuth.FormattingEnabled = true;
            this.cboAuth.Location = new System.Drawing.Point(130, 135);
            this.cboAuth.Name = "cboAuth";
            this.cboAuth.Size = new System.Drawing.Size(330, 21);
            this.cboAuth.TabIndex = 15;
            this.cboAuth.SelectedIndexChanged += new System.EventHandler(this.Input_Changed);
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location = new System.Drawing.Point(130, 165);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(330, 20);
            this.txtPassword.TabIndex = 16;
            // 
            // txtKeyFile
            // 
            this.txtKeyFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKeyFile.Location = new System.Drawing.Point(130, 195);
            this.txtKeyFile.Name = "txtKeyFile";
            this.txtKeyFile.Size = new System.Drawing.Size(245, 20);
            this.txtKeyFile.TabIndex = 17;
            // 
            // btnBrowseKey
            // 
            this.btnBrowseKey.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseKey.Location = new System.Drawing.Point(385, 193);
            this.btnBrowseKey.Name = "btnBrowseKey";
            this.btnBrowseKey.Size = new System.Drawing.Size(75, 24);
            this.btnBrowseKey.TabIndex = 18;
            this.btnBrowseKey.Text = "Chọn...";
            this.btnBrowseKey.UseVisualStyleBackColor = true;
            this.btnBrowseKey.Click += new System.EventHandler(this.btnBrowseKey_Click);
            // 
            // txtPath
            // 
            this.txtPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPath.Location = new System.Drawing.Point(130, 225);
            this.txtPath.Name = "txtPath";
            this.txtPath.Size = new System.Drawing.Size(330, 20);
            this.txtPath.TabIndex = 19;
            this.txtPath.TextChanged += new System.EventHandler(this.Input_Changed);
            // 
            // cboEncoding
            // 
            this.cboEncoding.FormattingEnabled = true;
            this.cboEncoding.Location = new System.Drawing.Point(130, 255);
            this.cboEncoding.Name = "cboEncoding";
            this.cboEncoding.Size = new System.Drawing.Size(150, 21);
            this.cboEncoding.TabIndex = 20;
            // 
            // chkSavePassword
            // 
            this.chkSavePassword.AutoSize = true;
            this.chkSavePassword.Location = new System.Drawing.Point(130, 285);
            this.chkSavePassword.Name = "chkSavePassword";
            this.chkSavePassword.Size = new System.Drawing.Size(250, 17);
            this.chkSavePassword.TabIndex = 21;
            this.chkSavePassword.Text = "Lưu mật khẩu (mã hoá bằng Windows DPAPI)";
            this.chkSavePassword.UseVisualStyleBackColor = true;
            // 
            // chkAddBookmark
            // 
            this.chkAddBookmark.AutoSize = true;
            this.chkAddBookmark.Location = new System.Drawing.Point(130, 309);
            this.chkAddBookmark.Name = "chkAddBookmark";
            this.chkAddBookmark.Size = new System.Drawing.Size(250, 17);
            this.chkAddBookmark.TabIndex = 22;
            this.chkAddBookmark.Text = "Thêm vào Bookmark";
            this.chkAddBookmark.UseVisualStyleBackColor = true;
            // 
            // lblUrl
            // 
            this.lblUrl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUrl.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblUrl.AutoEllipsis = true;
            this.lblUrl.Location = new System.Drawing.Point(12, 341);
            this.lblUrl.Name = "lblUrl";
            this.lblUrl.Size = new System.Drawing.Size(448, 13);
            this.lblUrl.TabIndex = 23;
            this.lblUrl.Text = "sftp://";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(304, 367);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 25);
            this.btnOK.TabIndex = 24;
            this.btnOK.Text = "Kết nối";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(385, 367);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.TabIndex = 25;
            this.btnCancel.Text = "Huỷ";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // FormConnection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(472, 400);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblUrl);
            this.Controls.Add(this.chkAddBookmark);
            this.Controls.Add(this.chkSavePassword);
            this.Controls.Add(this.cboEncoding);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.btnBrowseKey);
            this.Controls.Add(this.txtKeyFile);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.cboAuth);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.numPort);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtHost);
            this.Controls.Add(this.txtNickname);
            this.Controls.Add(this.cboProtocol);
            this.Controls.Add(this.lblEncoding);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.lblKeyFile);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblAuth);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblHost);
            this.Controls.Add(this.lblNickname);
            this.Controls.Add(this.lblProtocol);
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FormConnection";
            this.Text = "Mở kết nối";
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProtocol;
        private System.Windows.Forms.Label lblNickname;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblAuth;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblKeyFile;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.Label lblEncoding;
        private System.Windows.Forms.ComboBox cboProtocol;
        private System.Windows.Forms.TextBox txtNickname;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.ComboBox cboAuth;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtKeyFile;
        private System.Windows.Forms.Button btnBrowseKey;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.ComboBox cboEncoding;
        private System.Windows.Forms.CheckBox chkSavePassword;
        private System.Windows.Forms.CheckBox chkAddBookmark;
        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
