using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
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
        private readonly IoTRepository _iotRepo;
        private readonly CameraService _cameraService;
        private readonly YoloInferenceService _yolo;
        private readonly CycleStateMachineService _stateMachine;
        private readonly object _detectionLock = new object();
        private List<DetectionBox> _detections = new List<DetectionBox>();
        private int _iotWaitVersion;

        public AppSettingsData Settings { get; private set; }
        public RoiConfigData RoiConfig { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsModelLoaded => _yolo != null && _yolo.IsLoaded;

        public event Action<Bitmap, double> FrameReceived;
        public event Action<string> CameraError;
        public event Action<CycleRecord> CycleCompleted;

        public IReadOnlyList<DetectionBox> Detections
        {
            get
            {
                lock (_detectionLock)
                {
                    return _detections.ToArray();
                }
            }
        }

        public MainInspectionController()
        {
            _settingsRepo = new AppSettingsRepository();
            _roiRepo = new RoiConfigRepository();
            _historyRepo = new HistoryRepository();
            _iotRepo = new IoTRepository();
            _cameraService = new CameraService();
            _yolo = new YoloInferenceService();
            _stateMachine = new CycleStateMachineService();

            _stateMachine.CycleCompleted += record =>
            {
                _historyRepo.AddRecord(record);
                CycleCompleted?.Invoke(record);
            };
            _stateMachine.CycleWaitingForIoT += PollIoTVerification;
            _cameraService.FrameReceived += ProcessFrame;
            _cameraService.CameraError += msg => CameraError?.Invoke(msg);

            ReloadConfigs();
        }

        public void ReloadConfigs()
        {
            Settings = _settingsRepo.Load();
            RoiConfig = _roiRepo.Load();
            _yolo.Load(Settings.ModelPath, Settings.Provider);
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

        private void ProcessFrame(Bitmap bmp, double fps)
        {
            var detections = _yolo.Detect(bmp,
                (float)Settings.Confidence,
                (float)Settings.Iou);

            lock (_detectionLock)
            {
                _detections = detections;
            }

            _stateMachine.ProcessFrame(detections, RoiConfig,
                bmp.Width, bmp.Height,
                Settings.DebounceFrames,
                Settings.LostTrackTimeoutMs,
                DateTime.Now);

            FrameReceived?.Invoke(bmp, fps);
        }

        private async void PollIoTVerification(DateTime tStart, DateTime tEnd,
            EvidenceStatus inMachine)
        {
            int waitVersion = ++_iotWaitVersion;
            var timeout = DateTime.Now.AddMilliseconds(Settings.IoTWaitTimeoutMs);
            EvidenceStatus lastStatus = EvidenceStatus.Unknown;
            string ioTCycleId = null;

            while (DateTime.Now < timeout && waitVersion == _iotWaitVersion)
            {
                var result = await _iotRepo.CheckUvCompletedAsync(
                    Settings.SqlConnectionString,
                    Settings.IoTTableName,
                    Settings.MachineId,
                    tStart,
                    tEnd,
                    Settings.MarginBeforeSec,
                    Settings.MarginAfterSec);

                if (result.Status == EvidenceStatus.Yes)
                {
                    ioTCycleId = result.CycleId;
                    _stateMachine.CompleteIoTVerification(EvidenceStatus.Yes, ioTCycleId,
                        "UV hoàn thành trong cửa sổ thời gian");
                    return;
                }

                if (result.Status == EvidenceStatus.No)
                    lastStatus = EvidenceStatus.No;

                await Task.Delay(250);
            }

            if (waitVersion != _iotWaitVersion)
                return;

            if (lastStatus == EvidenceStatus.No)
            {
                _stateMachine.CompleteIoTVerification(EvidenceStatus.No, null,
                    inMachine == EvidenceStatus.Yes ? "UV không hoàn thành sau thời gian chờ" : "Bỏ qua máy và không có UV hoàn thành");
            }
            else
            {
                _stateMachine.CloseAfterIoTTimeout("Không nhận được dữ liệu UV hoàn thành trong thời gian chờ");
            }
        }

        public CycleState CurrentState => _stateMachine.CurrentState;

        public void Stop()
        {
            _iotWaitVersion++;
            _cameraService.Stop();
            IsRunning = false;
            _stateMachine.SetRunning(false);
        }

        public void Dispose()
        {
            _cameraService.Dispose();
            _yolo.Dispose();
        }
    }
}
