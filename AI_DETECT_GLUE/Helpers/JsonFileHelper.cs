using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace AI_DETECT_GLUE.Helpers
{
    public static class JsonFileHelper
    {
        private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

        public static T Load<T>(string filePath, Func<T> fallbackFactory) where T : class
        {
            if (!File.Exists(filePath))
                return fallbackFactory();

            try
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                string json = File.ReadAllText(filePath, Encoding.UTF8).TrimStart('\uFEFF');
                using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    return (serializer.ReadObject(ms) as T) ?? fallbackFactory();
                }
            }
            catch
            {
                return fallbackFactory();
            }
        }

        public static void Save<T>(string filePath, T data) where T : class
        {
            var serializer = new DataContractJsonSerializer(typeof(T));
            using (var ms = new MemoryStream())
            {
                serializer.WriteObject(ms, data);
                File.WriteAllText(filePath, Encoding.UTF8.GetString(ms.ToArray()), Utf8NoBom);
            }
        }
    }
}
