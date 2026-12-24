using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP
{
    /// <summary>Phần hiển thị của FormMain: lưới tệp, cây Bookmark/History, thanh trạng thái.</summary>
    public partial class FormMain
    {
        private enum TreeMode
        {
            Bookmarks,
            History
        }

        private TreeMode _treeMode = TreeMode.Bookmarks;
        private string _shownPath;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusLabel;
        private ToolStripStatusLabel _transferLabel;
        private Dictionary<ToolStripMenuItem, string> _columnMenu;

        // ===================== Khởi tạo giao diện =====================
        private void SetupView()
        {
            // Thanh trạng thái (thêm bằng code để không phải sửa file Designer).
            _statusLabel = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft, Text = "Chưa kết nối" };
            _transferLabel = new ToolStripStatusLabel { Text = "" };
            _statusStrip = new StatusStrip();
            _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _transferLabel });
            Controls.Add(_statusStrip);

            SetupGrid();
            SetupTree();
            SetupColumnMenu();
            SetupCustomizeToolbarMenu();
            SetupTextEncodingMenu();

            tSbtnLeft.Text = "Back";
            tSbtnRight.Text = "Forward";
            tSbtnUp.Text = "Enclosing Folder";
            tSbtnOpenSomething.Text = "PuTTY";
            tSbtnOpenSomething.ToolTipText = "Open in PuTTY";
            tSbtnOpenBrowser.ToolTipText = "Open in Web Browser";
            toolStripComboBox1.ToolTipText = "Quick Connect: chọn bookmark hoặc gõ host rồi Enter";
            toolStripTextBox1.ToolTipText = "Đường dẫn trên server - gõ rồi Enter để chuyển thư mục";
            tStbSearch.ToolTipText = "Lọc theo tên trong thư mục hiện tại";

            toolStripTextBox1.KeyDown += PathBox_KeyDown;
            tStbSearch.TextChanged += (s, e) => ShowDirectory();
            toolStripComboBox1.DropDownStyle = ComboBoxStyle.DropDown;
            toolStripComboBox1.SelectedIndexChanged += QuickConnect_SelectedIndexChanged;
            toolStripComboBox1.KeyDown += QuickConnect_KeyDown;
        }

        private void SetupGrid()
        {
            var g = dataGridView1;
            g.AutoGenerateColumns = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = true;
            g.RowHeadersVisible = false;
            g.AllowUserToResizeRows = false;
            g.BackgroundColor = SystemColors.Window;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.None;
            g.AllowDrop = true;
            g.StandardTab = true;

            g.Columns.Clear();
            AddColumn("colName", "Filename", 260, DataGridViewAutoSizeColumnMode.Fill);
            AddColumn("colSize", "Size", 80).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            AddColumn("colModified", "Modified", 130).DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            AddColumn("colOwner", "Owner", 60);
            AddColumn("colGroup", "Group", 60);
            AddColumn("colPermissions", "Permissions", 90);
            AddColumn("colKind", "Kind", 90);
            AddColumn("colExtension", "Extension", 70);

            g.CellFormatting += Grid_CellFormatting;
            g.CellDoubleClick += async (s, e) => { if (e.RowIndex >= 0) await _commands.RunAsync(_openSelectedCommand); };
            g.KeyDown += Grid_KeyDown;
            g.SelectionChanged += (s, e) => { _commands.RefreshStates(); UpdateStatusBar(); };
            g.MouseDown += Grid_MouseDown;
            g.DragEnter += (s, e) =>
                e.Effect = _browser.IsConnected && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            g.DragDrop += (s, e) => UploadPaths((string[])e.Data.GetData(DataFormats.FileDrop));
        }

        private DataGridViewColumn AddColumn(string name, string header, int width,
            DataGridViewAutoSizeColumnMode mode = DataGridViewAutoSizeColumnMode.None)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = name, HeaderText = header, Width = width, AutoSizeMode = mode,
                ReadOnly = true, SortMode = DataGridViewColumnSortMode.Automatic
            };
            dataGridView1.Columns.Add(col);
            return col;
        }

        private void SetupTree()
        {
            treeView1.HideSelection = false;
            treeView1.FullRowSelect = true;
            treeView1.ShowLines = false;
            treeView1.NodeMouseDoubleClick += async (s, e) =>
            {
                var profile = e.Node.Tag as ConnectionProfile;
                if (profile != null) await _commands.RunAsync(new Commands.UiCommand("Kết nối", () => ConnectToProfileAsync(profile)));
            };
            treeView1.AfterSelect += (s, e) => _commands.RefreshStates();
        }

        /// <summary>View > Column: mỗi mục bật/tắt một cột của lưới.</summary>
        private void SetupColumnMenu()
        {
            _columnMenu = new Dictionary<ToolStripMenuItem, string>
            {
                { filenameToolStripMenuItem, "colName" },
                { sizeToolStripMenuItem, "colSize" },
                { modifiedToolStripMenuItem, "colModified" },
                { ownerToolStripMenuItem, "colOwner" },
                { groupToolStripMenuItem, "colGroup" },
                { permissionsToolStripMenuItem, "colPermissions" },
                { kindToolStripMenuItem, "colKind" },
                { extentionToolStripMenuItem, "colExtension" }
            };
            foreach (var pair in _columnMenu)
            {
                var item = pair.Key;
                var column = dataGridView1.Columns[pair.Value];
                item.CheckOnClick = true;
                item.CheckedChanged += (s, e) =>
                {
                    column.Visible = item.Checked;
                    SaveHiddenColumns();
                };
            }
            filenameToolStripMenuItem.Enabled = false; // luôn hiện cột tên

            // Các cột chỉ có ý nghĩa với dịch vụ cloud (S3...), SFTP/FTP không có.
            foreach (var item in new[] { storageClassToolStripMenuItem, versionToolStripMenuItem, regionToolStripMenuItem, checksumToolStripMenuItem })
            {
                item.Enabled = false;
                item.ToolTipText = "Không áp dụng cho SFTP/FTP";
            }
        }

        private void SaveHiddenColumns()
        {
            Settings.HiddenColumns = string.Join(";", _columnMenu.Where(p => !p.Key.Checked).Select(p => p.Value));
        }

        /// <summary>View > Customize Toolbar: mỗi mục bật/tắt một nút trên thanh công cụ.</summary>
        private void SetupCustomizeToolbarMenu()
        {
            var map = new Dictionary<ToolStripMenuItem, ToolStripItem>
            {
                { openConnectionToolStripMenuItem1, tSbtnOpenConnection },
                { quickConnectToolStripMenuItem, toolStripComboBox1 },
                { actionToolStripMenuItem, tSsplbtnAction },
                { infoToolStripMenuItem1, tSbtnGetInfo },
                { refreshToolStripMenuItem, tSbtnRefresh },
                { editToolStripMenuItem1, tSsplbtnEdit },
                { openInWebBrowserToolStripMenuItem, tSbtnOpenBrowser },
                { openInPuttyToolStripMenuItem, tSbtnOpenSomething },
                { newFolderToolStripMenuItem1, tSbtnNewFolder },
                { deleteToolStripMenuItem2, tSbtnDelete },
                { downloadToolStripMenuItem, tSbtnDowload },
                { uploadToolStripMenuItem1, tSbtnUpload },
                { transfersToolStripMenuItem, tSbtnTransfers },
                { logToolStripMenuItem, tSbtnLog },
            };
            // Dùng Available thay vì Visible: lúc form chưa hiện, button.Visible luôn trả về false
            // (vì toolbar chưa hiện) nên mọi mục bị bỏ tick và phải bấm 2 lần mới có tác dụng.
            var hidden = (Settings.HiddenToolbarItems ?? "").Split(';');
            foreach (var pair in map)
            {
                var button = pair.Value;
                var item = pair.Key;
                button.Available = !hidden.Contains(button.Name);
                item.CheckOnClick = true;
                item.Checked = button.Available;
                item.CheckedChanged += (s, e) =>
                {
                    button.Available = item.Checked;
                    Settings.HiddenToolbarItems = string.Join(";", map.Values.Where(v => !v.Available).Select(v => v.Name));
                };
            }
            customizeToolbarToolStripMenuItem.DropDownOpening += (s, e) =>
            {
                foreach (var pair in map) pair.Key.Checked = pair.Value.Available;
            };
        }

        /// <summary>View > Text Encoding: sinh danh sách bảng mã bằng code.</summary>
        private void SetupTextEncodingMenu()
        {
            foreach (var name in new[] { "utf-8", "windows-1258", "iso-8859-1", "us-ascii", "shift_jis" })
            {
                var item = new ToolStripMenuItem(name.ToUpperInvariant()) { Tag = name };
                item.Click += async (s, e) => await _commands.RunAsync(
                    new Commands.UiCommand("Text Encoding", () => ChangeEncodingAsync((string)item.Tag)));
                textEncodingToolStripMenuItem.DropDownItems.Add(item);
            }
            textEncodingToolStripMenuItem.DropDownOpening += (s, e) =>
            {
                foreach (ToolStripMenuItem item in textEncodingToolStripMenuItem.DropDownItems)
                {
                    item.Enabled = _browser.IsConnected;
                    item.Checked = _browser.IsConnected &&
                        string.Equals(_browser.Profile.EncodingName, (string)item.Tag, StringComparison.OrdinalIgnoreCase);
                }
            };
        }

        private void ApplySettings()
        {
            var hidden = (Settings.HiddenColumns ?? "").Split(';');
            foreach (var pair in _columnMenu)
            {
                pair.Key.Checked = !hidden.Contains(pair.Value);
                dataGridView1.Columns[pair.Value].Visible = pair.Key.Checked;
            }
            showHiddenFileToolStripMenuItem.Checked = Settings.ShowHiddenFiles;
            tSMain.Visible = Settings.ShowToolbar;
            hideToolbarToolStripMenuItem.Text = tSMain.Visible ? "Hide Toolbar" : "Show Toolbar";
            splitContainer1.Panel1Collapsed = !Settings.ShowBookmarkPanel;
            sortByToolStripMenuItem.DropDownItems.OfType<ToolStripMenuItem>().ToList().ForEach(i => i.CheckOnClick = false);
            UpdateSortChecks();
        }

        // ===================== Danh sách tệp =====================
        private void ShowDirectory()
        {
            var newPath = _browser.IsConnected ? _browser.CurrentPath : null;
            if (newPath != _shownPath && tStbSearch.Text.Length > 0)
            {
                tStbSearch.Clear();
                return;
            }
            var filter = tStbSearch.Text.Trim();
            var items = _browser.Items.Where(i => Settings.ShowHiddenFiles || !i.IsHidden);
            if (filter.Length > 0) items = items.Where(i => i.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);

            var g = dataGridView1;
            // Cùng thư mục (Refresh / tự Refresh) thì giữ dòng đang chọn và vị trí cuộn.
            var samePath = _browser.IsConnected && _shownPath == _browser.CurrentPath;
            var keepSelected = samePath ? new HashSet<string>(SelectedItems.Select(i => i.FullPath)) : new HashSet<string>();
            var keepScroll = samePath ? g.FirstDisplayedScrollingRowIndex : -1;
            var keepCurrent = samePath ? (g.CurrentRow?.Tag as RemoteItem)?.FullPath : null;
            _shownPath = _browser.IsConnected ? _browser.CurrentPath : null;

            g.SuspendLayout();
            g.Rows.Clear();
            foreach (var item in items)
            {
                var index = g.Rows.Add(item.Name, item.IsDirectory ? (object)null : item.Size,
                    item.Modified == DateTime.MinValue ? (object)null : item.Modified,
                    item.Owner, item.Group, item.PermissionsText, item.Kind, item.Extension);
                var row = g.Rows[index];
                row.Tag = item;
                if (item.IsDirectory) row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 70, 140);
                if (item.IsHidden) row.DefaultCellStyle.ForeColor = SystemColors.GrayText;
            }
            g.ClearSelection();
            if (samePath)
            {
                foreach (DataGridViewRow row in g.Rows)
                {
                    var item = (RemoteItem)row.Tag;
                    if (item.FullPath == keepCurrent) g.CurrentCell = row.Cells[0];
                }
                g.ClearSelection(); // gán CurrentCell sẽ tự chọn dòng đó: chọn lại đúng danh sách cũ
                foreach (DataGridViewRow row in g.Rows)
                {
                    if (keepSelected.Contains(((RemoteItem)row.Tag).FullPath)) row.Selected = true;
                }
                if (keepScroll >= 0 && g.Rows.Count > 0)
                    g.FirstDisplayedScrollingRowIndex = Math.Min(keepScroll, g.Rows.Count - 1);
            }
            g.ResumeLayout();

            toolStripTextBox1.Text = _browser.IsConnected ? _browser.CurrentPath : "";
            RefreshUi();
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["colSize"].Index && e.Value is long size)
            {
                e.Value = SizeFormatter.Format(size);
                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Chuột phải: chọn dòng dưới con trỏ (hoặc bỏ chọn nếu bấm vào chỗ trống) TRƯỚC khi
        /// contextMenuStripDgv mở ra, để menu áp dụng đúng cho mục đang trỏ.
        /// </summary>
        private void Grid_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            var hit = dataGridView1.HitTest(e.X, e.Y);
            if (hit.Type == DataGridViewHitTestType.ColumnHeader) return;
            if (hit.RowIndex < 0)
            {
                dataGridView1.ClearSelection();
            }
            else if (!dataGridView1.Rows[hit.RowIndex].Selected)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[hit.RowIndex].Selected = true;
            }
        }

        private async void Grid_KeyDown(object sender, KeyEventArgs e)
        {
            Commands.UiCommand command = null;
            if (e.KeyCode == Keys.Enter) command = _openSelectedCommand;
            else if (e.KeyCode == Keys.Back) command = _goUpCommand;
            else if (e.KeyCode == Keys.Delete) command = _deleteCommand;
            else if (e.KeyCode == Keys.F2) command = _renameCommand;
            else if (e.Control && e.KeyCode == Keys.C) command = _copyCommand;
            else if (e.Control && e.KeyCode == Keys.X) command = _cutCommand;
            else if (e.Control && e.KeyCode == Keys.V) command = _pasteCommand;
            else if (e.Control && e.KeyCode == Keys.A) command = _selectAllCommand;
            if (command == null) return;

            e.Handled = true;
            e.SuppressKeyPress = true;
            await _commands.RunAsync(command);
        }

        private List<RemoteItem> SelectedItems
        {
            get
            {
                return dataGridView1.SelectedRows.Cast<DataGridViewRow>()
                    .OrderBy(r => r.Index)
                    .Select(r => r.Tag as RemoteItem)
                    .Where(i => i != null)
                    .ToList();
            }
        }

        private RemoteItem SelectedItem
        {
            get { return SelectedItems.FirstOrDefault(); }
        }

        // ===================== Cây Bookmark / History =====================
        private void ShowTree(TreeMode mode)
        {
            _treeMode = mode;
            var repo = mode == TreeMode.Bookmarks ? _app.Bookmarks : _app.History;
            IEnumerable<ConnectionProfile> profiles = repo.GetAll();
            if (mode == TreeMode.Bookmarks) profiles = SortBookmarks(profiles);

            treeView1.BeginUpdate();
            treeView1.Nodes.Clear();
            var root = treeView1.Nodes.Add(mode == TreeMode.Bookmarks ? "Bookmarks" : "History");
            foreach (var p in profiles)
            {
                var text = mode == TreeMode.History
                    ? p.DisplayName + "  (" + p.LastConnected.ToString("dd/MM HH:mm") + ")"
                    : p.DisplayName;
                var node = root.Nodes.Add(text);
                node.Tag = p;
                node.ToolTipText = p.ToUrl();
            }
            root.Expand();
            treeView1.EndUpdate();

            tSbtnBookmarks.Checked = mode == TreeMode.Bookmarks && !splitContainer1.Panel1Collapsed;
            tSBtnHistory.Checked = mode == TreeMode.History && !splitContainer1.Panel1Collapsed;
        }

        private IEnumerable<ConnectionProfile> SortBookmarks(IEnumerable<ConnectionProfile> profiles)
        {
            switch (Settings.BookmarkSort)
            {
                case BookmarkSortMode.Hostname: return profiles.OrderBy(p => p.Host, StringComparer.OrdinalIgnoreCase);
                case BookmarkSortMode.Protocol: return profiles.OrderBy(p => p.Protocol).ThenBy(p => p.DisplayName);
                default: return profiles.OrderBy(p => p.DisplayName, StringComparer.CurrentCultureIgnoreCase);
            }
        }

        private void UpdateSortChecks()
        {
            nicknameToolStripMenuItem.Checked = Settings.BookmarkSort == BookmarkSortMode.Nickname;
            hostnameToolStripMenuItem.Checked = Settings.BookmarkSort == BookmarkSortMode.Hostname;
            protocolToolStripMenuItem.Checked = Settings.BookmarkSort == BookmarkSortMode.Protocol;
        }

        private ConnectionProfile SelectedBookmark
        {
            get
            {
                return _treeMode == TreeMode.Bookmarks ? treeView1.SelectedNode?.Tag as ConnectionProfile : null;
            }
        }

        private void UpdateQuickConnectList()
        {
            toolStripComboBox1.Items.Clear();
            foreach (var p in SortBookmarks(_app.Bookmarks.GetAll())) toolStripComboBox1.Items.Add(p);
        }

        // ===================== Trạng thái =====================
        private void RefreshUi()
        {
            Text = _browser.IsConnected ? "SaFeTP - " + _browser.Profile.DisplayName : "SaFeTP";
            toolStripTextBox1.Enabled = _browser.IsConnected;
            UpdateStatusBar();
            _commands.RefreshStates();
        }

        private void SetStatus(string text)
        {
            _statusLabel.Text = text;
        }

        private void UpdateStatusBar()
        {
            if (!_browser.IsConnected)
            {
                SetStatus("Chưa kết nối");
            }
            else
            {
                var selected = dataGridView1.SelectedRows.Count;
                var text = _browser.Profile.ToUrl(_browser.CurrentPath) + "  -  " + dataGridView1.Rows.Count + " mục";
                if (selected > 0) text += ", đã chọn " + selected;
                SetStatus(text);
            }

            var active = _app.Transfers.Items.Count(t => !t.IsFinished);
            _transferLabel.Text = active > 0 ? "Đang truyền: " + active : "";
        }
    }
}
