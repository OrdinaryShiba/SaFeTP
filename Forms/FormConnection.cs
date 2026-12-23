using System;
using System.Text;
using System.Windows.Forms;
using SaFeTP.Models;

namespace SaFeTP.Forms
{
    public enum ConnectionDialogMode
    {
        /// <summary>File > Open Connection: nút chính là "Kết nối".</summary>
        Connect,
        /// <summary>Bookmark > New/Edit Bookmark: nút chính là "Lưu".</summary>
        Bookmark
    }

    /// <summary>
    /// Hộp thoại nhập thông tin kết nối. Dùng chung cho Open Connection, New Bookmark và Edit Bookmark.
    /// Form không biết gì về SSH: chỉ đọc/ghi một ConnectionProfile.
    /// </summary>
    public partial class FormConnection : Form
    {
        private static readonly string[] Encodings = { "utf-8", "windows-1258", "iso-8859-1", "us-ascii", "shift_jis" };
        private readonly ConnectionDialogMode _mode;
        private bool _loading;
        private Protocol _lastProtocol;

        public FormConnection() : this(new ConnectionProfile(), ConnectionDialogMode.Connect)
        {
        }

        public FormConnection(ConnectionProfile profile, ConnectionDialogMode mode)
        {
            InitializeComponent();
            _mode = mode;
            Profile = profile ?? new ConnectionProfile();

            foreach (Protocol p in Enum.GetValues(typeof(Protocol))) cboProtocol.Items.Add(new ProtocolOption(p));
            cboAuth.Items.AddRange(new object[] { "Mật khẩu", "Private key (OpenSSH/PuTTY)", "Ẩn danh (anonymous)" });
            cboEncoding.Items.AddRange(Encodings);

            Text = mode == ConnectionDialogMode.Connect ? "Mở kết nối" : "Bookmark";
            btnOK.Text = mode == ConnectionDialogMode.Connect ? "Kết nối" : "Lưu";
            chkAddBookmark.Visible = mode == ConnectionDialogMode.Connect;
            LoadProfile();
        }

        /// <summary>Profile sau khi người dùng bấm OK.</summary>
        public ConnectionProfile Profile { get; private set; }

        public bool AddToBookmarks
        {
            get { return chkAddBookmark.Checked; }
        }

        private void LoadProfile()
        {
            _loading = true;
            cboProtocol.SelectedIndex = (int)Profile.Protocol;
            _lastProtocol = Profile.Protocol;
            txtNickname.Text = Profile.Nickname;
            txtHost.Text = Profile.Host;
            numPort.Value = Profile.Port <= 0 ? Profile.Protocol.DefaultPort() : Profile.Port;
            txtUser.Text = Profile.Username;
            cboAuth.SelectedIndex = (int)Profile.AuthMethod;
            txtPassword.Text = Profile.Password;
            txtKeyFile.Text = Profile.PrivateKeyPath;
            txtPath.Text = Profile.RemotePath;
            cboEncoding.Text = string.IsNullOrEmpty(Profile.EncodingName) ? "utf-8" : Profile.EncodingName;
            // Bookmark mới (chưa có server) thì gợi ý lưu mật khẩu; bookmark đã có thì giữ đúng lựa chọn cũ.
            chkSavePassword.Checked = Profile.SavePassword
                || (_mode == ConnectionDialogMode.Bookmark && string.IsNullOrEmpty(Profile.Host));
            _loading = false;
            UpdateUi();
        }

        private ConnectionProfile ReadProfile()
        {
            var p = Profile.Clone(false);
            p.Protocol = ((ProtocolOption)cboProtocol.SelectedItem).Protocol;
            p.Nickname = txtNickname.Text.Trim();
            p.Host = txtHost.Text.Trim();
            p.Port = (int)numPort.Value;
            p.AuthMethod = (AuthMethod)cboAuth.SelectedIndex;
            p.Username = p.AuthMethod == AuthMethod.Anonymous ? "anonymous" : txtUser.Text.Trim();
            p.Password = txtPassword.Text;
            p.PrivateKeyPath = txtKeyFile.Text.Trim();
            p.RemotePath = txtPath.Text.Trim();
            p.EncodingName = cboEncoding.Text.Trim();
            p.SavePassword = chkSavePassword.Checked;
            if (string.IsNullOrEmpty(p.Nickname)) p.Nickname = p.Username + "@" + p.Host;
            return p;
        }

