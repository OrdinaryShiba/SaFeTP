using SaFeTP.Core;
using SaFeTP.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace SaFeTP.Services
{
    /// <summary>
    /// Lớp cơ sở trừu tượng cho mọi giao thức (Template Method).
    /// Phần chung (ghi log, kiểm tra kết nối, xoá đệ quy, copy stream có tiến độ và huỷ)
    /// viết một lần ở đây; lớp con chỉ cài đặt các thao tác "Core" riêng của giao thức.
    /// </summary>
    public abstract class RemoteFileServiceBase : IRemoteFileService
    {
        private const int BufferSize = 64 * 1024;
        protected readonly IActivityLog Log;
        private bool _disposed;

        protected RemoteFileServiceBase(ConnectionProfile profile, IActivityLog log)
        {
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            Log = log;
        }

        public ConnectionProfile Profile { get; }
        public abstract bool IsConnected { get; }
        public abstract RemoteCapabilities Capabilities { get; }
        public string HomeDirectory { get; protected set; } = "/";

        // ---------- Các bước lớp con bắt buộc cài đặt ----------
        protected abstract void ConnectCore();
        protected abstract void DisconnectCore();
        protected abstract IList<RemoteItem> ListDirectoryCore(string path);
        protected abstract RemoteItem GetItemCore(string path);
        protected abstract void CreateDirectoryCore(string path);
        protected abstract void DeleteFileCore(string path);
        protected abstract void DeleteDirectoryCore(string path);
        protected abstract void RenameCore(string oldPath, string newPath);
        protected abstract Stream OpenReadCore(string path);
        protected abstract Stream OpenWriteCore(string path);

        // ---------- Các bước tuỳ chọn: mặc định là "không hỗ trợ" ----------
        protected virtual void SetPermissionsCore(string path, int octalMode)
        {
            throw new NotSupportedException(Profile.Protocol + " không hỗ trợ đổi quyền.");
        }

        protected virtual void CreateSymbolicLinkCore(string target, string link)
        {
            throw new NotSupportedException(Profile.Protocol + " không hỗ trợ symbolic link.");
        }

        protected virtual string ExecuteCommandCore(string command, bool throwOnError)
        {
            throw new NotSupportedException(Profile.Protocol + " không hỗ trợ chạy lệnh trên server.");
        }

        // ---------- Phần công khai (dùng chung) ----------
        public void Connect()
        {
            try
            {
                ThrowIfDisposed();
                Log?.Write(LogLevel.Info, "Đang kết nối " + Profile.ToUrl("/") + " ...");
                ConnectCore();
                Log?.Write(LogLevel.Info, "Đã kết nối. Thư mục home: " + HomeDirectory);
            }
            catch(Exception ex)
            {
                Log?.Write(LogLevel.Error, "Kết nối thất bại: " + ErrorMessages.Describe(ex));
                throw; // để UI báo đúng lý do và không lưu kết nối hỏng vào History
            }
        }

        public void Disconnect()
        {
            if (!IsConnected) return;
            DisconnectCore();
            Log?.Write(LogLevel.Info, "Đã ngắt kết nối " + Profile.Host);
        }

        public IList<RemoteItem> ListDirectory(string path)
        {
            EnsureConnected();
            path = RemotePath.Normalize(path);
            Log?.Write(LogLevel.Command, "LIST " + path);
            var items = ListDirectoryCore(path)
                .Where(i => i.Name != "." && i.Name != "..")
                .ToList();
            Log?.Write(LogLevel.Response, items.Count + " mục");
            return items;
        }

        public RemoteItem GetItem(string path)
        {
            EnsureConnected();
            return GetItemCore(RemotePath.Normalize(path));
        }

        public virtual bool Exists(string path)
        {
            try { return GetItem(path) != null; }
            catch { return false; }
        }

        public void CreateDirectory(string path)
        {
            EnsureConnected();
            Log?.Write(LogLevel.Command, "MKDIR " + path);
            CreateDirectoryCore(path);
        }

        public void CreateFile(string path)
        {
            EnsureConnected();
            Log?.Write(LogLevel.Command, "CREATE " + path);
            using (OpenWriteCore(path)) { }
        }

        public void Rename(string oldPath, string newPath)
        {
            EnsureConnected();
            Log?.Write(LogLevel.Command, "RENAME " + oldPath + " -> " + newPath);
            RenameCore(oldPath, newPath);
        }

        public void Delete(RemoteItem item)
        {
            EnsureConnected();
            if (item.IsDirectory && !item.IsSymbolicLink)
            {
                foreach (var child in ListDirectory(item.FullPath))
                {
                    Delete(child);
                }
                Log?.Write(LogLevel.Command, "RMDIR " + item.FullPath);
                DeleteDirectoryCore(item.FullPath);
            }
            else
            {
                Log?.Write(LogLevel.Command, "DELETE " + item.FullPath);
                DeleteFileCore(item.FullPath);
            }
        }

        public void SetPermissions(string path, int octalMode)
        {
            EnsureConnected();
            Log?.Write(LogLevel.Command, "CHMOD " + Convert.ToString(octalMode, 8) + " " + path);
            SetPermissionsCore(path, octalMode);
        }

        public void CreateSymbolicLink(string targetPath, string linkPath)
        {
            EnsureConnected();
            Log?.Write(LogLevel.Command, "SYMLINK " + linkPath + " -> " + targetPath);
            CreateSymbolicLinkCore(targetPath, linkPath);
        }

        public string ExecuteCommand(string command, bool throwOnError = false)
        {
            EnsureConnected();
            Log?.Write(LogLevel.Command, command);
            var result = ExecuteCommandCore(command, throwOnError);
            Log?.Write(LogLevel.Response, result);
            return result;
        }

        public Stream OpenRead(string path)
        {
            EnsureConnected();
            return OpenReadCore(path);
        }

        public Stream OpenWrite(string path)
        {
            EnsureConnected();
            return OpenWriteCore(path);
        }

        public void UploadFile(string localPath, string remotePath, Action<long> progress, CancellationToken token)
        {
            Log?.Write(LogLevel.Command, "UPLOAD " + localPath + " -> " + remotePath);
            using (var source = File.OpenRead(localPath))
            using (var target = OpenWrite(remotePath))
            {
                CopyStream(source, target, progress, token);
            }
        }

        public void DownloadFile(string remotePath, string localPath, Action<long> progress, CancellationToken token)
        {
            Log?.Write(LogLevel.Command, "DOWNLOAD " + remotePath + " -> " + localPath);
            var directory = Path.GetDirectoryName(localPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            var completed = false;
            try
            {
                using (var source = OpenRead(remotePath))
                using (var target = File.Create(localPath))
                {
                    CopyStream(source, target, progress, token);
                }
                completed = true;
            }
            finally
            {
                // Không để lại tệp dở dang khi bị huỷ hoặc lỗi.
                if (!completed && File.Exists(localPath)) File.Delete(localPath);
            }
        }

        protected static void CopyStream(Stream source, Stream target, Action<long> progress, CancellationToken token)
        {
            var buffer = new byte[BufferSize];
            int read;
            while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                token.ThrowIfCancellationRequested();
                target.Write(buffer, 0, read);
                progress?.Invoke(read);
            }
            target.Flush();
        }

        protected void EnsureConnected()
        {
            ThrowIfDisposed();
            if (!IsConnected) throw new InvalidOperationException("Chưa kết nối tới server.");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(GetType().Name);
        }

        public void Dispose()
        {
            if (_disposed) return;
            try { Disconnect(); } catch { /* bỏ qua lỗi khi đóng */ }
            Dispose(true);
            _disposed = true;
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
        }
    }
}
