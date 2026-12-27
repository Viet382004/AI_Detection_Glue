using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AI_DETECT_GLUE.Forms
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
            cboResultFilter.SelectedIndex = 0;
            LoadSampleHistory();
        }

        private void LoadSampleHistory()
        {
            dgvHistory.Rows.Clear();
            dgvHistory.Rows.Add("CYC-0104", "2026-12-26 20:51:04", "2026-12-26 20:51:12", "Có", "Hoàn thành", "IOT-9921", "OK", "Đủ điều kiện quy trình");
            dgvHistory.Rows.Add("CYC-0103", "2026-12-26 20:49:52", "2026-12-26 20:50:05", "Có", "Không", "-", "NG2 - UV Not Run", "Model vào máy nhưng không có tín hiệu UV hoàn thành");
            dgvHistory.Rows.Add("CYC-0102", "2026-12-26 20:48:41", "2026-12-26 20:48:49", "Không", "Không", "-", "NG1 - Skip Machine", "Model rời LEFT đi thẳng sang RIGHT, bỏ qua máy");
            dgvHistory.Rows.Add("CYC-0101", "2026-12-26 20:47:11", "2026-12-26 20:47:20", "Có", "Hoàn thành", "IOT-9920", "OK", "Đủ điều kiện quy trình");
            dgvHistory.Rows.Add("CYC-0100", "2026-12-26 20:45:30", "2026-12-26 20:45:39", "Chưa xác định", "Hoàn thành", "IOT-9919", "UNKNOWN", "Camera mất dấu model khi vào cửa máy");

            foreach (DataGridViewRow row in dgvHistory.Rows)
            {
                var res = Convert.ToString(row.Cells["colRes"].Value);
                if (res == "OK")
                    row.Cells["colRes"].Style.ForeColor = Color.FromArgb(46, 204, 113);
                else if (res != null && res.StartsWith("NG"))
                    row.Cells["colRes"].Style.ForeColor = Color.FromArgb(231, 76, 60);
                else
                    row.Cells["colRes"].Style.ForeColor = Color.FromArgb(241, 196, 15);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSampleHistory();
            string filter = Convert.ToString(cboResultFilter.SelectedItem);
            if (filter != "Tất cả")
            {
                for (int i = dgvHistory.Rows.Count - 1; i >= 0; i--)
                {
                    var val = Convert.ToString(dgvHistory.Rows[i].Cells["colRes"].Value);
                    if (val == null || !val.StartsWith(filter))
                    {
                        dgvHistory.Rows.RemoveAt(i);
                    }
                }
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File|*.csv";
                sfd.FileName = $"OP1_History_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("CycleID,T_Start,T_End,InMachine,UvDone,IoTCycleID,Result,Reason");
                    foreach (DataGridViewRow row in dgvHistory.Rows)
                    {
                        sb.AppendLine(string.Join(",",
                            row.Cells[0].Value,
                            row.Cells[1].Value,
                            row.Cells[2].Value,
                            row.Cells[3].Value,
                            row.Cells[4].Value,
                            row.Cells[5].Value,
                            row.Cells[6].Value,
                            $"\"{row.Cells[7].Value}\""));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Đã xuất file CSV thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dgvHistory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0) return;
            var row = dgvHistory.SelectedRows[0];
            lblPreviewInfo.Text =
                $"Cycle: {row.Cells[0].Value}\n" +
                $"Kết quả: {row.Cells[6].Value}\n" +
                $"Lý do: {row.Cells[7].Value}";
        }
    }
}
