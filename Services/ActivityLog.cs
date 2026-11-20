using System;
using System.Collections.Generic;
using System.Linq;
using SaFeTP.Core;

namespace SaFeTP.Services
{
    /// <summary>Nhật ký trong bộ nhớ, an toàn khi ghi từ nhiều luồng.</summary>
    public class ActivityLog : IActivityLog
    {
        private const int MaxEntries = 5000;
        private readonly object _sync = new object();
        private readonly List<LogEntry> _entries = new List<LogEntry>();

        public event EventHandler<LogEntry> EntryAdded;

        public IReadOnlyList<LogEntry> Entries
        {
            get { lock (_sync) return _entries.ToList(); }
        }

        public void Write(LogLevel level, string message)
        {
            var entry = new LogEntry { Time = DateTime.Now, Level = level, Message = (message ?? "").TrimEnd() };
            lock (_sync)
            {
                _entries.Add(entry);
                if (_entries.Count > MaxEntries) _entries.RemoveRange(0, _entries.Count - MaxEntries);
            }
            // Lưu ý: sự kiện có thể được gọi từ luồng nền -> form nhận phải dùng BeginInvoke.
            EntryAdded?.Invoke(this, entry);
        }

        public void Clear()
        {
            lock (_sync) _entries.Clear();
        }
    }
}
