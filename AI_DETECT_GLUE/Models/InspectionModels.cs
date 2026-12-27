using System;
using System.Drawing;

namespace AI_DETECT_GLUE.Models
{
    public enum CycleState
    {
        Stopped,
        Idle,
        Started,
        InMachine,
        WaitIoTVerify
    }

    public enum InspectionResultType
    {
        Ok,
        Ng1SkipMachine,
        Ng2UvNotRun,
        UnknownAbnormal,
        UnknownNeedCheck
    }

    public enum EvidenceStatus
    {
        Unknown,
        Yes,
        No
    }

    public class DetectionBox
    {
        public int TrackId { get; set; }
        public string Label { get; set; }
        public float Confidence { get; set; }
        public RectangleF Bounds { get; set; }

        public PointF BottomCenter =>
            new PointF(Bounds.X + Bounds.Width / 2f, Bounds.Y + Bounds.Height);
    }

    public class CycleRecord
    {
        public string CycleId { get; set; }
        public DateTime TStart { get; set; }
        public DateTime TEnd { get; set; }
        public EvidenceStatus InMachine { get; set; }
        public EvidenceStatus UvCompleted { get; set; }
        public string IoTCycleId { get; set; }
        public InspectionResultType Result { get; set; }
        public string Reason { get; set; }
        public string SnapshotPath { get; set; }

        public string ResultDisplayText
        {
            get
            {
                switch (Result)
                {
                    case InspectionResultType.Ok: return "OK";
                    case InspectionResultType.Ng1SkipMachine: return "NG1 - Skip Machine";
                    case InspectionResultType.Ng2UvNotRun: return "NG2 - UV Not Run";
                    case InspectionResultType.UnknownAbnormal: return "UNKNOWN - Bất thường";
                    default: return "UNKNOWN";
                }
            }
        }
    }
}
