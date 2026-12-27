using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AI_DETECT_GLUE.Controllers;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly HistoryController _controller;
        private List<CycleRecord> _currentRecords = new List<CycleRecord>();

        public HistoryForm()
        {
            InitializeComponent();
            _controller = new HistoryController();
            cboResultFilter.SelectedIndex = 0;
            LoadHistory();
        }

        private void LoadHistory(string filter = null)
        {
            _currentRecords = _controller.Search(filter);
            dgvHistory.Rows.Clear();

            foreach (var r in _currentRecords)
            {
                dgvHistory.Rows.Add(
                    r.CycleId,
                    r.TStart.ToString("yyyy-MM-dd HH:mm:ss"),
                    r.TEnd.ToString("yyyy-MM-dd HH:mm:ss"),
                    r.InMachine == EvidenceStatus.Yes ? "Có" : (r.InMachine == EvidenceStatus.No ? "Không" : "Chưa xác định"),
                    r.UvCompleted == EvidenceStatus.Yes ? "Hoàn thành" : "Không",
                    r.IoTCycleId,
                    r.ResultDisplayText,
                    r.Reason);
            }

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
            LoadHistory(Convert.ToString(cboResultFilter.SelectedItem));
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File|*.csv";
                sfd.FileName = $"OP1_History_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _controller.ExportCsv(sfd.FileName, _currentRecords);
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
