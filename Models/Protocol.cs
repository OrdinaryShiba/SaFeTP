namespace SaFeTP.Models
{
    /// <summary>Giao thức kết nối mà ứng dụng hỗ trợ.</summary>
    public enum Protocol
    {
        Sftp,
        Ftp,
        Ftps
    }

    /// <summary>Cách xác thực người dùng.</summary>
    public enum AuthMethod
    {
        Password,
        PrivateKey,
        Anonymous
    }

    public static class ProtocolExtensions
    {
        public static int DefaultPort(this Protocol protocol)
        {
            switch (protocol)
            {
                case Protocol.Sftp: return 22;
                default: return 21;
            }
        }

        public static string Scheme(this Protocol protocol)
        {
            switch (protocol)
            {
                case Protocol.Sftp: return "sftp";
                case Protocol.Ftps: return "ftps";
                default: return "ftp";
            }
        }

        public static string DisplayName(this Protocol protocol)
        {
            switch (protocol)
            {
                case Protocol.Sftp: return "SFTP (SSH File Transfer Protocol)";
                case Protocol.Ftps: return "FTP-SSL (Explicit TLS)";
                default: return "FTP (File Transfer Protocol)";
            }
        }
    }
}
