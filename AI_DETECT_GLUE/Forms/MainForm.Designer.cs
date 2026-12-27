using System.Drawing;
using System.Windows.Forms;

namespace AI_DETECT_GLUE.Forms
{
    partial class MainForm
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

        private Panel pnlHeader;
        private FlowLayoutPanel flpHeaderButtons;
        private Label lblTitle;
        private Label lblSystemStatus;
        private Label lblClock;
        private Button btnStartStop;
        private Button btnRoiConfig;
        private Button btnSettings;
        private Button btnHistory;

        private TableLayoutPanel tlpMain;
        private Panel pnlCam1;
        private Label lblCam1Header;
        private PictureBox picCam1;

        private Panel pnlSidebar;
        private Panel pnlResultBanner;
        private Label lblResultTitle;
        private Label lblResultValue;
        private Label lblResultReason;

        private GroupBox grpCycleInfo;
        private Label lblCycleStateTitle;
        private Label lblCycleStateValue;
        private Label lblTStartTitle;
        private Label lblTStartValue;
        private Label lblTEndTitle;
        private Label lblTEndValue;
        private Label lblInMachineTitle;
        private Label lblInMachineValue;
        private Label lblUvIoTTitle;
        private Label lblUvIoTValue;

        private GroupBox grpStats;
        private TableLayoutPanel tlpStats;
        private Label lblTotalVal;
        private Label lblOkVal;
        private Label lblNg1Val;
        private Label lblNg2Val;
        private Label lblUnknownVal;
        private Label lblYieldVal;

