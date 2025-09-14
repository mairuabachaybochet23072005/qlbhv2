using System.Windows.Forms;
namespace WindowsFormsApp1.Forms
{
    partial class CategoryEditForm
    {
        private System.ComponentModel.IContainer components = null; private TextBox txtCode, txtName, txtDesc; private CheckBox chkActive; private Button btnOK, btnCancel; private Label l1, l2, l3, l4;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            txtCode = new TextBox(); txtName = new TextBox(); txtDesc = new TextBox(); chkActive = new CheckBox(); btnOK = new Button(); btnCancel = new Button(); l1 = new Label(); l2 = new Label(); l3 = new Label(); l4 = new Label();
            l1.Text = "Mã"; l2.Text = "Tên"; l3.Text = "Mô tả"; l4.Text = "Hoạt động";
            int xL = 20, xC = 120, top = 20, gap = 38; l1.SetBounds(xL, top, 80, 24); txtCode.SetBounds(xC, top - 4, 200, 24); top += gap; l2.SetBounds(xL, top, 80, 24); txtName.SetBounds(xC, top - 4, 300, 24); top += gap; l3.SetBounds(xL, top, 80, 24); txtDesc.SetBounds(xC, top - 4, 300, 60); txtDesc.Multiline = true; top += gap + 30; l4.SetBounds(xL, top, 80, 24); chkActive.SetBounds(xC, top - 4, 120, 24);
            btnOK.Text = "Lưu"; btnCancel.Text = "Hủy"; btnOK.SetBounds(200, top + 50, 80, 30); btnCancel.SetBounds(300, top + 50, 80, 30); btnOK.Click += btnOK_Click; btnCancel.Click += btnCancel_Click;
            Controls.AddRange(new Control[] { l1, txtCode, l2, txtName, l3, txtDesc, l4, chkActive, btnOK, btnCancel }); Text = "Danh mục"; StartPosition = FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(500, top + 120); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        }
    }
}
