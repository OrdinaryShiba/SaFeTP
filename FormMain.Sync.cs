using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SaFeTP.Core;
using SaFeTP.Services;

namespace SaFeTP
{
    /// <summary>
    /// Đồng bộ danh sách tệp:
    ///  - Giữa các cửa sổ trong app: khi cửa sổ khác sửa thư mục đang xem (cùng server) thì tự Refresh
    ///    (nghe AppServices.RemoteChanged).
    ///  - Giữa các máy: SFTP không báo khi có thay đổi, nên tự Refresh định kỳ (View > Auto Refresh).
    /// </summary>
    public partial class FormMain
    {
        private static readonly int[] AutoRefreshChoices = { 0, 10, 30, 60 };

        private Timer _autoRefreshTimer;
        private ToolStripMenuItem _autoRefreshMenu;
        private bool _quietRefreshRunning;

        private void SetupSync()
        {
            _app.RemoteChanged += App_RemoteChanged;

            _autoRefreshTimer = new Timer(components);
            _autoRefreshTimer.Tick += async (s, e) => await AutoRefreshTickAsync();

            // View > Auto Refresh (tạo bằng code, không sửa Designer)
            _autoRefreshMenu = new ToolStripMenuItem("Auto Refresh");
            foreach (var seconds in AutoRefreshChoices)
            {
                var item = new ToolStripMenuItem(seconds == 0 ? "Tắt" : "Mỗi " + seconds + " giây") { Tag = seconds };
                item.Click += (s, e) =>
                {
                    Settings.AutoRefreshSeconds = (int)item.Tag;
                    ApplyAutoRefresh();
                };
                _autoRefreshMenu.DropDownItems.Add(item);
            }
            _autoRefreshMenu.DropDownOpening += (s, e) =>
            {
                foreach (ToolStripMenuItem item in _autoRefreshMenu.DropDownItems)
                    item.Checked = (int)item.Tag == Settings.AutoRefreshSeconds;
            };
            var index = viewToolStripMenuItem.DropDownItems.IndexOf(showHiddenFileToolStripMenuItem);
            viewToolStripMenuItem.DropDownItems.Insert(index + 1, _autoRefreshMenu);

            ApplyAutoRefresh();
        }

        private void TeardownSync()
        {
            _app.RemoteChanged -= App_RemoteChanged;
            _autoRefreshTimer?.Stop();
        }

        private void ApplyAutoRefresh()
        {
            var seconds = Settings.AutoRefreshSeconds;
            _autoRefreshTimer.Stop();
            if (seconds > 0)
            {
                _autoRefreshTimer.Interval = seconds * 1000;
                _autoRefreshTimer.Start();
            }
            _autoRefreshMenu.ToolTipText = seconds > 0
                ? "Tự làm mới thư mục đang xem mỗi " + seconds + " giây"
                : "Đang tắt tự làm mới";
        }

        /// <summary>Cửa sổ khác vừa sửa server: nếu là thư mục mình đang xem thì làm mới.</summary>
        private void App_RemoteChanged(object sender, RemoteChangedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => App_RemoteChanged(sender, e)));
                return;
            }
            if (ReferenceEquals(sender, _browser) || !_browser.IsConnected) return;
            if (!e.Profile.IsSameServer(_browser.Profile)) return;
            if (!e.Directories.Contains(RemotePath.Normalize(_browser.CurrentPath))) return;

            var _ = RefreshQuietlyAsync("Cửa sổ khác vừa thay đổi thư mục này, đã cập nhật.");
        }

        private Task AutoRefreshTickAsync()
        {
            // Bỏ qua khi chưa kết nối, đang mở hộp thoại (form bị khoá) hoặc đang gõ đổi tên...
            if (!_browser.IsConnected || !CanFocus) return Task.CompletedTask;
            return RefreshQuietlyAsync(null);
        }

        /// <summary>Làm mới "lặng lẽ": không hiện MessageBox, lỗi chỉ ghi vào Log.</summary>
        private async Task RefreshQuietlyAsync(string status)
        {
            if (_quietRefreshRunning) return;
            _quietRefreshRunning = true;
            try
            {
                await _browser.RefreshAsync();
                if (status != null) SetStatus(status);
            }
            catch (Exception ex)
            {
                _app.Log.Write(LogLevel.Error, "Tự làm mới: " + ErrorMessages.Describe(ex));
            }
            finally
            {
                _quietRefreshRunning = false;
            }
        }
    }
}
