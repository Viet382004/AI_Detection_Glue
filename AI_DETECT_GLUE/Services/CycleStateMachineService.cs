using System;
using System.Collections.Generic;
using System.Drawing;
using AI_DETECT_GLUE.Helpers;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Services
{
    public class CycleStateMachineService
    {
        private int _leftStableFrames;
        private int _machineStableFrames;
        private int _rightStableFrames;
        private bool _hasSeenLeft;
        private bool _enteredMachine;
        private DateTime _tStart;
        private DateTime _tEnd;
        private DateTime _lastModelSeen;

        public CycleState CurrentState { get; private set; } = CycleState.Stopped;
        public DateTime TStart => _tStart;
        public DateTime TEnd => _tEnd;
        public EvidenceStatus InMachineEvidence { get; private set; } = EvidenceStatus.Unknown;

        public event Action<CycleRecord> CycleCompleted;
        public event Action<DateTime, DateTime, EvidenceStatus> CycleWaitingForIoT;

        public void SetRunning(bool running)
        {
            CurrentState = running ? CycleState.Idle : CycleState.Stopped;
            if (!running) ResetCycle();
        }

        public void ProcessFrame(List<DetectionBox> detections, RoiConfigData roi,
            int frameWidth, int frameHeight, int debounceFrames,
            int lostTrackTimeoutMs, DateTime now)
        {
            if (CurrentState == CycleState.Stopped || detections == null || roi == null)
                return;

            DetectionBox model = null;
            float bestConfidence = 0f;
            foreach (var detection in detections)
            {
                if (detection.Label.Equals("model", StringComparison.OrdinalIgnoreCase) &&
                    detection.Confidence > bestConfidence)
                {
                    model = detection;
                    bestConfidence = detection.Confidence;
                }
            }

            if (model == null)
            {
                if (IsActiveCycle() && lostTrackTimeoutMs > 0 &&
                    (now - _lastModelSeen).TotalMilliseconds >= lostTrackTimeoutMs)
                {
                    CompleteCycle(EvidenceStatus.Unknown, EvidenceStatus.Unknown,
                        "Mất dấu model quá thời gian cho phép");
                }
                return;
            }

            _lastModelSeen = now;
            var bottomCenter = model.BottomCenter;

            var leftPolygon = RoiGeometryHelper.ToPixelPoints(roi.RoiLeft, frameWidth, frameHeight);
            var machinePolygon = RoiGeometryHelper.ToPixelPoints(roi.RoiMachine, frameWidth, frameHeight);
            var rightPolygon = RoiGeometryHelper.ToPixelPoints(roi.RoiRight, frameWidth, frameHeight);

            bool inLeft = RoiGeometryHelper.IsPointInPolygon(bottomCenter, ToPointF(leftPolygon));
            bool inMachine = RoiGeometryHelper.IsPointInPolygon(bottomCenter, ToPointF(machinePolygon));
            bool inRight = RoiGeometryHelper.IsPointInPolygon(bottomCenter, ToPointF(rightPolygon));

            if (CurrentState == CycleState.Idle)
            {
                if (inLeft)
                {
                    _leftStableFrames++;
                    _hasSeenLeft = _leftStableFrames >= Math.Max(1, debounceFrames);
                }
                else
                {
                    if (_hasSeenLeft)
                    {
                        _tStart = now;
                        _tEnd = DateTime.MinValue;
                        _enteredMachine = false;
                        InMachineEvidence = EvidenceStatus.Unknown;
                        CurrentState = CycleState.Started;
                    }
                    _leftStableFrames = 0;
                    _hasSeenLeft = false;
                }
            }
            else if (CurrentState == CycleState.Started)
            {
                if (inMachine)
                {
                    _machineStableFrames++;
                    if (_machineStableFrames >= Math.Max(1, debounceFrames))
                    {
                        _enteredMachine = true;
                        InMachineEvidence = EvidenceStatus.Yes;
                        CurrentState = CycleState.InMachine;
                    }
                }
                else
                {
                    _machineStableFrames = 0;
                }

                if (inRight)
                {
                    _rightStableFrames++;
                    if (_rightStableFrames >= Math.Max(1, debounceFrames))
                        CompleteCycle(InMachineEvidence,
                            EvidenceStatus.Unknown,
                            "Model tới RIGHT nhưng chưa xác nhận đầu ra máy");
                }
                else
                {
                    _rightStableFrames = 0;
                }
            }
            else if (CurrentState == CycleState.InMachine)
            {
                if (!inMachine)
                {
                    _machineStableFrames = 0;
                }

                if (inRight)
                {
                    _rightStableFrames++;
                    if (_rightStableFrames >= Math.Max(1, debounceFrames))
                        CompleteCycle(EvidenceStatus.Yes,
                            EvidenceStatus.Unknown,
                            "Model đã vào máy và tới RIGHT, chờ xác nhận UV");
                }
                else
                {
                    _rightStableFrames = 0;
                }
            }
            else if (CurrentState == CycleState.WaitIoTVerify)
            {
                // IoT polling is started by MainInspectionController after T_End.
            }
        }

        public void CompleteIoTVerification(EvidenceStatus uvCompleted, string ioTCycleId,
            string reason = null)
        {
            if (CurrentState != CycleState.WaitIoTVerify)
                return;

            var inMachine = _enteredMachine ? EvidenceStatus.Yes : InMachineEvidence;
            if (inMachine == EvidenceStatus.Unknown) inMachine = EvidenceStatus.No;

            var record = CreateRecord(inMachine, uvCompleted, ioTCycleId, reason);
            ResetCycle();
            CycleCompleted?.Invoke(record);
        }

        public void CloseAfterIoTTimeout(string reason)
        {
            if (CurrentState != CycleState.WaitIoTVerify)
                return;

            var record = CreateRecord(
                _enteredMachine ? EvidenceStatus.Yes : EvidenceStatus.No,
                EvidenceStatus.Unknown,
                null,
                reason);
            ResetCycle();
            CycleCompleted?.Invoke(record);
        }

        private void CompleteCycle(EvidenceStatus inMachine, EvidenceStatus uvCompleted,
            string reason)
        {
            _tEnd = DateTime.Now;

            if (uvCompleted == EvidenceStatus.Unknown)
            {
                CurrentState = CycleState.WaitIoTVerify;
                InMachineEvidence = inMachine;
                CycleWaitingForIoT?.Invoke(_tStart, _tEnd, inMachine);
                return;
            }

            var record = CreateRecord(inMachine, uvCompleted, null, reason);
            ResetCycle();
            CycleCompleted?.Invoke(record);
        }

        private CycleRecord CreateRecord(EvidenceStatus inMachine, EvidenceStatus uvCompleted,
            string ioTCycleId, string reason)
        {
            var result = EvaluateDecision(inMachine, uvCompleted);
            if (result == InspectionResultType.UnknownNeedCheck && string.IsNullOrEmpty(reason))
                reason = "Thiếu bằng chứng từ camera hoặc IoT";

            return new CycleRecord
            {
                CycleId = "CYC-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
                TStart = _tStart,
                TEnd = _tEnd == DateTime.MinValue ? DateTime.Now : _tEnd,
                InMachine = inMachine,
                UvCompleted = uvCompleted,
                IoTCycleId = ioTCycleId,
                Result = result,
                Reason = reason
            };
        }

        public InspectionResultType EvaluateDecision(EvidenceStatus inMachine, EvidenceStatus uvCompleted)
        {
            if (inMachine == EvidenceStatus.Unknown)
                return InspectionResultType.UnknownNeedCheck;
            if (inMachine == EvidenceStatus.Yes && uvCompleted == EvidenceStatus.Yes)
                return InspectionResultType.Ok;
            if (inMachine == EvidenceStatus.No && uvCompleted == EvidenceStatus.No)
                return InspectionResultType.Ng1SkipMachine;
            if (inMachine == EvidenceStatus.Yes && uvCompleted == EvidenceStatus.No)
                return InspectionResultType.Ng2UvNotRun;
            if (inMachine == EvidenceStatus.No && uvCompleted == EvidenceStatus.Yes)
                return InspectionResultType.UnknownAbnormal;
            if (uvCompleted == EvidenceStatus.Unknown)
                return InspectionResultType.UnknownNeedCheck;
            return InspectionResultType.UnknownNeedCheck;
        }

        private bool IsActiveCycle()
        {
            return CurrentState == CycleState.Started ||
                   CurrentState == CycleState.InMachine ||
                   CurrentState == CycleState.WaitIoTVerify;
        }

        private void ResetCycle()
        {
            _leftStableFrames = 0;
            _machineStableFrames = 0;
            _rightStableFrames = 0;
            _hasSeenLeft = false;
            _enteredMachine = false;
            _tStart = DateTime.MinValue;
            _tEnd = DateTime.MinValue;
            _lastModelSeen = DateTime.MinValue;
            InMachineEvidence = EvidenceStatus.Unknown;
            if (CurrentState != CycleState.Stopped)
                CurrentState = CycleState.Idle;
        }

        private static List<PointF> ToPointF(List<Point> points)
        {
            var result = new List<PointF>();
            foreach (var point in points)
                result.Add(new PointF(point.X, point.Y));
            return result;
        }
    }
}
