using System;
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
            _settings.DownloadFolder = txtDownloadFolder.Text.Trim();
            _settings.EditorPath = txtEditor.Text.Trim();
            _settings.PuttyPath = txtPutty.Text.Trim();
            _settings.MaxConcurrentTransfers = (int)numConcurrent.Value;
            _settings.MaxHistoryItems = (int)numHistory.Value;
            _settings.ShowHiddenFiles = chkShowHidden.Checked;
            _settings.ConfirmDelete = chkConfirmDelete.Checked;
            DialogResult = DialogResult.OK;
        }
    }
}
