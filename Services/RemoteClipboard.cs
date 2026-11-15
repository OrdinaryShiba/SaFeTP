using System.Collections.Generic;
using System.Linq;
using SaFeTP.Models;

namespace SaFeTP.Services
{
    /// <summary>Bộ nhớ tạm cho Cut / Copy / Paste các tệp trên server (chỉ trong ứng dụng).</summary>
    public class RemoteClipboard
    {
        public ConnectionProfile Source { get; private set; }
        public IReadOnlyList<RemoteItem> Items { get; private set; } = new List<RemoteItem>();
        public bool IsCut { get; private set; }

        public bool HasItems { get { return Items.Count > 0; } }

        public void Set(ConnectionProfile source, IEnumerable<RemoteItem> items, bool cut)
        {
            Source = source;
            Items = items.ToList();
            IsCut = cut;
        }

        public void Clear()
        {
            Items = new List<RemoteItem>();
            Source = null;
        }
    }
}
