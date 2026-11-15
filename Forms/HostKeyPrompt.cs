using System.Windows.Forms;
using SaFeTP.Core;
using SaFeTP.Services.Storage;

namespace SaFeTP.Forms
{
    /// <summary>
    /// Cài đặt IHostKeyVerifier bằng hộp thoại WinForms. Được gọi từ luồng nền (lúc SSH bắt tay)
    /// nên phải Invoke về luồng UI trước khi hiện MessageBox.
    /// </summary>
    public class HostKeyPrompt : IHostKeyVerifier
    {
        private readonly KnownHostsStore _knownHosts;

        public HostKeyPrompt(KnownHostsStore knownHosts)
        {
            _knownHosts = knownHosts;
        }

        public bool Verify(string host, int port, string keyType, string fingerprint)
        {
            var status = _knownHosts.Check(host, port, keyType, fingerprint);
            if (status == HostKeyStatus.Trusted) return true;

            var message = status == HostKeyStatus.Changed
                ? "CẢNH BÁO: host key của " + host + " ĐÃ THAY ĐỔI!\n" +
                  "Có thể server đã cài lại, hoặc ai đó đang giả mạo (man-in-the-middle).\n\n"
                : "Lần đầu kết nối tới " + host + ":" + port + ".\n\n";
            message += "Loại khoá: " + keyType + "\nSHA256: " + fingerprint + "\n\nBạn có tin tưởng server này không?";

            var answer = AskOnUiThread(message, status == HostKeyStatus.Changed ? MessageBoxIcon.Warning : MessageBoxIcon.Question);
            if (answer) _knownHosts.Trust(host, port, keyType, fingerprint);
            return answer;
        }

        private static bool AskOnUiThread(string message, MessageBoxIcon icon)
        {
            var owner = Application.OpenForms.Count > 0 ? Application.OpenForms[0] : null;
            if (owner != null && owner.InvokeRequired)
            {
                return (bool)owner.Invoke(new System.Func<bool>(() => Ask(owner, message, icon)));
            }
            return Ask(owner, message, icon);
        }

        private static bool Ask(IWin32Window owner, string message, MessageBoxIcon icon)
        {
            return MessageBox.Show(owner, message, "Xác minh host key", MessageBoxButtons.YesNo, icon,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
    }
}
