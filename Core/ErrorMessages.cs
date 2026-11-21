using System;
using System.Net;
using System.Net.Sockets;
using Renci.SshNet.Common;

namespace SaFeTP.Core
{
    /// <summary>Đổi exception kỹ thuật thành câu báo lỗi dễ hiểu cho người dùng.</summary>
    public static class ErrorMessages
    {
        public static string Describe(Exception ex)
        {
            if (ex is AggregateException agg && agg.InnerException != null) ex = agg.InnerException;

            if (ex is SshAuthenticationException) return "Sai tài khoản, mật khẩu hoặc private key.";
            if (ex is SshConnectionException && ex.Message.Contains("Key exchange"))
                return "Không thống nhất được thuật toán mã hoá với server.";
            if (ex is SshConnectionException) return "Mất kết nối SSH: " + ex.Message;
            if (ex is SftpPermissionDeniedException) return "Không có quyền thực hiện thao tác này trên server.";
            if (ex is SftpPathNotFoundException) return "Không tìm thấy tệp hoặc thư mục trên server (có thể đã bị xoá, đổi tên, hoặc là liên kết bị hỏng).";
            if (ex is SshOperationTimeoutException) return "Hết thời gian chờ server phản hồi.";
            if (ex is SocketException sock)
            {
                switch (sock.SocketErrorCode)
                {
                    case SocketError.HostNotFound: return "Không tìm thấy server (sai tên host hoặc DNS).";
                    case SocketError.ConnectionRefused: return "Server từ chối kết nối (sai cổng hoặc dịch vụ chưa chạy).";
                    case SocketError.TimedOut: return "Không kết nối được tới server (hết thời gian chờ).";
                }
                return "Lỗi mạng: " + sock.Message;
            }
            if (ex is WebException web && web.Response is FtpWebResponse ftp)
            {
                return "FTP " + (int)ftp.StatusCode + ": " + ftp.StatusDescription.Trim();
            }
            if (ex is ProxyException) return "Lỗi proxy: " + ex.Message;
            return ex.Message;
        }

        /// <summary>Lỗi do đường dẫn không tồn tại (SFTP: SSH_FX_NO_SUCH_FILE, FTP: 550).</summary>
        public static bool IsNotFound(Exception ex)
        {
            if (ex is AggregateException agg && agg.InnerException != null) ex = agg.InnerException;
            if (ex is SftpPathNotFoundException || ex is System.IO.FileNotFoundException) return true;
            return ex is WebException web && web.Response is FtpWebResponse ftp
                && ftp.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable;
        }
    }
}
