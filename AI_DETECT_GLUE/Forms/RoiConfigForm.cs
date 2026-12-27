using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AI_DETECT_GLUE.Controllers;
using AI_DETECT_GLUE.Helpers;
using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Forms
{
    public partial class RoiConfigForm : Form
    {
        private readonly RoiConfigController _controller;
        private readonly RoiConfigData _normData;
        private string _activeRoiKey = "ROI_MACHINE";
        private Image _backgroundImage = null;

        private int _dragPointIndex = -1;
        private int _hoverPointIndex = -1;
        private bool _isDirty = false;
        private const int HitRadiusPx = 10;

        public RoiConfigForm(Image currentCameraFrame = null)
        {
            _controller = new RoiConfigController();
            _normData = _controller.LoadRoi();

            InitializeComponent();
            cboCamera.SelectedIndex = 0;
            rbRoiMachine.Checked = true;

            if (currentCameraFrame != null)
            {
                _backgroundImage = (Image)currentCameraFrame.Clone();
            }

            this.Load += (s, e) =>
            {
                UpdatePointsList();
                picCanvas.Invalidate();
            };

            this.lstPoints.SelectedIndexChanged += (s, e) => picCanvas.Invalidate();
            this.FormClosing += (s, e) =>
            {
                if (_isDirty)
                {
                    _controller.SaveRoi(_normData);
                    _isDirty = false;
                }
            };
        }

        private List<NormalizedPoint> GetActiveNormList()
        {
            if (_normData == null) return new List<NormalizedPoint>();
            switch (_activeRoiKey)
            {
                case "ROI_LEFT": return _normData.RoiLeft;
                case "ROI_RIGHT": return _normData.RoiRight;
                default: return _normData.RoiMachine;
            }
        }

        private void RoiTypeChanged(object sender, EventArgs e)
        {
            _dragPointIndex = -1;
            _hoverPointIndex = -1;
            if (rbRoiLeft.Checked) _activeRoiKey = "ROI_LEFT";
            else if (rbRoiMachine.Checked) _activeRoiKey = "ROI_MACHINE";
            else if (rbRoiRight.Checked) _activeRoiKey = "ROI_RIGHT";

            UpdatePointsList();
            picCanvas.Invalidate();
        }

        private void UpdatePointsList()
        {
            lstPoints.Items.Clear();
            var pts = RoiGeometryHelper.ToPixelPoints(GetActiveNormList(), picCanvas.Width, picCanvas.Height);
            for (int i = 0; i < pts.Count; i++)
            {
                lstPoints.Items.Add($"#{i + 1}: ({pts[i].X}, {pts[i].Y})");
            }
        }

        private int FindHitPointIndex(Point location)
        {
            var pts = RoiGeometryHelper.ToPixelPoints(GetActiveNormList(), picCanvas.Width, picCanvas.Height);
            for (int i = 0; i < pts.Count; i++)
            {
                int dx = pts[i].X - location.X;
                int dy = pts[i].Y - location.Y;
                if (dx * dx + dy * dy <= HitRadiusPx * HitRadiusPx)
                {
                    return i;
                }
            }
            return -1;
        }

        private void picCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (picCanvas.Width <= 0 || picCanvas.Height <= 0) return;

            var list = GetActiveNormList();
            int hitIdx = FindHitPointIndex(e.Location);

            if (e.Button == MouseButtons.Left)
            {
                if (hitIdx >= 0)
                {
                    _dragPointIndex = hitIdx;
                    if (hitIdx < lstPoints.Items.Count) lstPoints.SelectedIndex = hitIdx;
                }
                else
                {
                    list.Add(RoiGeometryHelper.ToNormalizedPoint(e.Location, picCanvas.Width, picCanvas.Height));
                    _isDirty = true;
                    UpdatePointsList();
                    if (lstPoints.Items.Count > 0) lstPoints.SelectedIndex = lstPoints.Items.Count - 1;
                    picCanvas.Invalidate();
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (hitIdx >= 0)
                {
                    list.RemoveAt(hitIdx);
                    _isDirty = true;
                    UpdatePointsList();
                    picCanvas.Invalidate();
                }
                else if (list.Count > 0)
                {
                    list.RemoveAt(list.Count - 1);
                    _isDirty = true;
                    UpdatePointsList();
                    picCanvas.Invalidate();
                }
            }
        }

        private void picCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (picCanvas.Width <= 0 || picCanvas.Height <= 0) return;

            if (_dragPointIndex >= 0 && e.Button == MouseButtons.Left)
            {
                var list = GetActiveNormList();
                if (_dragPointIndex < list.Count)
                {
                    list[_dragPointIndex] = RoiGeometryHelper.ToNormalizedPoint(e.Location, picCanvas.Width, picCanvas.Height);
                    _isDirty = true;
                    int sel = _dragPointIndex;
                    UpdatePointsList();
                    if (sel < lstPoints.Items.Count) lstPoints.SelectedIndex = sel;
                    picCanvas.Invalidate();
                }
                return;
            }

            int hover = FindHitPointIndex(e.Location);
            if (hover != _hoverPointIndex)
            {
                _hoverPointIndex = hover;
                picCanvas.Cursor = _hoverPointIndex >= 0 ? Cursors.SizeAll : Cursors.Cross;
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (_dragPointIndex >= 0)
            {
                _dragPointIndex = -1;
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_backgroundImage != null)
            {
                g.DrawImage(_backgroundImage, 0, 0, picCanvas.Width, picCanvas.Height);
            }

            int w = picCanvas.Width;
            int h = picCanvas.Height;
            int highlightIdx = _hoverPointIndex >= 0 ? _hoverPointIndex : lstPoints.SelectedIndex;

            RoiGeometryHelper.DrawPolygonRoi(g, "ROI_LEFT", _normData.RoiLeft, w, h,
                Color.FromArgb(52, 152, 219), _activeRoiKey == "ROI_LEFT", highlightIdx, true);
            RoiGeometryHelper.DrawPolygonRoi(g, "ROI_MACHINE", _normData.RoiMachine, w, h,
                Color.FromArgb(241, 196, 15), _activeRoiKey == "ROI_MACHINE", highlightIdx, true);
            RoiGeometryHelper.DrawPolygonRoi(g, "ROI_RIGHT", _normData.RoiRight, w, h,
                Color.FromArgb(46, 204, 113), _activeRoiKey == "ROI_RIGHT", highlightIdx, true);
        }

        private void btnClearRoi_Click(object sender, EventArgs e)
        {
            GetActiveNormList().Clear();
            _isDirty = true;
            _dragPointIndex = -1;
            _hoverPointIndex = -1;
            UpdatePointsList();
            picCanvas.Invalidate();
        }

        private void btnUndoPoint_Click(object sender, EventArgs e)
        {
            var list = GetActiveNormList();
            int sel = lstPoints.SelectedIndex;
            if (sel >= 0 && sel < list.Count)
            {
                list.RemoveAt(sel);
                _isDirty = true;
            }
            else if (list.Count > 0)
            {
                list.RemoveAt(list.Count - 1);
                _isDirty = true;
            }
            UpdatePointsList();
            picCanvas.Invalidate();
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _backgroundImage?.Dispose();
                    _backgroundImage = Image.FromFile(ofd.FileName);
                    picCanvas.Invalidate();
                }
            }
        }

        private void btnCaptureCam_Click(object sender, EventArgs e)
        {
            var bmp = _controller.CaptureCameraFrame(out string camSource);
            if (bmp == null)
            {
                MessageBox.Show(
                    $"Không chụp được ảnh từ Camera ({camSource}). Nếu Camera đang chạy ở màn hình chính, hãy dùng ảnh hiện tại hoặc kiểm tra Camera Source.",
                    "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _backgroundImage?.Dispose();
            _backgroundImage = bmp;
            picCanvas.Invalidate();
        }

        private void btnSaveJson_Click(object sender, EventArgs e)
        {
            _controller.SaveRoi(_normData);
            _isDirty = false;
            MessageBox.Show(
                $"Đã lưu cấu hình ROI thành công vào:\n{_controller.RoiFilePath}",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
