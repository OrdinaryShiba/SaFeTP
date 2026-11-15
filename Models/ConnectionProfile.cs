using System;
using System.Xml.Serialization;
using SaFeTP.Services.Storage;

namespace SaFeTP.Models
{
    /// <summary>
    /// Thông tin một kết nối. Dùng chung cho Bookmark, History và Quick Connect.
    /// Mật khẩu không bao giờ được ghi ra file ở dạng rõ: chỉ trường EncryptedPassword
    /// (mã hoá bằng DPAPI của Windows) được serialize.
    /// </summary>
    [Serializable]
    public class ConnectionProfile
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nickname { get; set; } = "";
        public Protocol Protocol { get; set; } = Protocol.Sftp;
        public string Host { get; set; } = "";
        public int Port { get; set; } = 22;
        public string Username { get; set; } = "";
        public AuthMethod AuthMethod { get; set; } = AuthMethod.Password;
        public string PrivateKeyPath { get; set; } = "";
        public string RemotePath { get; set; } = "";
        public string EncodingName { get; set; } = "utf-8";
        public bool SavePassword { get; set; }
        public DateTime LastConnected { get; set; }

        /// <summary>Mật khẩu (hoặc passphrase của private key) chỉ nằm trong bộ nhớ.</summary>
        [XmlIgnore]
        public string Password { get; set; } = "";

        /// <summary>Dạng mã hoá của mật khẩu, dùng khi lưu ra XML.</summary>
        public string EncryptedPassword
        {
            get { return SavePassword ? SecretProtector.Protect(Password) : null; }
            set { Password = SecretProtector.Unprotect(value); }
        }

        [XmlIgnore]
        public string DisplayName
        {
            get { return string.IsNullOrWhiteSpace(Nickname) ? Username + "@" + Host : Nickname; }
        }

        /// <summary>URL dạng sftp://user@host:port/path.</summary>
        public string ToUrl(string path = null)
        {
            var p = string.IsNullOrEmpty(path) ? RemotePath : path;
            if (string.IsNullOrEmpty(p)) p = "/";
            if (!p.StartsWith("/")) p = "/" + p;
            var user = string.IsNullOrEmpty(Username) ? "" : Uri.EscapeDataString(Username) + "@";
            var port = Port == Protocol.DefaultPort() ? "" : ":" + Port;
            return Protocol.Scheme() + "://" + user + Host + port + p;
        }

        /// <summary>Tạo bản sao (Prototype). Id mới để không trùng bookmark gốc.</summary>
        public ConnectionProfile Clone(bool newId = true)
        {
            var copy = (ConnectionProfile)MemberwiseClone();
            if (newId) copy.Id = Guid.NewGuid();
            return copy;
        }

        /// <summary>Hai profile được coi là cùng một server nếu trùng giao thức, host, port và user.</summary>
        public bool IsSameServer(ConnectionProfile other)
        {
            return other != null
                && other.Protocol == Protocol
                && string.Equals(other.Host, Host, StringComparison.OrdinalIgnoreCase)
                && other.Port == Port
                && string.Equals(other.Username, Username, StringComparison.Ordinal);
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}
