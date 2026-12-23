using System;
using System.Threading;

namespace SaFeTP.Models
{
    public enum TransferDirection
    {
        Upload,
        Download
    }

    public enum TransferStatus
    {
        Queued,
        Running,
        Completed,
        Failed,
        Canceled
    }

    /// <summary>
    /// Một tác vụ trong hàng đợi truyền tệp. Luồng nền chỉ ghi các số liệu tiến độ,
    /// còn form Transfers đọc lại định kỳ bằng Timer nên không cần Invoke.
    /// </summary>
    public class TransferItem
    {
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private long _transferred;

        public TransferItem(ConnectionProfile profile, TransferDirection direction, string localPath, string remotePath)
        {
            Profile = profile;
            Direction = direction;
            LocalPath = localPath;
            RemotePath = remotePath;
            Status = TransferStatus.Queued;
            CreatedAt = DateTime.Now;
        }

        public Guid Id { get; } = Guid.NewGuid();
        public ConnectionProfile Profile { get; }
        public TransferDirection Direction { get; }
        public string LocalPath { get; }
        public string RemotePath { get; }
        public DateTime CreatedAt { get; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public TransferStatus Status { get; set; }
        public long TotalBytes { get; set; }
        public string Error { get; set; }

        /// <summary>Mục gốc trên server (chỉ có khi tải về), để "Thử lại" biết đúng là tệp hay thư mục.</summary>
        public RemoteItem Source { get; set; }

        public long TransferredBytes
        {
            get { return Interlocked.Read(ref _transferred); }
        }

        public CancellationToken CancellationToken
        {
            get { return _cts.Token; }
        }

        public bool IsFinished
        {
            get { return Status == TransferStatus.Completed || Status == TransferStatus.Failed || Status == TransferStatus.Canceled; }
        }

        public string Name
        {
            get
            {
                var p = Direction == TransferDirection.Upload ? LocalPath : RemotePath;
                var trimmed = p.TrimEnd('/', '\\');
                var idx = Math.Max(trimmed.LastIndexOf('/'), trimmed.LastIndexOf('\\'));
                return idx >= 0 ? trimmed.Substring(idx + 1) : trimmed;
            }
        }

        public int Percent
        {
            get
            {
                if (TotalBytes <= 0) return Status == TransferStatus.Completed ? 100 : 0;
                return (int)Math.Min(100, TransferredBytes * 100 / TotalBytes);
            }
        }

        /// <summary>Tốc độ trung bình (byte/giây).</summary>
        public double BytesPerSecond
        {
            get
            {
                if (StartedAt == null) return 0;
                var end = FinishedAt ?? DateTime.Now;
                var seconds = (end - StartedAt.Value).TotalSeconds;
                return seconds <= 0 ? 0 : TransferredBytes / seconds;
            }
        }

        public void AddProgress(long bytes)
        {
            Interlocked.Add(ref _transferred, bytes);
        }

        public void ResetProgress()
        {
            Interlocked.Exchange(ref _transferred, 0);
        }

        public void Cancel()
        {
            if (!IsFinished) _cts.Cancel();
        }
    }
}
