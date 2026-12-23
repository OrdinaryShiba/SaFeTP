using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services
{
    /// <summary>
    /// Controller của một cửa sổ duyệt (Browser). Giữ phiên kết nối, thư mục hiện tại,
    /// lịch sử Back/Forward và thực hiện mọi thao tác trên server.
    /// Form chỉ lo hiển thị + hộp thoại, không gọi trực tiếp SSH.NET (tách UI khỏi nghiệp vụ).
    /// Mọi thao tác chạy nền qua Task.Run và được xếp hàng tuần tự bằng SemaphoreSlim
    /// vì một SftpClient không nên dùng song song từ nhiều luồng.
    /// </summary>
    public class BrowserController : IDisposable
    {
        private readonly AppServices _app;
        private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
        private IRemoteFileService _session;

        public BrowserController(AppServices app)
        {
            _app = app;
        }

        public event EventHandler ConnectionChanged;
        public event EventHandler DirectoryLoaded;

        public NavigationHistory Navigation { get; } = new NavigationHistory();
        public IList<RemoteItem> Items { get; private set; } = new List<RemoteItem>();

        public bool IsConnected { get { return _session != null && _session.IsConnected; } }
        public ConnectionProfile Profile { get { return _session?.Profile; } }
        public string CurrentPath { get { return Navigation.Current ?? "/"; } }

        public bool Supports(RemoteCapabilities capability)
        {
            return IsConnected && (_session.Capabilities & capability) == capability;
        }

        // ---------- Kết nối ----------
        public async Task ConnectAsync(ConnectionProfile profile)
        {
            await DisconnectAsync();
            var service = _app.Factory.Create(profile);
            try
            {
                await Task.Run(() => service.Connect());
            }
            catch
            {
                service.Dispose();
                throw;
            }

            _session = service;
            Navigation.Clear();
            _app.History.Add(profile);
            ConnectionChanged?.Invoke(this, EventArgs.Empty);

            var start = string.IsNullOrWhiteSpace(profile.RemotePath) ? service.HomeDirectory : profile.RemotePath;
            await NavigateAsync(start);
        }

        public async Task DisconnectAsync()
        {
            if (_session == null) return;
            var old = _session;
            _session = null;
            Items = new List<RemoteItem>();
            Navigation.Clear();
            await Task.Run(() => old.Dispose());
            ConnectionChanged?.Invoke(this, EventArgs.Empty);
            DirectoryLoaded?.Invoke(this, EventArgs.Empty);
        }

        // ---------- Điều hướng ----------
        public async Task NavigateAsync(string path, bool recordHistory = true)
        {
            path = RemotePath.Normalize(path);
            var items = await RunAsync(s => s.ListDirectory(path));
            Items = items.OrderByDescending(i => i.IsDirectory).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase).ToList();
            if (recordHistory) Navigation.Visit(path);
            DirectoryLoaded?.Invoke(this, EventArgs.Empty);
        }

        public Task RefreshAsync() { return NavigateAsync(CurrentPath, false); }

        /// <summary>Refresh sau khi chính cửa sổ này sửa server, rồi báo cho các cửa sổ khác.</summary>
        public async Task RefreshAfterChangeAsync(params string[] otherDirectories)
        {
            var profile = Profile;
            var dirs = new[] { CurrentPath }.Concat(otherDirectories ?? new string[0]).ToList();
            await RefreshAsync();
            _app.NotifyRemoteChanged(this, profile, dirs);
        }
        public Task GoUpAsync() { return NavigateAsync(RemotePath.GetParent(CurrentPath)); }

        public async Task GoBackAsync()
        {
            if (!Navigation.CanGoBack) return;
            var path = Navigation.Back();
            try { await NavigateAsync(path, false); }
            catch { Navigation.Forward(); throw; } // không mở được thì giữ nguyên vị trí cũ
        }

        public async Task GoForwardAsync()
        {
            if (!Navigation.CanGoForward) return;
            var path = Navigation.Forward();
            try { await NavigateAsync(path, false); }
            catch { Navigation.Back(); throw; }
        }

        // ---------- Thao tác tệp ----------
        public async Task CreateFolderAsync(string name)
        {
            ValidateName(name);
            await RunAsync(s => s.CreateDirectory(RemotePath.Combine(CurrentPath, name)));
            await RefreshAfterChangeAsync();
        }

        public async Task CreateFileAsync(string name)
        {
            ValidateName(name);
            await RunAsync(s => s.CreateFile(RemotePath.Combine(CurrentPath, name)));
            await RefreshAfterChangeAsync();
        }

        public async Task RenameAsync(RemoteItem item, string newName)
        {
            ValidateName(newName);
            var target = RemotePath.Combine(RemotePath.GetParent(item.FullPath), newName);
            await RunAsync(s => s.Rename(item.FullPath, target));
            await RefreshAfterChangeAsync();
        }

        public async Task DeleteAsync(IEnumerable<RemoteItem> items)
        {
            var list = items.ToList();
            await RunAsync(s => { foreach (var i in list) s.Delete(i); });
            await RefreshAfterChangeAsync();
        }

        public async Task CreateSymbolicLinkAsync(RemoteItem target, string linkName)
        {
            ValidateName(linkName);
            await RunAsync(s => s.CreateSymbolicLink(target.FullPath, RemotePath.Combine(CurrentPath, linkName)));
            await RefreshAfterChangeAsync();
        }

        public async Task SetPermissionsAsync(RemoteItem item, int mode)
        {
            await RunAsync(s => s.SetPermissions(item.FullPath, mode));
            await RefreshAfterChangeAsync();
        }

        /// <summary>
        /// Symlink trỏ tới thư mục (true) hay tệp (false). Liên kết hỏng (đích không tồn tại)
        /// thì ném lỗi "không tìm thấy" để UI báo cho người dùng.
        /// </summary>
        public Task<bool> IsLinkToDirectoryAsync(RemoteItem link)
        {
            return RunAsync(s =>
            {
                // SSH.NET Get() gọi realpath trước nên trả về thông tin của ĐÍCH (đi theo liên kết).
                // Nếu đích không tồn tại, realpath thất bại và Get() trả về chính symlink -> liên kết hỏng.
                // Không dùng ListDirectory để thử: với link trỏ tới tệp, server trả lỗi "No such file"
                // (ENOTDIR) giống hệt link hỏng nên không phân biệt được.
                var target = s.GetItem(link.FullPath);
                if (target == null || target.IsSymbolicLink)
                    throw new System.IO.FileNotFoundException("Liên kết hỏng: " + link.FullPath, link.FullPath);
                return target.IsDirectory;
            });
        }

        public Task<RemoteItem> GetInfoAsync(string path)
        {
            return RunAsync(s => s.GetItem(path));
        }

        public Task<string> ExecuteCommandAsync(string command, bool throwOnError = false)
        {
            var cd = "cd " + RemotePath.ShellQuote(CurrentPath) + " && ";
            return RunAsync(s => s.ExecuteCommand(cd + command, throwOnError));
        }

        /// <summary>Nhân bản tệp/thư mục ngay trên server (cp -r).</summary>
        public async Task DuplicateAsync(RemoteItem item, string newName)
        {
            ValidateName(newName);
            var target = RemotePath.Combine(RemotePath.GetParent(item.FullPath), newName);
            await RunAsync(s => s.ExecuteCommand("cp -rp " + RemotePath.ShellQuote(item.FullPath) + " " + RemotePath.ShellQuote(target), true));
            await RefreshAfterChangeAsync();
        }

        /// <summary>Dán các mục đã Cut (di chuyển) hoặc Copy (cp -r) vào thư mục hiện tại.</summary>
        public async Task PasteAsync(RemoteClipboard clipboard)
        {
            if (!clipboard.HasItems) return;
            if (!clipboard.Source.IsSameServer(Profile))
                throw new InvalidOperationException("Chỉ dán được trong cùng một server.");

            var items = clipboard.Items.ToList();
            var cut = clipboard.IsCut;
            var destination = CurrentPath;
            await RunAsync(s =>
            {
                foreach (var item in items)
                {
                    var target = RemotePath.Combine(destination, item.Name);
                    if (cut) s.Rename(item.FullPath, target);
                    else s.ExecuteCommand("cp -rp " + RemotePath.ShellQuote(item.FullPath) + " " + RemotePath.ShellQuote(target), true);
                }
            });
            if (cut) clipboard.Clear();
            // Cut = di chuyển: thư mục nguồn cũng thay đổi.
            var sources = cut ? items.Select(i => RemotePath.GetParent(i.FullPath)).ToArray() : new string[0];
            await RefreshAfterChangeAsync(sources);
        }

        public async Task CreateArchiveAsync(IList<RemoteItem> items, string archiveName)
        {
            ValidateName(archiveName);
            var names = string.Join(" ", items.Select(i => RemotePath.ShellQuote(i.Name)));
            await ExecuteCommandAsync("tar -czf " + RemotePath.ShellQuote(archiveName) + " " + names, true);
            await RefreshAfterChangeAsync();
        }

        public async Task ExpandArchiveAsync(RemoteItem archive)
        {
            var name = archive.Name.ToLowerInvariant();
            var file = RemotePath.ShellQuote(archive.Name);
            string command;
            if (name.EndsWith(".zip")) command = "unzip -o " + file;
            else if (name.EndsWith(".tar.gz") || name.EndsWith(".tgz")) command = "tar -xzf " + file;
            else if (name.EndsWith(".tar.bz2")) command = "tar -xjf " + file;
            else if (name.EndsWith(".tar")) command = "tar -xf " + file;
            else if (name.EndsWith(".gz")) command = "gunzip -k " + file;
            else throw new NotSupportedException("Không nhận dạng được định dạng nén của " + archive.Name);

            await ExecuteCommandAsync(command, true);
            await RefreshAfterChangeAsync();
        }

        /// <summary>Mở tệp bằng trình soạn thảo, tự upload khi lưu.</summary>
        public Task EditAsync(RemoteItem item, string editorPath)
        {
            return RunAsync(s => _app.Editor.Open(s, item, editorPath));
        }

        // ---------- Hỗ trợ ----------
        private static void ValidateName(string name)
        {
            if (!RemotePath.IsValidName(name))
                throw new ArgumentException("Tên không hợp lệ: \"" + name + "\"");
        }

        private Task RunAsync(Action<IRemoteFileService> action)
        {
            return RunAsync<object>(s => { action(s); return null; });
        }

        private async Task<T> RunAsync<T>(Func<IRemoteFileService, T> func)
        {
            var session = _session;
            if (session == null || !session.IsConnected)
                throw new InvalidOperationException("Chưa kết nối tới server.");

            await _gate.WaitAsync();
            try
            {
                return await Task.Run(() => func(session));
            }
            finally
            {
                _gate.Release();
            }
        }

        public void Dispose()
        {
            _session?.Dispose();
            _session = null;
        }
    }
}
