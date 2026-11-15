using System;
using System.IO;

namespace SaFeTP.Models
{
    public enum BookmarkSortMode
    {
        Nickname,
        Hostname,
        Protocol
    }

    /// <summary>Tuỳ chọn người dùng (Edit > Preferences), được lưu ra settings.xml.</summary>
    [Serializable]
    public class AppSettings
    {
        public string DownloadFolder { get; set; } =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

        public bool ShowHiddenFiles { get; set; }
        public bool ConfirmDelete { get; set; } = true;
        public int MaxConcurrentTransfers { get; set; } = 2;
        public int MaxHistoryItems { get; set; } = 20;
        public string EditorPath { get; set; } = "notepad.exe";
        public string PuttyPath { get; set; } = "putty.exe";
        public BookmarkSortMode BookmarkSort { get; set; } = BookmarkSortMode.Nickname;
        public bool ShowToolbar { get; set; } = true;
        public bool ShowBookmarkPanel { get; set; } = true;

        /// <summary>Các cột đang ẩn trong danh sách tệp, ví dụ "Owner;Group".</summary>
        public string HiddenColumns { get; set; } = "";

        /// <summary>Các nút toolbar đang ẩn (View > Customize Toolbar), lưu theo Name, ví dụ "tSbtnLog;tSbtnTransfers".</summary>
        public string HiddenToolbarItems { get; set; } = "";

        /// <summary>Tự Refresh thư mục đang xem sau mỗi N giây (0 = tắt). Để thấy thay đổi do máy khác làm.</summary>
        public int AutoRefreshSeconds { get; set; } = 30;
    }
}
