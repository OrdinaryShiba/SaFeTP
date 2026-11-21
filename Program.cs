using System;
using System.Windows.Forms;
using SaFeTP.Services;

namespace SaFeTP
{
    internal static class Program
    {
        /// <summary>Quản lý các cửa sổ Browser: ứng dụng chỉ thoát khi cửa sổ cuối cùng đóng.</summary>
        public static WindowManager Windows { get; private set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Windows = new WindowManager();
            Windows.Register(new FormMain(AppServices.Current));
            Application.Run(Windows);

            AppServices.Current.Dispose();
        }
    }

    /// <summary>
    /// ApplicationContext cho nhiều cửa sổ (File > New Browser). Thay cho Application.Run(form)
    /// vốn thoát cả ứng dụng ngay khi cửa sổ đầu tiên bị đóng.
    /// </summary>
    internal sealed class WindowManager : ApplicationContext
    {
        private int _openWindows;

        public void Register(Form form)
        {
            _openWindows++;
            form.FormClosed += (s, e) =>
            {
                _openWindows--;
                if (_openWindows == 0) ExitThread();
            };
            if (_openWindows == 1) form.Show();
        }
    }
}
