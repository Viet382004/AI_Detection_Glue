using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AI_DETECT_GLUE.Repositories
{
    public class IoTRepository
    {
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
