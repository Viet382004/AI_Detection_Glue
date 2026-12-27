using System;
using System.Collections.Generic;
using System.Drawing;
using AI_DETECT_GLUE.Models;
using AI_DETECT_GLUE.Repositories;
using AI_DETECT_GLUE.Services;

namespace AI_DETECT_GLUE.Controllers
{
    public sealed class MainInspectionController : IDisposable
    {
        private readonly AppSettingsRepository _settingsRepo;
        private readonly RoiConfigRepository _roiRepo;
        private readonly HistoryRepository _historyRepo;
        private readonly CameraService _cameraService;
        private readonly CycleStateMachineService _stateMachine;

        public AppSettingsData Settings { get; private set; }
        public RoiConfigData RoiConfig { get; private set; }
        public bool IsRunning { get; private set; }

        public event Action<Bitmap, double> FrameReceived;
        public event Action<string> CameraError;

        public MainInspectionController()
        {
            _settingsRepo = new AppSettingsRepository();
            _roiRepo = new RoiConfigRepository();
            _historyRepo = new HistoryRepository();
            _cameraService = new CameraService();
            _stateMachine = new CycleStateMachineService();

            _cameraService.FrameReceived += (bmp, fps) => FrameReceived?.Invoke(bmp, fps);
            _cameraService.CameraError += msg => CameraError?.Invoke(msg);

            ReloadConfigs();
        }

        public void ReloadConfigs()
        {
            Settings = _settingsRepo.Load();
            RoiConfig = _roiRepo.Load();
        }

        public List<CycleRecord> GetRecentCycles()
        {
            return _historyRepo.GetRecords();
        }

        public void Start()
        {
            ReloadConfigs();
            IsRunning = true;
            _stateMachine.SetRunning(true);
            _cameraService.Start(Settings.CameraSource, Settings.TargetFps);
        }

        public void Stop()
        {
            _cameraService.Stop();
            IsRunning = false;
            _stateMachine.SetRunning(false);
        }

        public void Dispose()
        {
            _cameraService.Dispose();
        }
    }
}
