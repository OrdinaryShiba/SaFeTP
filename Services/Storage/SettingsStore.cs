using SaFeTP.Core;
using SaFeTP.Models;

namespace SaFeTP.Services.Storage
{
    public class SettingsStore : ISettingsStore
    {
        private readonly XmlFileStore<AppSettings> _store = new XmlFileStore<AppSettings>("settings.xml");

        public SettingsStore()
        {
            Settings = _store.Load();
        }

        public AppSettings Settings { get; }

        public void Save()
        {
            _store.Save(Settings);
        }
    }
}
