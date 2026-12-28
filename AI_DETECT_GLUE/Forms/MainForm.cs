using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AI_DETECT_GLUE.Controllers;
using AI_DETECT_GLUE.Helpers;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Forms
{
    public partial class MainForm : Form
    {
        private readonly Timer _clockTimer;
        private readonly MainInspectionController _controller;

        public MainForm()
        {
            InitializeComponent();
            SetupCycleAndStatPanels();

            _controller = new MainInspectionController();
            _controller.FrameReceived += Controller_FrameReceived;
            _controller.CameraError += Controller_CameraError;
            _controller.CycleCompleted += Controller_CycleCompleted;

            _clockTimer = new Timer { Interval = 1000 };
            _clockTimer.Tick += (s, e) => lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            _clockTimer.Start();

            this.FormClosing += (s, e) =>
            {
                _controller.Dispose();
                _clockTimer.Stop();
            };

            LoadRecentCycles();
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
            tsslCam1.Text = $"Camera ({_controller.Settings.CameraSource}): Disconnected  |";
            tsslSql.Text = $"SQL ({_controller.Settings.IoTTableName}): Ready  |";
            tsslModel.Text = "YOLO: " + (_controller.IsModelLoaded ? "Loaded" : "Not Loaded") + "  |";
            tsslFps.Text = "FPS: 0.0";
        }

        private void Controller_FrameReceived(Bitmap frame, double fps)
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

                    tsslCam1.Text = $"Camera ({_controller.Settings.CameraSource}): Connected  |";
                    tsslModel.Text = "YOLO: " + (_controller.IsModelLoaded ? "Loaded" : "Not Loaded") + "  |";
                    tsslFps.Text = $"FPS: {fps:0.0}";

                    switch (_controller.CurrentState)
                    {
                        case CycleState.Idle:
                            lblCycleStateValue.Text = "IDLE (Đang giám sát)";
                            break;
                        case CycleState.Started:
                            lblCycleStateValue.Text = "STARTED (Model rời LEFT)";
                            break;
                        case CycleState.InMachine:
                            lblCycleStateValue.Text = "IN_MACHINE (Đã vào cửa máy)";
                            break;
                        case CycleState.WaitIoTVerify:
                            lblCycleStateValue.Text = "WAIT_IOT_VERIFY";
                            break;
                        case CycleState.Stopped:
                            lblCycleStateValue.Text = "STOPPED";
                            break;
                    }
                }));
            }
            catch
            {
                frame.Dispose();
            }
        }

        private void Controller_CycleCompleted(CycleRecord record)
        {
            if (IsDisposed || !IsHandleCreated) return;

            BeginInvoke((Action)(() =>
            {
                lblCycleStateValue.Text = record.ResultDisplayText;
                lblTStartValue.Text = record.TStart.ToString("HH:mm:ss.fff");
                lblTEndValue.Text = record.TEnd.ToString("HH:mm:ss.fff");
                lblInMachineValue.Text = record.InMachine == EvidenceStatus.Yes ? "CÓ (Camera)" :
                    (record.InMachine == EvidenceStatus.No ? "KHÔNG" : "CHƯA RÕ");
                lblUvIoTValue.Text = record.UvCompleted == EvidenceStatus.Yes ? "HOÀN THÀNH" :
                    (record.UvCompleted == EvidenceStatus.No ? "KHÔNG" : "CHƯA RÕ");
                LoadRecentCycles();
            }));
        }

        private void Controller_CameraError(string message)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)(() =>
            {
                StopMonitoring();
                MessageBox.Show(message, "Lỗi Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }));
        }

        private void LoadRecentCycles()
        {
            lblClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            dgvRecentCycles.Rows.Clear();

            foreach (var r in _controller.GetRecentCycles())
            {
                dgvRecentCycles.Rows.Add(
                    r.TEnd.ToString("HH:mm:ss"),
                    r.CycleId,
                    r.InMachine == EvidenceStatus.Yes ? "Có" : (r.InMachine == EvidenceStatus.No ? "Không" : "Chưa rõ"),
                    r.UvCompleted == EvidenceStatus.Yes ? "Hoàn thành" : "Không",
                    r.ResultDisplayText);
            }
            StyleRecentGridRows();
        }

        private void StyleRecentGridRows()
        {
            foreach (DataGridViewRow row in dgvRecentCycles.Rows)
            {
                var result = Convert.ToString(row.Cells["colResult"].Value);
                if (result == "OK")
                    row.Cells["colResult"].Style.ForeColor = Color.FromArgb(46, 204, 113);
                else if (result != null && result.StartsWith("NG"))
                    row.Cells["colResult"].Style.ForeColor = Color.FromArgb(231, 76, 60);
                else
                    row.Cells["colResult"].Style.ForeColor = Color.FromArgb(241, 196, 15);

                row.Cells["colResult"].Style.Font = new Font(dgvRecentCycles.Font, FontStyle.Bold);
            }
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!_controller.IsRunning) StartMonitoring();
            else StopMonitoring();
        }

        private void StartMonitoring()
        {
            _controller.Start();
            btnStartStop.Text = "■ STOP";
            btnStartStop.BackColor = Color.FromArgb(192, 57, 43);
            lblSystemStatus.Text = "● RUNNING";
            lblSystemStatus.ForeColor = Color.FromArgb(46, 204, 113);
            lblCycleStateValue.Text = "IDLE (Đang giám sát)";
            tsslCam1.Text = $"Camera ({_controller.Settings.CameraSource}): Connecting...  |";
        }

        private void StopMonitoring()
        {
            _controller.Stop();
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
                _controller.ReloadConfigs();
                picCam1.Invalidate();
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (var form = new SettingsForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _controller.ReloadConfigs();
                    if (!_controller.IsRunning) UpdateStatusBarIdle();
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
            var roi = _controller?.RoiConfig;
            if (roi == null) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = picCam1.Width;
            int h = picCam1.Height;
            if (w <= 0 || h <= 0) return;

            RoiGeometryHelper.DrawPolygonRoi(g, "ROI_LEFT (Lấy model)", roi.RoiLeft, w, h, Color.FromArgb(52, 152, 219));
            RoiGeometryHelper.DrawPolygonRoi(g, "ROI_MACHINE (Cửa máy)", roi.RoiMachine, w, h, Color.FromArgb(241, 196, 15));
            RoiGeometryHelper.DrawPolygonRoi(g, "ROI_RIGHT (Light Guide)", roi.RoiRight, w, h, Color.FromArgb(46, 204, 113));

            foreach (var detection in _controller.Detections)
            {
                float x = detection.Bounds.X * w / Math.Max(1, picCam1.Image?.Width ?? w);
                float y = detection.Bounds.Y * h / Math.Max(1, picCam1.Image?.Height ?? h);
                float boxWidth = detection.Bounds.Width * w / Math.Max(1, picCam1.Image?.Width ?? w);
                float boxHeight = detection.Bounds.Height * h / Math.Max(1, picCam1.Image?.Height ?? h);

                Color boxColor = detection.Label == "model" ? Color.FromArgb(46, 204, 113) :
                    (detection.Label == "hand" ? Color.FromArgb(52, 152, 219) : Color.FromArgb(241, 196, 15));

                using (var pen = new Pen(boxColor, 2f))
                using (var brush = new SolidBrush(Color.FromArgb(220, Color.Black)))
                using (var font = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                {
                    g.DrawRectangle(pen, x, y, boxWidth, boxHeight);
                    string text = $"{detection.Label} {detection.Confidence:P0}";
                    var textSize = g.MeasureString(text, font);
                    g.FillRectangle(brush, x, Math.Max(0, y - textSize.Height), textSize.Width + 6, textSize.Height);
                    g.DrawString(text, font, Brushes.White, x + 3, Math.Max(0, y - textSize.Height));
                }
            }
        }
    }
}
