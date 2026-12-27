using System.Drawing;
using System.Windows.Forms;

namespace AI_DETECT_GLUE.Forms
{
    partial class RoiConfigForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Panel pnlLeftCanvas;
        private PictureBox picCanvas;
        private Panel pnlRightTools;
        private Panel pnlTopTools;
        private Panel pnlBottomButtons;
        private Label lblCamSelect;
        private ComboBox cboCamera;
        private Button btnLoadImage;
        private Button btnCaptureCam;
        private GroupBox grpRoiType;
        private RadioButton rbRoiLeft;
        private RadioButton rbRoiMachine;
        private RadioButton rbRoiRight;
        private Label lblHint;
        private Label lblPointsTitle;
        private ListBox lstPoints;
        private Button btnUndoPoint;
        private Button btnClearRoi;
        private Button btnSaveJson;
        private Button btnClose;

        private void InitializeComponent()
        {
            this.pnlLeftCanvas = new System.Windows.Forms.Panel();
            this.picCanvas = new System.Windows.Forms.PictureBox();
            this.pnlRightTools = new System.Windows.Forms.Panel();
            this.lstPoints = new System.Windows.Forms.ListBox();
            this.pnlBottomButtons = new System.Windows.Forms.Panel();
            this.btnUndoPoint = new System.Windows.Forms.Button();
            this.btnClearRoi = new System.Windows.Forms.Button();
            this.btnSaveJson = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlTopTools = new System.Windows.Forms.Panel();
            this.lblCamSelect = new System.Windows.Forms.Label();
            this.cboCamera = new System.Windows.Forms.ComboBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnCaptureCam = new System.Windows.Forms.Button();
            this.grpRoiType = new System.Windows.Forms.GroupBox();
            this.rbRoiLeft = new System.Windows.Forms.RadioButton();
            this.rbRoiMachine = new System.Windows.Forms.RadioButton();
            this.rbRoiRight = new System.Windows.Forms.RadioButton();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblPointsTitle = new System.Windows.Forms.Label();
            this.pnlLeftCanvas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).BeginInit();
            this.pnlRightTools.SuspendLayout();
            this.pnlBottomButtons.SuspendLayout();
            this.pnlTopTools.SuspendLayout();
            this.grpRoiType.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeftCanvas
            // 
            this.pnlLeftCanvas.Controls.Add(this.picCanvas);
            this.pnlLeftCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftCanvas.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftCanvas.Name = "pnlLeftCanvas";
            this.pnlLeftCanvas.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeftCanvas.Size = new System.Drawing.Size(862, 633);
            this.pnlLeftCanvas.TabIndex = 0;
            // 
            // picCanvas
            // 
            this.picCanvas.BackColor = System.Drawing.Color.Black;
            this.picCanvas.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCanvas.Location = new System.Drawing.Point(10, 10);
            this.picCanvas.Name = "picCanvas";
            this.picCanvas.Size = new System.Drawing.Size(842, 613);
            this.picCanvas.TabIndex = 0;
            this.picCanvas.TabStop = false;
            this.picCanvas.Click += new System.EventHandler(this.picCanvas_Click);
            this.picCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.picCanvas_Paint);
            this.picCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseDown);
            this.picCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseMove);
            this.picCanvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseUp);
            // 
            // pnlRightTools
            // 
            this.pnlRightTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(37)))), ((int)(((byte)(48)))));
            this.pnlRightTools.Controls.Add(this.lstPoints);
            this.pnlRightTools.Controls.Add(this.pnlBottomButtons);
            this.pnlRightTools.Controls.Add(this.pnlTopTools);
            this.pnlRightTools.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRightTools.Location = new System.Drawing.Point(862, 0);
            this.pnlRightTools.Name = "pnlRightTools";
            this.pnlRightTools.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRightTools.Size = new System.Drawing.Size(300, 633);
            this.pnlRightTools.TabIndex = 1;
            // 
            // lstPoints
            // 
            this.lstPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(31)))));
            this.lstPoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstPoints.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lstPoints.ItemHeight = 21;
            this.lstPoints.Location = new System.Drawing.Point(12, 320);
            this.lstPoints.Name = "lstPoints";
            this.lstPoints.Size = new System.Drawing.Size(276, 205);
            this.lstPoints.TabIndex = 0;
            // 
            // pnlBottomButtons
            // 
            this.pnlBottomButtons.Controls.Add(this.btnUndoPoint);
            this.pnlBottomButtons.Controls.Add(this.btnClearRoi);
            this.pnlBottomButtons.Controls.Add(this.btnSaveJson);
            this.pnlBottomButtons.Controls.Add(this.btnClose);
            this.pnlBottomButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomButtons.Location = new System.Drawing.Point(12, 525);
            this.pnlBottomButtons.Name = "pnlBottomButtons";
            this.pnlBottomButtons.Size = new System.Drawing.Size(276, 96);
            this.pnlBottomButtons.TabIndex = 1;
            // 
            // btnUndoPoint
            // 
            this.btnUndoPoint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(62)))), ((int)(((byte)(78)))));
            this.btnUndoPoint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndoPoint.Location = new System.Drawing.Point(2, 8);
            this.btnUndoPoint.Name = "btnUndoPoint";
            this.btnUndoPoint.Size = new System.Drawing.Size(132, 34);
            this.btnUndoPoint.TabIndex = 0;
            this.btnUndoPoint.Text = "↩ Xóa điểm";
            this.btnUndoPoint.UseVisualStyleBackColor = false;
            this.btnUndoPoint.Click += new System.EventHandler(this.btnUndoPoint_Click);
            // 
            // btnClearRoi
            // 
            this.btnClearRoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(43)))), ((int)(((byte)(33)))));
            this.btnClearRoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearRoi.Location = new System.Drawing.Point(142, 8);
            this.btnClearRoi.Name = "btnClearRoi";
            this.btnClearRoi.Size = new System.Drawing.Size(132, 34);
            this.btnClearRoi.TabIndex = 1;
            this.btnClearRoi.Text = "🗑 Xóa ROI này";
            this.btnClearRoi.UseVisualStyleBackColor = false;
            this.btnClearRoi.Click += new System.EventHandler(this.btnClearRoi_Click);
            // 
            // btnSaveJson
            // 
            this.btnSaveJson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSaveJson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveJson.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveJson.Location = new System.Drawing.Point(2, 50);
            this.btnSaveJson.Name = "btnSaveJson";
            this.btnSaveJson.Size = new System.Drawing.Size(132, 38);
            this.btnSaveJson.TabIndex = 2;
            this.btnSaveJson.Text = "💾 Lưu & Áp dụng";
            this.btnSaveJson.UseVisualStyleBackColor = false;
            this.btnSaveJson.Click += new System.EventHandler(this.btnSaveJson_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(68)))), ((int)(((byte)(84)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(142, 50);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(132, 38);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlTopTools
            // 
            this.pnlTopTools.Controls.Add(this.lblCamSelect);
            this.pnlTopTools.Controls.Add(this.cboCamera);
            this.pnlTopTools.Controls.Add(this.btnLoadImage);
            this.pnlTopTools.Controls.Add(this.btnCaptureCam);
            this.pnlTopTools.Controls.Add(this.grpRoiType);
            this.pnlTopTools.Controls.Add(this.lblHint);
            this.pnlTopTools.Controls.Add(this.lblPointsTitle);
            this.pnlTopTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopTools.Location = new System.Drawing.Point(12, 12);
            this.pnlTopTools.Name = "pnlTopTools";
            this.pnlTopTools.Size = new System.Drawing.Size(276, 308);
            this.pnlTopTools.TabIndex = 2;
            // 
            // lblCamSelect
            // 
            this.lblCamSelect.AutoSize = true;
            this.lblCamSelect.Location = new System.Drawing.Point(2, 2);
            this.lblCamSelect.Name = "lblCamSelect";
            this.lblCamSelect.Size = new System.Drawing.Size(108, 21);
            this.lblCamSelect.TabIndex = 0;
            this.lblCamSelect.Text = "Chọn Camera:";
            // 
            // cboCamera
            // 
            this.cboCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCamera.Items.AddRange(new object[] {
            "Camera 1 (Overview ~60°)"});
            this.cboCamera.Location = new System.Drawing.Point(2, 26);
            this.cboCamera.Name = "cboCamera";
            this.cboCamera.Size = new System.Drawing.Size(272, 29);
            this.cboCamera.TabIndex = 1;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(56)))), ((int)(((byte)(70)))));
            this.btnLoadImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadImage.Location = new System.Drawing.Point(2, 64);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(132, 34);
            this.btnLoadImage.TabIndex = 2;
            this.btnLoadImage.Text = "📂 Tải ảnh mẫu";
            this.btnLoadImage.UseVisualStyleBackColor = false;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnCaptureCam
            // 
            this.btnCaptureCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnCaptureCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaptureCam.Location = new System.Drawing.Point(142, 64);
            this.btnCaptureCam.Name = "btnCaptureCam";
            this.btnCaptureCam.Size = new System.Drawing.Size(132, 34);
            this.btnCaptureCam.TabIndex = 3;
            this.btnCaptureCam.Text = "📷 Chụp Camera";
            this.btnCaptureCam.UseVisualStyleBackColor = false;
            this.btnCaptureCam.Click += new System.EventHandler(this.btnCaptureCam_Click);
            // 
            // grpRoiType
            // 
            this.grpRoiType.Controls.Add(this.rbRoiLeft);
            this.grpRoiType.Controls.Add(this.rbRoiMachine);
            this.grpRoiType.Controls.Add(this.rbRoiRight);
            this.grpRoiType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(225)))));
            this.grpRoiType.Location = new System.Drawing.Point(2, 110);
            this.grpRoiType.Name = "grpRoiType";
            this.grpRoiType.Size = new System.Drawing.Size(272, 112);
            this.grpRoiType.TabIndex = 4;
            this.grpRoiType.TabStop = false;
            this.grpRoiType.Text = "Chọn vùng ROI cần vẽ";
            // 
            // rbRoiLeft
            // 
            this.rbRoiLeft.AutoSize = true;
            this.rbRoiLeft.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.rbRoiLeft.Location = new System.Drawing.Point(12, 24);
            this.rbRoiLeft.Name = "rbRoiLeft";
            this.rbRoiLeft.Size = new System.Drawing.Size(237, 25);
            this.rbRoiLeft.TabIndex = 0;
            this.rbRoiLeft.Text = "ROI_LEFT (Khu vực lấy model)";
            this.rbRoiLeft.CheckedChanged += new System.EventHandler(this.RoiTypeChanged);
            // 
            // rbRoiMachine
            // 
            this.rbRoiMachine.AutoSize = true;
            this.rbRoiMachine.ForeColor = System.Drawing.Color.Gold;
            this.rbRoiMachine.Location = new System.Drawing.Point(12, 52);
            this.rbRoiMachine.Name = "rbRoiMachine";
            this.rbRoiMachine.Size = new System.Drawing.Size(273, 25);
            this.rbRoiMachine.TabIndex = 1;
            this.rbRoiMachine.Text = "ROI_MACHINE (Cửa máy - Đa giác)";
            this.rbRoiMachine.CheckedChanged += new System.EventHandler(this.RoiTypeChanged);
            // 
            // rbRoiRight
            // 
            this.rbRoiRight.AutoSize = true;
            this.rbRoiRight.ForeColor = System.Drawing.Color.LightGreen;
            this.rbRoiRight.Location = new System.Drawing.Point(12, 80);
            this.rbRoiRight.Name = "rbRoiRight";
            this.rbRoiRight.Size = new System.Drawing.Size(259, 25);
            this.rbRoiRight.TabIndex = 2;
            this.rbRoiRight.Text = "ROI_RIGHT (Chuyển Light Guide)";
            this.rbRoiRight.CheckedChanged += new System.EventHandler(this.RoiTypeChanged);
            // 
            // lblHint
            // 
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(178)))), ((int)(((byte)(196)))));
            this.lblHint.Location = new System.Drawing.Point(2, 230);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(272, 44);
            this.lblHint.TabIndex = 5;
            this.lblHint.Text = "Click trái: thêm điểm mới | Kéo-thả đỉnh: chỉnh vị trí | Click phải lên đỉnh: xóa" +
    " điểm đó.";
            // 
            // lblPointsTitle
            // 
            this.lblPointsTitle.AutoSize = true;
            this.lblPointsTitle.Location = new System.Drawing.Point(2, 282);
            this.lblPointsTitle.Name = "lblPointsTitle";
            this.lblPointsTitle.Size = new System.Drawing.Size(168, 21);
            this.lblPointsTitle.TabIndex = 6;
            this.lblPointsTitle.Text = "Danh sách tọa độ đỉnh:";
            // 
            // RoiConfigForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.ClientSize = new System.Drawing.Size(1162, 633);
            this.Controls.Add(this.pnlLeftCanvas);
            this.Controls.Add(this.pnlRightTools);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "RoiConfigForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cấu hình Vùng ROI Đa giác (ROI Config)";
            this.pnlLeftCanvas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).EndInit();
            this.pnlRightTools.ResumeLayout(false);
            this.pnlBottomButtons.ResumeLayout(false);
            this.pnlTopTools.ResumeLayout(false);
            this.pnlTopTools.PerformLayout();
            this.grpRoiType.ResumeLayout(false);
            this.grpRoiType.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
