using System.Runtime.Serialization;

namespace AI_DETECT_GLUE.Models
{
    [DataContract]
    public class AppSettingsData
    {
        [DataMember] public string CameraSource { get; set; } = "0";
        [DataMember] public int TargetFps { get; set; } = 30;
        [DataMember] public string ModelPath { get; set; } = @"models\op1_model_detect.onnx";
        [DataMember] public decimal Confidence { get; set; } = 0.50M;
        [DataMember] public decimal Iou { get; set; } = 0.45M;
        [DataMember] public string Provider { get; set; } = "CPU";
        [DataMember] public string SqlConnectionString { get; set; } = "Server=localhost;Database=OP1_Inspection;Trusted_Connection=True;";
        [DataMember] public string IoTTableName { get; set; } = "LINE_4";
        [DataMember] public string MachineId { get; set; } = "OP1_GLUE_UV_01";
        [DataMember] public int IoTWaitTimeoutMs { get; set; } = 3000;
        [DataMember] public int MarginBeforeSec { get; set; } = 2;
        [DataMember] public int MarginAfterSec { get; set; } = 3;
        [DataMember] public int DebounceFrames { get; set; } = 3;
        [DataMember] public int LostTrackTimeoutMs { get; set; } = 15000;
        [DataMember] public bool SaveNgSnapshot { get; set; } = true;
        [DataMember] public string SnapshotDir { get; set; } = @"snapshots\";
    }
}
