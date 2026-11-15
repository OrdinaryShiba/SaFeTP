namespace SaFeTP.Forms
{
    partial class FormPreferences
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
            this.lblPref0 = new System.Windows.Forms.Label();
            this.lblPref1 = new System.Windows.Forms.Label();
            this.lblPref2 = new System.Windows.Forms.Label();
            this.lblPref3 = new System.Windows.Forms.Label();
            this.lblPref4 = new System.Windows.Forms.Label();
            this.txtDownloadFolder = new System.Windows.Forms.TextBox();
            this.btnBrowseDownload = new System.Windows.Forms.Button();
            this.txtEditor = new System.Windows.Forms.TextBox();
            this.btnBrowseEditor = new System.Windows.Forms.Button();
            this.txtPutty = new System.Windows.Forms.TextBox();
            this.btnBrowsePutty = new System.Windows.Forms.Button();
            this.numConcurrent = new System.Windows.Forms.NumericUpDown();
            this.lblRestartHint = new System.Windows.Forms.Label();
            this.numHistory = new System.Windows.Forms.NumericUpDown();
            this.chkShowHidden = new System.Windows.Forms.CheckBox();
            this.chkConfirmDelete = new System.Windows.Forms.CheckBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numConcurrent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPref0
            // 
            this.lblPref0.Location = new System.Drawing.Point(12, 18);
            this.lblPref0.Name = "lblPref0";
            this.lblPref0.Size = new System.Drawing.Size(120, 13);
            this.lblPref0.TabIndex = 0;
            this.lblPref0.Text = "Thư mục tải về:";
            // 
            // lblPref1
            // 
            this.lblPref1.Location = new System.Drawing.Point(12, 48);
            this.lblPref1.Name = "lblPref1";
            this.lblPref1.Size = new System.Drawing.Size(120, 13);
            this.lblPref1.TabIndex = 1;
            this.lblPref1.Text = "Trình soạn thảo:";
            // 
            // lblPref2
            // 
            this.lblPref2.Location = new System.Drawing.Point(12, 78);
            this.lblPref2.Name = "lblPref2";
            this.lblPref2.Size = new System.Drawing.Size(120, 13);
            this.lblPref2.TabIndex = 2;
            this.lblPref2.Text = "Đường dẫn PuTTY:";
            // 
            // lblPref3
            // 
            this.lblPref3.Location = new System.Drawing.Point(12, 108);
            this.lblPref3.Name = "lblPref3";
            this.lblPref3.Size = new System.Drawing.Size(120, 13);
            this.lblPref3.TabIndex = 3;
            this.lblPref3.Text = "Số tác vụ song song:";
            // 
            // lblPref4
            // 
            this.lblPref4.Location = new System.Drawing.Point(12, 138);
            this.lblPref4.Name = "lblPref4";
            this.lblPref4.Size = new System.Drawing.Size(120, 13);
            this.lblPref4.TabIndex = 4;
            this.lblPref4.Text = "Số mục History:";
            // 
            // txtDownloadFolder
            // 
            this.txtDownloadFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDownloadFolder.Location = new System.Drawing.Point(140, 15);
            this.txtDownloadFolder.Name = "txtDownloadFolder";
            this.txtDownloadFolder.Size = new System.Drawing.Size(250, 20);
            this.txtDownloadFolder.TabIndex = 5;
            // 
            // btnBrowseDownload
            // 
            this.btnBrowseDownload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseDownload.Location = new System.Drawing.Point(396, 13);
            this.btnBrowseDownload.Name = "btnBrowseDownload";
            this.btnBrowseDownload.Size = new System.Drawing.Size(60, 24);
            this.btnBrowseDownload.TabIndex = 6;
            this.btnBrowseDownload.Text = "...";
            this.btnBrowseDownload.UseVisualStyleBackColor = true;
            this.btnBrowseDownload.Click += new System.EventHandler(this.btnBrowseDownload_Click);
            // 
            // txtEditor
            // 
            this.txtEditor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEditor.Location = new System.Drawing.Point(140, 45);
            this.txtEditor.Name = "txtEditor";
            this.txtEditor.Size = new System.Drawing.Size(250, 20);
            this.txtEditor.TabIndex = 7;
            // 
            // btnBrowseEditor
            // 
            this.btnBrowseEditor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseEditor.Location = new System.Drawing.Point(396, 43);
            this.btnBrowseEditor.Name = "btnBrowseEditor";
            this.btnBrowseEditor.Size = new System.Drawing.Size(60, 24);
            this.btnBrowseEditor.TabIndex = 8;
            this.btnBrowseEditor.Text = "...";
            this.btnBrowseEditor.UseVisualStyleBackColor = true;
            this.btnBrowseEditor.Click += new System.EventHandler(this.btnBrowseEditor_Click);
            // 
            // txtPutty
            // 
            this.txtPutty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPutty.Location = new System.Drawing.Point(140, 75);
            this.txtPutty.Name = "txtPutty";
            this.txtPutty.Size = new System.Drawing.Size(250, 20);
            this.txtPutty.TabIndex = 9;
            // 
            // btnBrowsePutty
            // 
            this.btnBrowsePutty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowsePutty.Location = new System.Drawing.Point(396, 73);
            this.btnBrowsePutty.Name = "btnBrowsePutty";
            this.btnBrowsePutty.Size = new System.Drawing.Size(60, 24);
            this.btnBrowsePutty.TabIndex = 10;
            this.btnBrowsePutty.Text = "...";
            this.btnBrowsePutty.UseVisualStyleBackColor = true;
            this.btnBrowsePutty.Click += new System.EventHandler(this.btnBrowsePutty_Click);
            // 
            // numConcurrent
            // 
            this.numConcurrent.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numConcurrent.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numConcurrent.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numConcurrent.Location = new System.Drawing.Point(140, 105);
            this.numConcurrent.Name = "numConcurrent";
            this.numConcurrent.Size = new System.Drawing.Size(60, 20);
            this.numConcurrent.TabIndex = 11;
            // 
            // lblRestartHint
            // 
            this.lblRestartHint.AutoSize = true;
            this.lblRestartHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRestartHint.Location = new System.Drawing.Point(210, 108);
            this.lblRestartHint.Name = "lblRestartHint";
            this.lblRestartHint.Size = new System.Drawing.Size(200, 13);
            this.lblRestartHint.TabIndex = 12;
            this.lblRestartHint.Text = "(áp dụng sau khi mở lại app)";
            // 
            // numHistory
            // 
            this.numHistory.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numHistory.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numHistory.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numHistory.Location = new System.Drawing.Point(140, 135);
            this.numHistory.Name = "numHistory";
            this.numHistory.Size = new System.Drawing.Size(60, 20);
            this.numHistory.TabIndex = 13;
            // 
            // chkShowHidden
            // 
            this.chkShowHidden.AutoSize = true;
            this.chkShowHidden.Location = new System.Drawing.Point(140, 165);
            this.chkShowHidden.Name = "chkShowHidden";
            this.chkShowHidden.Size = new System.Drawing.Size(200, 17);
            this.chkShowHidden.TabIndex = 14;
            this.chkShowHidden.Text = "Hiện tệp ẩn (bắt đầu bằng dấu chấm)";
            this.chkShowHidden.UseVisualStyleBackColor = true;
            // 
            // chkConfirmDelete
            // 
            this.chkConfirmDelete.AutoSize = true;
            this.chkConfirmDelete.Location = new System.Drawing.Point(140, 189);
            this.chkConfirmDelete.Name = "chkConfirmDelete";
            this.chkConfirmDelete.Size = new System.Drawing.Size(200, 17);
            this.chkConfirmDelete.TabIndex = 15;
            this.chkConfirmDelete.Text = "Hỏi lại trước khi xoá";
            this.chkConfirmDelete.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(300, 225);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 25);
            this.btnOK.TabIndex = 16;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(381, 225);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Huỷ";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // FormPreferences
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 262);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.chkConfirmDelete);
            this.Controls.Add(this.chkShowHidden);
            this.Controls.Add(this.numHistory);
            this.Controls.Add(this.lblRestartHint);
            this.Controls.Add(this.numConcurrent);
            this.Controls.Add(this.btnBrowsePutty);
            this.Controls.Add(this.txtPutty);
            this.Controls.Add(this.btnBrowseEditor);
            this.Controls.Add(this.txtEditor);
            this.Controls.Add(this.btnBrowseDownload);
            this.Controls.Add(this.txtDownloadFolder);
            this.Controls.Add(this.lblPref4);
            this.Controls.Add(this.lblPref3);
            this.Controls.Add(this.lblPref2);
            this.Controls.Add(this.lblPref1);
            this.Controls.Add(this.lblPref0);
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FormPreferences";
            this.Text = "Preferences";
            ((System.ComponentModel.ISupportInitialize)(this.numConcurrent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPref0;
        private System.Windows.Forms.Label lblPref1;
        private System.Windows.Forms.Label lblPref2;
        private System.Windows.Forms.Label lblPref3;
        private System.Windows.Forms.Label lblPref4;
        private System.Windows.Forms.TextBox txtDownloadFolder;
        private System.Windows.Forms.Button btnBrowseDownload;
        private System.Windows.Forms.TextBox txtEditor;
        private System.Windows.Forms.Button btnBrowseEditor;
        private System.Windows.Forms.TextBox txtPutty;
        private System.Windows.Forms.Button btnBrowsePutty;
        private System.Windows.Forms.NumericUpDown numConcurrent;
        private System.Windows.Forms.Label lblRestartHint;
        private System.Windows.Forms.NumericUpDown numHistory;
        private System.Windows.Forms.CheckBox chkShowHidden;
        private System.Windows.Forms.CheckBox chkConfirmDelete;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
