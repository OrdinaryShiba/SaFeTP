using System;
using System.Collections.Generic;
using System.Linq;
using SaFeTP.Core;
using SaFeTP.Models;
using SaFeTP.Services.Storage;

namespace SaFeTP.Services
{
    /// <summary>
    /// Composition Root: nơi duy nhất tạo và nối các service với nhau.
    /// Mọi cửa sổ (kể cả "New Browser") dùng chung một AppServices nên chung Bookmark,
    /// hàng đợi Transfers và Log - giống CyberDuck.
    /// </summary>
    public sealed class AppServices : IDisposable
    {
        private static readonly Lazy<AppServices> _current = new Lazy<AppServices>(() => new AppServices());

        public static AppServices Current
        {
            get { return _current.Value; }
        }

        private AppServices()
        {
            Settings = new SettingsStore();
            Log = new ActivityLog();
            KnownHosts = new KnownHostsStore();
            Bookmarks = new ProfileRepository("bookmarks.xml");
            History = new HistoryRepository("history.xml", () => Settings.Settings.MaxHistoryItems);
            Clipboard = new RemoteClipboard();

            IHostKeyVerifier verifier = new Forms.HostKeyPrompt(KnownHosts);
            Factory = new RemoteFileServiceFactory(Log, verifier);
            Transfers = new TransferManager(Factory, Log, Settings.Settings.MaxConcurrentTransfers);
            Editor = new RemoteEditor(Transfers, Log);
        }

        public ISettingsStore Settings { get; }
        public IActivityLog Log { get; }
        public KnownHostsStore KnownHosts { get; }
        public IProfileRepository Bookmarks { get; }
        public IProfileRepository History { get; }
        public RemoteClipboard Clipboard { get; }
        public IRemoteFileServiceFactory Factory { get; }
        public ITransferManager Transfers { get; }
        public RemoteEditor Editor { get; }

        /// <summary>
        /// Observer: một cửa sổ vừa làm thay đổi thư mục trên server (tạo, xoá, đổi tên...).
        /// Các cửa sổ khác đang mở cùng thư mục trên cùng server nghe sự kiện này để tự Refresh.
        /// </summary>
        public event EventHandler<RemoteChangedEventArgs> RemoteChanged;

        public void NotifyRemoteChanged(object source, ConnectionProfile profile, IEnumerable<string> directories)
        {
            if (profile == null) return;
            var dirs = directories.Where(d => !string.IsNullOrEmpty(d)).Select(RemotePath.Normalize).Distinct().ToList();
            RemoteChanged?.Invoke(source, new RemoteChangedEventArgs(profile, dirs));
        }

        public void Dispose()
        {
            Editor?.Dispose();
        }
    }

    public class RemoteChangedEventArgs : EventArgs
    {
        public RemoteChangedEventArgs(ConnectionProfile profile, IReadOnlyList<string> directories)
        {
            Profile = profile;
            Directories = directories;
        }

        public ConnectionProfile Profile { get; }

        /// <summary>Các thư mục (đường dẫn đã chuẩn hoá) có nội dung vừa thay đổi.</summary>
        public IReadOnlyList<string> Directories { get; }
    }
}
