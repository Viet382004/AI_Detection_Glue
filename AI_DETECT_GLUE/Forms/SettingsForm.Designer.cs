using System.Drawing;
using System.Windows.Forms;

namespace AI_DETECT_GLUE.Forms
{
    partial class SettingsForm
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

        private TabControl tabMain;
        private TabPage tabAi;
        private TabPage tabCamera;
        private TabPage tabIoT;
        private TabPage tabState;

        private TextBox txtModelPath;
        private Button btnBrowseModel;
        private NumericUpDown numConf;
        private NumericUpDown numIou;
        private ComboBox cboProvider;

        private TextBox txtCam1Source;
        private NumericUpDown numFps;

        private TextBox txtSqlConn;
        private TextBox txtIoTTable;
        private TextBox txtMachineId;
        private NumericUpDown numIoTTimeoutMs;
        private NumericUpDown numMarginBeforeSec;
        private NumericUpDown numMarginAfterSec;
        private Button btnTestSql;

        private NumericUpDown numDebounceFrames;
        private NumericUpDown numLostTrackMs;
        private CheckBox chkSaveNgSnapshot;
        private TextBox txtSnapshotDir;

        private Panel pnlBottom;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            this.tabMain = new TabControl();
            this.tabAi = new TabPage();
            this.tabCamera = new TabPage();
            this.tabIoT = new TabPage();
            this.tabState = new TabPage();

            this.txtModelPath = new TextBox();
            this.btnBrowseModel = new Button();
            this.numConf = new NumericUpDown();
            this.numIou = new NumericUpDown();
            this.cboProvider = new ComboBox();

            this.txtCam1Source = new TextBox();
            this.numFps = new NumericUpDown();

            this.txtSqlConn = new TextBox();
            this.txtIoTTable = new TextBox();
            this.txtMachineId = new TextBox();
            this.numIoTTimeoutMs = new NumericUpDown();
            this.numMarginBeforeSec = new NumericUpDown();
            this.numMarginAfterSec = new NumericUpDown();
            this.btnTestSql = new Button();

            this.numDebounceFrames = new NumericUpDown();
            this.numLostTrackMs = new NumericUpDown();
            this.chkSaveNgSnapshot = new CheckBox();
            this.txtSnapshotDir = new TextBox();

