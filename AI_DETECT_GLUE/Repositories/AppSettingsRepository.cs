using System;
using System.IO;
using AI_DETECT_GLUE.Helpers;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Repositories
{
    public class AppSettingsRepository
    {
        public string FilePath { get; }

        public AppSettingsRepository(string filePath = null)
        {
            FilePath = filePath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_settings.json");
        }

        public AppSettingsData Load()
        {
            return JsonFileHelper.Load(FilePath, () => new AppSettingsData());
        }

        public void Save(AppSettingsData data)
        {
            JsonFileHelper.Save(FilePath, data);
        }
    }
}
