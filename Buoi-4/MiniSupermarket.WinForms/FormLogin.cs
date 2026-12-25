namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                bool success = await ApiClientService.LoginAsync(username, password);
                if (success)
                {
                    using var mainShell = new FormMainShell();
                    this.Hide();
                    mainShell.ShowDialog();

                    // Nếu đăng xuất từ FormMainShell thì mở lại FormLogin để đổi tài khoản khác
                    if (mainShell.IsLogoutRequested)
                    {
                        txtPass.Clear();
                        this.Show();
                        txtUser.Focus();
                        txtUser.SelectAll();
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                {
                    string msg = string.IsNullOrWhiteSpace(ApiClientService.LastLoginError)
                        ? "Sai tài khoản hoặc mật khẩu!"
                        : ApiClientService.LastLoginError;
                    MessageBox.Show(msg, "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server API (http://localhost:5238):\n" + ex.Message,
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }
    }
}
