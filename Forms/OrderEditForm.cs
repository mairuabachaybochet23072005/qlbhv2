using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.DAO;

namespace WindowsFormsApp1.Forms
{
    public partial class OrderEditForm : Form
    {
        private readonly ICustomerDao _customerDao;
        private readonly IProductDao _productDao;
        public Order Order { get; private set; }
        private bool _isNew;
        private BindingSource _bsLines = new BindingSource();
        private List<OrderLine> _lines;
        // Constructor dành cho Designer
        public OrderEditForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                Order = new Order();
                _lines = new List<OrderLine>();
                _bsLines.DataSource = _lines;
                dgvLines.DataSource = _bsLines;
                return;
            }
        }

        private List<Product> _productsCache;

        public OrderEditForm(ICustomerDao customerDao, IProductDao productDao, Order order = null)
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return; // tránh chạy logic khi mở designer
            _customerDao = customerDao; _productDao = productDao;
            _isNew = order == null;
            Order = order == null ? new Order { OrderDate = DateTime.Now } : Clone(order);
            _productsCache = _productDao.GetAll().OrderBy(p => p.Name).ToList();
            _lines = Order.Lines.Select(l => new OrderLine { Id = l.Id == Guid.Empty ? Guid.NewGuid() : l.Id, OrderId = Order.Id, ProductId = l.ProductId, ProductName = l.ProductName, Quantity = l.Quantity, UnitPrice = l.UnitPrice }).ToList();
            LoadCustomers();
            LoadProductsColumn();
            Bind();
        }
        private Order Clone(Order o) => new Order { Id = o.Id, Code = o.Code, CustomerId = o.CustomerId, OrderDate = o.OrderDate, Lines = o.Lines.ToList() };
        private void LoadCustomers() { var list = _customerDao.GetAll().OrderBy(c => c.Name).ToList(); cboCustomer.DisplayMember = "Name"; cboCustomer.ValueMember = "Id"; cboCustomer.DataSource = list; if (Order.CustomerId != Guid.Empty) cboCustomer.SelectedValue = Order.CustomerId; }
        private void LoadProductsColumn()
        {
            var colObj = dgvLines.Columns["colProduct"] as DataGridViewComboBoxColumn;
            if (_productDao == null || colObj == null) return;
            if (_productsCache == null) _productsCache = _productDao.GetAll().OrderBy(p => p.Name).ToList();
            colObj.DisplayMember = "Name";
            colObj.ValueMember = "Id";
            colObj.DataSource = _productsCache;
        }

        private void Bind() { txtCode.Text = Order.Code; dtpDate.Value = Order.OrderDate; _bsLines.DataSource = _lines; dgvLines.DataSource = _bsLines; Recalc(); }
        private void btnAddLine_Click(object s, EventArgs e)
        {
            if (_productsCache == null) _productsCache = _productDao.GetAll().OrderBy(p => p.Name).ToList();
            var prod = _productsCache.FirstOrDefault();
            var line = new OrderLine { Id = Guid.NewGuid(), OrderId = Order.Id, Quantity = 1 };
            if (prod != null)
            {
                line.ProductId = prod.Id;
                line.ProductName = prod.Name;
                line.UnitPrice = prod.Price;
            }
            _lines.Add(line);
            _bsLines.ResetBindings(false);
            Recalc();
        }
        private void btnRemoveLine_Click(object s, EventArgs e) { if (dgvLines.CurrentRow == null) return; var line = (OrderLine)dgvLines.CurrentRow.DataBoundItem; _lines.Remove(line); _bsLines.ResetBindings(false); Recalc(); }
        private void dgvLines_CellValueChanged(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var col = dgvLines.Columns[e.ColumnIndex];
            var line = (OrderLine)dgvLines.Rows[e.RowIndex].DataBoundItem;
            bool requireReset = false;
            if (col.Name == "colProduct")
            {
                if (_productsCache == null) _productsCache = _productDao.GetAll().OrderBy(p => p.Name).ToList();
                var prod = _productsCache.FirstOrDefault(p => p.Id == line.ProductId);
                if (prod != null)
                {
                    line.ProductName = prod.Name;
                    line.UnitPrice = prod.Price;
                }
                else
                {
                    line.ProductName = null;
                    line.UnitPrice = 0;
                }
                requireReset = true; // name & price columns need refresh
            }
            else if (col.Name == "colQty")
            {
                // ensure quantity integer >0 handled by validating; amount cell will format via recalc
            }
            Recalc();
            if (requireReset) _bsLines.ResetBindings(false);
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Gán sự kiện CellFormatting (nếu chưa) để hiển thị Thành tiền mà không lưu
            //if (!dgvLines.CellFormattingHandled)
            //{
            //    dgvLines.CellFormatting += (s2, ev) =>
            //    {
            //        if (ev.RowIndex >= 0 && dgvLines.Columns[ev.ColumnIndex].Name == "colAmount")
            //        {
            //            var ln = dgvLines.Rows[ev.RowIndex].DataBoundItem as OrderLine;
            //            if (ln != null) ev.Value = (ln.Quantity * ln.UnitPrice).ToString("N0");
            //        }
            //    };
            //    dgvLines.CellFormattingHandled = true;
            //}
        }
        private void dgvLines_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var col = dgvLines.Columns[e.ColumnIndex];
            if (col.Name == "colQty")
            {
                if (!int.TryParse(Convert.ToString(e.FormattedValue), out var qty) || qty <= 0)
                {
                    MessageBox.Show("Số lượng phải > 0");
                    e.Cancel = true;
                }
            }
        }
        private void dgvLines_EditingControlShowing(object s, DataGridViewEditingControlShowingEventArgs e) { e.Control.Leave += (s2, e2) => { dgvLines.CommitEdit(DataGridViewDataErrorContexts.Commit); }; }
        private void dgvLines_CurrentCellDirtyStateChanged(object s, EventArgs e) { if (dgvLines.IsCurrentCellDirty) dgvLines.CommitEdit(DataGridViewDataErrorContexts.Commit); }
        private void Recalc()
        {
            decimal total = _lines.Sum(l => l.Quantity * l.UnitPrice);
            this.Text = $"Đơn hàng";
            var lbl = this.Controls.Find("lTotal", true).FirstOrDefault() as Label;
            if (lbl != null) lbl.Text = total.ToString("N0");
        }
        private void dgvLines_CellEndEdit(object s, DataGridViewCellEventArgs e) { Recalc(); }
        private void dgvLines_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Chặn exception combo product không hợp lệ, chỉ bỏ qua
            e.ThrowException = false;
        }

        private void btnOK_Click(object s, EventArgs e)
        {
            dgvLines.EndEdit();
            _bsLines.EndEdit();
            if (string.IsNullOrWhiteSpace(txtCode.Text)) { MessageBox.Show("Mã không được trống"); return; }
            if (cboCustomer.SelectedValue == null) { MessageBox.Show("Chọn khách hàng"); return; }
            if (!_lines.Any()) { MessageBox.Show("Chưa có dòng hàng"); return; }
            // Bổ sung ProductName & OrderId nếu thiếu
            var prodCache = _productDao.GetAll().ToDictionary(p => p.Id, p => p);
            foreach (var l in _lines)
            {
                if (l.OrderId == Guid.Empty) l.OrderId = Order.Id;
                if ((l.ProductName == null || l.ProductName.Trim().Length == 0) && prodCache.TryGetValue(l.ProductId, out var pr))
                {
                    l.ProductName = pr.Name;
                    if (l.UnitPrice <= 0) l.UnitPrice = pr.Price;
                }
            }
            Order.Code = txtCode.Text.Trim();
            Order.CustomerId = (Guid)cboCustomer.SelectedValue;
            Order.OrderDate = dtpDate.Value;
            Order.Lines = _lines.Where(l => l.ProductId != Guid.Empty).ToList();
            DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object s, EventArgs e) { DialogResult = DialogResult.Cancel; }
    }
}
