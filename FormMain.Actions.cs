using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using SaFeTP.Core;
using SaFeTP.Forms;
using SaFeTP.Models;

namespace SaFeTP
{
    /// <summary>Thân của các command: hỏi người dùng (hộp thoại) rồi giao việc cho controller/service.</summary>
    public partial class FormMain
    {
        // ===================== Kết nối =====================
        private void NewBrowser()
        {
            var window = new FormMain(_app);
            Program.Windows.Register(window);
            window.Show();
            window.Location = new System.Drawing.Point(Location.X + 30, Location.Y + 30);
        }

        /// <summary>Open Connection: hiện FormConnection, có thể kèm thông tin điền sẵn.</summary>
        private async Task OpenConnectionAsync(ConnectionProfile preset)
        {
            using (var dialog = new FormConnection(preset ?? new ConnectionProfile(), ConnectionDialogMode.Connect))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (dialog.AddToBookmarks) _app.Bookmarks.Add(dialog.Profile.Clone());
                await ConnectAsync(dialog.Profile);
            }
        }

        /// <summary>Kết nối từ Bookmark/History. Nếu chưa lưu mật khẩu thì mở hộp thoại để nhập.</summary>
        private Task ConnectToProfileAsync(ConnectionProfile profile)
        {
            var needsPassword = profile.AuthMethod == AuthMethod.Password && string.IsNullOrEmpty(profile.Password);
            return needsPassword ? OpenConnectionAsync(profile.Clone(false)) : ConnectAsync(profile.Clone(false));
        }

