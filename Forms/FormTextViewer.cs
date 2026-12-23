using System.Windows.Forms;

namespace SaFeTP.Forms
{
    /// <summary>Hiển thị một đoạn văn bản dài (kết quả Send Command...).</summary>
    public partial class FormTextViewer : Form
    {
        public FormTextViewer()
        {
            InitializeComponent();
        }

        public static void ShowText(IWin32Window owner, string title, string text)
        {
            using (var form = new FormTextViewer())
            {
                form.Text = title;
                form.rtbText.Text = string.IsNullOrEmpty(text) ? "(không có kết quả)" : text.Replace("\r\n", "\n").Replace("\n", "\r\n");
                form.ShowDialog(owner);
            }
        }
    }
}
