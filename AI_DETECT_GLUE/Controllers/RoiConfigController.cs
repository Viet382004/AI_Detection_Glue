using System.Drawing;
using AI_DETECT_GLUE.Models;
using AI_DETECT_GLUE.Repositories;
using AI_DETECT_GLUE.Services;

namespace AI_DETECT_GLUE.Controllers
{
    public class RoiConfigController
    {
        private readonly RoiConfigRepository _roiRepo;
        private readonly AppSettingsRepository _settingsRepo;

        public string RoiFilePath => _roiRepo.FilePath;

        public RoiConfigController()
        {
            _roiRepo = new RoiConfigRepository();
            _settingsRepo = new AppSettingsRepository();
        }

        public RoiConfigData LoadRoi()
        {
            return _roiRepo.Load();
        }

        public void SaveRoi(RoiConfigData data)
        {
            _roiRepo.Save(data);
        }

        public Bitmap CaptureCameraFrame(out string cameraSource)
        {
            var settings = _settingsRepo.Load();
            cameraSource = settings.CameraSource;
            using (var cam = new CameraService())
            {
                return cam.CaptureSingleFrame(cameraSource);
            }
        }
    }
}
