using SaFeTP.Commands;
using SaFeTP.Core;
using SaFeTP.Forms;
using SaFeTP.Models;
using SaFeTP.Services;
using System;
using System.Linq;
using System.Windows.Forms;
namespace SaFeTP
{
    /// <summary>
    /// Cửa sổ duyệt chính. Lớp được chia thành nhiều file partial cho dễ đọc:
    ///  - FormMain.cs          : khởi tạo, sự kiện chung, xử lý lỗi.
    ///  - FormMain.Commands.cs : đăng ký command cho từng mục MenuStrip / ToolStrip.
    ///  - FormMain.Actions.cs  : phần thân của từng command (mở hộp thoại, gọi controller).
    ///  - FormMain.View.cs     : hiển thị danh sách tệp, cây Bookmark/History, thanh trạng thái.
    ///  - FormMain.ContextMenus.cs : menu chuột phải của lưới tệp, tiêu đề cột và cây Bookmark/History.
    ///  - FormMain.Sync.cs     : đồng bộ giữa các cửa sổ và tự Refresh định kỳ.
    ///  - FormMain.Toolbar.cs  : menu chọn trình soạn thảo của nút Edit, chữ gợi ý Quick Connect.
    /// Logic làm việc với server nằm ở BrowserController, không nằm trong form.
    /// </summary>
    public partial class FormMain : Form
    {
        private readonly AppServices _app;
        private readonly BrowserController _browser;
        private readonly CommandBinder _commands;

        public FormMain() : this(AppServices.Current)
        {
        }

        public FormMain(AppServices app)
        {
            InitializeComponent();
            _app = app;
            _browser = new BrowserController(app);
            _commands = new CommandBinder(OnCommandError);

            SetupView();
            RegisterCommands();
            SetupContextMenus();
            SetupToolbarExtras();
            SetupSync();
            WireEvents();
        }

        private AppSettings Settings
        {
            get { return _app.Settings.Settings; }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            ApplySettings();
            ShowTree(TreeMode.Bookmarks);
            UpdateQuickConnectList();
            RefreshUi();
        }

        private void WireEvents()
        {
            _browser.ConnectionChanged += (s, e) => RefreshUi();
            _browser.DirectoryLoaded += (s, e) => ShowDirectory();
            _app.Bookmarks.Changed += Bookmarks_Changed;
            _app.History.Changed += Bookmarks_Changed;
            _app.Transfers.TransferFinished += Transfers_TransferFinished;

            // Cập nhật trạng thái nút ngay trước khi menu mở ra.
            foreach (ToolStripMenuItem top in menuStrip1.Items)
            {
                top.DropDownOpening += (s, e) => _commands.RefreshStates();
            }
            tSsplbtnAction.DropDownOpening += (s, e) => _commands.RefreshStates();
        }

        private void Bookmarks_Changed(object sender, EventArgs e)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(new Action(() => Bookmarks_Changed(sender, e))); return; }
            ShowTree(_treeMode);
            UpdateQuickConnectList();
        }

        private void Transfers_TransferFinished(object sender, TransferItem item)
        {
            // Sự kiện đến từ luồng nền -> chuyển về luồng UI.
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(async () =>
            {
                UpdateStatusBar();
                var sameFolder = item.Direction == TransferDirection.Upload
                    && item.Status == TransferStatus.Completed
                    && _browser.IsConnected
                    && item.Profile.IsSameServer(_browser.Profile)
                    && RemotePath.GetParent(item.RemotePath) == _browser.CurrentPath;
                if (sameFolder)
                {
                    try { await _browser.RefreshAsync(); }
                    catch (Exception ex) { _app.Log.Write(LogLevel.Error, ex.Message); }
                }
                if (item.Status == TransferStatus.Failed)
                {
                    SetStatus("Lỗi khi truyền " + item.Name + ": " + item.Error);
                }
            }));
        }

        /// <summary>Mọi lỗi trong command đi qua đây: ghi log và báo người dùng một lần.</summary>
        private void OnCommandError(UiCommand command, Exception ex)
        {
            Cursor = Cursors.Default;
            var message = ErrorMessages.Describe(ex);
            _app.Log.Write(LogLevel.Error, command.Name + ": " + message);
            SetStatus("Lỗi: " + message);
            MessageBox.Show(this, message, command.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
            RefreshUi();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_app.Transfers.HasActiveTransfers &&
                MessageBox.Show(this, "Vẫn còn tệp đang truyền. Thoát và huỷ tất cả?", "Thoát",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
            _app.Transfers.CancelAll();
            Application.Exit();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            var last = Application.OpenForms.OfType<FormMain>().Count() == 1;
            if (e.CloseReason != CloseReason.UserClosing || !last || !_app.Transfers.HasActiveTransfers)
                return;

            if (MessageBox.Show(this, "Vẫn còn tệp đang truyền. Thoát và huỷ tất cả?", "Thoát",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                _app.Transfers.CancelAll();
            else
                e.Cancel = true;
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _app.Bookmarks.Changed -= Bookmarks_Changed;
            _app.History.Changed -= Bookmarks_Changed;
            _app.Transfers.TransferFinished -= Transfers_TransferFinished;
            TeardownSync();
            _app.Settings.Save();
            _browser.Dispose();
            base.OnFormClosed(e);
        }
    }
}
