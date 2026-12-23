using System;
using System.Windows.Forms;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Forms
{
    /// <summary>Hộp thoại Info / Get Info: xem thông tin và đổi quyền (chmod) cho tệp.</summary>
    public partial class FormFileInfo : Form
    {
        private readonly RemoteItem _item;

        public FormFileInfo() : this(new RemoteItem { Name = "", FullPath = "/" }, false)
        {
        }

        public FormFileInfo(RemoteItem item, bool canChangePermissions)
        {
            InitializeComponent();
            _item = item;

            // Tên tệp có dấu '&' phải hiện đúng, không bị coi là phím tắt.
            lblName.UseMnemonic = lblPath.UseMnemonic = lblOwner.UseMnemonic = false;

            Text = "Thông tin - " + item.Name;
            lblName.Text = item.Name;
            lblPath.Text = item.FullPath;
            lblKind.Text = item.Kind;
            lblSize.Text = item.IsDirectory ? "-" : SizeFormatter.Format(item.Size) + " (" + item.Size.ToString("N0") + " byte)";
            lblModified.Text = item.Modified == DateTime.MinValue ? "-" : item.Modified.ToString("dd/MM/yyyy HH:mm:ss");
            lblOwner.Text = (item.Owner ?? "-") + " / " + (item.Group ?? "-");
            txtMode.Text = item.Permissions >= 0 ? Convert.ToString(item.Permissions, 8) : "";

            txtMode.ReadOnly = !canChangePermissions;
            btnApply.Visible = canChangePermissions;
            lblHint.Visible = canChangePermissions;
            UpdateModeText(); // server không trả về quyền thì ô trống, TextChanged không tự chạy
        }

        /// <summary>Quyền mới (dạng số) nếu người dùng bấm Áp dụng.</summary>
        public int? NewMode { get; private set; }

        private static int? ParseOctal(string text)
        {
            try
            {
                var value = Convert.ToInt32(text.Trim(), 8);
                return value >= 0 && value <= 0xFFF ? value : (int?)null;
            }
            catch (FormatException) { return null; }
            catch (ArgumentException) { return null; }
            catch (OverflowException) { return null; }
        }

        private void txtMode_TextChanged(object sender, EventArgs e)
        {
            UpdateModeText();
        }

        private void UpdateModeText()
        {
            var mode = ParseOctal(txtMode.Text);
            lblModeText.Text = mode.HasValue
                ? new RemoteItem { Name = _item.Name, IsDirectory = _item.IsDirectory, Permissions = mode.Value & 0x1FF }.PermissionsText
                : txtMode.Text.Trim().Length == 0 ? "-" : "không hợp lệ";
            btnApply.Enabled = mode.HasValue;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            NewMode = ParseOctal(txtMode.Text);
            if (NewMode.HasValue) DialogResult = DialogResult.OK;
        }
    }
}
