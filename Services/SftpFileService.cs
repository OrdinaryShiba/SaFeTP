using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Renci.SshNet;
using Renci.SshNet.Common;
using Renci.SshNet.Sftp;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services
{
    /// <summary>Cài đặt IRemoteFileService bằng SSH.NET (SftpClient + SshClient cho lệnh shell).</summary>
    public class SftpFileService : RemoteFileServiceBase
    {
        private readonly IHostKeyVerifier _hostKeyVerifier;
        private SftpClient _sftp;
        private SshClient _ssh;
        private ConnectionInfo _connectionInfo;

        public SftpFileService(ConnectionProfile profile, IActivityLog log, IHostKeyVerifier hostKeyVerifier)
            : base(profile, log)
        {
            _hostKeyVerifier = hostKeyVerifier;
        }
        private void CleanupSftp()
        {
            if (_sftp != null)
            {
                _sftp.HostKeyReceived -= OnHostKeyReceived;
                try { _sftp.Dispose(); } catch { /* Bỏ qua lỗi khi giải phóng */ }
                _sftp = null;
            }
        }
        public override bool IsConnected
        {
            get { return _sftp != null && _sftp.IsConnected; }
        }

        public override RemoteCapabilities Capabilities
        {
            get
            {
                return RemoteCapabilities.Permissions | RemoteCapabilities.SymbolicLinks
                    | RemoteCapabilities.ShellCommands | RemoteCapabilities.ServerSideCopy;
            }
        }

        protected override void ConnectCore()
        {
            try
            {
                _connectionInfo = BuildConnectionInfo();
                _sftp = new SftpClient(_connectionInfo);
                _sftp.HostKeyReceived += OnHostKeyReceived;
                _sftp.Connect();
                HomeDirectory = _sftp.WorkingDirectory;
            }
            catch (Exception ex)
            {
                CleanupSftp();
                throw new Exception(ErrorMessages.Describe(ex), ex);
            }
        }

        private ConnectionInfo BuildConnectionInfo()
        {
            var methods = new List<AuthenticationMethod>();
            if (Profile.AuthMethod == AuthMethod.PrivateKey)
            {
                var key = string.IsNullOrEmpty(Profile.Password)
                    ? new PrivateKeyFile(Profile.PrivateKeyPath)
                    : new PrivateKeyFile(Profile.PrivateKeyPath, Profile.Password);
                methods.Add(new PrivateKeyAuthenticationMethod(Profile.Username, key));
            }
            else
            {
                methods.Add(new PasswordAuthenticationMethod(Profile.Username, Profile.Password ?? ""));

                // Một số server chỉ bật keyboard-interactive: trả lời mọi câu hỏi bằng mật khẩu.
                var keyboard = new KeyboardInteractiveAuthenticationMethod(Profile.Username);
                keyboard.AuthenticationPrompt += (s, e) =>
                {
                    foreach (var prompt in e.Prompts) prompt.Response = Profile.Password ?? "";
                };
                methods.Add(keyboard);
            }

            var info = new ConnectionInfo(Profile.Host, Profile.Port, Profile.Username, methods.ToArray())
            {
                Timeout = TimeSpan.FromSeconds(20)
            };
            try { info.Encoding = Encoding.GetEncoding(Profile.EncodingName ?? "utf-8"); }
            catch (ArgumentException) { info.Encoding = Encoding.UTF8; }
            return info;
        }

        private void OnHostKeyReceived(object sender, HostKeyEventArgs e)
        {
            e.CanTrust = _hostKeyVerifier == null
                || _hostKeyVerifier.Verify(Profile.Host, Profile.Port, e.HostKeyName, e.FingerPrintSHA256);
            if (!e.CanTrust) Log?.Write(LogLevel.Error, "Người dùng từ chối host key của " + Profile.Host);
        }

        protected override void DisconnectCore()
        {
            _ssh?.Disconnect();
            _sftp?.Disconnect();
        }

        protected override IList<RemoteItem> ListDirectoryCore(string path)
        {
            return _sftp.ListDirectory(path).Select(ToRemoteItem).ToList();
        }

        protected override RemoteItem GetItemCore(string path)
        {
            return ToRemoteItem(_sftp.Get(path));
        }

        public override bool Exists(string path)
        {
            return IsConnected && _sftp.Exists(path);
        }

        protected override void CreateDirectoryCore(string path) {
            // Loại bỏ dấu '/' hoặc '\' ở cuối nếu có để tránh bị thành "folder/ (1)"
            string basePath = path.TrimEnd('/', '\\');
            string targetPath = basePath;
            int counter = 1;

            // Dùng chính đối tượng _sftp để kiểm tra đường dẫn đã tồn tại chưa
            while (_sftp.Exists(targetPath))
            {
                targetPath = $"{basePath} ({counter})";
                counter++;
            }

            // Truyền đường dẫn mới (không trùng) vào hàm của thư viện
            _sftp.CreateDirectory(targetPath);
        }
        protected override void DeleteFileCore(string path) { _sftp.DeleteFile(path); }
        protected override void DeleteDirectoryCore(string path) { _sftp.DeleteDirectory(path); }
        protected override void RenameCore(string oldPath, string newPath) { _sftp.RenameFile(oldPath, newPath); }
        protected override Stream OpenReadCore(string path) { return _sftp.OpenRead(path); }
        protected override Stream OpenWriteCore(string path) { return _sftp.Create(path); }

        protected override void SetPermissionsCore(string path, int octalMode)
        {
            _sftp.ChangePermissions(path, (short)octalMode);
        }

        protected override void CreateSymbolicLinkCore(string target, string link)
        {
            _sftp.SymbolicLink(target, link);
        }

        protected override string ExecuteCommandCore(string command, bool throwOnError)
        {
            // Dùng một kết nối SSH riêng (mở khi cần) để chạy lệnh shell.
            if (_ssh == null || !_ssh.IsConnected)
            {
                _ssh?.Dispose();
                _ssh = new SshClient(_connectionInfo);
                _ssh.HostKeyReceived += (s, e) => e.CanTrust = true; // host key đã được xác minh ở phiên SFTP
                _ssh.Connect();
            }

            using (var cmd = _ssh.CreateCommand(command))
            {
                cmd.CommandTimeout = TimeSpan.FromMinutes(2);
                var output = cmd.Execute();
                if (throwOnError && cmd.ExitStatus != 0)
                {
                    throw new InvalidOperationException("Lệnh trên server thất bại: " +
                        (string.IsNullOrWhiteSpace(cmd.Error) ? "mã lỗi " + cmd.ExitStatus : cmd.Error.Trim()));
                }
                if (cmd.ExitStatus != 0 && !string.IsNullOrEmpty(cmd.Error))
                {
                    output += Environment.NewLine + cmd.Error;
                }
                return output;
            }
        }

        private static RemoteItem ToRemoteItem(ISftpFile file)
        {
            var mode = 0;
            if (file.OwnerCanRead) mode |= 0x100;
            if (file.OwnerCanWrite) mode |= 0x80;
            if (file.OwnerCanExecute) mode |= 0x40;
            if (file.GroupCanRead) mode |= 0x20;
            if (file.GroupCanWrite) mode |= 0x10;
            if (file.GroupCanExecute) mode |= 0x8;
            if (file.OthersCanRead) mode |= 0x4;
            if (file.OthersCanWrite) mode |= 0x2;
            if (file.OthersCanExecute) mode |= 0x1;

            return new RemoteItem
            {
                Name = file.Name,
                FullPath = file.FullName,
                IsDirectory = file.IsDirectory,
                IsSymbolicLink = file.IsSymbolicLink,
                Size = file.IsDirectory ? 0 : file.Length,
                Modified = file.LastWriteTime,
                Owner = file.UserId.ToString(),
                Group = file.GroupId.ToString(),
                Permissions = mode
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _ssh?.Dispose();
                _sftp?.Dispose();
            }
        }
    }
}
