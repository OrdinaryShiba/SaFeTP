using System;
using System.IO;
using System.Xml.Serialization;

namespace SaFeTP.Services.Storage
{
    /// <summary>Đọc/ghi một đối tượng bất kỳ ra file XML trong %AppData%\SaFeTP (Generic).</summary>
    public class XmlFileStore<T> where T : class, new()
    {
        private readonly XmlSerializer _serializer = new XmlSerializer(typeof(T));

        public XmlFileStore(string fileName)
        {
            FilePath = Path.Combine(AppDataFolder, fileName);
        }

        public static string AppDataFolder
        {
            get
            {
                var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SaFeTP");
                Directory.CreateDirectory(folder);
                return folder;
            }
        }

        public string FilePath { get; }

        public T Load()
        {
            if (!File.Exists(FilePath)) return new T();
            try
            {
                using (var stream = File.OpenRead(FilePath))
                {
                    return (T)_serializer.Deserialize(stream) ?? new T();
                }
            }
            catch (InvalidOperationException)
            {
                // File hỏng: giữ lại bản sao để người dùng kiểm tra rồi bắt đầu lại từ đầu.
                File.Copy(FilePath, FilePath + ".bak", true);
                return new T();
            }
        }

        public void Save(T value)
        {
            var temp = FilePath + ".tmp";
            using (var stream = File.Create(temp))
            {
                _serializer.Serialize(stream, value);
            }
            if (File.Exists(FilePath)) File.Delete(FilePath);
            File.Move(temp, FilePath);
        }
    }
}