            this.pnlBottom = new Panel();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            this.Text = "Cài đặt Hệ thống (AI, Camera, IoT & State Machine)";
            this.Size = new Size(720, 480);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(24, 28, 36);
            this.ForeColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9.5F);

            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Padding = new Point(12, 6);

            // Tab 1: AI
            this.tabAi.Text = "AI Model (YOLO ONNX)";
            this.tabAi.BackColor = Color.FromArgb(30, 35, 44);
            this.tabAi.Padding = new Padding(16);

            this.txtModelPath.Location = new Point(210, 21);
            this.txtModelPath.Size = new Size(360, 26);
            this.txtModelPath.Text = @"models\op1_model_detect.onnx";

            this.btnBrowseModel.Text = "Chọn file...";
            this.btnBrowseModel.Location = new Point(578, 20);
            this.btnBrowseModel.Size = new Size(92, 28);
            this.btnBrowseModel.FlatStyle = FlatStyle.Flat;
            this.btnBrowseModel.BackColor = Color.FromArgb(52, 62, 78);
            this.btnBrowseModel.Click += new System.EventHandler(this.btnBrowseModel_Click);

            this.numConf.Location = new Point(210, 69);
            this.numConf.DecimalPlaces = 2;
            this.numConf.Increment = 0.05M;
            this.numConf.Minimum = 0.1M;
            this.numConf.Maximum = 0.99M;
            this.numConf.Value = 0.50M;

            this.numIou.Location = new Point(210, 113);
            this.numIou.DecimalPlaces = 2;
            this.numIou.Increment = 0.05M;
            this.numIou.Minimum = 0.1M;
            this.numIou.Maximum = 0.99M;
            this.numIou.Value = 0.45M;

            this.cboProvider.Location = new Point(210, 157);
            this.cboProvider.Size = new Size(220, 28);
            this.cboProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboProvider.Items.AddRange(new object[] { "CPU", "DirectML (GPU)", "CUDA (NVIDIA)" });

            this.tabAi.Controls.AddRange(new Control[] {
                this.txtModelPath, this.btnBrowseModel, this.numConf, this.numIou, this.cboProvider
            });

            // Tab 2: Camera
            this.tabCamera.Text = "Camera";
            this.tabCamera.BackColor = Color.FromArgb(30, 35, 44);
            this.tabCamera.Padding = new Padding(16);

            this.txtCam1Source.Location = new Point(220, 21);
            this.txtCam1Source.Size = new Size(420, 26);
            this.txtCam1Source.Text = "0";

            this.numFps.Location = new Point(220, 69);
            this.numFps.Minimum = 5;
            this.numFps.Maximum = 60;
            this.numFps.Value = 30;

            this.tabCamera.Controls.AddRange(new Control[] {
                this.txtCam1Source, this.numFps
            });

            // Tab 3: IoT & SQL
            this.tabIoT.Text = "IoT & SQL Server";
            this.tabIoT.BackColor = Color.FromArgb(30, 35, 44);
            this.tabIoT.Padding = new Padding(16);

            this.txtSqlConn.Location = new Point(210, 21);
            this.txtSqlConn.Size = new Size(450, 26);
            this.txtSqlConn.Text = "Server=localhost;Database=OP1_Inspection;Trusted_Connection=True;";

            this.txtIoTTable.Location = new Point(210, 69);
            this.txtIoTTable.Size = new Size(200, 26);
            this.txtIoTTable.Text = "LINE_4";

            this.txtMachineId.Location = new Point(210, 113);
            this.txtMachineId.Size = new Size(200, 26);
            this.txtMachineId.Text = "OP1_GLUE_UV_01";

            this.btnTestSql.Text = "Test Connection";
            this.btnTestSql.Location = new Point(430, 112);
            this.btnTestSql.Size = new Size(140, 28);
            this.btnTestSql.FlatStyle = FlatStyle.Flat;
            this.btnTestSql.BackColor = Color.FromArgb(41, 128, 185);
            this.btnTestSql.Click += new System.EventHandler(this.btnTestSql_Click);

            this.numIoTTimeoutMs.Location = new Point(210, 157);
            this.numIoTTimeoutMs.Minimum = 500;
            this.numIoTTimeoutMs.Maximum = 30000;
            this.numIoTTimeoutMs.Increment = 500;
            this.numIoTTimeoutMs.Value = 3000;

            this.numMarginBeforeSec.Location = new Point(210, 201);
            this.numMarginBeforeSec.Minimum = 0;
            this.numMarginBeforeSec.Maximum = 60;
            this.numMarginBeforeSec.Value = 2;

            this.numMarginAfterSec.Location = new Point(210, 245);
            this.numMarginAfterSec.Minimum = 0;
            this.numMarginAfterSec.Maximum = 60;
            this.numMarginAfterSec.Value = 3;

            this.tabIoT.Controls.AddRange(new Control[] {
                this.txtSqlConn, this.txtIoTTable, this.txtMachineId, this.btnTestSql,
                this.numIoTTimeoutMs, this.numMarginBeforeSec, this.numMarginAfterSec
            });

            // Tab 4: State Machine
            this.tabState.Text = "State Machine & Lưu trữ";
            this.tabState.BackColor = Color.FromArgb(30, 35, 44);
            this.tabState.Padding = new Padding(16);

            this.numDebounceFrames.Location = new Point(220, 21);
            this.numDebounceFrames.Minimum = 1;
            this.numDebounceFrames.Maximum = 30;
            this.numDebounceFrames.Value = 3;

            this.numLostTrackMs.Location = new Point(220, 69);
            this.numLostTrackMs.Minimum = 1000;
            this.numLostTrackMs.Maximum = 60000;
            this.numLostTrackMs.Increment = 1000;
            this.numLostTrackMs.Value = 15000;

            this.chkSaveNgSnapshot.Text = "Tự động lưu ảnh bằng chứng khi có NG / UNKNOWN";
            this.chkSaveNgSnapshot.Location = new Point(20, 122);
            this.chkSaveNgSnapshot.AutoSize = true;
            this.chkSaveNgSnapshot.Checked = true;

            this.txtSnapshotDir.Location = new Point(220, 165);
            this.txtSnapshotDir.Size = new Size(420, 26);
            this.txtSnapshotDir.Text = @"snapshots\";

            this.tabState.Controls.AddRange(new Control[] {
                this.numDebounceFrames, this.numLostTrackMs, this.chkSaveNgSnapshot, this.txtSnapshotDir
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabAi, this.tabCamera, this.tabIoT, this.tabState });

            // Bottom bar
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Height = 56;
            this.pnlBottom.BackColor = Color.FromArgb(32, 37, 48);

            this.btnSave.Text = "💾 Lưu cài đặt";
            this.btnSave.Size = new Size(130, 36);
            this.btnSave.Location = new Point(425, 10);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.BackColor = Color.FromArgb(39, 174, 96);
            this.btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Hủy";
            this.btnCancel.Size = new Size(110, 36);
            this.btnCancel.Location = new Point(568, 10);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.BackColor = Color.FromArgb(58, 68, 84);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.pnlBottom.Controls.AddRange(new Control[] { this.btnSave, this.btnCancel });

            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlBottom);

            this.ResumeLayout(false);
        }
    }
}
