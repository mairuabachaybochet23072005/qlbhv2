using System;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        public Models.User LoggedInUser { get; private set; }
        public LoginForm(AuthService authService)
        {
            _authService = authService;
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = _authService.Login(txtUser.Text.Trim(), txtPass.Text);
            if (user == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoggedInUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
