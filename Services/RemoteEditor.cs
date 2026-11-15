using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services
{
    /// <summary>
    /// Tính năng "Edit": tải tệp về thư mục tạm, mở bằng trình soạn thảo,
    /// theo dõi thay đổi và tự upload lại mỗi khi người dùng bấm Save.
    /// </summary>
    public class RemoteEditor : IDisposable
    {
        private readonly ITransferManager _transfers;
        private readonly IActivityLog _log;
        private readonly List<EditSession> _sessions = new List<EditSession>();

        public RemoteEditor(ITransferManager transfers, IActivityLog log)
        {
            _transfers = transfers;
            _log = log;
        }

        /// <summary>Tải tệp về (đồng bộ, gọi trong Task.Run) rồi mở bằng editorPath.</summary>
        public void Open(IRemoteFileService service, RemoteItem item, string editorPath)
        {
            var folder = Path.Combine(Path.GetTempPath(), "SaFeTP", Guid.NewGuid().ToString("N").Substring(0, 8));
            Directory.CreateDirectory(folder);
            var localPath = Path.Combine(folder, item.Name);
            service.DownloadFile(item.FullPath, localPath, null, default(System.Threading.CancellationToken));

            var session = new EditSession(service.Profile, item.FullPath, localPath, OnFileSaved);
            lock (_sessions) _sessions.Add(session);

            var start = string.IsNullOrWhiteSpace(editorPath)
                ? new ProcessStartInfo(localPath) { UseShellExecute = true }
                : new ProcessStartInfo(editorPath, "\"" + localPath + "\"") { UseShellExecute = true };
            Process.Start(start);
            _log?.Write(LogLevel.Info, "Đang sửa " + item.FullPath + " (bản tạm: " + localPath + ")");
        }

        private void OnFileSaved(EditSession session)
        {
            _log?.Write(LogLevel.Info, "Phát hiện thay đổi, upload lại " + session.RemotePath);
            _transfers.EnqueueUpload(session.Profile, session.LocalPath, RemotePath.GetParent(session.RemotePath));
        }

        public void Dispose()
        {
            lock (_sessions)
            {
                foreach (var s in _sessions) s.Dispose();
                _sessions.Clear();
            }
        }

        /// <summary>Một tệp đang được sửa, có FileSystemWatcher riêng.</summary>
        private sealed class EditSession : IDisposable
        {
            private readonly FileSystemWatcher _watcher;
            private readonly System.Threading.Timer _debounce;

            public EditSession(ConnectionProfile profile, string remotePath, string localPath, Action<EditSession> onSaved)
            {
                Profile = profile.Clone(false);
                RemotePath = remotePath;
                LocalPath = localPath;

                // Nhiều editor ghi file nhiều lần liên tiếp: chờ 1 giây yên lặng rồi mới upload.
                _debounce = new System.Threading.Timer(_ => onSaved(this));
                _watcher = new FileSystemWatcher(Path.GetDirectoryName(localPath), Path.GetFileName(localPath))
                {
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size,
                    EnableRaisingEvents = true
                };
                _watcher.Changed += (s, e) => _debounce.Change(1000, System.Threading.Timeout.Infinite);
            }

            public ConnectionProfile Profile { get; }
            public string RemotePath { get; }
            public string LocalPath { get; }

            public void Dispose()
            {
                _watcher.Dispose();
                _debounce.Dispose();
            }
        }
    }
}
