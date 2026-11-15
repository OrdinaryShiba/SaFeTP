namespace SaFeTP.Forms
{
    partial class FormFileInfo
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
            this.lblCap0 = new System.Windows.Forms.Label();
            this.lblCap1 = new System.Windows.Forms.Label();
            this.lblCap2 = new System.Windows.Forms.Label();
            this.lblCap3 = new System.Windows.Forms.Label();
            this.lblCap4 = new System.Windows.Forms.Label();
            this.lblCap5 = new System.Windows.Forms.Label();
            this.lblCap6 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPath = new System.Windows.Forms.Label();
            this.lblKind = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblModified = new System.Windows.Forms.Label();
            this.lblOwner = new System.Windows.Forms.Label();
            this.txtMode = new System.Windows.Forms.TextBox();
            this.lblModeText = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCap0
            // 
            this.lblCap0.Location = new System.Drawing.Point(12, 18);
            this.lblCap0.Name = "lblCap0";
            this.lblCap0.Size = new System.Drawing.Size(100, 13);
            this.lblCap0.TabIndex = 0;
            this.lblCap0.Text = "Tên:";
            // 
            // lblCap1
            // 
            this.lblCap1.Location = new System.Drawing.Point(12, 46);
            this.lblCap1.Name = "lblCap1";
            this.lblCap1.Size = new System.Drawing.Size(100, 13);
            this.lblCap1.TabIndex = 1;
            this.lblCap1.Text = "Đường dẫn:";
            // 
            // lblCap2
            // 
            this.lblCap2.Location = new System.Drawing.Point(12, 74);
            this.lblCap2.Name = "lblCap2";
            this.lblCap2.Size = new System.Drawing.Size(100, 13);
            this.lblCap2.TabIndex = 2;
            this.lblCap2.Text = "Loại:";
            // 
            // lblCap3
            // 
            this.lblCap3.Location = new System.Drawing.Point(12, 102);
            this.lblCap3.Name = "lblCap3";
            this.lblCap3.Size = new System.Drawing.Size(100, 13);
            this.lblCap3.TabIndex = 3;
            this.lblCap3.Text = "Kích thước:";
            // 
            // lblCap4
            // 
            this.lblCap4.Location = new System.Drawing.Point(12, 130);
            this.lblCap4.Name = "lblCap4";
            this.lblCap4.Size = new System.Drawing.Size(100, 13);
            this.lblCap4.TabIndex = 4;
            this.lblCap4.Text = "Sửa lần cuối:";
            // 
            // lblCap5
            // 
            this.lblCap5.Location = new System.Drawing.Point(12, 158);
            this.lblCap5.Name = "lblCap5";
            this.lblCap5.Size = new System.Drawing.Size(100, 13);
            this.lblCap5.TabIndex = 5;
            this.lblCap5.Text = "Owner / Group:";
            // 
            // lblCap6
            // 
            this.lblCap6.Location = new System.Drawing.Point(12, 186);
            this.lblCap6.Name = "lblCap6";
            this.lblCap6.Size = new System.Drawing.Size(100, 13);
            this.lblCap6.TabIndex = 6;
            this.lblCap6.Text = "Quyền (octal):";
            // 
            // lblName
            // 
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblName.AutoEllipsis = true;
            this.lblName.Location = new System.Drawing.Point(120, 18);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(330, 13);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "-";
            // 
            // lblPath
            // 
            this.lblPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPath.AutoEllipsis = true;
            this.lblPath.Location = new System.Drawing.Point(120, 46);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(330, 13);
            this.lblPath.TabIndex = 8;
            this.lblPath.Text = "-";
            // 
            // lblKind
            // 
            this.lblKind.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKind.AutoEllipsis = true;
            this.lblKind.Location = new System.Drawing.Point(120, 74);
            this.lblKind.Name = "lblKind";
            this.lblKind.Size = new System.Drawing.Size(330, 13);
            this.lblKind.TabIndex = 9;
            this.lblKind.Text = "-";
            // 
            // lblSize
            // 
            this.lblSize.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSize.AutoEllipsis = true;
            this.lblSize.Location = new System.Drawing.Point(120, 102);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(330, 13);
            this.lblSize.TabIndex = 10;
            this.lblSize.Text = "-";
            // 
            // lblModified
            // 
            this.lblModified.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModified.AutoEllipsis = true;
            this.lblModified.Location = new System.Drawing.Point(120, 130);
            this.lblModified.Name = "lblModified";
            this.lblModified.Size = new System.Drawing.Size(330, 13);
            this.lblModified.TabIndex = 11;
            this.lblModified.Text = "-";
            // 
            // lblOwner
            // 
            this.lblOwner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOwner.AutoEllipsis = true;
            this.lblOwner.Location = new System.Drawing.Point(120, 158);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.Size = new System.Drawing.Size(330, 13);
            this.lblOwner.TabIndex = 12;
            this.lblOwner.Text = "-";
            // 
            // txtMode
            // 
            this.txtMode.MaxLength = 4;
            this.txtMode.Location = new System.Drawing.Point(120, 183);
            this.txtMode.Name = "txtMode";
            this.txtMode.Size = new System.Drawing.Size(60, 20);
            this.txtMode.TabIndex = 13;
            this.txtMode.TextChanged += new System.EventHandler(this.txtMode_TextChanged);
            // 
            // lblModeText
            // 
            this.lblModeText.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblModeText.Location = new System.Drawing.Point(190, 186);
            this.lblModeText.Name = "lblModeText";
            this.lblModeText.Size = new System.Drawing.Size(150, 13);
            this.lblModeText.TabIndex = 14;
            this.lblModeText.Text = "---------";
            // 
            // lblHint
            // 
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(120, 214);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(330, 13);
            this.lblHint.TabIndex = 15;
            this.lblHint.Text = "Ví dụ: 644 cho tệp, 755 cho thư mục";
            // 
            // btnApply
            // 
            this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApply.Location = new System.Drawing.Point(294, 245);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 25);
            this.btnApply.TabIndex = 16;
            this.btnApply.Text = "Áp dụng";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(375, 245);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 25);
            this.btnClose.TabIndex = 17;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // FormFileInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(462, 282);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblModeText);
            this.Controls.Add(this.txtMode);
            this.Controls.Add(this.lblOwner);
            this.Controls.Add(this.lblModified);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblKind);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCap6);
            this.Controls.Add(this.lblCap5);
            this.Controls.Add(this.lblCap4);
            this.Controls.Add(this.lblCap3);
            this.Controls.Add(this.lblCap2);
            this.Controls.Add(this.lblCap1);
            this.Controls.Add(this.lblCap0);
            this.CancelButton = this.btnClose;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "FormFileInfo";
            this.Text = "Thông tin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCap0;
        private System.Windows.Forms.Label lblCap1;
        private System.Windows.Forms.Label lblCap2;
        private System.Windows.Forms.Label lblCap3;
        private System.Windows.Forms.Label lblCap4;
        private System.Windows.Forms.Label lblCap5;
        private System.Windows.Forms.Label lblCap6;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.Label lblKind;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblModified;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.TextBox txtMode;
        private System.Windows.Forms.Label lblModeText;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClose;
    }
}
