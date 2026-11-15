using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SaFeTP.Commands;
using SaFeTP.Models;

namespace SaFeTP
{
    /// <summary>
    /// Menu chuột phải (ContextMenuStrip) của FormMain:
    ///  - contextMenuStripDgv      : lưới tệp (dataGridView1)
    ///  - _columnHeaderMenu        : tiêu đề cột của lưới (ẩn/hiện cột)
    ///  - contextMenuStripTreeView : cây Bookmark / History (treeView1)
    /// Mục menu KHÔNG viết lại logic: chúng dùng lại các UiCommand đã đăng ký trong
    /// FormMain.Commands.cs (tìm theo tên), nên điều kiện bật/tắt giống hệt menu chính.
    /// </summary>
    public partial class FormMain
    {
        private ContextMenuStrip _columnHeaderMenu;
        private ToolStripMenuItem _ctxShowHidden;
        private ToolStripMenuItem _ctxTreeConnect;

        /// <summary>Các mục chỉ hiện khi đã kết nối (khi chưa kết nối menu chỉ còn "Open Connection").</summary>
        private readonly List<ToolStripItem> _gridConnectedOnly = new List<ToolStripItem>();
        private readonly List<ToolStripItem> _treeBookmarkOnly = new List<ToolStripItem>();
        private readonly List<ToolStripItem> _treeHistoryOnly = new List<ToolStripItem>();

        private void SetupContextMenus()
        {
            SetupGridContextMenu();
            SetupColumnHeaderMenu();
            SetupTreeContextMenu();
        }

        /// <summary>Tạo một mục menu gắn với command có sẵn. Trả về null nếu không tìm thấy command.</summary>
        private ToolStripMenuItem AddCommandItem(ToolStripItemCollection items, string commandName, string text,
            string keys = null, Image image = null, List<ToolStripItem> group = null)
        {
            var command = _commands.Find(commandName);
            if (command == null) return null;
            return AddCommandItem(items, command, text, keys, image, group);
        }

        private ToolStripMenuItem AddCommandItem(ToolStripItemCollection items, UiCommand command, string text,
            string keys = null, Image image = null, List<ToolStripItem> group = null)
        {
            var item = new ToolStripMenuItem(text) { ShortcutKeyDisplayString = keys, Image = image };
            items.Add(item);
            _commands.Bind(command, item);
            group?.Add(item);
            return item;
        }

        private static ToolStripSeparator AddSeparator(ToolStripItemCollection items, List<ToolStripItem> group = null)
        {
            var sep = new ToolStripSeparator();
            items.Add(sep);
            group?.Add(sep);
            return sep;
        }

        // ===================== Lưới tệp =====================
        private void SetupGridContextMenu()
        {
            var menu = contextMenuStripDgv;
            var items = menu.Items;
            var g = _gridConnectedOnly;
            items.Clear();

            var open = AddCommandItem(items, "Inside", "Open", "Enter", null, g);
            if (open != null) open.Font = new Font(open.Font, FontStyle.Bold);
            AddCommandItem(items, "Edit", "Open in Editor", null, null, g);
            AddCommandItem(items, "Edit With", "Edit With...", null, null, g);
            AddCommandItem(items, "Info", "Info", "Ctrl+I", tSbtnGetInfo.Image, g);
            AddSeparator(items, g);

            AddCommandItem(items, "Download", "Download", "Alt+Down", tSbtnDowload.Image, g);
            AddCommandItem(items, "Download As", "Download As...", null, null, g);
            AddCommandItem(items, "Download To", "Download To...", null, null, g);
            AddCommandItem(items, "Upload", "Upload...", "Ctrl+U", tSbtnUpload.Image, g);
            AddSeparator(items, g);

            AddCommandItem(items, "Cut", "Cut", "Ctrl+X", null, g);
            AddCommandItem(items, "Copy", "Copy", "Ctrl+C", null, g);
            AddCommandItem(items, "Paste", "Paste", "Ctrl+V", null, g);
            AddCommandItem(items, "Copy URL", "Copy URL", null, null, g);
            AddCommandItem(items, "Open URL", "Open URL", null, null, g);
            AddSeparator(items, g);

            AddCommandItem(items, "New Folder", "New Folder...", "Ctrl+Shift+N", tSbtnNewFolder.Image, g);
            AddCommandItem(items, "New File", "New File...", null, null, g);
            AddCommandItem(items, "New Symbolic Link", "New Symbolic Link...", null, null, g);
            AddCommandItem(items, "Rename", "Rename...", "F2", null, g);
            AddCommandItem(items, "Duplicate", "Duplicate...", null, null, g);
            AddCommandItem(items, "Delete", "Delete", "Del", tSbtnDelete.Image, g);
            AddSeparator(items, g);

            AddCommandItem(items, "Create Archive", "Create Archive...", null, null, g);
            AddCommandItem(items, "Expand Archive", "Expand Archive", null, null, g);
            AddCommandItem(items, "Send Command", "Send Command...", null, null, g);
            AddSeparator(items, g);

            AddCommandItem(items, "Refresh", "Refresh", "F5", tSbtnRefresh.Image, g);
            AddCommandItem(items, "Enclosing Folder", "Enclosing Folder", "Backspace", tSbtnUp.Image, g);
            AddCommandItem(items, "Select All", "Select All", "Ctrl+A", null, g);
            _ctxShowHidden = AddCommandItem(items, "Show Hidden Files", "Show Hidden Files", null, null, g);
            AddSeparator(items, g);

            AddCommandItem(items, "Open Connection", "Open Connection...", "Ctrl+O", tSbtnOpenConnection.Image);
            AddCommandItem(items, "Disconnect", "Disconnect", "Ctrl+Shift+D", tSbtnDisconnect.Image, g);

            menu.Opening += GridMenu_Opening;
        }

