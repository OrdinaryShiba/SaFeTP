using System;
using System.Drawing;
using System.Windows.Forms;
using SaFeTP.Core;

namespace SaFeTP.Forms
{
    /// <summary>Cửa sổ nhật ký (Window > Activity, View > Toggle Log Drawer, nút Log). Singleton.</summary>
    public partial class FormActivityLog : Form
    {
        private static FormActivityLog _instance;
        private readonly IActivityLog _log;

        public FormActivityLog() : this(Services.AppServices.Current.Log)
        {
        }

        public FormActivityLog(IActivityLog log)
        {
            InitializeComponent();
            _log = log;
            BuildContextMenu();
        }

        /// <summary>Menu chuột phải cho ô nhật ký: Copy (phần đang chọn hoặc tất cả), Select All, Clear.</summary>
        private void BuildContextMenu()
        {
            if (components == null) components = new System.ComponentModel.Container();
            var menu = new ContextMenuStrip(components);
            var copy = new ToolStripMenuItem("Copy", null, (s, e) =>
            {
                var text = rtbLog.SelectionLength > 0 ? rtbLog.SelectedText : rtbLog.Text;
                if (text.Length > 0) Clipboard.SetText(text);
            }) { ShortcutKeyDisplayString = "Ctrl+C" };
            var selectAll = new ToolStripMenuItem("Select All", null, (s, e) => rtbLog.SelectAll()) { ShortcutKeyDisplayString = "Ctrl+A" };
            var autoScroll = new ToolStripMenuItem("Tự cuộn xuống cuối", null, (s, e) => chkAutoScroll.Checked = !chkAutoScroll.Checked);
            var clear = new ToolStripMenuItem("Clear Log", null, btnClear_Click);

            menu.Items.AddRange(new ToolStripItem[] { copy, selectAll, new ToolStripSeparator(), autoScroll, new ToolStripSeparator(), clear });
            menu.Opening += (s, e) =>
            {
                copy.Text = rtbLog.SelectionLength > 0 ? "Copy" : "Copy All";
                copy.Enabled = rtbLog.TextLength > 0;
                selectAll.Enabled = rtbLog.TextLength > 0;
                clear.Enabled = rtbLog.TextLength > 0;
                autoScroll.Checked = chkAutoScroll.Checked;
            };
            rtbLog.ContextMenuStrip = menu;
        }

        public static void ShowSingleton(IActivityLog log)
        {
            if (_instance == null || _instance.IsDisposed) _instance = new FormActivityLog(log);
            _instance.Show();
            if (_instance.WindowState == FormWindowState.Minimized) _instance.WindowState = FormWindowState.Normal;
            _instance.Activate();
        }

        /// <summary>Bật/tắt: đang hiện thì ẩn, đang ẩn hoặc đang thu nhỏ thì hiện.</summary>
        public static void Toggle(IActivityLog log)
        {
            if (_instance != null && !_instance.IsDisposed && _instance.Visible
                && _instance.WindowState != FormWindowState.Minimized) _instance.Hide();
            else ShowSingleton(log);
        }

        private void FormActivityLog_Load(object sender, EventArgs e)
        {
            foreach (var entry in _log.Entries) Append(entry);
            _log.EntryAdded += Log_EntryAdded;
        }

        private void Log_EntryAdded(object sender, LogEntry entry)
        {
            // Sự kiện có thể đến từ luồng nền.
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(() => Append(entry)));
        }

        private void Append(LogEntry entry)
        {
            // Nhớ vùng đang chọn: khi tắt tự cuộn, log mới không được làm mất đoạn người dùng đang bôi đen.
            var start = rtbLog.SelectionStart;
            var length = rtbLog.SelectionLength;
            rtbLog.Select(rtbLog.TextLength, 0);
            rtbLog.SelectionColor = ColorFor(entry.Level);
            rtbLog.AppendText(entry + Environment.NewLine);
            if (chkAutoScroll.Checked) rtbLog.ScrollToCaret();
            else rtbLog.Select(start, length);
        }

        private static Color ColorFor(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Command: return Color.RoyalBlue;
                case LogLevel.Response: return Color.DimGray;
                case LogLevel.Error: return Color.Firebrick;
                default: return SystemColors.WindowText;
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (rtbLog.TextLength > 0) Clipboard.SetText(rtbLog.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _log.Clear();
            rtbLog.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void FormActivityLog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
            else
            {
                _log.EntryAdded -= Log_EntryAdded;
            }
        }
    }
}
