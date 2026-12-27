using System;
using System.Drawing;
using System.Windows.Forms;
using AI_DETECT_GLUE.Controllers;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Forms
{
    public partial class SettingsForm : Form
    {
        private readonly SettingsController _controller;
        private AppSettingsData _settings;

        public SettingsForm()
        {
            InitializeComponent();
            SetupLabelsAndStyles();
            _controller = new SettingsController();
            LoadSettings();
        }

        private void SetupLabelsAndStyles()
        {
            AddLabel(tabAi, "Đường dẫn Model (.onnx):", 20, 24);
            AddLabel(tabAi, "Confidence Threshold:", 20, 72);
            AddLabel(tabAi, "NMS IoU Threshold:", 20, 116);
            AddLabel(tabAi, "Execution Provider:", 20, 160);
            StyleTextBox(txtModelPath);

            AddLabel(tabCamera, "Camera Source (Index / RTSP):", 20, 24);
            AddLabel(tabCamera, "Target FPS:", 20, 72);
            StyleTextBox(txtCam1Source);

            AddLabel(tabIoT, "SQL Connection String:", 20, 24);
            AddLabel(tabIoT, "Bảng dữ liệu IoT:", 20, 72);
            AddLabel(tabIoT, "Machine ID:", 20, 116);
            AddLabel(tabIoT, "IoT Wait Timeout (ms):", 20, 160);
            AddLabel(tabIoT, "Time Margin Before (s):", 20, 204);
            AddLabel(tabIoT, "Time Margin After (s):", 20, 248);
            StyleTextBox(txtSqlConn);
            StyleTextBox(txtIoTTable);
            StyleTextBox(txtMachineId);

            AddLabel(tabState, "Debounce ROI (frames):", 20, 24);
            AddLabel(tabState, "Lost Track Timeout (ms):", 20, 72);
            AddLabel(tabState, "Thư mục lưu ảnh NG:", 20, 168);
            StyleTextBox(txtSnapshotDir);
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(200, 212, 228)
            };
            parent.Controls.Add(lbl);
        }

        private void StyleTextBox(TextBox tb)
        {
            tb.BackColor = Color.FromArgb(20, 24, 31);
            tb.ForeColor = Color.WhiteSmoke;
            tb.BorderStyle = BorderStyle.FixedSingle;
        }

        private void LoadSettings()
        {
            _settings = _controller.LoadSettings();

            txtModelPath.Text = _settings.ModelPath;
            numConf.Value = Math.Max(numConf.Minimum, Math.Min(numConf.Maximum, _settings.Confidence));
            numIou.Value = Math.Max(numIou.Minimum, Math.Min(numIou.Maximum, _settings.Iou));
            int pIdx = cboProvider.Items.IndexOf(_settings.Provider);
            cboProvider.SelectedIndex = pIdx >= 0 ? pIdx : 0;

            txtCam1Source.Text = _settings.CameraSource;
            numFps.Value = Math.Max(numFps.Minimum, Math.Min(numFps.Maximum, _settings.TargetFps));

            txtSqlConn.Text = _settings.SqlConnectionString;
            txtIoTTable.Text = _settings.IoTTableName;
            txtMachineId.Text = _settings.MachineId;
            numIoTTimeoutMs.Value = Math.Max(numIoTTimeoutMs.Minimum, Math.Min(numIoTTimeoutMs.Maximum, _settings.IoTWaitTimeoutMs));
            numMarginBeforeSec.Value = Math.Max(numMarginBeforeSec.Minimum, Math.Min(numMarginBeforeSec.Maximum, _settings.MarginBeforeSec));
            numMarginAfterSec.Value = Math.Max(numMarginAfterSec.Minimum, Math.Min(numMarginAfterSec.Maximum, _settings.MarginAfterSec));

            numDebounceFrames.Value = Math.Max(numDebounceFrames.Minimum, Math.Min(numDebounceFrames.Maximum, _settings.DebounceFrames));
            numLostTrackMs.Value = Math.Max(numLostTrackMs.Minimum, Math.Min(numLostTrackMs.Maximum, _settings.LostTrackTimeoutMs));
            chkSaveNgSnapshot.Checked = _settings.SaveNgSnapshot;
            txtSnapshotDir.Text = _settings.SnapshotDir;
        }

        private void btnBrowseModel_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "ONNX Model|*.onnx|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtModelPath.Text = ofd.FileName;
                }
            }
        }

        private async void btnTestSql_Click(object sender, EventArgs e)
        {
            btnTestSql.Enabled = false;
            btnTestSql.Text = "Testing...";
            try
            {
                var result = await _controller.TestSqlConnectionAsync(txtSqlConn.Text.Trim(), txtIoTTable.Text.Trim());
                MessageBox.Show(
                    result.Message,
                    "SQL Connection Test",
                    MessageBoxButtons.OK,
                    result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                btnTestSql.Enabled = true;
                btnTestSql.Text = "Test Connection";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _settings.ModelPath = txtModelPath.Text.Trim();
            _settings.Confidence = numConf.Value;
            _settings.Iou = numIou.Value;
            _settings.Provider = Convert.ToString(cboProvider.SelectedItem);

            _settings.CameraSource = txtCam1Source.Text.Trim();
            _settings.TargetFps = (int)numFps.Value;

            _settings.SqlConnectionString = txtSqlConn.Text.Trim();
            _settings.IoTTableName = txtIoTTable.Text.Trim();
            _settings.MachineId = txtMachineId.Text.Trim();
            _settings.IoTWaitTimeoutMs = (int)numIoTTimeoutMs.Value;
            _settings.MarginBeforeSec = (int)numMarginBeforeSec.Value;
            _settings.MarginAfterSec = (int)numMarginAfterSec.Value;

            _settings.DebounceFrames = (int)numDebounceFrames.Value;
            _settings.LostTrackTimeoutMs = (int)numLostTrackMs.Value;
            _settings.SaveNgSnapshot = chkSaveNgSnapshot.Checked;
            _settings.SnapshotDir = txtSnapshotDir.Text.Trim();

            _controller.SaveSettings(_settings);

            MessageBox.Show("Đã lưu cấu hình hệ thống!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
