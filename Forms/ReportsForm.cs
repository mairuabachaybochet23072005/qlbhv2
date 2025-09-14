using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly ReportService _service;
        private readonly Random _rnd = new Random();
        public ReportsForm(ReportService service)
        {
            _service = service;
            InitializeComponent();
            dtFrom.Value = DateTime.Today.AddDays(-7);
            dtTo.Value = DateTime.Today;
            ApplyGridStyles();
        }
        private void btnLoad_Click(object s, EventArgs e)
        {
            var from = dtFrom.Value.Date; var to = dtTo.Value.Date;
            var sales = _service.SalesByDateRange(from, to).Select(x => new { Ngay = x.Date, Tong = x.Total }).ToList();
            dgvDaily.DataSource = sales;
            chartDaily.Series["DoanhThu"].Points.Clear();
            foreach (var r in sales) chartDaily.Series["DoanhThu"].Points.AddXY(r.Ngay.ToString("dd/MM"), r.Tong);
            var tops = _service.TopProducts(from, to).Select(x => new { SanPham = x.Product, SoLuong = x.Quantity, DoanhThu = x.Amount }).ToList();
            dgvTop.DataSource = tops;
            chartTop.Series["SoLuong"].Points.Clear();
            foreach (var r in tops) chartTop.Series["SoLuong"].Points.AddXY(r.SanPham, r.SoLuong);
            var cust = _service.SalesPerCustomer(from, to).Select(x => new { KhachHang = x.Customer, DoanhThu = x.Amount }).ToList();
            dgvCustomer.DataSource = cust;
            chartCustomer.Series["DoanhThuKH"].Points.Clear();
            foreach (var r in cust) chartCustomer.Series["DoanhThuKH"].Points.AddXY(r.KhachHang, r.DoanhThu);
            LocalizeReportHeaders();
            RandomizeChartColors();
        }

        private void LocalizeReportHeaders()
        {
            void Set(DataGridView dgv, string prop, string header)
            { if (dgv.Columns.Contains(prop)) dgv.Columns[prop].HeaderText = header; }
            Set(dgvDaily, "Ngay", "Ngày");
            Set(dgvDaily, "Tong", "Tổng");
            Set(dgvTop, "SanPham", "Sản phẩm");
            Set(dgvTop, "SoLuong", "Số lượng");
            Set(dgvTop, "DoanhThu", "Doanh thu");
            Set(dgvCustomer, "KhachHang", "Khách hàng");
            Set(dgvCustomer, "DoanhThu", "Doanh thu");
        }

        private void ApplyGridStyles()
        {
            DataGridView[] grids = { dgvDaily, dgvTop, dgvCustomer };
            foreach (var g in grids)
            {
                g.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
                g.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.SteelBlue;
                g.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
                g.BorderStyle = BorderStyle.None;
            }
        }

        private void RandomizeChartColors()
        {
            void ColorSeries(System.Windows.Forms.DataVisualization.Charting.Series s)
            {
                foreach (var p in s.Points)
                {
                    p.Color = System.Drawing.Color.FromArgb(255, _rnd.Next(40, 200), _rnd.Next(40, 200), _rnd.Next(40, 200));
                }
            }
            ColorSeries(chartDaily.Series["DoanhThu"]);
            ColorSeries(chartTop.Series["SoLuong"]);
            ColorSeries(chartCustomer.Series["DoanhThuKH"]);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "report.csv" })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    var sb = new System.Text.StringBuilder();
                    // Active tab decide which grid
                    DataGridView grid = null;
                    if (tab.SelectedTab == tabDaily) grid = dgvDaily; else if (tab.SelectedTab == tabTop) grid = dgvTop; else if (tab.SelectedTab == tabCustomer) grid = dgvCustomer;
                    if (grid == null) return;
                    // headers
                    var headers = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => Escape(c.HeaderText));
                    sb.AppendLine(string.Join(",", headers));
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var cells = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => Escape(Convert.ToString(row.Cells[c.Index].Value)));
                        sb.AppendLine(string.Join(",", cells));
                    }
                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Đã xuất CSV.");
                }
            }
        }
        private string Escape(string v)
        {
            if (v == null) return ""; if (v.Contains("\"") || v.Contains(",")) return "\"" + v.Replace("\"", "\"\"") + "\""; return v;
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = "report.pdf" })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    // Simple PDF: render chart image + table text via iTextSharp if available else fallback to image-only PDF using PrintDocument -> not adding external package now.
                    // Fallback: create a bitmap combining chart + grid text then embed into a very basic PDF (unsupported natively) -> so we will implement chart+grid bitmap and save as PNG alongside.
                    // To keep inside current dependencies, we instead export a PNG snapshot (notify user) if PDF lib absent.
                    MessageBox.Show("Chức năng PDF cần thêm thư viện iTextSharp. Tạm thời xuất PNG cùng thư mục.");
                    var bmp = new System.Drawing.Bitmap(tab.Width, tab.Height);
                    tab.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height));
                    var pngPath = System.IO.Path.ChangeExtension(sfd.FileName, ".png");
                    bmp.Save(pngPath, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show("Đã lưu " + pngPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi export: " + ex.Message);
                }
            }
        }
    }
}
