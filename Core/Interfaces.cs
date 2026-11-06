using System;
using System.Collections.Generic;
using SaFeTP.Models;

namespace SaFeTP.Core
{
    /// <summary>Factory tạo đúng service theo giao thức của profile (Factory Method).</summary>
    public interface IRemoteFileServiceFactory
    {
        IRemoteFileService Create(ConnectionProfile profile);
    }

    /// <summary>Kho lưu danh sách kết nối (Bookmark hoặc History) - Repository pattern.</summary>
    public interface IProfileRepository
    {
        event EventHandler Changed;
        IReadOnlyList<ConnectionProfile> GetAll();
        ConnectionProfile Find(Guid id);
        void Add(ConnectionProfile profile);
        void Update(ConnectionProfile profile);
        void Remove(Guid id);
        void Save();
    }

    /// <summary>Lưu/đọc tuỳ chọn người dùng.</summary>
    public interface ISettingsStore
    {
        AppSettings Settings { get; }
        void Save();
    }

    public enum LogLevel
    {
        Info,
        Command,
        Response,
        Error
    }

    public class LogEntry
    {
        public DateTime Time { get; set; }
        public LogLevel Level { get; set; }
        public string Message { get; set; }

        public override string ToString()
        {
            return string.Format("[{0:HH:mm:ss}] {1,-8} {2}", Time, Level, Message);
        }
    }

    /// <summary>Nhật ký hoạt động (Window > Activity / Log Drawer).</summary>
    public interface IActivityLog
    {
        event EventHandler<LogEntry> EntryAdded;
        IReadOnlyList<LogEntry> Entries { get; }
        void Write(LogLevel level, string message);
        void Clear();
    }

    /// <summary>Hỏi người dùng có tin host key của server SSH lạ hay không.</summary>
    public interface IHostKeyVerifier
    {
        bool Verify(string host, int port, string keyType, string fingerprint);
    }

    /// <summary>Hàng đợi truyền tệp chạy nền.</summary>
    public interface ITransferManager
    {
        event EventHandler<TransferItem> TransferFinished;
        IReadOnlyList<TransferItem> Items { get; }
        TransferItem EnqueueUpload(ConnectionProfile profile, string localPath, string remoteDirectory);
        TransferItem EnqueueDownload(ConnectionProfile profile, RemoteItem item, string localPath);
        void Cancel(TransferItem item);
        void CancelAll();
        void ClearFinished();
        bool HasActiveTransfers { get; }
    }
}
