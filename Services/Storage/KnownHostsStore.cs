using System;
using System.Collections.Generic;
using System.Linq;

namespace SaFeTP.Services.Storage
{
    public class KnownHost
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string KeyType { get; set; }
        public string Fingerprint { get; set; }
    }

    public class KnownHostList
    {
        public List<KnownHost> Items { get; set; } = new List<KnownHost>();
    }

    public enum HostKeyStatus
    {
        Unknown,
        Trusted,
        Changed
    }

    /// <summary>Tương tự ~/.ssh/known_hosts: nhớ fingerprint của server đã tin tưởng.</summary>
    public class KnownHostsStore
    {
        private readonly object _sync = new object();
        private readonly XmlFileStore<KnownHostList> _store = new XmlFileStore<KnownHostList>("known_hosts.xml");
        private readonly KnownHostList _data;

        public KnownHostsStore()
        {
            _data = _store.Load();
        }

        public HostKeyStatus Check(string host, int port, string keyType, string fingerprint)
        {
            lock (_sync)
            {
                var entry = Find(host, port, keyType);
                if (entry == null) return HostKeyStatus.Unknown;
                return entry.Fingerprint == fingerprint ? HostKeyStatus.Trusted : HostKeyStatus.Changed;
            }
        }

        public void Trust(string host, int port, string keyType, string fingerprint)
        {
            lock (_sync)
            {
                var entry = Find(host, port, keyType);
                if (entry == null)
                {
                    entry = new KnownHost { Host = host, Port = port, KeyType = keyType };
                    _data.Items.Add(entry);
                }
                entry.Fingerprint = fingerprint;
                _store.Save(_data);
            }
        }

        private KnownHost Find(string host, int port, string keyType)
        {
            return _data.Items.FirstOrDefault(k =>
                string.Equals(k.Host, host, StringComparison.OrdinalIgnoreCase) && k.Port == port && k.KeyType == keyType);
        }
    }
}
