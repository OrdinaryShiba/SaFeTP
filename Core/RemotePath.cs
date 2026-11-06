using System;
using System.Linq;

namespace SaFeTP.Core
{
    /// <summary>Tiện ích xử lý đường dẫn kiểu Unix trên server (luôn dùng dấu '/').</summary>
    public static class RemotePath
    {
        public static string Combine(string directory, string name)
        {
            if (string.IsNullOrEmpty(directory)) directory = "/";
            if (name.StartsWith("/")) return Normalize(name);
            return Normalize(directory.TrimEnd('/') + "/" + name);
        }

        public static string GetParent(string path)
        {
            path = Normalize(path);
            if (path == "/") return "/";
            var idx = path.LastIndexOf('/');
            return idx <= 0 ? "/" : path.Substring(0, idx);
        }

        public static string GetFileName(string path)
        {
            path = Normalize(path);
            var idx = path.LastIndexOf('/');
            return idx < 0 ? path : path.Substring(idx + 1);
        }

        /// <summary>Bỏ "//", xử lý "." và "..".</summary>
        public static string Normalize(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return "/";
            path = path.Replace('\\', '/');
            var parts = path.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            var stack = new System.Collections.Generic.List<string>();
            foreach (var part in parts)
            {
                if (part == ".") continue;
                if (part == "..")
                {
                    if (stack.Count > 0) stack.RemoveAt(stack.Count - 1);
                    continue;
                }
                stack.Add(part);
            }
            return "/" + string.Join("/", stack);
        }

        /// <summary>Bọc tham số cho shell: 'a b' -> 'a b', chống chèn lệnh.</summary>
        public static string ShellQuote(string value)
        {
            return "'" + (value ?? "").Replace("'", "'\"'\"'") + "'";
        }

        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name != "." && name != ".."
                && !name.Any(c => c == '/' || c == '\0');
        }
    }
}
