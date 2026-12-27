using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AI_DETECT_GLUE.Services;

namespace AI_DETECT_GLUE.Forms
{
    public partial class MainForm : Form
    {
        private bool _isRunning = false;
        private readonly Timer _clockTimer;
        private readonly CameraService _cameraService;
        private RoiConfigData _roiConfig;
        private AppSettingsData _settings;

        public MainForm()
        {
            InitializeComponent();
            SetupCycleAndStatPanels();

            _settings = AppSettingsService.Load();
            _roiConfig = RoiConfigService.Load();
            _cameraService = new CameraService();
            _cameraService.FrameReceived += CameraService_FrameReceived;
            _cameraService.CameraError += CameraService_CameraError;

            _clockTimer = new Timer();
            _clockTimer.Interval = 1000;
            _clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            };
            _clockTimer.Start();

            this.FormClosing += (s, e) =>
            {
                _cameraService.Dispose();
                _clockTimer.Stop();
            };

            LoadSampleData();
            UpdateStatusBarIdle();
        }

        private void SetupCycleAndStatPanels()
        {
            AddCycleRow(lblCycleStateTitle, "Trạng thái:", lblCycleStateValue, "STOPPED", 26, Color.Gold);
            AddCycleRow(lblTStartTitle, "T_Start (Rời LEFT):", lblTStartValue, "20:51:04.210", 52, Color.White);
            AddCycleRow(lblTEndTitle, "T_End (Qua RIGHT):", lblTEndValue, "20:51:12.085", 78, Color.White);
            AddCycleRow(lblInMachineTitle, "Model vào máy:", lblInMachineValue, "CÓ (Camera)", 104, Color.FromArgb(46, 204, 113));
            AddCycleRow(lblUvIoTTitle, "Tín hiệu UV (LINE_4):", lblUvIoTValue, "HOÀN THÀNH", 130, Color.FromArgb(46, 204, 113));

            tlpStats.Controls.Add(CreateStatTile("TOTAL", "104", lblTotalVal, Color.White), 0, 0);
            tlpStats.Controls.Add(CreateStatTile("OK", "98", lblOkVal, Color.FromArgb(46, 204, 113)), 1, 0);
            tlpStats.Controls.Add(CreateStatTile("YIELD", "94.2%", lblYieldVal, Color.DeepSkyBlue), 2, 0);
            tlpStats.Controls.Add(CreateStatTile("NG1 (Skip)", "2", lblNg1Val, Color.FromArgb(231, 76, 60)), 0, 1);
            tlpStats.Controls.Add(CreateStatTile("NG2 (No UV)", "3", lblNg2Val, Color.FromArgb(230, 126, 34)), 1, 1);
            tlpStats.Controls.Add(CreateStatTile("UNKNOWN", "1", lblUnknownVal, Color.FromArgb(241, 196, 15)), 2, 1);
        }

        private void AddCycleRow(Label lblKey, string keyText, Label lblVal, string valText, int top, Color valColor)
        {
            lblKey.Text = keyText;
            lblKey.ForeColor = Color.FromArgb(170, 182, 200);
            lblKey.AutoSize = true;
            lblKey.Location = new Point(12, top);

            lblVal.Text = valText;
            lblVal.ForeColor = valColor;
            lblVal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblVal.AutoSize = true;
            lblVal.Location = new Point(165, top);

            grpCycleInfo.Controls.Add(lblKey);
            grpCycleInfo.Controls.Add(lblVal);
        }

