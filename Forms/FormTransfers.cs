using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Forms
{
    /// <summary>
    /// Cửa sổ Transfers (Window > Transfers). Chỉ có MỘT cửa sổ cho cả ứng dụng (Singleton),
    /// tự làm mới mỗi 500 ms từ ITransferManager.
    /// </summary>
    public partial class FormTransfers : Form
    {
        private static FormTransfers _instance;
        private readonly ITransferManager _manager;

        public FormTransfers() : this(Services.AppServices.Current.Transfers)
        {
        }

        public FormTransfers(ITransferManager manager)
        {
            InitializeComponent();
            _manager = manager;
            BuildColumns();
            BuildContextMenu();
        }

        // ===================== Menu chuột phải =====================
        private ToolStripMenuItem _ctxStop, _ctxRetry, _ctxReveal, _ctxCopyError, _ctxCopyUrl;

        private System.Collections.Generic.List<TransferItem> SelectedTransfers
        {
            get
            {
                return dgvTransfers.SelectedRows.Cast<DataGridViewRow>()
                    .OrderBy(r => r.Index)
                    .Select(r => r.Tag as TransferItem)
                    .Where(t => t != null)
                    .ToList();
            }
        }

        private void BuildContextMenu()
        {
            var menu = new ContextMenuStrip(components);
            _ctxStop = new ToolStripMenuItem("Dừng", null, btnStop_Click);
            _ctxRetry = new ToolStripMenuItem("Thử lại", null, (s, e) => RetrySelected());
            _ctxReveal = new ToolStripMenuItem("Mở thư mục chứa tệp", null, btnReveal_Click);
            _ctxCopyUrl = new ToolStripMenuItem("Copy URL trên server", null, (s, e) =>
                Clipboard.SetText(string.Join(Environment.NewLine, SelectedTransfers.Select(t => t.Profile.ToUrl(t.RemotePath)))));
            _ctxCopyError = new ToolStripMenuItem("Copy thông báo lỗi", null, (s, e) =>
                Clipboard.SetText(string.Join(Environment.NewLine, SelectedTransfers
                    .Where(t => !string.IsNullOrEmpty(t.Error)).Select(t => t.Name + ": " + t.Error))));
            var stopAll = new ToolStripMenuItem("Dừng tất cả", null, btnStopAll_Click);
            var clear = new ToolStripMenuItem("Xoá các mục đã xong", null, btnClear_Click);

            menu.Items.AddRange(new ToolStripItem[]
            {
                _ctxStop, _ctxRetry, new ToolStripSeparator(),
                _ctxReveal, _ctxCopyUrl, _ctxCopyError, new ToolStripSeparator(),
                stopAll, clear
            });
            menu.Opening += (s, e) =>
            {
                var selected = SelectedTransfers;
                _ctxStop.Enabled = selected.Any(t => !t.IsFinished);
                _ctxRetry.Enabled = selected.Any(CanRetry);
                _ctxReveal.Enabled = selected.Count == 1;
                _ctxCopyUrl.Enabled = selected.Count > 0;
                _ctxCopyError.Enabled = selected.Any(t => !string.IsNullOrEmpty(t.Error));
                stopAll.Enabled = _manager.HasActiveTransfers;
                clear.Enabled = _manager.Items.Any(t => t.IsFinished);
            };
            dgvTransfers.ContextMenuStrip = menu;

            // Chuột phải chọn luôn dòng dưới con trỏ.
            dgvTransfers.CellMouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;
                var row = dgvTransfers.Rows[e.RowIndex];
                if (row.Selected) return;
                dgvTransfers.ClearSelection();
                row.Selected = true;
                dgvTransfers.CurrentCell = row.Cells[1];
            };
        }

        private static bool CanRetry(TransferItem t)
        {
            return t.Status == TransferStatus.Failed || t.Status == TransferStatus.Canceled;
        }

        /// <summary>Đưa lại các tác vụ lỗi / đã huỷ vào hàng đợi.</summary>
        private void RetrySelected()
        {
            foreach (var t in SelectedTransfers.Where(CanRetry))
            {
                if (t.Direction == TransferDirection.Upload)
                {
                    _manager.EnqueueUpload(t.Profile, t.LocalPath, RemotePath.GetParent(t.RemotePath));
                }
                else
                {
                    // TransferItem không lưu RemoteItem gốc: dựng lại từ đường dẫn. Thư mục tải dở
                    // đã có sẵn ở máy nên dùng nó để biết đây là thư mục hay tệp.
                    var remote = new RemoteItem
                    {
                        Name = t.Name,
                        FullPath = t.RemotePath,
                        Size = t.TotalBytes,
                        IsDirectory = Directory.Exists(t.LocalPath)
                    };
                    _manager.EnqueueDownload(t.Profile, remote, t.LocalPath);
                }
            }
            refreshTimer_Tick(this, EventArgs.Empty);
        }

        /// <summary>Hiện (hoặc đưa lên trước) cửa sổ Transfers duy nhất.</summary>
        public static void ShowSingleton(ITransferManager manager)
        {
            if (_instance == null || _instance.IsDisposed) _instance = new FormTransfers(manager);
            _instance.Show();
            if (_instance.WindowState == FormWindowState.Minimized) _instance.WindowState = FormWindowState.Normal;
            _instance.Activate();
        }

        private void BuildColumns()
        {
            dgvTransfers.AutoGenerateColumns = false;
            dgvTransfers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDirection", HeaderText = "", Width = 30 });
            dgvTransfers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Tên", Width = 200 });
            dgvTransfers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Trạng thái", Width = 90 });
            dgvTransfers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProgress", HeaderText = "Tiến độ", Width = 160 });
            dgvTransfers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSpeed", HeaderText = "Tốc độ", Width = 80 });
            dgvTransfers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPath", HeaderText = "Đường dẫn", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            var items = _manager.Items;

            // Đồng bộ số dòng với số tác vụ rồi ghi đè nội dung từng dòng (nhanh, không nháy).
            while (dgvTransfers.Rows.Count < items.Count) dgvTransfers.Rows.Add();
            while (dgvTransfers.Rows.Count > items.Count) dgvTransfers.Rows.RemoveAt(dgvTransfers.Rows.Count - 1);

            for (var i = 0; i < items.Count; i++)
            {
                var t = items[i];
                var row = dgvTransfers.Rows[i];
                row.Tag = t;
                row.Cells[0].Value = t.Direction == TransferDirection.Upload ? "↑" : "↓";
                row.Cells[1].Value = t.Name;
                row.Cells[2].Value = StatusText(t);
                row.Cells[3].Value = string.Format("{0}% ({1} / {2})", t.Percent,
                    SizeFormatter.Format(t.TransferredBytes), SizeFormatter.Format(t.TotalBytes));
                row.Cells[4].Value = t.Status == TransferStatus.Running ? SizeFormatter.Format((long)t.BytesPerSecond) + "/s" : "";
                row.Cells[5].Value = t.Direction == TransferDirection.Upload
                    ? t.LocalPath + "  →  " + t.Profile.ToUrl(t.RemotePath)
                    : t.Profile.ToUrl(t.RemotePath) + "  →  " + t.LocalPath;
                row.Cells[2].ToolTipText = t.Error ?? "";
            }

            var active = items.Count(x => !x.IsFinished);
            lblSummary.Text = active == 0 ? "Không có tác vụ đang chạy" : active + " tác vụ đang chạy / chờ";
        }

        private static string StatusText(TransferItem t)
        {
            switch (t.Status)
            {
                case TransferStatus.Queued: return "Đang chờ";
                case TransferStatus.Running: return "Đang chạy";
                case TransferStatus.Completed: return "Hoàn tất";
                case TransferStatus.Canceled: return "Đã huỷ";
                default: return "Lỗi";
            }
        }

        private TransferItem SelectedItem
        {
            get { return dgvTransfers.CurrentRow?.Tag as TransferItem; }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvTransfers.SelectedRows)
            {
                var item = row.Tag as TransferItem;
                if (item != null) _manager.Cancel(item);
            }
        }

        private void btnStopAll_Click(object sender, EventArgs e)
        {
            _manager.CancelAll();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _manager.ClearFinished();
            refreshTimer_Tick(sender, e);
        }

        private void btnReveal_Click(object sender, EventArgs e)
        {
            var item = SelectedItem;
            if (item == null) return;
            var path = item.LocalPath;
            if (File.Exists(path)) Process.Start("explorer.exe", "/select,\"" + path + "\"");
            else if (Directory.Exists(path)) Process.Start("explorer.exe", "\"" + path + "\"");
        }

        private void FormTransfers_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Đóng cửa sổ chỉ ẩn đi, hàng đợi vẫn chạy nền.
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }
    }
}
