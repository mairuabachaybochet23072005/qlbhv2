using System.Windows.Forms;
namespace WindowsFormsApp1.Forms
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer components = null; private TextBox txtCode; private ComboBox cboCustomer; private DateTimePicker dtpDate; private DataGridView dgvLines; private Button btnAddLine, btnRemoveLine, btnOK, btnCancel; private Label l1, l2, l3, l4, lTotal, lTotalText; private BindingSource bs;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            txtCode = new TextBox(); cboCustomer = new ComboBox(); dtpDate = new DateTimePicker(); dgvLines = new DataGridView(); btnAddLine = new Button(); btnRemoveLine = new Button(); btnOK = new Button(); btnCancel = new Button(); l1 = new Label(); l2 = new Label(); l3 = new Label(); l4 = new Label(); lTotal = new Label(); lTotalText = new Label();
            l1.Text = "Mã"; l2.Text = "Khách hàng"; l3.Text = "Ngày"; l4.Text = "Dòng hàng"; lTotalText.Text = "Tổng"; lTotal.Text = "0"; lTotal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            int xL = 20, xC = 130, top = 18, gap = 36; l1.SetBounds(xL, top, 100, 24); txtCode.SetBounds(xC, top - 4, 180, 24); top += gap; l2.SetBounds(xL, top, 100, 24); cboCustomer.SetBounds(xC, top - 4, 260, 24); top += gap; l3.SetBounds(xL, top, 100, 24); dtpDate.SetBounds(xC, top - 4, 180, 24); top += gap; l4.SetBounds(xL, top, 100, 24);
            dgvLines.SetBounds(20, top + 24, 600, 260);
            dgvLines.AllowUserToAddRows = false; dgvLines.AutoGenerateColumns = false; dgvLines.RowHeadersVisible = false; dgvLines.EditMode = DataGridViewEditMode.EditOnEnter;
            var colProduct = new DataGridViewComboBoxColumn() { Name = "colProduct", HeaderText = "Sản phẩm", DataPropertyName = "ProductId", Width = 180 }; var colName = new DataGridViewTextBoxColumn() { Name = "colName", HeaderText = "Tên", DataPropertyName = "ProductName", ReadOnly = true, Width = 160 }; var colQty = new DataGridViewTextBoxColumn() { Name = "colQty", HeaderText = "SL", DataPropertyName = "Quantity", Width = 60 }; var colPrice = new DataGridViewTextBoxColumn() { Name = "colPrice", HeaderText = "Giá", DataPropertyName = "UnitPrice", ReadOnly = true, Width = 100 }; var colAmount = new DataGridViewTextBoxColumn() { Name = "colAmount", HeaderText = "Thành tiền", Width = 110, ReadOnly = true };
            dgvLines.Columns.AddRange(new DataGridViewColumn[] { colProduct, colName, colQty, colPrice, colAmount });
            dgvLines.CellValueChanged += dgvLines_CellValueChanged; dgvLines.CurrentCellDirtyStateChanged += dgvLines_CurrentCellDirtyStateChanged; dgvLines.CellEndEdit += dgvLines_CellEndEdit; dgvLines.EditingControlShowing += dgvLines_EditingControlShowing; dgvLines.DataError += dgvLines_DataError; dgvLines.CellValidating += dgvLines_CellValidating;
            btnAddLine.Text = "+"; btnAddLine.SetBounds(630, top + 24, 40, 30); btnAddLine.Click += btnAddLine_Click; btnRemoveLine.Text = "-"; btnRemoveLine.SetBounds(630, top + 60, 40, 30); btnRemoveLine.Click += btnRemoveLine_Click;
            btnOK.Text = "Lưu"; btnCancel.Text = "Hủy"; btnOK.SetBounds(420, top + 300, 80, 32); btnCancel.SetBounds(520, top + 300, 80, 32); btnOK.Click += btnOK_Click; btnCancel.Click += btnCancel_Click;
            lTotalText.SetBounds(20, top + 300, 60, 32); lTotal.SetBounds(90, top + 300, 140, 32);
            Controls.AddRange(new Control[] { l1, txtCode, l2, cboCustomer, l3, dtpDate, l4, dgvLines, btnAddLine, btnRemoveLine, lTotalText, lTotal, btnOK, btnCancel });
            Text = "Đơn hàng"; StartPosition = FormStartPosition.CenterParent; ClientSize = new System.Drawing.Size(700, top + 350); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        }
    }
}
