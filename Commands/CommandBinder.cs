using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SaFeTP.Commands
{
    /// <summary>
    /// Gắn UiCommand vào các ToolStripItem (menu, nút toolbar, split button) và
    /// cập nhật Enabled theo CanExecute. Lỗi trong command được gom về một chỗ xử lý.
    /// </summary>
    public class CommandBinder
    {
        private readonly List<KeyValuePair<UiCommand, ToolStripItem>> _bindings =
            new List<KeyValuePair<UiCommand, ToolStripItem>>();
        private readonly Dictionary<string, UiCommand> _byName = new Dictionary<string, UiCommand>();
        private readonly Action<UiCommand, Exception> _onError;

        public CommandBinder(Action<UiCommand, Exception> onError)
        {
            _onError = onError;
        }

        /// <summary>Gắn command vào các nút. Gọi không kèm nút thì chỉ đăng ký tên (dùng với Find).</summary>
        public UiCommand Bind(UiCommand command, params ToolStripItem[] items)
        {
            if (!_byName.ContainsKey(command.Name)) _byName[command.Name] = command;
            foreach (var item in items.Where(i => i != null))
            {
                _bindings.Add(new KeyValuePair<UiCommand, ToolStripItem>(command, item));

                // Với split button, phần nút chính dùng ButtonClick, phần mũi tên mở dropdown.
                var split = item as ToolStripSplitButton;
                if (split != null) split.ButtonClick += async (s, e) => await RunAsync(command);
                else item.Click += async (s, e) => await RunAsync(command);
            }
            return command;
        }

        /// <summary>Tìm command đã đăng ký theo tên (để gắn thêm vào menu chuột phải...).</summary>
        public UiCommand Find(string name)
        {
            UiCommand command;
            return _byName.TryGetValue(name, out command) ? command : null;
        }

        public async System.Threading.Tasks.Task RunAsync(UiCommand command)
        {
            if (!command.CanExecute) return;
            try
            {
                await command.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _onError?.Invoke(command, ex);
            }
            finally
            {
                RefreshStates();
            }
        }

        /// <summary>Bật/tắt mọi nút theo trạng thái hiện tại (đã kết nối chưa, có chọn tệp không...).</summary>
        public void RefreshStates()
        {
            foreach (var pair in _bindings)
            {
                pair.Value.Enabled = pair.Key.CanExecute;
            }
        }
    }
}
