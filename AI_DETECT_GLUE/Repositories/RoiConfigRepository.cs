using System;
using System.IO;
using AI_DETECT_GLUE.Helpers;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Repositories
{
    public class RoiConfigRepository
    {
        public string FilePath { get; }

        public RoiConfigRepository(string filePath = null)
        {
            FilePath = filePath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roi_config.json");
        }

        public RoiConfigData Load()
        {
            return JsonFileHelper.Load(FilePath, () => new RoiConfigData());
        }

        public void Save(RoiConfigData data)
        {
            JsonFileHelper.Save(FilePath, data);
        }
    }
}
