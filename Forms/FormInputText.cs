using System;
using System.Windows.Forms;

namespace SaFeTP.Forms
{
    /// <summary>Hộp thoại nhập một dòng chữ, dùng lại cho New Folder, New File, Rename, Go to Folder, Send Command...</summary>
    public partial class FormInputText : Form
    {
        public FormInputText()
        {
            InitializeComponent();
            lblPrompt.UseMnemonic = false; // tên tệp có dấu '&' phải hiện đúng, không bị coi là phím tắt
        }

        public string Value
        {
            get { return txtValue.Text.Trim(); }
            set { txtValue.Text = value; }
        }

        /// <summary>Trả về chuỗi người dùng nhập, hoặc null nếu bấm Huỷ / để trống.</summary>
        public static string Ask(IWin32Window owner, string title, string prompt, string defaultValue = "")
        {
            using (var form = new FormInputText())
            {
                form.Text = title;
                form.lblPrompt.Text = prompt;
                form.Value = defaultValue ?? "";
                if (form.ShowDialog(owner) != DialogResult.OK || form.Value.Length == 0) return null;
                return form.Value;
            }
        }

        private void FormInputText_Shown(object sender, EventArgs e)
        {
            // Chọn sẵn phần tên (không gồm đuôi) giống Finder/CyberDuck khi đổi tên.
            // Với đường dẫn hoặc URL (có dấu '/') thì chọn hết, vì dấu chấm không phải đuôi tệp.
            var text = txtValue.Text;
            var dot = text.IndexOf('/') >= 0 ? -1 : text.LastIndexOf('.');
            txtValue.Focus();
            txtValue.Select(0, dot > 0 ? dot : text.Length);
        }
    }
}
