using System;
using System.Collections.Generic;
using System.Linq;
using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services.Storage
{
    /// <summary>Lớp gốc của dữ liệu XML: một danh sách ConnectionProfile.</summary>
    public class ProfileList
    {
        public List<ConnectionProfile> Items { get; set; } = new List<ConnectionProfile>();
    }

    /// <summary>Repository lưu Bookmark vào bookmarks.xml.</summary>
    public class ProfileRepository : IProfileRepository
    {
        private readonly XmlFileStore<ProfileList> _store;
        private readonly List<ConnectionProfile> _items;

        public ProfileRepository(string fileName)
        {
            _store = new XmlFileStore<ProfileList>(fileName);
            _items = _store.Load().Items;
        }

        public event EventHandler Changed;

        public IReadOnlyList<ConnectionProfile> GetAll()
        {
            return _items.ToList();
        }

        public ConnectionProfile Find(Guid id)
        {
            return _items.FirstOrDefault(p => p.Id == id);
        }

        public virtual void Add(ConnectionProfile profile)
        {
            _items.Add(profile);
            Save();
        }

        public void Update(ConnectionProfile profile)
        {
            var index = _items.FindIndex(p => p.Id == profile.Id);
            if (index < 0) _items.Add(profile);
            else _items[index] = profile;
            Save();
        }

        public void Remove(Guid id)
        {
            _items.RemoveAll(p => p.Id == id);
            Save();
        }

        public void Save()
        {
            _store.Save(new ProfileList { Items = _items });
            Changed?.Invoke(this, EventArgs.Empty);
        }

        protected List<ConnectionProfile> Items
        {
            get { return _items; }
        }
    }

    /// <summary>
    /// History là một Repository đặc biệt (kế thừa): server mới nhất lên đầu,
    /// không trùng lặp và giới hạn số lượng.
    /// </summary>
    public class HistoryRepository : ProfileRepository
    {
        private readonly Func<int> _maxItems;

        public HistoryRepository(string fileName, Func<int> maxItems) : base(fileName)
        {
            _maxItems = maxItems;
        }

        public override void Add(ConnectionProfile profile)
        {
            var entry = profile.Clone();
            entry.LastConnected = DateTime.Now;
            Items.RemoveAll(p => p.IsSameServer(entry));
            Items.Insert(0, entry);
            var max = Math.Max(1, _maxItems());
            if (Items.Count > max) Items.RemoveRange(max, Items.Count - max);
            Save();
        }
    }
}
