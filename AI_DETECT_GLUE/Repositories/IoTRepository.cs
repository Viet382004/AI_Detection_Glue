using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Repositories
{
    public class IoTRepository
    {
        public async Task<(EvidenceStatus Status, string CycleId)> CheckUvCompletedAsync(
            string connectionString, string tableName, string machineId,
            DateTime tStart, DateTime tEnd, int marginBeforeSeconds, int marginAfterSeconds)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    string escapedTable = "[" + (tableName ?? "LINE_4").Replace("]", "]]" ) + "]";
                    using (var cmd = new SqlCommand("SELECT TOP 100 * FROM " + escapedTable, conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var table = new DataTable();
                        table.Load(reader);

                        string timestampColumn = FindColumn(table, "timestamp", "time", "datetime", "created", "cycle_time", "event_time");
                        string machineColumn = FindColumn(table, "machine", "machine_id", "machineid", "device", "device_id");
                        string statusColumn = FindColumn(table, "uv", "status", "state", "result", "complete", "completion");
                        string cycleColumn = FindColumn(table, "cycle", "cycle_id", "iot_cycle", "record_id", "id");

                        if (string.IsNullOrEmpty(timestampColumn) || string.IsNullOrEmpty(statusColumn))
                            return (EvidenceStatus.Unknown, null);

                        var windowStart = tStart.AddSeconds(-Math.Max(0, marginBeforeSeconds));
                        var windowEnd = tEnd.AddSeconds(Math.Max(0, marginAfterSeconds));

                        foreach (DataRow row in table.Rows)
                        {
                            if (!DateTime.TryParse(Convert.ToString(row[timestampColumn]), out DateTime timestamp))
                                continue;
                            if (timestamp < windowStart || timestamp > windowEnd)
                                continue;

                            if (!string.IsNullOrEmpty(machineColumn) && !string.IsNullOrEmpty(machineId))
                            {
                                string rowMachine = Convert.ToString(row[machineColumn]);
                                if (!string.Equals(rowMachine, machineId, StringComparison.OrdinalIgnoreCase))
                                    continue;
                            }

                            string status = Convert.ToString(row[statusColumn]);
                            if (IsUvCompleted(status))
                            {
                                string cycleId = string.IsNullOrEmpty(cycleColumn) ? null : Convert.ToString(row[cycleColumn]);
                                return (EvidenceStatus.Yes, cycleId);
                            }
                        }

                        return (EvidenceStatus.No, null);
                    }
                }
            }
            catch
            {
                return (EvidenceStatus.Unknown, null);
            }
        }

        private static string FindColumn(DataTable table, params string[] preferredNames)
        {
            foreach (string preferred in preferredNames)
            {
                foreach (DataColumn column in table.Columns)
                {
                    if (column.ColumnName.IndexOf(preferred, StringComparison.OrdinalIgnoreCase) >= 0)
                        return column.ColumnName;
                }
            }
            return null;
        }

        private static bool IsUvCompleted(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return false;
            string value = status.Trim();
            return value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("done", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("complete", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("completed", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("success", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("ok", StringComparison.OrdinalIgnoreCase) ||
                   value.IndexOf("complete", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   value.IndexOf("done", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public async Task<(bool Success, string Message)> TestConnectionAsync(string connectionString, string tableName)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    string sql = "SELECT COUNT(1) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TableName", tableName ?? "LINE_4");
                        int count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                        if (count > 0)
                            return (true, $"Kết nối SQL Server thành công! Đã tìm thấy bảng [{tableName}].");

                        return (true, $"Kết nối SQL Server thành công nhưng chưa thấy bảng [{tableName}].");
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi kết nối SQL Server: {ex.Message}");
            }
        }
    }
}