        private void UpdateUi()
        {
            if (cboProtocol.SelectedItem == null) return;
            var protocol = ((ProtocolOption)cboProtocol.SelectedItem).Protocol;
            var auth = (AuthMethod)Math.Max(0, cboAuth.SelectedIndex);

            // Private key chỉ có ý nghĩa với SFTP; Anonymous chỉ có ý nghĩa với FTP.
            if (protocol == Protocol.Sftp && auth == AuthMethod.Anonymous) cboAuth.SelectedIndex = 0;
            if (protocol != Protocol.Sftp && auth == AuthMethod.PrivateKey) cboAuth.SelectedIndex = 0;
            auth = (AuthMethod)Math.Max(0, cboAuth.SelectedIndex);

            txtUser.Enabled = auth != AuthMethod.Anonymous;
            txtPassword.Enabled = auth != AuthMethod.Anonymous;
            lblPassword.Text = auth == AuthMethod.PrivateKey ? "Passphrase:" : "Mật khẩu:";
            txtKeyFile.Enabled = btnBrowseKey.Enabled = auth == AuthMethod.PrivateKey;

            if (!_loading) lblUrl.Text = ReadProfile().ToUrl();
        }

        private void cboProtocol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading && cboProtocol.SelectedItem != null)
            {
                // Chỉ đổi cổng khi đang dùng cổng mặc định, để không ghi đè cổng người dùng tự nhập.
                var protocol = ((ProtocolOption)cboProtocol.SelectedItem).Protocol;
                if ((int)numPort.Value == _lastProtocol.DefaultPort()) numPort.Value = protocol.DefaultPort();
                _lastProtocol = protocol;
            }
            UpdateUi();
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            UpdateUi();
        }

        private void btnBrowseKey_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn private key";
                dialog.Filter = "Private key (*.pem;*.key;id_*)|*.pem;*.key;id_*|Tất cả (*.*)|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK) txtKeyFile.Text = dialog.FileName;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            var p = ReadProfile();
            string error = null;
            if (string.IsNullOrWhiteSpace(p.Host)) error = "Vui lòng nhập địa chỉ server.";
            else if (!IsValidHost(p.Host)) error = "Địa chỉ server chỉ gồm tên miền hoặc IP, không kèm sftp://, tài khoản, đường dẫn hay khoảng trắng.";
            else if (p.AuthMethod != AuthMethod.Anonymous && string.IsNullOrWhiteSpace(p.Username)) error = "Vui lòng nhập tài khoản.";
            else if (p.AuthMethod == AuthMethod.PrivateKey && !System.IO.File.Exists(p.PrivateKeyPath)) error = "Không tìm thấy file private key.";
            else if (!IsValidEncoding(p.EncodingName)) error = "Mã ký tự \"" + p.EncodingName + "\" không được hỗ trợ.";

            if (error != null)
            {
                MessageBox.Show(this, error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }
            Profile = p;
            DialogResult = DialogResult.OK;
        }

        private static bool IsValidHost(string host)
        {
            return host.IndexOfAny(new[] { '/', '\\', '@', ' ', '\t' }) < 0;
        }

        private static bool IsValidEncoding(string name)
        {
            try
            {
                Encoding.GetEncoding(name);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        /// <summary>Phần tử của combobox, hiển thị tên đầy đủ của giao thức.</summary>
        private sealed class ProtocolOption
        {
            public ProtocolOption(Protocol protocol) { Protocol = protocol; }
            public Protocol Protocol { get; }
            public override string ToString() { return Protocol.DisplayName(); }
        }
    }
}
