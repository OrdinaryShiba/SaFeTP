using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services
{
    /// <summary>
    /// Hàng đợi truyền tệp. Mỗi tác vụ mở một kết nối riêng (giống CyberDuck) để không chặn
    /// cửa sổ duyệt tệp, số tác vụ chạy đồng thời giới hạn bằng SemaphoreSlim.
    /// </summary>
    public class TransferManager : ITransferManager
    {
        private readonly IRemoteFileServiceFactory _factory;
        private readonly IActivityLog _log;
        private readonly SemaphoreSlim _slots;
        private readonly object _sync = new object();
        private readonly List<TransferItem> _items = new List<TransferItem>();

        public TransferManager(IRemoteFileServiceFactory factory, IActivityLog log, int maxConcurrent)
        {
            _factory = factory;
            _log = log;
            _slots = new SemaphoreSlim(Math.Max(1, maxConcurrent));
        }

        /// <summary>Được gọi từ luồng nền khi một tác vụ kết thúc (thành công, lỗi hoặc huỷ).</summary>
        public event EventHandler<TransferItem> TransferFinished;

        public IReadOnlyList<TransferItem> Items
        {
            get { lock (_sync) return _items.ToList(); }
        }

        public bool HasActiveTransfers
        {
            get { lock (_sync) return _items.Any(i => !i.IsFinished); }
        }

        public TransferItem EnqueueUpload(ConnectionProfile profile, string localPath, string remoteDirectory)
        {
            var remotePath = RemotePath.Combine(remoteDirectory, Path.GetFileName(localPath.TrimEnd('\\', '/')));
            var item = new TransferItem(profile.Clone(false), TransferDirection.Upload, localPath, remotePath);
            Start(item, svc => RunUpload(svc, item));
            return item;
        }

        public TransferItem EnqueueDownload(ConnectionProfile profile, RemoteItem remote, string localPath)
        {
            var item = new TransferItem(profile.Clone(false), TransferDirection.Download, localPath, remote.FullPath)
            {
                Source = remote
            };
            Start(item, svc => RunDownload(svc, item, remote));
            return item;
        }

        public void Cancel(TransferItem item)
        {
            item.Cancel();
        }

        public void CancelAll()
        {
            foreach (var item in Items) item.Cancel();
        }

        public void ClearFinished()
        {
            lock (_sync) _items.RemoveAll(i => i.IsFinished);
        }

        private void Start(TransferItem item, Action<IRemoteFileService> work)
        {
            lock (_sync) _items.Add(item);
            Task.Run(async () =>
            {
                try
                {
                    await _slots.WaitAsync(item.CancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    Finish(item, TransferStatus.Canceled, null);
                    return;
                }

                try
                {
                    item.Status = TransferStatus.Running;
                    item.StartedAt = DateTime.Now;
                    using (var service = _factory.Create(item.Profile))
                    {
                        service.Connect();
                        work(service);
                    }
                    Finish(item, TransferStatus.Completed, null);
                }
                catch (OperationCanceledException)
                {
                    Finish(item, TransferStatus.Canceled, null);
                }
                catch (Exception ex)
                {
                    Finish(item, TransferStatus.Failed, ErrorMessages.Describe(ex));
                }
                finally
                {
                    _slots.Release();
                }
            });
        }

        private void Finish(TransferItem item, TransferStatus status, string error)
        {
            item.Status = status;
            item.Error = error;
            item.FinishedAt = DateTime.Now;
            var level = status == TransferStatus.Failed ? LogLevel.Error : LogLevel.Info;
            _log?.Write(level, string.Format("{0} {1}: {2}{3}", item.Direction, item.Name, status,
                error == null ? "" : " - " + error));
            TransferFinished?.Invoke(this, item);
        }

        // ---------- Upload ----------
        private static void RunUpload(IRemoteFileService service, TransferItem item)
        {
            if (Directory.Exists(item.LocalPath))
            {
                item.TotalBytes = new DirectoryInfo(item.LocalPath)
                    .EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
                UploadDirectory(service, item, item.LocalPath, item.RemotePath);
            }
            else
            {
                item.TotalBytes = new FileInfo(item.LocalPath).Length;
                service.UploadFile(item.LocalPath, item.RemotePath, item.AddProgress, item.CancellationToken);
            }
        }

        private static void UploadDirectory(IRemoteFileService service, TransferItem item, string localDir, string remoteDir)
        {
            item.CancellationToken.ThrowIfCancellationRequested();
            if (!service.Exists(remoteDir)) service.CreateDirectory(remoteDir);

            foreach (var file in Directory.GetFiles(localDir))
            {
                service.UploadFile(file, RemotePath.Combine(remoteDir, Path.GetFileName(file)),
                    item.AddProgress, item.CancellationToken);
            }
            foreach (var dir in Directory.GetDirectories(localDir))
            {
                UploadDirectory(service, item, dir, RemotePath.Combine(remoteDir, Path.GetFileName(dir)));
            }
        }

        // ---------- Download ----------
        private static void RunDownload(IRemoteFileService service, TransferItem item, RemoteItem remote)
        {
            if (remote.IsDirectory)
            {
                item.TotalBytes = MeasureRemote(service, remote.FullPath, item.CancellationToken);
                DownloadDirectory(service, item, remote.FullPath, item.LocalPath);
            }
            else
            {
                item.TotalBytes = remote.Size;
                service.DownloadFile(remote.FullPath, item.LocalPath, item.AddProgress, item.CancellationToken);
            }
        }

        private static long MeasureRemote(IRemoteFileService service, string path, CancellationToken token)
        {
            long total = 0;
            foreach (var child in service.ListDirectory(path))
            {
                token.ThrowIfCancellationRequested();
                total += child.IsDirectory ? MeasureRemote(service, child.FullPath, token) : child.Size;
            }
            return total;
        }

        private static void DownloadDirectory(IRemoteFileService service, TransferItem item, string remoteDir, string localDir)
        {
            item.CancellationToken.ThrowIfCancellationRequested();
            Directory.CreateDirectory(localDir);
            foreach (var child in service.ListDirectory(remoteDir))
            {
                var target = Path.Combine(localDir, child.Name);
                if (child.IsDirectory) DownloadDirectory(service, item, child.FullPath, target);
                else service.DownloadFile(child.FullPath, target, item.AddProgress, item.CancellationToken);
            }
        }
    }
}
