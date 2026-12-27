using System.Drawing;
using System.Windows.Forms;

namespace AI_DETECT_GLUE.Forms
{
    partial class HistoryForm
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

        private Panel pnlFilter;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Label lblResult;
        private ComboBox cboResultFilter;
        private Button btnSearch;
        private Button btnExportCsv;

        private DataGridView dgvHistory;
        private Panel pnlPreview;
        private Label lblPreviewTitle;
        private PictureBox picSnapshot;
        private Label lblPreviewInfo;

        private void InitializeComponent()
        {
            this.pnlFilter = new Panel();
            this.lblFrom = new Label();
            this.dtpFrom = new DateTimePicker();
            this.lblTo = new Label();
            this.dtpTo = new DateTimePicker();
            this.lblResult = new Label();
            this.cboResultFilter = new ComboBox();
            this.btnSearch = new Button();
            this.btnExportCsv = new Button();

            this.dgvHistory = new DataGridView();
            this.pnlPreview = new Panel();
            this.lblPreviewTitle = new Label();
            this.picSnapshot = new PictureBox();
            this.lblPreviewInfo = new Label();

            this.SuspendLayout();

            this.Text = "Lịch sử Kiểm tra & Truy xuất Chu trình (OP1 History)";
            this.Size = new Size(1220, 680);
            this.MinimumSize = new Size(980, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(24, 28, 36);
            this.ForeColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 9.5F);

            // Top filter bar
            this.pnlFilter.Dock = DockStyle.Top;
            this.pnlFilter.Height = 56;
            this.pnlFilter.BackColor = Color.FromArgb(32, 37, 48);
            this.pnlFilter.Padding = new Padding(12, 12, 12, 10);

            this.lblFrom.Text = "Từ ngày:";
            this.lblFrom.Location = new Point(14, 18);
            this.lblFrom.AutoSize = true;

            this.dtpFrom.Location = new Point(82, 14);
            this.dtpFrom.Width = 140;
            this.dtpFrom.Format = DateTimePickerFormat.Short;

            this.lblTo.Text = "Đến ngày:";
            this.lblTo.Location = new Point(236, 18);
            this.lblTo.AutoSize = true;

            this.dtpTo.Location = new Point(310, 14);
            this.dtpTo.Width = 140;
            this.dtpTo.Format = DateTimePickerFormat.Short;

            this.lblResult.Text = "Kết quả:";
            this.lblResult.Location = new Point(468, 18);
            this.lblResult.AutoSize = true;

            this.cboResultFilter.Location = new Point(534, 14);
            this.cboResultFilter.Width = 160;
            this.cboResultFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboResultFilter.Items.AddRange(new object[] { "Tất cả", "OK", "NG1", "NG2", "UNKNOWN" });

            this.btnSearch.Text = "🔍 Tìm kiếm";
            this.btnSearch.Location = new Point(712, 12);
            this.btnSearch.Size = new Size(110, 32);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.BackColor = Color.FromArgb(41, 128, 185);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnExportCsv.Text = "📤 Xuất CSV";
            this.btnExportCsv.Location = new Point(834, 12);
            this.btnExportCsv.Size = new Size(110, 32);
            this.btnExportCsv.FlatStyle = FlatStyle.Flat;
            this.btnExportCsv.BackColor = Color.FromArgb(39, 174, 96);
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            this.pnlFilter.Controls.AddRange(new Control[] {
                this.lblFrom, this.dtpFrom, this.lblTo, this.dtpTo,
                this.lblResult, this.cboResultFilter, this.btnSearch, this.btnExportCsv
            });

            // Right preview panel
            this.pnlPreview.Dock = DockStyle.Right;
            this.pnlPreview.Width = 310;
            this.pnlPreview.BackColor = Color.FromArgb(30, 35, 44);
            this.pnlPreview.Padding = new Padding(10);

            this.lblPreviewTitle.Text = "Ảnh bằng chứng & Chi tiết";
            this.lblPreviewTitle.Dock = DockStyle.Top;
            this.lblPreviewTitle.Height = 28;
            this.lblPreviewTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            this.picSnapshot.Dock = DockStyle.Top;
            this.picSnapshot.Height = 220;
            this.picSnapshot.BackColor = Color.Black;
            this.picSnapshot.SizeMode = PictureBoxSizeMode.Zoom;

            this.lblPreviewInfo.Dock = DockStyle.Fill;
            this.lblPreviewInfo.Padding = new Padding(0, 12, 0, 0);
            this.lblPreviewInfo.Text = "Chọn một chu trình để xem chi tiết.";
            this.lblPreviewInfo.ForeColor = Color.Gainsboro;

            this.pnlPreview.Controls.Add(this.lblPreviewInfo);
            this.pnlPreview.Controls.Add(this.picSnapshot);
            this.pnlPreview.Controls.Add(this.lblPreviewTitle);

            // DataGridView
            this.dgvHistory.Dock = DockStyle.Fill;
            this.dgvHistory.BackgroundColor = Color.FromArgb(24, 28, 36);
            this.dgvHistory.BorderStyle = BorderStyle.None;
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.EnableHeadersVisualStyles = false;
            this.dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(38, 44, 56);
            this.dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.WhiteSmoke;
            this.dgvHistory.DefaultCellStyle.BackColor = Color.FromArgb(30, 35, 44);
            this.dgvHistory.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
            this.dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 73, 94);
            this.dgvHistory.GridColor = Color.FromArgb(48, 56, 70);
            this.dgvHistory.SelectionChanged += new System.EventHandler(this.dgvHistory_SelectionChanged);

            this.dgvHistory.Columns.Add("colId", "Cycle ID");
            this.dgvHistory.Columns.Add("colTStart", "T_Start");
            this.dgvHistory.Columns.Add("colTEnd", "T_End");
            this.dgvHistory.Columns.Add("colIn", "Vào máy");
            this.dgvHistory.Columns.Add("colUv", "UV IoT");
            this.dgvHistory.Columns.Add("colIotId", "IoT ID");
            this.dgvHistory.Columns.Add("colRes", "Kết quả");
            this.dgvHistory.Columns.Add("colReason", "Nguyên nhân / Ghi chú");

            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.pnlPreview);
            this.Controls.Add(this.pnlFilter);

            this.ResumeLayout(false);
        }
    }
}
