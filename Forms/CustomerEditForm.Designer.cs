using System.Windows.Forms;
namespace WindowsFormsApp1.Forms
{
    partial class CustomerEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtCode; private TextBox txtName; private TextBox txtPhone; private TextBox txtAddress; private CheckBox chkActive; private Button btnOK; private Button btnCancel; private Label l1, l2, l3, l4, l5;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            txtCode = new TextBox(); txtName = new TextBox(); txtPhone = new TextBox(); txtAddress = new TextBox(); chkActive = new CheckBox(); btnOK = new Button(); btnCancel = new Button(); l1 = new Label(); l2 = new Label(); l3 = new Label(); l4 = new Label(); l5 = new Label();
            l1.Text = "Mã"; l2.Text = "Tên"; l3.Text = "Điện thoại"; l4.Text = "Địa chỉ"; l5.Text = "Hoạt động";
            int xL = 20, xC = 130; int top = 20; int gap = 38;
            l1.SetBounds(xL, top, 80, 24); txtCode.SetBounds(xC, top - 4, 220, 24); top += gap;
            l2.SetBounds(xL, top, 80, 24); txtName.SetBounds(xC, top - 4, 300, 24); top += gap;
            l3.SetBounds(xL, top, 80, 24); txtPhone.SetBounds(xC, top - 4, 220, 24); top += gap;
            l4.SetBounds(xL, top, 80, 24); txtAddress.SetBounds(xC, top - 4, 300, 24); top += gap;
            l5.SetBounds(xL, top, 80, 24); chkActive.SetBounds(xC, top - 4, 120, 24);
            btnOK.Text = "Lưu"; btnCancel.Text = "Hủy"; btnOK.SetBounds(200, top + 40, 80, 30); btnCancel.SetBounds(300, top + 40, 80, 30);
            btnOK.Click += btnOK_Click; btnCancel.Click += btnCancel_Click;
            Controls.AddRange(new Control[] { l1, txtCode, l2, txtName, l3, txtPhone, l4, txtAddress, l5, chkActive, btnOK, btnCancel });
            Text = "Khách hàng"; StartPosition = FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(480, top + 100); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        }
    }
}