        private void GridMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Bấm phải lên tiêu đề cột -> mở menu ẩn/hiện cột thay cho menu tệp.
            var p = dataGridView1.PointToClient(Cursor.Position);
            if (dataGridView1.ClientRectangle.Contains(p) &&
                dataGridView1.HitTest(p.X, p.Y).Type == DataGridViewHitTestType.ColumnHeader)
            {
                e.Cancel = true;
                BeginInvoke(new Action(() => _columnHeaderMenu.Show(dataGridView1, p)));
                return;
            }

            var connected = _browser.IsConnected;
            foreach (var item in _gridConnectedOnly) item.Visible = connected;
            if (_ctxShowHidden != null) _ctxShowHidden.Checked = Settings.ShowHiddenFiles;
            _commands.RefreshStates();
        }

        // ===================== Tiêu đề cột =====================
        private void SetupColumnHeaderMenu()
        {
            _columnHeaderMenu = new ContextMenuStrip(components);
            foreach (var pair in _columnMenu)
            {
                var source = pair.Key; // mục tương ứng trong View > Column
                var item = new ToolStripMenuItem(source.Text) { Tag = source };
                item.Click += (s, e) => source.Checked = !source.Checked;
                _columnHeaderMenu.Items.Add(item);
            }
            _columnHeaderMenu.Items.Add(new ToolStripSeparator());

            var showAll = new ToolStripMenuItem("Show All Columns");
            showAll.Click += (s, e) =>
            {
                foreach (var source in _columnMenu.Keys) source.Checked = true;
            };
            _columnHeaderMenu.Items.Add(showAll);

            var autoSize = new ToolStripMenuItem("Auto-size Columns");
            autoSize.Click += (s, e) => dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
            _columnHeaderMenu.Items.Add(autoSize);

            _columnHeaderMenu.Opening += (s, e) =>
            {
                foreach (var item in _columnHeaderMenu.Items.OfType<ToolStripMenuItem>())
                {
                    var source = item.Tag as ToolStripMenuItem;
                    if (source == null) continue;
                    item.Checked = source.Checked;
                    item.Enabled = source.Enabled;
                }
            };
        }

        // ===================== Cây Bookmark / History =====================
        /// <summary>Profile của nút đang chọn trên cây (cả Bookmark lẫn History).</summary>
        private ConnectionProfile SelectedTreeProfile
        {
            get { return treeView1.SelectedNode?.Tag as ConnectionProfile; }
        }