        private Panel CreateStatTile(string title, string value, Label valueLabel, Color accent)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(32, 37, 48),
                Margin = new Padding(3)
            };
            var lblT = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 18,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(165, 178, 196),
                TextAlign = ContentAlignment.BottomCenter
            };
            valueLabel.Text = value;
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            valueLabel.ForeColor = accent;
            valueLabel.TextAlign = ContentAlignment.MiddleCenter;

            pnl.Controls.Add(valueLabel);
            pnl.Controls.Add(lblT);
            return pnl;
        }

        private void UpdateStatusBarIdle()
        {
            tsslCam1.Text = $"Camera ({_settings.CameraSource}): Disconnected  |";
            tsslSql.Text = $"SQL ({_settings.IoTTableName}): Ready  |";
            tsslFps.Text = "FPS: 0.0";
        }

        private void CameraService_FrameReceived(Bitmap frame, double fps)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                frame.Dispose();
                return;
            }

            try
            {
                BeginInvoke((Action)(() =>
                {
                    if (IsDisposed)
                    {
                        frame.Dispose();
                        return;
                    }

                    var old = picCam1.Image;
                    picCam1.Image = frame;
                    old?.Dispose();

                    tsslCam1.Text = $"Camera ({_settings.CameraSource}): Connected  |";
                    tsslFps.Text = $"FPS: {fps:0.0}";
                }));
            }
            catch
            {
                frame.Dispose();
            }
        }

        private void CameraService_CameraError(string message)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)(() =>
            {
                StopMonitoring();
                MessageBox.Show(message, "Lỗi Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }));
        }

        private void LoadSampleData()
        {
            lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            dgvRecentCycles.Rows.Clear();
            dgvRecentCycles.Rows.Add("20:51:12", "CYC-0104", "Có", "Hoàn thành", "OK");
            dgvRecentCycles.Rows.Add("20:50:05", "CYC-0103", "Có", "Không", "NG2 - UV Not Run");
            dgvRecentCycles.Rows.Add("20:48:49", "CYC-0102", "Không", "Không", "NG1 - Skip Machine");
            dgvRecentCycles.Rows.Add("20:47:20", "CYC-0101", "Có", "Hoàn thành", "OK");

            StyleRecentGridRows();
        }

        private void StyleRecentGridRows()
        {
            foreach (DataGridViewRow row in dgvRecentCycles.Rows)
            {
                var result = Convert.ToString(row.Cells["colResult"].Value);
                if (result == "OK")
                {
                    row.Cells["colResult"].Style.ForeColor = Color.FromArgb(46, 204, 113);
                    row.Cells["colResult"].Style.Font = new Font(dgvRecentCycles.Font, FontStyle.Bold);
                }
                else if (result != null && result.StartsWith("NG"))
                {
                    row.Cells["colResult"].Style.ForeColor = Color.FromArgb(231, 76, 60);
                    row.Cells["colResult"].Style.Font = new Font(dgvRecentCycles.Font, FontStyle.Bold);
                }
                else
                {
                    row.Cells["colResult"].Style.ForeColor = Color.FromArgb(241, 196, 15);
                    row.Cells["colResult"].Style.Font = new Font(dgvRecentCycles.Font, FontStyle.Bold);
                }
            }
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!_isRunning)
            {
                StartMonitoring();
            }
            else
            {
                StopMonitoring();
            }
        }

        private void StartMonitoring()
        {
            _settings = AppSettingsService.Load();
            _roiConfig = RoiConfigService.Load();

            _isRunning = true;
            btnStartStop.Text = "■ STOP";
            btnStartStop.BackColor = Color.FromArgb(192, 57, 43);
            lblSystemStatus.Text = "● RUNNING";
            lblSystemStatus.ForeColor = Color.FromArgb(46, 204, 113);
            lblCycleStateValue.Text = "IDLE (Đang giám sát)";
            tsslCam1.Text = $"Camera ({_settings.CameraSource}): Connecting...  |";

            _cameraService.Start(_settings.CameraSource, _settings.TargetFps);
        }

        private void StopMonitoring()
        {
            _cameraService.Stop();
            _isRunning = false;
            btnStartStop.Text = "▶ START";
            btnStartStop.BackColor = Color.FromArgb(39, 174, 96);
            lblSystemStatus.Text = "● STOPPED";
            lblSystemStatus.ForeColor = Color.FromArgb(231, 76, 60);
            lblCycleStateValue.Text = "STOPPED";
            UpdateStatusBarIdle();
        }

        private void btnRoiConfig_Click(object sender, EventArgs e)
        {
            using (var form = new RoiConfigForm(picCam1.Image))
            {
                form.ShowDialog(this);
                _roiConfig = RoiConfigService.Load();
                picCam1.Invalidate();
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (var form = new SettingsForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _settings = AppSettingsService.Load();
                    if (!_isRunning)
                    {
                        UpdateStatusBarIdle();
                    }
                }
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            using (var form = new HistoryForm())
            {
                form.ShowDialog(this);
            }
        }

        private void picCam1_Paint(object sender, PaintEventArgs e)
        {
            if (_roiConfig == null) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = picCam1.Width;
            int h = picCam1.Height;
            if (w <= 0 || h <= 0) return;

            DrawRoiPolygon(g, "ROI_LEFT (Lấy model)", _roiConfig.RoiLeft, w, h, Color.FromArgb(52, 152, 219));
            DrawRoiPolygon(g, "ROI_MACHINE (Cửa máy)", _roiConfig.RoiMachine, w, h, Color.FromArgb(241, 196, 15));
            DrawRoiPolygon(g, "ROI_RIGHT (Light Guide)", _roiConfig.RoiRight, w, h, Color.FromArgb(46, 204, 113));
        }

        private void DrawRoiPolygon(Graphics g, string label, List<NormalizedPoint> normPts, int w, int h, Color color)
        {
            var pts = RoiConfigService.ToPixelPoints(normPts, w, h);
            if (pts.Count < 2) return;

            using (var pen = new Pen(color, 2.2f))
            using (var fillBrush = new SolidBrush(Color.FromArgb(30, color)))
            using (var brush = new SolidBrush(color))
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                if (pts.Count >= 3)
                {
                    g.FillPolygon(fillBrush, pts.ToArray());
                    g.DrawPolygon(pen, pts.ToArray());
                }
                else
                {
                    g.DrawLine(pen, pts[0], pts[1]);
                }
                g.DrawString(label, font, brush, pts[0].X + 4, Math.Max(4, pts[0].Y - 20));
            }
        }

        private void grpCycleInfo_Enter(object sender, EventArgs e)
        {

        }
    }
}
