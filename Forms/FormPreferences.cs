using System;
using System.IO;
using System.Windows.Forms;
using SaFeTP.Models;

namespace SaFeTP.Forms
{
    /// <summary>Edit > Preferences.</summary>
    public partial class FormPreferences : Form
    {
        private readonly AppSettings _settings;

        public FormPreferences() : this(new AppSettings())
        {
        }

        public FormPreferences(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;
            txtDownloadFolder.Text = settings.DownloadFolder;
            txtEditor.Text = settings.EditorPath;
            txtPutty.Text = settings.PuttyPath;
            numConcurrent.Value = Math.Max(numConcurrent.Minimum, Math.Min(numConcurrent.Maximum, settings.MaxConcurrentTransfers));
            numHistory.Value = Math.Max(numHistory.Minimum, Math.Min(numHistory.Maximum, settings.MaxHistoryItems));
            chkShowHidden.Checked = settings.ShowHiddenFiles;
            chkConfirmDelete.Checked = settings.ConfirmDelete;
        }

        private void btnBrowseDownload_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog { SelectedPath = txtDownloadFolder.Text })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) txtDownloadFolder.Text = dialog.SelectedPath;
            }
        }

        private void btnBrowseEditor_Click(object sender, EventArgs e)
        {
            BrowseExe(txtEditor);
        }

        private void btnBrowsePutty_Click(object sender, EventArgs e)
        {
            BrowseExe(txtPutty);
        }

        private void BrowseExe(TextBox target)
        {
            using (var dialog = new OpenFileDialog { Filter = "Chương trình (*.exe)|*.exe" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) target.Text = dialog.FileName;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            var folder = txtDownloadFolder.Text.Trim();
            if (!EnsureDownloadFolder(folder))
            {
                txtDownloadFolder.Focus();
                return;
            }

            // Để trống thì quay về chương trình mặc định.
            var defaults = new AppSettings();
            var editor = txtEditor.Text.Trim();
            var putty = txtPutty.Text.Trim();
            _settings.DownloadFolder = folder;
            _settings.EditorPath = editor.Length > 0 ? editor : defaults.EditorPath;
            _settings.PuttyPath = putty.Length > 0 ? putty : defaults.PuttyPath;
            _settings.MaxConcurrentTransfers = (int)numConcurrent.Value;
            _settings.MaxHistoryItems = (int)numHistory.Value;
            _settings.ShowHiddenFiles = chkShowHidden.Checked;
            _settings.ConfirmDelete = chkConfirmDelete.Checked;
            DialogResult = DialogResult.OK;
        }

        /// <summary>Kiểm tra thư mục tải về; chưa có thì hỏi để tạo. Trả về false nếu không dùng được.</summary>
        private bool EnsureDownloadFolder(string folder)
        {
            if (folder.Length == 0)
            {
                ShowWarning("Vui lòng chọn thư mục tải về.");
                return false;
            }
            if (Directory.Exists(folder)) return true;

            var answer = MessageBox.Show(this, "Thư mục \"" + folder + "\" chưa tồn tại. Tạo mới?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return false;
            try
            {
                Directory.CreateDirectory(folder);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                || ex is ArgumentException || ex is NotSupportedException)
            {
                ShowWarning("Không tạo được thư mục: " + ex.Message);
                return false;
            }
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