        private void SetupTreeContextMenu()
        {
            var menu = contextMenuStripTreeView;
            var items = menu.Items;
            items.Clear();

            Func<bool> hasProfile = () => SelectedTreeProfile != null;
            Func<bool> historySelected = () => _treeMode == TreeMode.History && SelectedTreeProfile != null;

            // Dùng chung cho cả hai chế độ
            _ctxTreeConnect = AddCommandItem(items,
                new UiCommand("Connect", () => ConnectToProfileAsync(SelectedTreeProfile), hasProfile),
                "Connect", "Enter", tSbtnOpenConnection.Image);
            _ctxTreeConnect.Font = new Font(_ctxTreeConnect.Font, FontStyle.Bold);
            AddCommandItem(items, new UiCommand("Copy Bookmark URL", CopyTreeProfileUrl, hasProfile), "Copy URL");
            AddSeparator(items);

            // Chỉ cho Bookmark
            var b = _treeBookmarkOnly;
            AddCommandItem(items, "Edit Bookmark", "Edit Bookmark...", null, null, b);
            AddCommandItem(items, "Duplicate Bookmark", "Duplicate Bookmark", null, null, b);
            AddCommandItem(items, "Delete Bookmark", "Delete Bookmark", "Del", null, b);
            AddSeparator(items, b);
            AddCommandItem(items, "New Bookmark", "New Bookmark...", "Ctrl+Shift+B", null, b);
            var sortBy = new ToolStripMenuItem("Sort By");
            items.Add(sortBy);
            b.Add(sortBy);
            foreach (var mode in new[] { BookmarkSortMode.Nickname, BookmarkSortMode.Hostname, BookmarkSortMode.Protocol })
            {
                var item = AddCommandItem(sortBy.DropDownItems, "Sort by " + mode, mode.ToString());
                if (item != null) item.Tag = mode;
            }

            // Chỉ cho History
            var h = _treeHistoryOnly;
            AddCommandItem(items, new UiCommand("Add to Bookmarks", AddHistoryToBookmarks, historySelected),
                "Add to Bookmarks", null, null, h);
            AddCommandItem(items, new UiCommand("Remove from History", RemoveFromHistory, historySelected),
                "Remove from History", "Del", null, h);
            AddSeparator(items, h);
            AddCommandItem(items, new UiCommand("Clear History", ClearHistory,
                    () => _treeMode == TreeMode.History && _app.History.GetAll().Count > 0),
                "Clear History...", null, null, h);

            menu.Opening += (s, e) =>
            {
                var bookmarks = _treeMode == TreeMode.Bookmarks;
                foreach (var item in _treeBookmarkOnly) item.Visible = bookmarks;
                foreach (var item in _treeHistoryOnly) item.Visible = !bookmarks;
                foreach (var item in sortBy.DropDownItems.OfType<ToolStripMenuItem>())
                {
                    item.Checked = item.Tag is BookmarkSortMode m && m == Settings.BookmarkSort;
                }
                _commands.RefreshStates();
            };

            // Chuột phải chọn luôn nút dưới con trỏ (TreeView mặc định không làm việc này).
            treeView1.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right) treeView1.SelectedNode = treeView1.GetNodeAt(e.Location);
            };
            treeView1.KeyDown += Tree_KeyDown;
        }

        private async void Tree_KeyDown(object sender, KeyEventArgs e)
        {
            UiCommand command = null;
            if (e.KeyCode == Keys.Enter) command = _commands.Find("Connect");
            else if (e.KeyCode == Keys.Delete)
                command = _commands.Find(_treeMode == TreeMode.Bookmarks ? "Delete Bookmark" : "Remove from History");
            if (command == null) return;

            e.Handled = true;
            e.SuppressKeyPress = true;
            await _commands.RunAsync(command);
        }

        private void CopyTreeProfileUrl()
        {
            Clipboard.SetText(SelectedTreeProfile.ToUrl());
            SetStatus("Đã copy URL vào clipboard");
        }

        private void AddHistoryToBookmarks()
        {
            var copy = SelectedTreeProfile.Clone();
            _app.Bookmarks.Add(copy);
            SetStatus("Đã thêm " + copy.DisplayName + " vào Bookmark");
        }

        private void RemoveFromHistory()
        {
            _app.History.Remove(SelectedTreeProfile.Id);
        }

        private void ClearHistory()
        {
            if (MessageBox.Show(this, "Xoá toàn bộ lịch sử kết nối?", "Clear History",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            foreach (var p in _app.History.GetAll().ToList()) _app.History.Remove(p.Id);
        }
    }
}
