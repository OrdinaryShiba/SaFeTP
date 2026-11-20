using System.Collections.Generic;

namespace SaFeTP.Services
{
    /// <summary>Lịch sử duyệt thư mục cho nút Back / Forward (hai ngăn xếp, giống trình duyệt web).</summary>
    public class NavigationHistory
    {
        private readonly Stack<string> _back = new Stack<string>();
        private readonly Stack<string> _forward = new Stack<string>();

        public string Current { get; private set; }

        public bool CanGoBack { get { return _back.Count > 0; } }
        public bool CanGoForward { get { return _forward.Count > 0; } }

        /// <summary>Ghi nhận việc đi tới thư mục mới (xoá nhánh Forward).</summary>
        public void Visit(string path)
        {
            if (path == Current) return;
            if (Current != null) _back.Push(Current);
            _forward.Clear();
            Current = path;
        }

        public string Back()
        {
            if (!CanGoBack) return Current;
            _forward.Push(Current);
            Current = _back.Pop();
            return Current;
        }

        public string Forward()
        {
            if (!CanGoForward) return Current;
            _back.Push(Current);
            Current = _forward.Pop();
            return Current;
        }

        public void Clear()
        {
            _back.Clear();
            _forward.Clear();
            Current = null;
        }
    }
}
