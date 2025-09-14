using System;
using System.Windows.Forms;
using WindowsFormsApp1.Models;

namespace WindowsFormsApp1.Forms
{
    public partial class CustomerEditForm : Form
    {
        public Customer Customer { get; private set; }
        private readonly bool _isNew;
        public CustomerEditForm(Customer customer = null)
        {
            _isNew = customer == null;
            Customer = customer == null ? new Customer { Active = true } : Clone(customer);
            InitializeComponent();
            if (!_isNew) txtCode.ReadOnly = true;
            Bind();
        }
        private Customer Clone(Customer c) => new Customer { Id = c.Id, Code = c.Code, Name = c.Name, Phone = c.Phone, Address = c.Address, Active = c.Active, CreatedAt = c.CreatedAt };
        private void Bind()
        {
            txtCode.Text = Customer.Code;
            txtName.Text = Customer.Name;
            txtPhone.Text = Customer.Phone;
            txtAddress.Text = Customer.Address;
            chkActive.Checked = Customer.Active;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Tên không được trống"); return; }
            if (_isNew && string.IsNullOrWhiteSpace(txtCode.Text)) { MessageBox.Show("Mã không được trống"); return; }
            Customer.Code = txtCode.Text.Trim();
            Customer.Name = txtName.Text.Trim();
            Customer.Phone = txtPhone.Text.Trim();
            Customer.Address = txtAddress.Text.Trim();
            Customer.Active = chkActive.Checked;
            DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;
    }
}
