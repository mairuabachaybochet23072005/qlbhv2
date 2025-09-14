using System;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1.Models;
using WindowsFormsApp1.DAO;

namespace WindowsFormsApp1.Forms
{
    public partial class ProductEditForm : Form
    {
        private readonly ICategoryDao _categoryDao;
        public Product Product { get; private set; }
        private bool _isNew;

        public ProductEditForm(IProductDao productDao, ICategoryDao categoryDao, Product product = null)
        {
            _categoryDao = categoryDao;
            _isNew = product == null;
            Product = product != null ? Clone(product) : new Product { Active = true, Price = 0, Stock = 0 };
            InitializeComponent();
            txtCode.ReadOnly = !_isNew; // cho phép sinh mã bên ngoài nếu muốn
            LoadCategories();
            BindData();
        }

        private Product Clone(Product p)
        {
            return new Product
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                CategoryId = p.CategoryId,
                Price = p.Price,
                Stock = p.Stock,
                Active = p.Active,
                CreatedAt = p.CreatedAt
            };
        }

        private void LoadCategories()
        {
            var cats = _categoryDao.GetAll().OrderBy(c => c.Name).ToList();
            cboCategory.DisplayMember = "Name";
            cboCategory.ValueMember = "Id";
            cboCategory.DataSource = cats;
            cboCategory.SelectedValue = Product.CategoryId ?? (cats.Any() ? cats.First().Id : Guid.Empty);
        }

        private void BindData()
        {
            txtCode.Text = Product.Code;
            txtName.Text = Product.Name;
            numPrice.Value = Product.Price >= numPrice.Minimum && Product.Price <= numPrice.Maximum ? Product.Price : 0;
            numStock.Value = Product.Stock >= numStock.Minimum && Product.Stock <= numStock.Maximum ? Product.Stock : 0;
            chkActive.Checked = Product.Active;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Tên không được trống");
                return;
            }
            if (_isNew && string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Mã không được trống");
                return;
            }
            Product.Code = txtCode.Text.Trim();
            Product.Name = txtName.Text.Trim();
            Product.CategoryId = cboCategory.SelectedValue is Guid g ? g : (Guid?)null;
            Product.Price = numPrice.Value;
            Product.Stock = (int)numStock.Value;
            Product.Active = chkActive.Checked;
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
