using System.Windows.Forms;

namespace WindowsFormsApp1.Forms
{
    partial class ProductEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtCode;
        private TextBox txtName;
        private ComboBox cboCategory;
        private NumericUpDown numPrice;
        private NumericUpDown numStock;
        private CheckBox chkActive;
        private Button btnOK;
        private Button btnCancel;
        private Label lblCode; private Label lblName; private Label lblCat; private Label lblPrice; private Label lblStock; private Label lblActive;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCode = new TextBox();
            this.txtName = new TextBox();
            this.cboCategory = new ComboBox();
            this.numPrice = new NumericUpDown();
            this.numStock = new NumericUpDown();
            this.chkActive = new CheckBox();
            this.btnOK = new Button();
            this.btnCancel = new Button();
            this.lblCode = new Label();
            this.lblName = new Label();
            this.lblCat = new Label();
            this.lblPrice = new Label();
            this.lblStock = new Label();
            this.lblActive = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            this.SuspendLayout();
            // labels
            this.lblCode.Text = "Mã"; this.lblCode.Left = 20; this.lblCode.Top = 20; this.lblCode.AutoSize = true;
            this.lblName.Text = "Tên"; this.lblName.Left = 20; this.lblName.Top = 60; this.lblName.AutoSize = true;
            this.lblCat.Text = "Danh mục"; this.lblCat.Left = 20; this.lblCat.Top = 100; this.lblCat.AutoSize = true;
            this.lblPrice.Text = "Giá"; this.lblPrice.Left = 20; this.lblPrice.Top = 140; this.lblPrice.AutoSize = true;
            this.lblStock.Text = "Tồn"; this.lblStock.Left = 20; this.lblStock.Top = 180; this.lblStock.AutoSize = true;
            this.lblActive.Text = "Hoạt động"; this.lblActive.Left = 20; this.lblActive.Top = 220; this.lblActive.AutoSize = true;
            // txtCode
            this.txtCode.Left = 120; this.txtCode.Top = 16; this.txtCode.Width = 220;
            // txtName
            this.txtName.Left = 120; this.txtName.Top = 56; this.txtName.Width = 320;
            // cboCategory
            this.cboCategory.Left = 120; this.cboCategory.Top = 96; this.cboCategory.Width = 220; this.cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            // numPrice
            this.numPrice.Left = 120; this.numPrice.Top = 136; this.numPrice.Width = 120; this.numPrice.Maximum = 100000000; this.numPrice.DecimalPlaces = 0; this.numPrice.ThousandsSeparator = true;
            // numStock
            this.numStock.Left = 120; this.numStock.Top = 176; this.numStock.Width = 120; this.numStock.Maximum = 1000000;
            // chkActive
            this.chkActive.Left = 120; this.chkActive.Top = 216; this.chkActive.Width = 120;
            // btnOK
            this.btnOK.Text = "Lưu"; this.btnOK.Left = 200; this.btnOK.Top = 270; this.btnOK.Width = 80; this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // btnCancel
            this.btnCancel.Text = "Hủy"; this.btnCancel.Left = 300; this.btnCancel.Top = 270; this.btnCancel.Width = 80; this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // form
            this.ClientSize = new System.Drawing.Size(480, 330);
            this.Controls.AddRange(new Control[] { lblCode, txtCode, lblName, txtName, lblCat, cboCategory, lblPrice, numPrice, lblStock, numStock, lblActive, chkActive, btnOK, btnCancel });
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.Text = "Sản phẩm";
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