        private async Task ConnectAsync(ConnectionProfile profile)
        {
            UseWaitCursor = true;
            SetStatus("Đang kết nối " + profile.Host + " ...");
            try
            {
                await _browser.ConnectAsync(profile);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async Task ChangeEncodingAsync(string encodingName)
        {
            var profile = _browser.Profile.Clone(false);
            var path = _browser.CurrentPath;
            profile.EncodingName = encodingName;
            profile.RemotePath = path;
            await ConnectAsync(profile);
        }

        private void QuickConnect_SelectedIndexChanged(object sender, EventArgs e)
        {
            var profile = toolStripComboBox1.SelectedItem as ConnectionProfile;
            if (profile == null) return;
            BeginInvoke(new Action(async () =>
                await _commands.RunAsync(new Commands.UiCommand("Quick Connect", () => ConnectToProfileAsync(profile)))));
        }

        /// <summary>Gõ "user@host:port" vào ô Quick Connect rồi Enter.</summary>
        private async void QuickConnect_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            var text = toolStripComboBox1.Text.Trim();
            if (text.Length == 0) return;

            var preset = new ConnectionProfile();
            var at = text.IndexOf('@');
            if (at > 0) { preset.Username = text.Substring(0, at); text = text.Substring(at + 1); }
            var colon = text.LastIndexOf(':');
            if (colon > 0 && int.TryParse(text.Substring(colon + 1), out var port)) { preset.Port = port; text = text.Substring(0, colon); }
            preset.Host = text;
            await _commands.RunAsync(new Commands.UiCommand("Quick Connect", () => OpenConnectionAsync(preset)));
        }

        private async void PathBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || !_browser.IsConnected) return;
            e.SuppressKeyPress = true;
            var path = toolStripTextBox1.Text.Trim();
            await _commands.RunAsync(new Commands.UiCommand("Go to Folder", () => _browser.NavigateAsync(path)));
        }

        // ===================== Thao tác tệp =====================
        private async Task OpenSelectedAsync()
        {
            var item = SelectedItem;
            if (item == null) return;
            if (item.IsDirectory)
            {
                await _browser.NavigateAsync(item.FullPath);
                return;
            }
            if (item.IsSymbolicLink)
            {
                // Hỏi server xem symlink trỏ tới thư mục hay tệp. Đích không còn tồn tại
                // thì báo "liên kết hỏng" thay vì để lỗi kỹ thuật bật ra.
                bool isDirectory;
                try
                {
                    isDirectory = await _browser.IsLinkToDirectoryAsync(item);
                }
                catch (Exception ex) when (ErrorMessages.IsNotFound(ex))
                {
                    ShowBrokenLink(item);
                    return;
                }
                if (isDirectory)
                {
                    await _browser.NavigateAsync(item.FullPath);
                    return;
                }
            }
            DownloadItems(new[] { item }, Settings.DownloadFolder);
        }

        private void ShowBrokenLink(RemoteItem link)
        {
            var message = "Liên kết \"" + link.Name + "\" bị hỏng: tệp hoặc thư mục mà nó trỏ tới không còn tồn tại trên server.\n\n"
                + "Bạn có thể xoá liên kết này, hoặc tạo lại tệp đích.";
            _app.Log.Write(LogLevel.Error, "Liên kết hỏng: " + link.FullPath);
            SetStatus("Liên kết hỏng: " + link.Name);
            MessageBox.Show(this, message, "Liên kết bị hỏng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private Task GoToFolderAsync()
        {
            var path = FormInputText.Ask(this, "Go to Folder", "Đường dẫn trên server:", _browser.CurrentPath);
            return path == null ? Task.CompletedTask : _browser.NavigateAsync(path);
        }

        private Task NewFolderAsync()
        {
            var name = FormInputText.Ask(this, "New Folder", "Tên thư mục mới:", "untitled folder");
            return name == null ? Task.CompletedTask : _browser.CreateFolderAsync(name);
        }

        private Task NewFileAsync()
        {
            var name = FormInputText.Ask(this, "New File", "Tên tệp mới:", "untitled.txt");
            return name == null ? Task.CompletedTask : _browser.CreateFileAsync(name);
        }

        private Task NewSymbolicLinkAsync()
        {
            var target = SelectedItem;
            var name = FormInputText.Ask(this, "New Symbolic Link", "Tên liên kết trỏ tới " + target.Name + ":", target.Name + " link");
            return name == null ? Task.CompletedTask : _browser.CreateSymbolicLinkAsync(target, name);
        }

        private Task RenameAsync()
        {
            var item = SelectedItem;
            var name = FormInputText.Ask(this, "Rename", "Tên mới:", item.Name);
            return name == null || name == item.Name ? Task.CompletedTask : _browser.RenameAsync(item, name);
        }

        private Task DuplicateAsync()
        {
            var item = SelectedItem;
            var ext = item.IsDirectory ? "" : Path.GetExtension(item.Name);
            var suggestion = Path.GetFileNameWithoutExtension(item.Name) + " copy" + ext;
            var name = FormInputText.Ask(this, "Duplicate", "Tên bản sao:", suggestion);
            return name == null ? Task.CompletedTask : _browser.DuplicateAsync(item, name);
        }

        private Task DeleteAsync()
        {
            var items = SelectedItems;
            if (Settings.ConfirmDelete)
            {
                var names = string.Join("\n", items.Take(10).Select(i => "  • " + i.Name));
                if (items.Count > 10) names += "\n  ... và " + (items.Count - 10) + " mục khác";
                var answer = MessageBox.Show(this, "Xoá vĩnh viễn trên server?\n\n" + names, "Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return Task.CompletedTask;
            }
            return _browser.DeleteAsync(items);
        }

        private async Task InfoAsync()
        {
            RemoteItem item;
            try
            {
                item = await _browser.GetInfoAsync(SelectedItem.FullPath);
            }
            catch (Exception ex) when (SelectedItem.IsSymbolicLink && ErrorMessages.IsNotFound(ex))
            {
                // Liên kết hỏng: hiện thông tin của chính liên kết (lấy từ danh sách thư mục).
                item = SelectedItem;
                SetStatus("Liên kết hỏng: " + item.Name + " (đích không tồn tại)");
            }
            using (var dialog = new FormFileInfo(item, _browser.Supports(RemoteCapabilities.Permissions)))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.NewMode.HasValue)
                {
                    await _browser.SetPermissionsAsync(item, dialog.NewMode.Value);
                }
            }
        }

        private async Task CreateArchiveAsync()
        {
            var items = SelectedItems;
            var suggestion = (items.Count == 1 ? items[0].Name : "Archive") + ".tar.gz";
            var name = FormInputText.Ask(this, "Create Archive", "Tên tệp nén (.tar.gz):", suggestion);
            if (name != null) await _browser.CreateArchiveAsync(items, name);
        }

        private Task ExpandArchiveAsync()
        {
            return _browser.ExpandArchiveAsync(SelectedItem);
        }

        private async Task SendCommandAsync()
        {
            var command = FormInputText.Ask(this, "Send Command", "Lệnh chạy trong " + _browser.CurrentPath + ":", "ls -la");
            if (command == null) return;
            var output = await _browser.ExecuteCommandAsync(command);
            FormTextViewer.ShowText(this, "$ " + command, output);
            await _browser.RefreshAfterChangeAsync();
        }

        private Task EditAsync(string editorPath)
        {
            SetStatus("Đang mở " + SelectedItem.Name + " để sửa...");
            return _browser.EditAsync(SelectedItem, editorPath);
        }

        private Task EditWithAsync()
        {
            using (var dialog = new OpenFileDialog { Title = "Chọn chương trình để sửa tệp", Filter = "Chương trình (*.exe)|*.exe" })
            {
                return dialog.ShowDialog(this) == DialogResult.OK ? EditAsync(dialog.FileName) : Task.CompletedTask;
            }
        }

        // ===================== Clipboard / URL =====================
        private void CopyToClipboard(bool cut)
        {
            _app.Clipboard.Set(_browser.Profile, SelectedItems, cut);
            SetStatus((cut ? "Đã cắt " : "Đã sao chép ") + _app.Clipboard.Items.Count + " mục. Mở thư mục đích rồi chọn Edit > Paste.");
        }

        private string CurrentUrl()
        {
            var item = SelectedItem;
            return _browser.Profile.ToUrl(item != null ? item.FullPath : _browser.CurrentPath);
        }

        private void CopyUrl()
        {
            var urls = SelectedItems.Count > 0
                ? string.Join(Environment.NewLine, SelectedItems.Select(i => _browser.Profile.ToUrl(i.FullPath)))
                : CurrentUrl();
            Clipboard.SetText(urls);
            SetStatus("Đã copy URL vào clipboard");
        }

        /// <summary>Open URL / Open in Web Browser: mở http://host/đường-dẫn trong trình duyệt.</summary>
        private void OpenUrl()
        {
            var item = SelectedItem;
            var path = item != null ? item.FullPath : _browser.CurrentPath;
            var url = "http://" + _browser.Profile.Host + path;
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void OpenInPutty()
        {
            var p = _browser.Profile;
            var args = string.Format("-ssh {0}@{1} -P {2}", p.Username, p.Host, p.Port);
            try
            {
                Process.Start(new ProcessStartInfo(Settings.PuttyPath, args) { UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                throw new InvalidOperationException("Không tìm thấy PuTTY. Hãy cài PuTTY hoặc khai báo đường dẫn trong Edit > Preferences.");
            }
        }

        // ===================== Truyền tệp =====================
        private void DownloadSelected()
        {
            DownloadItems(SelectedItems, Settings.DownloadFolder);
        }

        private void DownloadTo()
        {
            using (var dialog = new FolderBrowserDialog { Description = "Tải về thư mục", SelectedPath = Settings.DownloadFolder })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) DownloadItems(SelectedItems, dialog.SelectedPath);
            }
        }

        private void DownloadAs()
        {
            var item = SelectedItem;
            using (var dialog = new SaveFileDialog { FileName = item.Name, InitialDirectory = Settings.DownloadFolder })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                _app.Transfers.EnqueueDownload(_browser.Profile, item, dialog.FileName);
                AfterEnqueue(1);
            }
        }

        private void DownloadItems(System.Collections.Generic.IEnumerable<RemoteItem> items, string folder)
        {
            var count = 0;
            foreach (var item in items)
            {
                var target = Path.Combine(folder, item.Name);
                if (File.Exists(target) || Directory.Exists(target))
                {
                    var answer = MessageBox.Show(this,
                        "\"" + item.Name + "\" đã có trong " + folder + ".\n\nYes = ghi đè,  No = giữ cả hai,  Cancel = bỏ qua",
                        "Download", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (answer == DialogResult.Cancel) continue;
                    if (answer == DialogResult.No) target = UniquePath(target);
                }
                _app.Transfers.EnqueueDownload(_browser.Profile, item, target);
                count++;
            }
            AfterEnqueue(count);
        }

        private static string UniquePath(string path)
        {
            var dir = Path.GetDirectoryName(path);
            var name = Path.GetFileNameWithoutExtension(path);
            var ext = Path.GetExtension(path);
            for (var i = 1; ; i++)
            {
                var candidate = Path.Combine(dir, name + " (" + i + ")" + ext);
                if (!File.Exists(candidate) && !Directory.Exists(candidate)) return candidate;
            }
        }

        private void Upload()
        {
            using (var dialog = new OpenFileDialog { Title = "Chọn tệp để upload", Multiselect = true })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) UploadPaths(dialog.FileNames);
            }
        }

        /// <summary>Upload danh sách tệp/thư mục (từ hộp thoại hoặc kéo thả từ Explorer).</summary>
        private void UploadPaths(string[] paths)
        {
            if (paths == null || !_browser.IsConnected) return;
            var existing = _browser.Items.Select(i => i.Name).ToList();
            var count = 0;
            foreach (var path in paths)
            {
                var name = Path.GetFileName(path.TrimEnd('\\'));
                if (existing.Contains(name) && MessageBox.Show(this, "\"" + name + "\" đã có trên server. Ghi đè?", "Upload",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    continue;
                }
                _app.Transfers.EnqueueUpload(_browser.Profile, path, _browser.CurrentPath);
                count++;
            }
            AfterEnqueue(count);
        }

        private void AfterEnqueue(int count)
        {
            if (count == 0) return;
            SetStatus("Đã thêm " + count + " mục vào hàng đợi Transfers");
            FormTransfers.ShowSingleton(_app.Transfers);
            Activate();
            UpdateStatusBar();
        }

        /// <summary>File > New Download: tải một URL http/https/ftp về thư mục Downloads.</summary>
        private async Task NewDownloadAsync()
        {
            var url = FormInputText.Ask(this, "New Download", "URL cần tải (http, https, ftp):", "https://");
            if (url == null || !Uri.TryCreate(url, UriKind.Absolute, out var uri)) return;

            var name = Path.GetFileName(uri.LocalPath);
            if (string.IsNullOrEmpty(name)) name = "download";
            var target = UniquePath(Path.Combine(Settings.DownloadFolder, name));
            SetStatus("Đang tải " + uri + " ...");
            _app.Log.Write(LogLevel.Command, "GET " + uri);
            using (var client = new WebClient())
            {
                await client.DownloadFileTaskAsync(uri, target);
            }
            _app.Log.Write(LogLevel.Info, "Đã lưu " + target);
            SetStatus("Đã tải về " + target);
        }

        // ===================== Bookmark =====================
        private void NewBookmark()
        {
            var preset = _browser.IsConnected ? _browser.Profile.Clone() : new ConnectionProfile();
            if (_browser.IsConnected) preset.RemotePath = _browser.CurrentPath;
            using (var dialog = new FormConnection(preset, ConnectionDialogMode.Bookmark))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) _app.Bookmarks.Add(dialog.Profile);
            }
            ShowSidePanel(TreeMode.Bookmarks);
        }

        private void EditBookmark()
        {
            using (var dialog = new FormConnection(SelectedBookmark, ConnectionDialogMode.Bookmark))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) _app.Bookmarks.Update(dialog.Profile);
            }
        }

        private void DeleteBookmark()
        {
            var bookmark = SelectedBookmark;
            if (MessageBox.Show(this, "Xoá bookmark \"" + bookmark.DisplayName + "\"?", "Delete Bookmark",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _app.Bookmarks.Remove(bookmark.Id);
            }
        }

        private void DuplicateBookmark()
        {
            var copy = SelectedBookmark.Clone();
            copy.Nickname += " (copy)";
            _app.Bookmarks.Add(copy);
        }

        private void SortBookmarksBy(BookmarkSortMode mode)
        {
            Settings.BookmarkSort = mode;
            UpdateSortChecks();
            ShowTree(TreeMode.Bookmarks);
            UpdateQuickConnectList();
        }

        private void ShowSidePanel(TreeMode mode)
        {
            splitContainer1.Panel1Collapsed = false;
            Settings.ShowBookmarkPanel = true;
            ShowTree(mode);
        }

        private void ToggleBookmarkPanel()
        {
            splitContainer1.Panel1Collapsed = !splitContainer1.Panel1Collapsed;
            Settings.ShowBookmarkPanel = !splitContainer1.Panel1Collapsed;
            ShowTree(_treeMode);
        }

        // ===================== View / Khác =====================
        private void ToggleToolbar()
        {
            tSMain.Visible = !tSMain.Visible;
            Settings.ShowToolbar = tSMain.Visible;
            hideToolbarToolStripMenuItem.Text = tSMain.Visible ? "Hide Toolbar" : "Show Toolbar";
        }

        private void ToggleHiddenFiles()
        {
            Settings.ShowHiddenFiles = !Settings.ShowHiddenFiles;
            showHiddenFileToolStripMenuItem.Checked = Settings.ShowHiddenFiles;
            ShowDirectory();
        }

        private void ShowPreferences()
        {
            using (var dialog = new FormPreferences(Settings))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                _app.Settings.Save();
                ApplySettings();
                ShowDirectory();
            }
        }

        private void ShowNotSupported(string feature)
        {
            MessageBox.Show(this,
                "\"" + feature + "\" là tính năng gắn với dịch vụ cloud/Cryptomator, chưa hỗ trợ trong SaFeTP.",
                feature, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAbout()
        {
            MessageBox.Show(this,
                "SaFeTP - SFTP/FTP client\nĐồ án IT008\n\nThư viện: SSH.NET, BouncyCastle\nDữ liệu: " +
                Services.Storage.XmlFileStore<Services.Storage.ProfileList>.AppDataFolder,
                "About SaFeTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
