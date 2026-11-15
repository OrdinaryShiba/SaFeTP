using System;
using System.Threading.Tasks;

namespace SaFeTP.Commands
{
    /// <summary>
    /// Command pattern: một hành động của người dùng (New Folder, Download...) được đóng gói
    /// thành đối tượng gồm tên, điều kiện được phép chạy và việc cần làm.
    /// Nhiều nút (menu, toolbar, menu Action) có thể dùng chung một command.
    /// </summary>
    public class UiCommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool> _canExecute;

        public UiCommand(string name, Func<Task> execute, Func<bool> canExecute = null)
        {
            Name = name;
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public UiCommand(string name, Action execute, Func<bool> canExecute = null)
            : this(name, () => { execute(); return Task.CompletedTask; }, canExecute)
        {
        }

        public string Name { get; }

        /// <summary>Command đang chạy (async) thì không cho bấm lần nữa.</summary>
        public bool IsRunning { get; private set; }

        public bool CanExecute
        {
            get { return !IsRunning && (_canExecute == null || _canExecute()); }
        }

        public async Task ExecuteAsync()
        {
            if (!CanExecute) return;
            IsRunning = true;
            try
            {
                await _execute();
            }
            finally
            {
                IsRunning = false;
            }
        }
    }

    /// <summary>Command cho tính năng chưa làm: luôn bấm được và báo cho người dùng biết.</summary>
    public class NotImplementedCommand : UiCommand
    {
        public NotImplementedCommand(string name, Action<string> notify)
            : base(name, () => notify(name))
        {
        }
    }
}
