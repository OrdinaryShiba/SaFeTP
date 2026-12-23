using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SaFeTP.Models;

namespace SaFeTP.Core
{
    /// <summary>Những tính năng mà mỗi giao thức có hoặc không có. UI dựa vào đây để bật/tắt nút.</summary>
    [Flags]
    public enum RemoteCapabilities
    {
        None = 0,
        Permissions = 1,      // chmod
        SymbolicLinks = 2,    // tạo symlink
        ShellCommands = 4,    // Send Command, Duplicate, Archive...
        ServerSideCopy = 8    // copy trên server không cần tải về
    }

    /// <summary>
    /// Trừu tượng hoá một phiên làm việc với server tệp (SFTP, FTP...).
    /// Form chỉ làm việc qua interface này nên không phụ thuộc SSH.NET hay FtpWebRequest.
    /// Mọi phương thức đều đồng bộ (blocking); phía UI gọi qua Task.Run.
    /// </summary>
    public interface IRemoteFileService : IDisposable
    {
        ConnectionProfile Profile { get; }
        bool IsConnected { get; }
        RemoteCapabilities Capabilities { get; }

        /// <summary>Thư mục "home" sau khi đăng nhập.</summary>
        string HomeDirectory { get; }

        void Connect();
        void Disconnect();

        IList<RemoteItem> ListDirectory(string path);
        RemoteItem GetItem(string path);
        bool Exists(string path);

        void CreateDirectory(string path);
        void CreateFile(string path);
        void Rename(string oldPath, string newPath);

        /// <summary>Xoá tệp, hoặc xoá đệ quy nếu là thư mục.</summary>
        void Delete(RemoteItem item);

        void SetPermissions(string path, int octalMode);
        void CreateSymbolicLink(string targetPath, string linkPath);

        /// <summary>Chạy lệnh shell trên server (chỉ SFTP/SSH). Trả về stdout + stderr.</summary>
        string ExecuteCommand(string command, bool throwOnError = false);

        Stream OpenRead(string path);
        Stream OpenWrite(string path);

        /// <summary>Tải một tệp lên, báo tiến độ theo số byte vừa gửi.</summary>
        void UploadFile(string localPath, string remotePath, Action<long> progress, CancellationToken token);

        /// <summary>Tải một tệp về, báo tiến độ theo số byte vừa nhận.</summary>
        void DownloadFile(string remotePath, string localPath, Action<long> progress, CancellationToken token);
    }
}
