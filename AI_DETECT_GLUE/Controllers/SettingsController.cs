using System.Threading.Tasks;
using AI_DETECT_GLUE.Models;
using AI_DETECT_GLUE.Repositories;

namespace AI_DETECT_GLUE.Controllers
{
    public class SettingsController
    {
        private readonly AppSettingsRepository _settingsRepo;
        private readonly IoTRepository _iotRepo;

        public SettingsController()
        {
            _settingsRepo = new AppSettingsRepository();
            _iotRepo = new IoTRepository();
        }

        public AppSettingsData LoadSettings()
        {
            return _settingsRepo.Load();
        }

        public void SaveSettings(AppSettingsData data)
        {
            _settingsRepo.Save(data);
        }

        public Task<(bool Success, string Message)> TestSqlConnectionAsync(string connectionString, string tableName)
        {
            return _iotRepo.TestConnectionAsync(connectionString, tableName);
        }
    }
}
