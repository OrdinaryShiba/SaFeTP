using System;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services
{
    /// <summary>
    /// Factory: chọn lớp cài đặt theo giao thức. Thêm giao thức mới (WebDAV, S3...)
    /// chỉ cần viết lớp con của RemoteFileServiceBase và thêm một nhánh ở đây.
    /// </summary>
    public class RemoteFileServiceFactory : IRemoteFileServiceFactory
    {
        private readonly IActivityLog _log;
        private readonly IHostKeyVerifier _hostKeyVerifier;

        public RemoteFileServiceFactory(IActivityLog log, IHostKeyVerifier hostKeyVerifier)
        {
            _log = log;
            _hostKeyVerifier = hostKeyVerifier;
        }

        public IRemoteFileService Create(ConnectionProfile profile)
        {
            switch (profile.Protocol)
            {
                case Protocol.Sftp:
                    return new SftpFileService(profile, _log, _hostKeyVerifier);
                case Protocol.Ftp:
                case Protocol.Ftps:
                    return new FtpFileService(profile, _log);
                default:
                    throw new NotSupportedException("Giao thức chưa được hỗ trợ: " + profile.Protocol);
            }
        }
    }
}
