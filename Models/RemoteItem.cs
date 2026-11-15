using System;
using System.IO;

namespace SaFeTP.Models
{
    /// <summary>Một tệp/thư mục trên server, độc lập với thư viện SFTP hay FTP bên dưới.</summary>
    public class RemoteItem
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public bool IsDirectory { get; set; }
        public bool IsSymbolicLink { get; set; }
        public long Size { get; set; }
        public DateTime Modified { get; set; }
        public string Owner { get; set; } = "";
        public string Group { get; set; } = "";

        /// <summary>Quyền dạng số bát phân (ví dụ 755). -1 nếu server không cung cấp.</summary>
        public int Permissions { get; set; } = -1;

        public bool IsHidden
        {
            get { return Name != null && Name.StartsWith("."); }
        }

        public string Extension
        {
            get { return IsDirectory ? "" : Path.GetExtension(Name ?? "").TrimStart('.').ToLowerInvariant(); }
        }

        public string Kind
        {
            get
            {
                if (IsSymbolicLink) return "Liên kết";
                if (IsDirectory) return "Thư mục";
                return Extension.Length == 0 ? "Tệp" : "Tệp " + Extension.ToUpperInvariant();
            }
        }

        /// <summary>Chuỗi quyền kiểu Unix: drwxr-xr-x.</summary>
        public string PermissionsText
        {
            get
            {
                if (Permissions < 0) return "";
                var chars = "rwxrwxrwx".ToCharArray();
                for (var i = 0; i < 9; i++)
                {
                    if ((Permissions & (1 << (8 - i))) == 0) chars[i] = '-';
                }
                return (IsDirectory ? "d" : IsSymbolicLink ? "l" : "-") + new string(chars);
            }
        }

        public override string ToString()
        {
            return FullPath;
        }
    }
}
