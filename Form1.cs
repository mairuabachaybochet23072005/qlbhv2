using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using WindowsFormsApp1.Data;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.Services;
using WindowsFormsApp1.DAO;
using WindowsFormsApp1.DAO.InMemory; // (có thể bỏ sau nếu không cần)
using WindowsFormsApp1.Forms;
//using WindowsFormsApp1.DAO.SqlServer; // bỏ SQL Server
using WindowsFormsApp1.DAO.Ef;
using System.Configuration;
using System.Drawing.Printing;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
    // Luôn dùng EF + SQLite
    private IDaoFactory _factory; 
        private IProductDao ProductDao => _factory.ProductDao;
        private ICustomerDao CustomerDao => _factory.CustomerDao;
        private ICategoryDao CategoryDao => _factory.CategoryDao;
        private IOrderDao OrderDao => _factory.OrderDao;
        private BindingSource _bsProducts = new BindingSource();
        private BindingSource _bsCustomers = new BindingSource();
        private BindingSource _bsCategories = new BindingSource();
        private BindingSource _bsOrders = new BindingSource();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _factory = new EfDaoFactory();
            this.Text += " [SQLite/EF]";
            RefreshAll();
        }

        private void RefreshAll()
        {
            _bsProducts.DataSource = null; _bsProducts.DataSource = ProductDao.GetAll().ToList();
            dgvProducts.DataSource = _bsProducts;
            _bsCustomers.DataSource = null; _bsCustomers.DataSource = CustomerDao.GetAll().ToList();
            dgvCustomers.DataSource = _bsCustomers;
            _bsCategories.DataSource = null; _bsCategories.DataSource = CategoryDao.GetAll().ToList();
            dgvCategories.DataSource = _bsCategories;
            var customers = CustomerDao.GetAll().ToList();
            _bsOrders.DataSource = null; _bsOrders.DataSource = OrderDao.GetAll().Select(o => new { o.Id, o.Code, o.OrderDate, Customer = customers.FirstOrDefault(c => c.Id == o.CustomerId)?.Name, o.Total }).ToList();
            dgvOrders.DataSource = _bsOrders;
            HideIdColumns();
            LocalizeHeaders();
        }

        private void LocalizeHeaders()
        {
            void Set(DataGridView dgv, string prop, string header)
            {
                if (dgv.Columns.Contains(prop)) dgv.Columns[prop].HeaderText = header;
            }
            // Products
            Set(dgvProducts, "Code", "Mã");
            Set(dgvProducts, "Name", "Tên sản phẩm");
            Set(dgvProducts, "CategoryId", "Danh mục");
            Set(dgvProducts, "Price", "Giá");
            // Customers
            Set(dgvCustomers, "Code", "Mã");
            Set(dgvCustomers, "Name", "Tên khách hàng");
            Set(dgvCustomers, "Phone", "Điện thoại");
            // Categories
            Set(dgvCategories, "Code", "Mã");
            Set(dgvCategories, "Name", "Danh mục");
            // Orders (anonymous projection fields)
            Set(dgvOrders, "Code", "Mã đơn");
            Set(dgvOrders, "OrderDate", "Ngày");
            Set(dgvOrders, "Customer", "Khách hàng");
            Set(dgvOrders, "Total", "Tổng tiền");
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Find print button (from designer panelTop) and toggle visibility
            var printBtn = this.Controls.Find("btnPrintInvoice", true).FirstOrDefault() as Button;
            if (printBtn != null)
            {
                var ordersTab = tabMain.TabPages.Cast<TabPage>().FirstOrDefault(tp => tp == tabOrders);
                printBtn.Enabled = (tabMain.SelectedTab == ordersTab);
            }
        }

        private void HideIdColumns()
        {
            void Hide(DataGridView dgv)
            {
                if (dgv == null) return;
                if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
            }
            Hide(dgvProducts);
            Hide(dgvCustomers);
            Hide(dgvCategories);
            Hide(dgvOrders);
        }

        #region Product CRUD
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var count = ProductDao.GetAll().Count();
            var code = "P" + (count + 1).ToString("D3");
            var form = new ProductEditForm(ProductDao, CategoryDao, new Product { Code = code });
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                ProductDao.Add(form.Product);
                RefreshAll();
            }
        }
        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            var item = (Product)dgvProducts.CurrentRow.DataBoundItem;
            var form = new ProductEditForm(ProductDao, CategoryDao, item);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                ProductDao.Update(form.Product);
                RefreshAll();
            }
        }
        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            var item = (Product)dgvProducts.CurrentRow.DataBoundItem;
            if (MessageBox.Show("Xóa sản phẩm?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ProductDao.Delete(item.Id);
                RefreshAll();
            }
        }
        private void btnExportProducts_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "products.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExcelExporter.ExportProducts(sfd.FileName, ProductDao.GetAll());
                    MessageBox.Show("Đã xuất file.");
                }
            }
        }
        #endregion

        #region Customer CRUD
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            var count = CustomerDao.GetAll().Count();
            var code = "C" + (count + 1).ToString("D3");
            var form = new CustomerEditForm(new Customer { Code = code });
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                CustomerDao.Add(form.Customer);
                RefreshAll();
            }
        }
        private void btnEditCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            var item = (Customer)dgvCustomers.CurrentRow.DataBoundItem;
            var form = new CustomerEditForm(item);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                CustomerDao.Update(form.Customer);
                RefreshAll();
            }
        }
        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            var item = (Customer)dgvCustomers.CurrentRow.DataBoundItem;
            if (MessageBox.Show("Xóa khách hàng?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CustomerDao.Delete(item.Id);
                RefreshAll();
            }
        }
        private void btnExportCustomers_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "customers.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExcelExporter.ExportCustomers(sfd.FileName, CustomerDao.GetAll());
                    MessageBox.Show("Đã xuất file.");
                }
            }
        }
        #endregion

        #region Category CRUD
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            var count = CategoryDao.GetAll().Count();
            var code = "DM" + (count + 1).ToString("D3");
            var form = new CategoryEditForm(new Category { Code = code });
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                CategoryDao.Add(form.Category);
                RefreshAll();
            }
        }
        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;
            var item = (Category)dgvCategories.CurrentRow.DataBoundItem;
            var form = new CategoryEditForm(item);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                CategoryDao.Update(form.Category);
                RefreshAll();
            }
        }
        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;
            var item = (Category)dgvCategories.CurrentRow.DataBoundItem;
            if (MessageBox.Show("Xóa danh mục?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CategoryDao.Delete(item.Id);
                RefreshAll();
            }
        }
        private void btnExportCategories_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "categories.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExcelExporter.ExportCategories(sfd.FileName, CategoryDao.GetAll());
                    MessageBox.Show("Đã xuất file.");
                }
            }
        }
        #endregion

        #region Orders
        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            if (!CustomerDao.GetAll().Any()) { MessageBox.Show("Chưa có khách hàng"); return; }
            if (!ProductDao.GetAll().Any()) { MessageBox.Show("Chưa có sản phẩm"); return; }
            var count = OrderDao.GetAll().Count();
            var code = "O" + (count + 1).ToString("D4");
            var form = new OrderEditForm(CustomerDao, ProductDao, new Order { Code = code });
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                OrderDao.Add(form.Order);
                RefreshAll();
            }
        }
        private void btnEditOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            dynamic row = dgvOrders.CurrentRow.DataBoundItem;
            Guid id = row.Id;
            var order = OrderDao.GetAll().FirstOrDefault(o => o.Id == id);
            if (order == null) return;
            var form = new OrderEditForm(CustomerDao, ProductDao, order);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                OrderDao.Update(form.Order);
                RefreshAll();
            }
        }
        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            dynamic row = dgvOrders.CurrentRow.DataBoundItem;
            Guid id = row.Id;
            if (MessageBox.Show("Xóa đơn hàng?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                OrderDao.Delete(id);
                RefreshAll();
            }
        }
        #endregion

        private void BtnReports_Click(object sender, EventArgs e)
        {
            var svc = new ReportService(OrderDao, ProductDao, CustomerDao);
            using (var f = new ReportsForm(svc))
            {
                f.ShowDialog(this);
            }
        }

        private Order GetSelectedOrderFull()
        {
            if (dgvOrders.CurrentRow == null) return null;
            dynamic row = dgvOrders.CurrentRow.DataBoundItem;
            Guid id = row.Id;
            return OrderDao.GetAll().FirstOrDefault(o => o.Id == id);
        }

        private void BtnPrintInvoice_Click(object sender, EventArgs e)
        {
            var order = GetSelectedOrderFull();
            if (order == null) { MessageBox.Show("Chọn đơn hàng"); return; }
            PrintDocument pd = new PrintDocument();
            pd.DocumentName = $"Invoice_{order.Code}";
            pd.PrintPage += (s, ev) => DrawInvoice(ev, order);
            using (var dlg = new PrintPreviewDialog { Document = pd, Width = 1000, Height = 800 })
            {
                try { dlg.ShowDialog(this); } catch (Exception ex) { MessageBox.Show("Lỗi in: " + ex.Message); }
            }
        }

        private void DrawInvoice(PrintPageEventArgs ev, Order order)
        {
            float y = 40; float left = 50; var g = ev.Graphics; var font = new Font("Arial", 10); var bold = new Font("Arial", 10, FontStyle.Bold);
            g.DrawString("HÓA ĐƠN BÁN HÀNG", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, left, y); y += 30;
            g.DrawString($"Mã: {order.Code}", font, Brushes.Black, left, y); y += 18;
            g.DrawString($"Ngày: {order.OrderDate:dd/MM/yyyy HH:mm}", font, Brushes.Black, left, y); y += 18;
            g.DrawString($"Khách: {CustomerDao.Get(order.CustomerId)?.Name}", font, Brushes.Black, left, y); y += 25;
            g.DrawLine(Pens.Black, left, y, left + 700, y); y += 5;
            g.DrawString("Sản phẩm", bold, Brushes.Black, left, y);
            g.DrawString("SL", bold, Brushes.Black, left + 320, y);
            g.DrawString("Đơn giá", bold, Brushes.Black, left + 370, y);
            g.DrawString("Thành tiền", bold, Brushes.Black, left + 470, y);
            y += 20; g.DrawLine(Pens.Black, left, y, left + 700, y); y += 5;
            foreach (var l in order.Lines)
            {
                decimal amount = l.Quantity * l.UnitPrice;
                g.DrawString(l.ProductName, font, Brushes.Black, left, y);
                g.DrawString(l.Quantity.ToString(), font, Brushes.Black, left + 320, y);
                g.DrawString(l.UnitPrice.ToString("N0"), font, Brushes.Black, left + 370, y);
                g.DrawString(amount.ToString("N0"), font, Brushes.Black, left + 470, y);
                y += 18;
                if (y > ev.MarginBounds.Bottom - 100) { ev.HasMorePages = true; return; }
            }
            y += 10; g.DrawLine(Pens.Black, left, y, left + 700, y); y += 10;
            g.DrawString($"TỔNG: {order.Lines.Sum(l => l.Quantity * l.UnitPrice):N0}", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, left + 470, y);
        }

        private string Prompt(string text, string defaultValue = "")
        {
            var form = new Form() { Width = 400, Height = 150, Text = text, StartPosition = FormStartPosition.CenterParent };
            var txt = new TextBox() { Left = 20, Top = 20, Width = 340, Text = defaultValue };
            var ok = new Button() { Text = "OK", Left = 200, Width = 70, Top = 60, DialogResult = DialogResult.OK };
            var cancel = new Button() { Text = "Hủy", Left = 290, Width = 70, Top = 60, DialogResult = DialogResult.Cancel };
            form.Controls.Add(txt); form.Controls.Add(ok); form.Controls.Add(cancel);
            form.AcceptButton = ok; form.CancelButton = cancel;
            return form.ShowDialog(this) == DialogResult.OK ? txt.Text : null;
        }
    }
}
