using System;
using System.Windows.Forms;
using SaFeTP.Commands;
using SaFeTP.Core;
using SaFeTP.Forms;

namespace SaFeTP
{
    /// <summary>
    /// Bảng nối "nút nào -> command nào". Mỗi command khai báo MỘT lần (tên, điều kiện, hành động)
    /// rồi gắn vào mọi nút tương ứng ở MenuStrip, thanh công cụ và menu Action.
    /// Thân của các hành động nằm ở FormMain.Actions.cs.
    /// </summary>
    public partial class FormMain
    {
        // Các command còn được dùng bởi phím tắt / double-click nên giữ lại tham chiếu.
        private UiCommand _openSelectedCommand;
        private UiCommand _goUpCommand;
        private UiCommand _deleteCommand;
        private UiCommand _renameCommand;
        private UiCommand _copyCommand;
        private UiCommand _cutCommand;
        private UiCommand _pasteCommand;
        private UiCommand _selectAllCommand;

        private void RegisterCommands()
        {
            // ---- Điều kiện dùng chung ----
            Func<bool> connected = () => _browser.IsConnected;
            // Dựa trên SelectedItems (Tag != null): lúc đang đổ dữ liệu vào grid, dòng mới được chọn trước khi gán Tag
            Func<bool> hasSelection = () => _browser.IsConnected && SelectedItems.Count > 0;
            Func<bool> single = () => _browser.IsConnected && SelectedItems.Count == 1;
            Func<bool> singleFile = () => single() && !SelectedItem.IsDirectory;
            Func<bool> canShell = () => _browser.Supports(RemoteCapabilities.ShellCommands);
            Func<bool> bookmarkSelected = () => SelectedBookmark != null;
            var b = _commands;

            // ================= File =================
            b.Bind(new UiCommand("New Browser", NewBrowser), newBrowserToolStripMenuItem, newBrowserToolStripMenuItem1);
            b.Bind(new UiCommand("Open Connection", () => OpenConnectionAsync(null)),
                openConnectionToolStripMenuItem, tSbtnOpenConnection);
            b.Bind(new UiCommand("New Download", NewDownloadAsync), newDowloadToolStripMenuItem);
            b.Bind(new UiCommand("New Folder", NewFolderAsync, connected),
                newFolderToolStripMenuItem, newFolderToolStripMenuItem2, tSbtnNewFolder);
            b.Bind(new UiCommand("New File", NewFileAsync, connected), newFileToolStripMenuItem, newFileToolStripMenuItem1);
            b.Bind(new UiCommand("New Symbolic Link", NewSymbolicLinkAsync,
                    () => single() && _browser.Supports(RemoteCapabilities.SymbolicLinks)),
                newSymbolicLinkToolStripMenuItem, newSymbolicLinkToolStripMenuItem1);
            _renameCommand = b.Bind(new UiCommand("Rename", RenameAsync, single), renameToolStripMenuItem, renameToolStripMenuItem1);
            b.Bind(new UiCommand("Duplicate", DuplicateAsync, () => single() && canShell()),
                duplicateToolStripMenuItem, duplicateToolStripMenuItem1);
            b.Bind(new UiCommand("Open URL", OpenUrl, connected), openURLToolStripMenuItem, openURLToolStripMenuItem1);
            b.Bind(new UiCommand("Edit With", EditWithAsync, singleFile), fileWithToolStripMenuItem, editWithToolStripMenuItem);
            b.Bind(new UiCommand("Info", InfoAsync, single), infoToolStripMenuItem, infoToolStripMenuItem2, tSbtnGetInfo);
            b.Bind(new UiCommand("Download", DownloadSelected, hasSelection),
                dowloadToolStripMenuItem, dowloadToolStripMenuItem1, tSbtnDowload);
            b.Bind(new UiCommand("Download As", DownloadAs, singleFile), dowloadAsToolStripMenuItem, dowloaToolStripMenuItem);
            b.Bind(new UiCommand("Download To", DownloadTo, hasSelection), downloadToToolStripMenuItem, downloadToToolStripMenuItem1);
            b.Bind(new UiCommand("Upload", Upload, connected), uploadToolStripMenuItem, uploadToolStripMenuItem2, tSbtnUpload);
            _deleteCommand = b.Bind(new UiCommand("Delete", DeleteAsync, hasSelection),
                deleteToolStripMenuItem, deleteToolStripMenuItem3, tSbtnDelete);
            b.Bind(new UiCommand("Create Archive", CreateArchiveAsync, () => hasSelection() && canShell()),
                createArchiveToolStripMenuItem, createArchiveToolStripMenuItem1);
            b.Bind(new UiCommand("Expand Archive", ExpandArchiveAsync, () => singleFile() && canShell()),
                expandArchiveToolStripMenuItem, expandArchiveToolStripMenuItem1);
            // Exit đã được nối sẵn trong Designer (exitToolStripMenuItem_Click).

            // Các tính năng của CyberDuck gắn với dịch vụ cloud / Cryptomator: báo chưa hỗ trợ.
            Action<string> notSupported = ShowNotSupported;
            b.Bind(new NotImplementedCommand("Request Files", notSupported), requestFilesToolStripMenuItem);

            // ================= Edit =================
            _cutCommand = b.Bind(new UiCommand("Cut", () => CopyToClipboard(true), hasSelection), cutToolStripMenuItem);
            _copyCommand = b.Bind(new UiCommand("Copy", () => CopyToClipboard(false), hasSelection), copyToolStripMenuItem);
            b.Bind(new UiCommand("Copy URL", CopyUrl, connected), copyURLToolStripMenuItem, copyURLToolStripMenuItem1);
            // Lưu ý: mục này trong Designer tên là deleteToolStripMenuItem1 nhưng Text là "Paste".
            _pasteCommand = b.Bind(new UiCommand("Paste", () => _browser.PasteAsync(_app.Clipboard),
                    () => _browser.IsConnected && _app.Clipboard.HasItems && (_app.Clipboard.IsCut || canShell())),
                deleteToolStripMenuItem1);
            _selectAllCommand = b.Bind(new UiCommand("Select All", () => dataGridView1.SelectAll(), connected), selectAllToolStripMenuItem);
            b.Bind(new UiCommand("Preferences", ShowPreferences), preferencesToolStripMenuItem);

            // ================= View =================
            b.Bind(new UiCommand("Hide Toolbar", ToggleToolbar), hideToolbarToolStripMenuItem);
            b.Bind(new UiCommand("Show Hidden Files", ToggleHiddenFiles), showHiddenFileToolStripMenuItem);
            b.Bind(new UiCommand("Toggle Log Drawer", () => FormActivityLog.Toggle(_app.Log)), toggleTToolStripMenuItem);
            // Column, Customize Toolbar và Text Encoding là menu con: xem FormMain.View.cs.

            // ================= Go =================
            b.Bind(new UiCommand("Refresh", () => _browser.RefreshAsync(), connected),
                refreshToolStripMenuItem1, refreshToolStripMenuItem2, tSbtnRefresh);
            b.Bind(new UiCommand("Go to Folder", GoToFolderAsync, connected), goToToolStripMenuItem);
            b.Bind(new UiCommand("Back", () => _browser.GoBackAsync(), () => connected() && _browser.Navigation.CanGoBack),
                backToolStripMenuItem, tSbtnLeft);
            b.Bind(new UiCommand("Forward", () => _browser.GoForwardAsync(), () => connected() && _browser.Navigation.CanGoForward),
                forwardToolStripMenuItem, tSbtnRight);
            _goUpCommand = b.Bind(new UiCommand("Enclosing Folder", () => _browser.GoUpAsync(),
                    () => connected() && _browser.CurrentPath != "/"),
                enclosingFolderToolStripMenuItem, tSbtnUp);
            _openSelectedCommand = b.Bind(new UiCommand("Inside", OpenSelectedAsync, single), insideToolStripMenuItem);
            b.Bind(new UiCommand("Search", () => { tStbSearch.Focus(); tStbSearch.SelectAll(); }, connected), searchToolStripMenuItem);
            b.Bind(new UiCommand("Send Command", SendCommandAsync, canShell), sendCommandToolStripMenuItem);
            b.Bind(new UiCommand("Open in PuTTY", OpenInPutty, () => connected() && _browser.Profile.Protocol == Models.Protocol.Sftp),
                openInPuttyToolStripMenuItem1, tSbtnOpenSomething);
            b.Bind(new UiCommand("Open in Web Browser", OpenUrl, connected), tSbtnOpenBrowser);
            b.Bind(new UiCommand("Stop", () => _app.Transfers.CancelAll(), () => _app.Transfers.HasActiveTransfers), stopToolStripMenuItem);
            b.Bind(new UiCommand("Disconnect", () => _browser.DisconnectAsync(), connected),
                disconnectToolStripMenuItem, tSbtnDisconnect);

            // ================= Edit (toolbar) =================
            // Sửa tệp bằng trình soạn thảo: dùng ở menu chuột phải của lưới (không gắn vào toolbar).
            b.Bind(new UiCommand("Edit", () => EditAsync(Settings.EditorPath), singleFile));
            // Nút Edit trên toolbar: bấm vào mở danh sách giống menu Edit (xem FormMain.Toolbar.cs).
            b.Bind(new UiCommand("Edit Menu", () => tSsplbtnEdit.ShowDropDown()), tSsplbtnEdit);
            b.Bind(new UiCommand("Action", () => tSsplbtnAction.ShowDropDown()), tSsplbtnAction);

            // ================= Bookmark =================
            b.Bind(new UiCommand("Toggle Bookmarks", ToggleBookmarkPanel), toggleBookmarksToolStripMenuItem);
            b.Bind(new UiCommand("Sort by Nickname", () => SortBookmarksBy(Models.BookmarkSortMode.Nickname)), nicknameToolStripMenuItem);
            b.Bind(new UiCommand("Sort by Hostname", () => SortBookmarksBy(Models.BookmarkSortMode.Hostname)), hostnameToolStripMenuItem);
            b.Bind(new UiCommand("Sort by Protocol", () => SortBookmarksBy(Models.BookmarkSortMode.Protocol)), protocolToolStripMenuItem);
            b.Bind(new UiCommand("New Bookmark", NewBookmark), newBookmarkToolStripMenuItem, newBookmarkToolStripMenuItem1);
            b.Bind(new UiCommand("Delete Bookmark", DeleteBookmark, bookmarkSelected), deleteBookmarkToolStripMenuItem);
            b.Bind(new UiCommand("Edit Bookmark", EditBookmark, bookmarkSelected), editBookmarkToolStripMenuItem);
            b.Bind(new UiCommand("Duplicate Bookmark", DuplicateBookmark, bookmarkSelected), duplicateBookmarkToolStripMenuItem);
            b.Bind(new UiCommand("History", () => ShowSidePanel(TreeMode.History)), historyToolStripMenuItem, tSBtnHistory);
            b.Bind(new UiCommand("Bookmarks", () => ShowSidePanel(TreeMode.Bookmarks)), tSbtnBookmarks);
            b.Bind(new UiCommand("Browser", () => { splitContainer1.Panel1Collapsed = true; Settings.ShowBookmarkPanel = false; ShowTree(_treeMode); }),
                tSbtnBrowser);

            // ================= Window / Help =================
            b.Bind(new UiCommand("Minimize", () => WindowState = FormWindowState.Minimized), minimizeToolStripMenuItem);
            b.Bind(new UiCommand("Transfers", () => FormTransfers.ShowSingleton(_app.Transfers)), transfersToolStripMenuItem1, tSbtnTransfers);
            b.Bind(new UiCommand("Activity", () => FormActivityLog.ShowSingleton(_app.Log)), activityToolStripMenuItem, tSbtnLog);
            b.Bind(new UiCommand("About", ShowAbout), helpToolStripMenuItem);

            AssignShortcuts();
        }

        /// <summary>
        /// Chỉ gán phím tắt không đụng tới ô nhập chữ. Del, Ctrl+C/X/V/A, F2, Enter, Backspace
        /// được xử lý riêng trong Grid_KeyDown để không phá thao tác gõ trong ô đường dẫn.
        /// </summary>
        private void AssignShortcuts()
        {
            openConnectionToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            newBrowserToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newFolderToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.N;
            infoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.I;
            uploadToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.U;
            dowloadToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.Down;
            refreshToolStripMenuItem1.ShortcutKeys = Keys.F5;
            goToToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.G;
            backToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.Left;
            forwardToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.Right;
            enclosingFolderToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.Up;
            searchToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            disconnectToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
            newBookmarkToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.B;
            transfersToolStripMenuItem1.ShortcutKeys = Keys.Control | Keys.T;
            toggleTToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            preferencesToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Oemcomma;
        }
    }
}
