using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SaFeTP
{
    /// <summary>
    /// Phần bổ sung cho thanh công cụ tSMain:
    ///  - Nút "Edit" (tSsplbtnEdil) mở danh sách giống menu Edit.
    ///  - Chữ gợi ý "Quick Connect" hiện mờ trong ComboBox khi chưa nhập gì.
    /// </summary>
    public partial class FormMain
    {
        private void SetupToolbarExtras()
        {
            SetupEditDropDown();
            SetupQuickConnectCue();
        }

        // ===================== Edit (split button) =====================
        /// <summary>
        /// Nút Edit trên toolbar có đúng các mục như menu Edit của MenuStrip (Cut, Copy, Copy URL,
        /// Paste, Select All, Preferences) để người dùng thấy cùng một chức năng ở hai nơi.
        /// Các mục dùng chung command với menu Edit nên bật/tắt giống hệt.
        /// </summary>
        private void SetupEditDropDown()
        {
            var items = tSsplbtnEdit.DropDownItems;
            items.Clear();
            AddCommandItem(items, "Cut", cutToolStripMenuItem.Text, "Ctrl+X", cutToolStripMenuItem.Image);
            AddCommandItem(items, "Copy", copyToolStripMenuItem.Text, "Ctrl+C", copyToolStripMenuItem.Image);
            AddCommandItem(items, "Copy URL", copyURLToolStripMenuItem.Text, null, copyURLToolStripMenuItem.Image);
            AddCommandItem(items, "Paste", deleteToolStripMenuItem1.Text, "Ctrl+V", deleteToolStripMenuItem1.Image);
            AddCommandItem(items, "Select All", selectAllToolStripMenuItem.Text, "Ctrl+A", selectAllToolStripMenuItem.Image);
            AddSeparator(items);
            AddCommandItem(items, "Preferences", preferencesToolStripMenuItem.Text, "Ctrl+,", preferencesToolStripMenuItem.Image);

            tSsplbtnEdit.DropDownOpening += (s, e) => _commands.RefreshStates();
            tSsplbtnEdit.ToolTipText = "Edit: Cut, Copy, Copy URL, Paste, Select All, Preferences";
        }

        // ===================== Quick Connect =====================
        private const int CB_SETCUEBANNER = 0x1703;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        /// <summary>Chữ "Quick Connect" hiện mờ trong ô khi ô đang trống (cue banner của Windows).</summary>
        private void SetupQuickConnectCue()
        {
            var combo = toolStripComboBox1.ComboBox;
            Action apply = () => SendMessage(combo.Handle, CB_SETCUEBANNER, IntPtr.Zero, "Quick Connect");
            if (combo.IsHandleCreated) apply();
            combo.HandleCreated += (s, e) => apply();
        }
    }
}