        private GroupBox grpRecent;
        private DataGridView dgvRecentCycles;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colCycleId;
        private DataGridViewTextBoxColumn colInMachine;
        private DataGridViewTextBoxColumn colUvDone;
        private DataGridViewTextBoxColumn colResult;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel tsslCam1;
        private ToolStripStatusLabel tsslModel;
        private ToolStripStatusLabel tsslSql;
        private ToolStripStatusLabel tsslFps;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSystemStatus = new System.Windows.Forms.Label();
            this.lblClock = new System.Windows.Forms.Label();
            this.flpHeaderButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnRoiConfig = new System.Windows.Forms.Button();
            this.btnStartStop = new System.Windows.Forms.Button();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCam1 = new System.Windows.Forms.Panel();
            this.picCam1 = new System.Windows.Forms.PictureBox();
            this.lblCam1Header = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.grpRecent = new System.Windows.Forms.GroupBox();
            this.dgvRecentCycles = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCycleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInMachine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUvDone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.grpCycleInfo = new System.Windows.Forms.GroupBox();
            this.pnlResultBanner = new System.Windows.Forms.Panel();
            this.lblResultReason = new System.Windows.Forms.Label();
            this.lblResultValue = new System.Windows.Forms.Label();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.lblCycleStateTitle = new System.Windows.Forms.Label();
            this.lblCycleStateValue = new System.Windows.Forms.Label();
            this.lblTStartTitle = new System.Windows.Forms.Label();
            this.lblTStartValue = new System.Windows.Forms.Label();
            this.lblTEndTitle = new System.Windows.Forms.Label();
            this.lblTEndValue = new System.Windows.Forms.Label();
            this.lblInMachineTitle = new System.Windows.Forms.Label();
            this.lblInMachineValue = new System.Windows.Forms.Label();
            this.lblUvIoTTitle = new System.Windows.Forms.Label();
            this.lblUvIoTValue = new System.Windows.Forms.Label();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblOkVal = new System.Windows.Forms.Label();
            this.lblNg1Val = new System.Windows.Forms.Label();
            this.lblNg2Val = new System.Windows.Forms.Label();
            this.lblUnknownVal = new System.Windows.Forms.Label();
            this.lblYieldVal = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.tsslCam1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslModel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslSql = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslFps = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlHeader.SuspendLayout();
            this.flpHeaderButtons.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlCam1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCam1)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.grpRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentCycles)).BeginInit();
            this.grpStats.SuspendLayout();
            this.pnlResultBanner.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(37)))), ((int)(((byte)(48)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSystemStatus);
            this.pnlHeader.Controls.Add(this.lblClock);
            this.pnlHeader.Controls.Add(this.flpHeaderButtons);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlHeader.Size = new System.Drawing.Size(1422, 60);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(602, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "OP1 AI INSPECTION  |  GLUE & UV PROCESS MONITORING";
            // 
            // lblSystemStatus
            // 
            this.lblSystemStatus.AutoSize = true;
            this.lblSystemStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSystemStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblSystemStatus.Location = new System.Drawing.Point(540, 20);
            this.lblSystemStatus.Name = "lblSystemStatus";
            this.lblSystemStatus.Size = new System.Drawing.Size(107, 25);
            this.lblSystemStatus.TabIndex = 1;
            this.lblSystemStatus.Text = "● STOPPED";
            // 
            // lblClock
            // 
            this.lblClock.AutoSize = true;
            this.lblClock.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblClock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(195)))), ((int)(((byte)(215)))));
            this.lblClock.Location = new System.Drawing.Point(660, 21);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(200, 22);
            this.lblClock.TabIndex = 2;
            this.lblClock.Text = "2026-12-26 20:53:00";
            // 
            // flpHeaderButtons
            // 
            this.flpHeaderButtons.BackColor = System.Drawing.Color.Transparent;
            this.flpHeaderButtons.Controls.Add(this.btnSettings);
            this.flpHeaderButtons.Controls.Add(this.btnHistory);
            this.flpHeaderButtons.Controls.Add(this.btnRoiConfig);
            this.flpHeaderButtons.Controls.Add(this.btnStartStop);
            this.flpHeaderButtons.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpHeaderButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpHeaderButtons.Location = new System.Drawing.Point(908, 10);
            this.flpHeaderButtons.Name = "flpHeaderButtons";
            this.flpHeaderButtons.Size = new System.Drawing.Size(500, 40);
            this.flpHeaderButtons.TabIndex = 3;
            this.flpHeaderButtons.WrapContents = false;
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(66)))));
            this.btnSettings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(82)))), ((int)(((byte)(102)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(390, 0);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(110, 38);
            this.btnSettings.TabIndex = 0;
            this.btnSettings.Text = "⚙ Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(66)))));
            this.btnHistory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(82)))), ((int)(((byte)(102)))));
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(272, 0);
            this.btnHistory.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(110, 38);
            this.btnHistory.TabIndex = 1;
            this.btnHistory.Text = "📋 History";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnRoiConfig
            // 
            this.btnRoiConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(66)))));
            this.btnRoiConfig.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(82)))), ((int)(((byte)(102)))));
            this.btnRoiConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoiConfig.ForeColor = System.Drawing.Color.White;
            this.btnRoiConfig.Location = new System.Drawing.Point(149, 0);
            this.btnRoiConfig.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnRoiConfig.Name = "btnRoiConfig";
            this.btnRoiConfig.Size = new System.Drawing.Size(115, 38);
            this.btnRoiConfig.TabIndex = 2;
            this.btnRoiConfig.Text = "⬡ ROI Config";
            this.btnRoiConfig.UseVisualStyleBackColor = false;
            this.btnRoiConfig.Click += new System.EventHandler(this.btnRoiConfig_Click);
            // 
            // btnStartStop
            // 
            this.btnStartStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnStartStop.FlatAppearance.BorderSize = 0;
            this.btnStartStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartStop.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnStartStop.ForeColor = System.Drawing.Color.White;
            this.btnStartStop.Location = new System.Drawing.Point(31, 0);
            this.btnStartStop.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnStartStop.Name = "btnStartStop";
            this.btnStartStop.Size = new System.Drawing.Size(110, 38);
            this.btnStartStop.TabIndex = 3;
            this.btnStartStop.Text = "▶ START";
            this.btnStartStop.UseVisualStyleBackColor = false;
            this.btnStartStop.Click += new System.EventHandler(this.btnStartStop_Click);
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpMain.Controls.Add(this.pnlCam1, 0, 0);
            this.tlpMain.Controls.Add(this.pnlSidebar, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 60);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(8);
            this.tlpMain.RowCount = 1;
            this.tlpMain.Size = new System.Drawing.Size(1422, 727);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlCam1
            // 
            this.pnlCam1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(19)))), ((int)(((byte)(25)))));
            this.pnlCam1.Controls.Add(this.picCam1);
            this.pnlCam1.Controls.Add(this.lblCam1Header);
            this.pnlCam1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCam1.Location = new System.Drawing.Point(8, 8);
            this.pnlCam1.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlCam1.Name = "pnlCam1";
            this.pnlCam1.Padding = new System.Windows.Forms.Padding(4);
            this.pnlCam1.Size = new System.Drawing.Size(950, 711);
            this.pnlCam1.TabIndex = 0;
            // 
            // picCam1
            // 
            this.picCam1.BackColor = System.Drawing.Color.Black;
            this.picCam1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCam1.Location = new System.Drawing.Point(4, 32);
            this.picCam1.Name = "picCam1";
            this.picCam1.Size = new System.Drawing.Size(942, 675);
            this.picCam1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCam1.TabIndex = 0;
            this.picCam1.TabStop = false;
            this.picCam1.Paint += new System.Windows.Forms.PaintEventHandler(this.picCam1_Paint);
            // 
            // lblCam1Header
            // 
            this.lblCam1Header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(44)))), ((int)(((byte)(56)))));
            this.lblCam1Header.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCam1Header.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCam1Header.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(222)))), ((int)(((byte)(238)))));
            this.lblCam1Header.Location = new System.Drawing.Point(4, 4);
            this.lblCam1Header.Name = "lblCam1Header";
            this.lblCam1Header.Size = new System.Drawing.Size(942, 28);
            this.lblCam1Header.TabIndex = 1;
            this.lblCam1Header.Text = "  CAMERA — OVERVIEW (~60°: LEFT → MACHINE → LIGHT GUIDE)";
            this.lblCam1Header.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.grpRecent);
            this.pnlSidebar.Controls.Add(this.grpStats);
            this.pnlSidebar.Controls.Add(this.grpCycleInfo);
            this.pnlSidebar.Controls.Add(this.pnlResultBanner);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebar.Location = new System.Drawing.Point(967, 11);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(444, 705);
            this.pnlSidebar.TabIndex = 1;
            // 
            // grpRecent
            // 
            this.grpRecent.Controls.Add(this.dgvRecentCycles);
            this.grpRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRecent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(225)))));
            this.grpRecent.Location = new System.Drawing.Point(4, 400);
            this.grpRecent.Name = "grpRecent";
            this.grpRecent.Padding = new System.Windows.Forms.Padding(6);
            this.grpRecent.Size = new System.Drawing.Size(440, 305);
            this.grpRecent.TabIndex = 0;
            this.grpRecent.TabStop = false;
            this.grpRecent.Text = "Lịch sử Chu trình Gần nhất";
            // 
            // dgvRecentCycles
            // 
            this.dgvRecentCycles.AllowUserToAddRows = false;
            this.dgvRecentCycles.AllowUserToDeleteRows = false;
            this.dgvRecentCycles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentCycles.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.dgvRecentCycles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(44)))), ((int)(((byte)(56)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentCycles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecentCycles.ColumnHeadersHeight = 29;
            this.dgvRecentCycles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colCycleId,
            this.colInMachine,
            this.colUvDone,
            this.colResult});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentCycles.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecentCycles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentCycles.EnableHeadersVisualStyles = false;
            this.dgvRecentCycles.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(56)))), ((int)(((byte)(70)))));
            this.dgvRecentCycles.Location = new System.Drawing.Point(6, 28);
            this.dgvRecentCycles.Name = "dgvRecentCycles";
            this.dgvRecentCycles.ReadOnly = true;
            this.dgvRecentCycles.RowHeadersVisible = false;
            this.dgvRecentCycles.RowHeadersWidth = 51;
            this.dgvRecentCycles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentCycles.Size = new System.Drawing.Size(428, 271);
            this.dgvRecentCycles.TabIndex = 0;
            // 
            // colTime
            // 
            this.colTime.FillWeight = 18F;
            this.colTime.HeaderText = "Time";
            this.colTime.MinimumWidth = 6;
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // 
            // colCycleId
            // 
            this.colCycleId.FillWeight = 20F;
            this.colCycleId.HeaderText = "Cycle";
            this.colCycleId.MinimumWidth = 6;
            this.colCycleId.Name = "colCycleId";
            this.colCycleId.ReadOnly = true;
            // 
            // colInMachine
            // 
            this.colInMachine.FillWeight = 17F;
            this.colInMachine.HeaderText = "Vào máy";
            this.colInMachine.MinimumWidth = 6;
            this.colInMachine.Name = "colInMachine";
            this.colInMachine.ReadOnly = true;
            // 
            // colUvDone
            // 
            this.colUvDone.FillWeight = 18F;
            this.colUvDone.HeaderText = "UV";
            this.colUvDone.MinimumWidth = 6;
            this.colUvDone.Name = "colUvDone";
            this.colUvDone.ReadOnly = true;
            // 
            // colResult
            // 
            this.colResult.FillWeight = 27F;
            this.colResult.HeaderText = "Kết quả";
            this.colResult.MinimumWidth = 6;
            this.colResult.Name = "colResult";
            this.colResult.ReadOnly = true;
            // 
            // grpStats
            // 
            this.grpStats.Controls.Add(this.tlpStats);
            this.grpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(225)))));
            this.grpStats.Location = new System.Drawing.Point(4, 275);
            this.grpStats.Name = "grpStats";
            this.grpStats.Size = new System.Drawing.Size(440, 125);
            this.grpStats.TabIndex = 1;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Thống kê Ca làm việc";
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 3;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(3, 25);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 2;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStats.Size = new System.Drawing.Size(434, 97);
            this.tlpStats.TabIndex = 0;
            // 
            // grpCycleInfo
            // 
            this.grpCycleInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCycleInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(225)))));
            this.grpCycleInfo.Location = new System.Drawing.Point(4, 115);
            this.grpCycleInfo.Name = "grpCycleInfo";
            this.grpCycleInfo.Padding = new System.Windows.Forms.Padding(10);
            this.grpCycleInfo.Size = new System.Drawing.Size(440, 160);
            this.grpCycleInfo.TabIndex = 2;
            this.grpCycleInfo.TabStop = false;
            this.grpCycleInfo.Text = "Trạng thái Chu trình (State Machine & IoT)";
            this.grpCycleInfo.Enter += new System.EventHandler(this.grpCycleInfo_Enter);
            // 
            // pnlResultBanner
            // 
            this.pnlResultBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.pnlResultBanner.Controls.Add(this.lblResultReason);
            this.pnlResultBanner.Controls.Add(this.lblResultValue);
            this.pnlResultBanner.Controls.Add(this.lblResultTitle);
            this.pnlResultBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlResultBanner.Location = new System.Drawing.Point(4, 0);
            this.pnlResultBanner.Name = "pnlResultBanner";
            this.pnlResultBanner.Padding = new System.Windows.Forms.Padding(12);
            this.pnlResultBanner.Size = new System.Drawing.Size(440, 115);
            this.pnlResultBanner.TabIndex = 3;
            // 
            // lblResultReason
            // 
            this.lblResultReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResultReason.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblResultReason.ForeColor = System.Drawing.Color.White;
            this.lblResultReason.Location = new System.Drawing.Point(12, 84);
            this.lblResultReason.Name = "lblResultReason";
            this.lblResultReason.Size = new System.Drawing.Size(416, 19);
            this.lblResultReason.TabIndex = 0;
            this.lblResultReason.Text = "Model đã vào máy và hoàn thành chu trình UV.";
            // 
            // lblResultValue
            // 
            this.lblResultValue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResultValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblResultValue.ForeColor = System.Drawing.Color.White;
            this.lblResultValue.Location = new System.Drawing.Point(12, 32);
            this.lblResultValue.Name = "lblResultValue";
            this.lblResultValue.Size = new System.Drawing.Size(416, 52);
            this.lblResultValue.TabIndex = 1;
            this.lblResultValue.Text = "OK";
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResultTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(255)))), ((int)(((byte)(240)))));
            this.lblResultTitle.Location = new System.Drawing.Point(12, 12);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(416, 20);
            this.lblResultTitle.TabIndex = 2;
            this.lblResultTitle.Text = "KẾT QUẢ CHU TRÌNH HIỆN TẠI";
            // 
            // lblCycleStateTitle
            // 
            this.lblCycleStateTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCycleStateTitle.Name = "lblCycleStateTitle";
            this.lblCycleStateTitle.Size = new System.Drawing.Size(100, 23);
            this.lblCycleStateTitle.TabIndex = 0;
            // 
            // lblCycleStateValue
            // 
            this.lblCycleStateValue.Location = new System.Drawing.Point(0, 0);
            this.lblCycleStateValue.Name = "lblCycleStateValue";
            this.lblCycleStateValue.Size = new System.Drawing.Size(100, 23);
            this.lblCycleStateValue.TabIndex = 0;
            // 
            // lblTStartTitle
            // 
            this.lblTStartTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTStartTitle.Name = "lblTStartTitle";
            this.lblTStartTitle.Size = new System.Drawing.Size(100, 23);
            this.lblTStartTitle.TabIndex = 0;
            // 
            // lblTStartValue
            // 
            this.lblTStartValue.Location = new System.Drawing.Point(0, 0);
            this.lblTStartValue.Name = "lblTStartValue";
            this.lblTStartValue.Size = new System.Drawing.Size(100, 23);
            this.lblTStartValue.TabIndex = 0;
            // 
            // lblTEndTitle
            // 
            this.lblTEndTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTEndTitle.Name = "lblTEndTitle";
            this.lblTEndTitle.Size = new System.Drawing.Size(100, 23);
            this.lblTEndTitle.TabIndex = 0;
            // 
            // lblTEndValue
            // 
            this.lblTEndValue.Location = new System.Drawing.Point(0, 0);
            this.lblTEndValue.Name = "lblTEndValue";
            this.lblTEndValue.Size = new System.Drawing.Size(100, 23);
            this.lblTEndValue.TabIndex = 0;
            // 
            // lblInMachineTitle
            // 
            this.lblInMachineTitle.Location = new System.Drawing.Point(0, 0);
            this.lblInMachineTitle.Name = "lblInMachineTitle";
            this.lblInMachineTitle.Size = new System.Drawing.Size(100, 23);
            this.lblInMachineTitle.TabIndex = 0;
            // 
            // lblInMachineValue
            // 
            this.lblInMachineValue.Location = new System.Drawing.Point(0, 0);
            this.lblInMachineValue.Name = "lblInMachineValue";
            this.lblInMachineValue.Size = new System.Drawing.Size(100, 23);
            this.lblInMachineValue.TabIndex = 0;
            // 
            // lblUvIoTTitle
            // 
            this.lblUvIoTTitle.Location = new System.Drawing.Point(0, 0);
            this.lblUvIoTTitle.Name = "lblUvIoTTitle";
            this.lblUvIoTTitle.Size = new System.Drawing.Size(100, 23);
            this.lblUvIoTTitle.TabIndex = 0;
            // 
            // lblUvIoTValue
            // 
            this.lblUvIoTValue.Location = new System.Drawing.Point(0, 0);
            this.lblUvIoTValue.Name = "lblUvIoTValue";
            this.lblUvIoTValue.Size = new System.Drawing.Size(100, 23);
            this.lblUvIoTValue.TabIndex = 0;
            // 
            // lblTotalVal
            // 
            this.lblTotalVal.Location = new System.Drawing.Point(0, 0);
            this.lblTotalVal.Name = "lblTotalVal";
            this.lblTotalVal.Size = new System.Drawing.Size(100, 23);
            this.lblTotalVal.TabIndex = 0;
            // 
            // lblOkVal
            // 
            this.lblOkVal.Location = new System.Drawing.Point(0, 0);
            this.lblOkVal.Name = "lblOkVal";
            this.lblOkVal.Size = new System.Drawing.Size(100, 23);
            this.lblOkVal.TabIndex = 0;
            // 
            // lblNg1Val
            // 
            this.lblNg1Val.Location = new System.Drawing.Point(0, 0);
            this.lblNg1Val.Name = "lblNg1Val";
            this.lblNg1Val.Size = new System.Drawing.Size(100, 23);
            this.lblNg1Val.TabIndex = 0;
            // 
            // lblNg2Val
            // 
            this.lblNg2Val.Location = new System.Drawing.Point(0, 0);
            this.lblNg2Val.Name = "lblNg2Val";
            this.lblNg2Val.Size = new System.Drawing.Size(100, 23);
            this.lblNg2Val.TabIndex = 0;
            // 
            // lblUnknownVal
            // 
            this.lblUnknownVal.Location = new System.Drawing.Point(0, 0);
            this.lblUnknownVal.Name = "lblUnknownVal";
            this.lblUnknownVal.Size = new System.Drawing.Size(100, 23);
            this.lblUnknownVal.TabIndex = 0;
            // 
            // lblYieldVal
            // 
            this.lblYieldVal.Location = new System.Drawing.Point(0, 0);
            this.lblYieldVal.Name = "lblYieldVal";
            this.lblYieldVal.Size = new System.Drawing.Size(100, 23);
            this.lblYieldVal.TabIndex = 0;
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(37)))), ((int)(((byte)(48)))));
            this.statusStrip.ForeColor = System.Drawing.Color.Gainsboro;
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslCam1,
            this.tsslModel,
            this.tsslSql,
            this.tsslFps});
            this.statusStrip.Location = new System.Drawing.Point(0, 787);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1422, 26);
            this.statusStrip.TabIndex = 2;
            // 
            // tsslCam1
            // 
            this.tsslCam1.Name = "tsslCam1";
            this.tsslCam1.Size = new System.Drawing.Size(169, 20);
            this.tsslCam1.Text = "Camera: Disconnected  |";
            // 
            // tsslModel
            // 
            this.tsslModel.Name = "tsslModel";
            this.tsslModel.Size = new System.Drawing.Size(157, 20);
            this.tsslModel.Text = "Model: (Not loaded)  |";
            // 
            // tsslSql
            // 
            this.tsslSql.Name = "tsslSql";
            this.tsslSql.Size = new System.Drawing.Size(153, 20);
            this.tsslSql.Text = "SQL (LINE_4): Ready  |";
            // 
            // tsslFps
            // 
            this.tsslFps.Name = "tsslFps";
            this.tsslFps.Size = new System.Drawing.Size(58, 20);
            this.tsslFps.Text = "FPS: 0.0";
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.ClientSize = new System.Drawing.Size(1422, 813);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.MinimumSize = new System.Drawing.Size(1200, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OP1 AI Inspection System – Glue & UV Process Monitoring";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.flpHeaderButtons.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.pnlCam1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCam1)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.grpRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentCycles)).EndInit();
            this.grpStats.ResumeLayout(false);
            this.pnlResultBanner.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
