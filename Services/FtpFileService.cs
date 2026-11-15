using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services
{
    /// <summary>
    /// Cài đặt IRemoteFileService cho FTP / FTPS bằng FtpWebRequest có sẵn trong .NET Framework.
    /// Mỗi thao tác là một request riêng (FTP không giữ "phiên" như SSH).
    /// </summary>
    public class FtpFileService : RemoteFileServiceBase
    {
        // drwxr-xr-x  2 user group 4096 Jan 01 12:00 name
        private static readonly Regex UnixLine = new Regex(
            @"^(?<type>[\-dl])(?<perm>[rwxsStT\-]{9})\s+\d+\s+(?<owner>\S+)\s+(?<group>\S+)\s+(?<size>\d+)\s+(?<date>\w{3}\s+\d{1,2}\s+(\d{1,2}:\d{2}|\d{4}))\s+(?<name>.+)$",
            RegexOptions.Compiled);

        // 01-01-24  12:00PM  <DIR>  name   (IIS)
        private static readonly Regex WindowsLine = new Regex(
            @"^(?<date>\d{2}-\d{2}-\d{2,4}\s+\d{1,2}:\d{2}(AM|PM)?)\s+(?<size><DIR>|\d+)\s+(?<name>.+)$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private bool _connected;

        public FtpFileService(ConnectionProfile profile, IActivityLog log) : base(profile, log)
        {
        }

        public override bool IsConnected
        {
            get { return _connected; }
        }

        public override RemoteCapabilities Capabilities
        {
            get { return RemoteCapabilities.None; }
        }

        private FtpWebRequest CreateRequest(string path, string method)
        {
            var uri = new UriBuilder("ftp", Profile.Host, Profile.Port, path).Uri;
            var request = (FtpWebRequest)WebRequest.Create(uri);
            request.Method = method;
            request.EnableSsl = Profile.Protocol == Protocol.Ftps;
            request.UsePassive = true;
            request.UseBinary = true;
            request.KeepAlive = true;
            request.Timeout = 20000;
            request.Credentials = Profile.AuthMethod == AuthMethod.Anonymous
                ? new NetworkCredential("anonymous", "anonymous@")
                : new NetworkCredential(Profile.Username, Profile.Password);
            return request;
        }

        private string Execute(string path, string method)
        {
            var request = CreateRequest(path, method);
            using (var response = (FtpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream(), GetEncoding()))
            {
                var body = reader.ReadToEnd();
                return method == WebRequestMethods.Ftp.PrintWorkingDirectory ? response.StatusDescription : body;
            }
        }

        private Encoding GetEncoding()
        {
            try { return Encoding.GetEncoding(Profile.EncodingName ?? "utf-8"); }
            catch (ArgumentException) { return Encoding.UTF8; }
        }

        protected override void ConnectCore()
        {
            // FTP không có lệnh "connect" riêng: thử PWD để kiểm tra đăng nhập.
            var status = Execute("/", WebRequestMethods.Ftp.PrintWorkingDirectory);
            var match = Regex.Match(status ?? "", "\"(?<p>[^\"]*)\"");
            HomeDirectory = match.Success ? match.Groups["p"].Value : "/";
            _connected = true;
        }

        protected override void DisconnectCore()
        {
            _connected = false;
        }

        protected override IList<RemoteItem> ListDirectoryCore(string path)
        {
            var text = Execute(path.TrimEnd('/') + "/", WebRequestMethods.Ftp.ListDirectoryDetails);
            var result = new List<RemoteItem>();
            foreach (var raw in text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                var item = ParseLine(raw.Trim(), path);
                if (item != null) result.Add(item);
            }
            return result;
        }

        private static RemoteItem ParseLine(string line, string directory)
        {
            var m = UnixLine.Match(line);
            if (m.Success)
            {
                var name = m.Groups["name"].Value;
                var isLink = m.Groups["type"].Value == "l";
                if (isLink && name.Contains(" -> ")) name = name.Substring(0, name.IndexOf(" -> ", StringComparison.Ordinal));
                return new RemoteItem
                {
                    Name = name,
                    FullPath = RemotePath.Combine(directory, name),
                    IsDirectory = m.Groups["type"].Value == "d",
                    IsSymbolicLink = isLink,
                    Size = long.Parse(m.Groups["size"].Value),
                    Modified = ParseUnixDate(m.Groups["date"].Value),
                    Owner = m.Groups["owner"].Value,
                    Group = m.Groups["group"].Value,
                    Permissions = ParsePermissions(m.Groups["perm"].Value)
                };
            }

            m = WindowsLine.Match(line);
            if (m.Success)
            {
                var name = m.Groups["name"].Value;
                var isDir = m.Groups["size"].Value.Equals("<DIR>", StringComparison.OrdinalIgnoreCase);
                DateTime.TryParse(m.Groups["date"].Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);
                return new RemoteItem
                {
                    Name = name,
                    FullPath = RemotePath.Combine(directory, name),
                    IsDirectory = isDir,
                    Size = isDir ? 0 : long.Parse(m.Groups["size"].Value),
                    Modified = date
                };
            }
            return null;
        }

        private static DateTime ParseUnixDate(string text)
        {
            var formats = new[] { "MMM d HH:mm", "MMM dd HH:mm", "MMM d yyyy", "MMM dd yyyy" };
            var normalized = Regex.Replace(text, @"\s+", " ");
            if (DateTime.TryParseExact(normalized, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                // Không có năm nghĩa là trong vòng 6 tháng gần đây.
                if (!normalized.Contains(":")) return date;
                return date > DateTime.Now ? date.AddYears(-1) : date;
            }
            return DateTime.MinValue;
        }

        private static int ParsePermissions(string perm)
        {
            var mode = 0;
            for (var i = 0; i < 9 && i < perm.Length; i++)
            {
                if (perm[i] != '-' && perm[i] != 'S' && perm[i] != 'T') mode |= 1 << (8 - i);
            }
            return mode;
        }

        protected override RemoteItem GetItemCore(string path)
        {
            var parent = RemotePath.GetParent(path);
            var name = RemotePath.GetFileName(path);
            if (path == "/") return new RemoteItem { Name = "/", FullPath = "/", IsDirectory = true };
            foreach (var item in ListDirectoryCore(parent))
            {
                if (item.Name == name) return item;
            }
            throw new FileNotFoundException("Không tìm thấy " + path);
        }

        protected override void CreateDirectoryCore(string path) { Execute(path, WebRequestMethods.Ftp.MakeDirectory); }
        protected override void DeleteFileCore(string path) { Execute(path, WebRequestMethods.Ftp.DeleteFile); }
        protected override void DeleteDirectoryCore(string path) { Execute(path, WebRequestMethods.Ftp.RemoveDirectory); }

        protected override void RenameCore(string oldPath, string newPath)
        {
            var request = CreateRequest(oldPath, WebRequestMethods.Ftp.Rename);
            // RenameTo nhận đường dẫn tương đối so với thư mục chứa tệp cũ hoặc tuyệt đối.
            request.RenameTo = newPath;
            using (request.GetResponse()) { }
        }

        protected override Stream OpenReadCore(string path)
        {
            var request = CreateRequest(path, WebRequestMethods.Ftp.DownloadFile);
            var response = request.GetResponse();
            return new CallbackStream(response.GetResponseStream(), response.Dispose);
        }

        protected override Stream OpenWriteCore(string path)
        {
            var request = CreateRequest(path, WebRequestMethods.Ftp.UploadFile);
            var stream = request.GetRequestStream();
            // Với FTP phải lấy response sau khi đóng stream thì server mới xác nhận xong.
            return new CallbackStream(stream, () => request.GetResponse().Dispose());
        }
    }
}
