using System;
using System.Windows.Forms;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Forms
{
    public partial class CategoryEditForm : Form
    {
        public Category Category { get; private set; }
        private bool _isNew;
        public CategoryEditForm(Category category = null)
        {
            _isNew = category == null;
            Category = category == null ? new Category { Active = true } : Clone(category);
            InitializeComponent();
            if (!_isNew) txtCode.ReadOnly = true;
            Bind();
        }
        private Category Clone(Category c) => new Category { Id = c.Id, Code = c.Code, Name = c.Name, Description = c.Description, Active = c.Active };
        private void Bind() { txtCode.Text = Category.Code; txtName.Text = Category.Name; txtDesc.Text = Category.Description; chkActive.Checked = Category.Active; }
        private void btnOK_Click(object s, EventArgs e) { if (_isNew && string.IsNullOrWhiteSpace(txtCode.Text)) { MessageBox.Show("Mã không được trống"); return; } if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Tên không được trống"); return; } Category.Code = txtCode.Text.Trim(); Category.Name = txtName.Text.Trim(); Category.Description = txtDesc.Text.Trim(); Category.Active = chkActive.Checked; DialogResult = DialogResult.OK; }
        private void btnCancel_Click(object s, EventArgs e) => DialogResult = DialogResult.Cancel;
    }
}
