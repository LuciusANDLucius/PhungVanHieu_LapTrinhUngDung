using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private int _selectedUserId = 0;

        public FormUserManagement()
        {
            InitializeComponent();
            SetupUsersGrid();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
        }

        private void SetupUsersGrid()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Mã NV", Width = 75 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Username", HeaderText = "Tên đăng nhập", Width = 160 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Họ và tên nhân viên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Role", HeaderText = "Vai trò (Role)", Width = 140 });
            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Đang hoạt động", Width = 130 });
        }

        private async void FormUserManagement_Load(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chức năng này chỉ dành riêng cho Quản trị viên (Admin)!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var users = await client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.Rows[e.RowIndex].DataBoundItem is UserDto u)
            {
                _selectedUserId = u.UserId > 0 ? u.UserId : u.Id;
                txtUsername.Text = u.Username;
                txtFullName.Text = u.FullName;
                txtPassword.Clear();
                cboRole.SelectedItem = u.Role;
                lblSelectedStatus.Text = $"Đang chọn: #{_selectedUserId} - {u.Username} ({(u.IsActive ? "Hoạt động" : "Đang khóa")})";
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var res = await client.PostAsJsonAsync("users", newUser);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show($"Không thể tạo tài khoản ({res.StatusCode}):\n{err}", "Thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách để đặt lại mật khẩu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPass = string.IsNullOrWhiteSpace(txtPassword.Text) ? "123456" : txtPassword.Text.Trim();
            if (MessageBox.Show($"Đặt lại mật khẩu cho tài khoản '{txtUsername.Text}' thành '{newPass}'?",
                "Xác nhận Reset mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var res = await client.PutAsJsonAsync($"users/{_selectedUserId}/reset-password", new { NewPassword = newPass });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Đã đặt lại mật khẩu thành '{newPass}' thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Clear();
                }
                else
                {
                    string err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show("Không thể đặt lại mật khẩu: " + err, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnToggleLock_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách để Khóa / Mở khóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var res = await client.PutAsync($"users/{_selectedUserId}/toggle-lock", null);
                string body = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã cập nhật trạng thái Khóa / Mở khóa tài khoản!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                }
                else
                {
                    MessageBox.Show("Không thể thay đổi trạng thái khóa:\n" + body, "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            ClearInputs();
            await LoadUsersAsync();
        }

        private void ClearInputs()
        {
            _selectedUserId = 0;
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cboRole.SelectedIndex = 1;
            lblSelectedStatus.Text = "Chưa chọn tài khoản";
        }
    }
}
