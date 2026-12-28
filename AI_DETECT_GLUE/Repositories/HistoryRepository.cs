using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Repositories
{
    public class HistoryRepository
    {
        private readonly List<CycleRecord> _sampleRecords = new List<CycleRecord>
        {
            new CycleRecord
            {
                CycleId = "CYC-0104",
                TStart = new DateTime(2026, 12, 26, 20, 51, 4),
                TEnd = new DateTime(2026, 12, 26, 20, 51, 12),
                InMachine = EvidenceStatus.Yes,
                UvCompleted = EvidenceStatus.Yes,
                IoTCycleId = "IOT-9921",
                Result = InspectionResultType.Ok,
                Reason = "Đủ điều kiện quy trình"
            },
            new CycleRecord
            {
                CycleId = "CYC-0103",
                TStart = new DateTime(2026, 12, 26, 20, 49, 52),
                TEnd = new DateTime(2026, 12, 26, 20, 50, 5),
                InMachine = EvidenceStatus.Yes,
                UvCompleted = EvidenceStatus.No,
                IoTCycleId = "-",
                Result = InspectionResultType.Ng2UvNotRun,
                Reason = "Model vào máy nhưng không có tín hiệu UV hoàn thành"
            },
            new CycleRecord
            {
                CycleId = "CYC-0102",
                TStart = new DateTime(2026, 12, 26, 20, 48, 41),
                TEnd = new DateTime(2026, 12, 26, 20, 48, 49),
                InMachine = EvidenceStatus.No,
                UvCompleted = EvidenceStatus.No,
                IoTCycleId = "-",
                Result = InspectionResultType.Ng1SkipMachine,
                Reason = "Model rời LEFT đi thẳng sang RIGHT, bỏ qua máy"
            },
            new CycleRecord
            {
                CycleId = "CYC-0101",
                TStart = new DateTime(2026, 12, 26, 20, 47, 11),
                TEnd = new DateTime(2026, 12, 26, 20, 47, 20),
                InMachine = EvidenceStatus.Yes,
                UvCompleted = EvidenceStatus.Yes,
                IoTCycleId = "IOT-9920",
                Result = InspectionResultType.Ok,
                Reason = "Đủ điều kiện quy trình"
            },
            new CycleRecord
            {
                CycleId = "CYC-0100",
                TStart = new DateTime(2026, 12, 26, 20, 45, 30),
                TEnd = new DateTime(2026, 12, 26, 20, 45, 39),
                InMachine = EvidenceStatus.Unknown,
                UvCompleted = EvidenceStatus.Yes,
                IoTCycleId = "IOT-9919",
                Result = InspectionResultType.UnknownNeedCheck,
                Reason = "Camera mất dấu model khi vào cửa máy"
            }
        };

        public void AddRecord(CycleRecord record)
        {
            if (record == null) return;
            _sampleRecords.Insert(0, record);
        }

        public List<CycleRecord> GetRecords(string resultPrefixFilter = null)
        {
            if (string.IsNullOrEmpty(resultPrefixFilter) || resultPrefixFilter == "Tất cả")
                return _sampleRecords.ToList();

            return _sampleRecords
                .Where(r => r.ResultDisplayText.StartsWith(resultPrefixFilter, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void ExportToCsv(string filePath, IEnumerable<CycleRecord> records)
        {
            var sb = new StringBuilder();
            sb.AppendLine("CycleID,T_Start,T_End,InMachine,UvDone,IoTCycleID,Result,Reason");
            foreach (var r in records)
            {
                sb.AppendLine(string.Join(",",
                    r.CycleId,
                    r.TStart.ToString("yyyy-MM-dd HH:mm:ss"),
                    r.TEnd.ToString("yyyy-MM-dd HH:mm:ss"),
                    r.InMachine,
                    r.UvCompleted,
                    r.IoTCycleId,
                    r.ResultDisplayText,
                    $"\"{r.Reason}\""));
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
