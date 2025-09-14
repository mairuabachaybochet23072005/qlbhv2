using System.Windows.Forms;
namespace WindowsFormsApp1.Forms
{
    partial class ReportsForm
    {
        private TabControl tab;
        private TabPage tabDaily;
        private TabPage tabTop;
        private TabPage tabCustomer;
        private DataGridView dgvDaily;
        private DataGridView dgvTop;
        private DataGridView dgvCustomer;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDaily;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTop;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCustomer;
        private Button btnLoad;
        private Button btnExportExcel;
        private Button btnExportPdf;
        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Label lblFrom;
        private Label lblTo;
        private void InitializeComponent()
        {
            this.tab = new TabControl();
            this.tabDaily = new TabPage();
            this.tabTop = new TabPage();
            this.tabCustomer = new TabPage();
            this.dgvDaily = new DataGridView();
            this.dgvTop = new DataGridView();
            this.dgvCustomer = new DataGridView();
            this.chartDaily = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTop = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartCustomer = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnLoad = new Button();
            this.dtFrom = new DateTimePicker();
            this.dtTo = new DateTimePicker();
            this.lblFrom = new Label();
            this.lblTo = new Label();
            this.SuspendLayout();
            // Filters
            this.lblFrom.Text = "Từ"; this.lblFrom.Left = 10; this.lblFrom.Top = 10; this.lblFrom.Width = 30;
            this.dtFrom.Left = 45; this.dtFrom.Top = 6; this.dtFrom.Width = 120;
            this.lblTo.Text = "Đến"; this.lblTo.Left = 180; this.lblTo.Top = 10; this.lblTo.Width = 35;
            this.dtTo.Left = 220; this.dtTo.Top = 6; this.dtTo.Width = 120;
            this.btnLoad.Text = "Tải"; this.btnLoad.Left = 360; this.btnLoad.Top = 5; this.btnLoad.Width = 70; this.btnLoad.Click += btnLoad_Click;
            this.btnExportExcel = new Button(); this.btnExportPdf = new Button();
            this.btnExportExcel.Text = "Xuất Excel"; this.btnExportExcel.Left = 440; this.btnExportExcel.Top = 5; this.btnExportExcel.Width = 100; this.btnExportExcel.Click += btnExportExcel_Click;
            this.btnExportPdf.Text = "Xuất PDF"; this.btnExportPdf.Left = 550; this.btnExportPdf.Top = 5; this.btnExportPdf.Width = 90; this.btnExportPdf.Click += btnExportPdf_Click;
            // TabControl
            this.tab.Left = 10; this.tab.Top = 40; this.tab.Width = 660; this.tab.Height = 380; this.tab.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            // Add TabPages early so they have size when laying out children
            this.tab.TabPages.AddRange(new TabPage[] { this.tabDaily, this.tabTop, this.tabCustomer });

            // Daily tab
            this.tabDaily.SuspendLayout();
            this.tabDaily.Text = "Doanh thu ngày";
            this.dgvDaily.ReadOnly = true; this.dgvDaily.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.dgvDaily.Width = 320; this.dgvDaily.Dock = DockStyle.Right;
            this.chartDaily.ChartAreas.Add("ca"); this.chartDaily.Series.Add("DoanhThu"); this.chartDaily.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column; this.chartDaily.Size = new System.Drawing.Size(200, 200); this.chartDaily.Dock = DockStyle.Fill; this.chartDaily.MinimumSize = new System.Drawing.Size(120, 120);
            this.tabDaily.Controls.Add(this.chartDaily); this.tabDaily.Controls.Add(this.dgvDaily);
            this.tabDaily.ResumeLayout(false);

            // Top tab
            this.tabTop.SuspendLayout();
            this.tabTop.Text = "Top sản phẩm";
            this.dgvTop.ReadOnly = true; this.dgvTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.dgvTop.Width = 320; this.dgvTop.Dock = DockStyle.Right;
            this.chartTop.ChartAreas.Add("ca2"); this.chartTop.Series.Add("SoLuong"); this.chartTop.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar; this.chartTop.Size = new System.Drawing.Size(200, 200); this.chartTop.Dock = DockStyle.Fill; this.chartTop.MinimumSize = new System.Drawing.Size(120, 120);
            this.tabTop.Controls.Add(this.chartTop); this.tabTop.Controls.Add(this.dgvTop);
            this.tabTop.ResumeLayout(false);

            // Customer tab
            this.tabCustomer.SuspendLayout();
            this.tabCustomer.Text = "Khách hàng";
            this.dgvCustomer.ReadOnly = true; this.dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.dgvCustomer.Width = 320; this.dgvCustomer.Dock = DockStyle.Right;
            this.chartCustomer.ChartAreas.Add("ca3"); this.chartCustomer.Series.Add("DoanhThuKH"); this.chartCustomer.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie; this.chartCustomer.Size = new System.Drawing.Size(200, 200); this.chartCustomer.Dock = DockStyle.Fill; this.chartCustomer.MinimumSize = new System.Drawing.Size(120, 120);
            this.tabCustomer.Controls.Add(this.chartCustomer); this.tabCustomer.Controls.Add(this.dgvCustomer);
            this.tabCustomer.ResumeLayout(false);
            // Form
            this.Text = "Báo cáo";
            this.ClientSize = new System.Drawing.Size(680, 430);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.btnExportPdf);
            this.Controls.Add(this.tab);
            this.StartPosition = FormStartPosition.CenterParent;
            this.ResumeLayout(false);
        }
    }
}
