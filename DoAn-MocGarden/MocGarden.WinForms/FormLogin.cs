namespace MocGarden.WinForms
{
    public class FormLogin : Form
    {
        private readonly TextBox _txtApiUrl = new() { Text = "http://localhost:5250", Width = 290 };
        private readonly TextBox _txtTraceUrl = new() { Text = EnterpriseSession.PublicTraceBaseUrl, Width = 290 };
        private readonly TextBox _txtUser = new() { Text = "qc01", Width = 290, Font = new Font("Segoe UI", 10.5F) };
        private readonly TextBox _txtPass = new() { Text = "123456", Width = 290, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 10.5F) };
        private readonly Button _btnLogin = new() { Text = "ĐĂNG NHẬP HỆ THỐNG ĐA TẦNG", Width = 290, Height = 42 };

        public FormLogin()
        {
            Text = "Đăng nhập — Hệ thống Đa tầng Mộc Garden (SV: Phùng Văn Hiếu - 2124110192)";
            ClientSize = new Size(520, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            var header = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = Color.FromArgb(20, 54, 38) };
            var lblTitle = new Label
            {
                Text = "🌿 TIỆM RAU CỦ QUẢ SẠCH MỘC GARDEN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(55, 16)
            };
            var lblSub = new Label
            {
                Text = "Quản lý 3 Nguồn hàng • Dấu mộc số QC • Kho đa tầng FEFO • QR Chống giả",
                ForeColor = Color.FromArgb(180, 235, 200),
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(42, 50)
            };
            header.Controls.AddRange(new Control[] { lblTitle, lblSub });

            AddField("Tài khoản:", _txtUser, 108);
            AddField("Mật khẩu:", _txtPass, 146);
            AddField("API Server:", _txtApiUrl, 186);
            AddField("URL Tem QR:", _txtTraceUrl, 222);

            _btnLogin.Location = new Point(165, 265);
            _btnLogin.BackColor = Color.FromArgb(22, 138, 76);
            _btnLogin.ForeColor = Color.White;
            _btnLogin.FlatStyle = FlatStyle.Flat;
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnLogin.Click += BtnLogin_Click;

            var lblQuick = new Label
            {
                Text = "Chọn nhanh 5 vai trò độc lập để kiểm thử (Mật khẩu: 123456):",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Location = new Point(26, 324)
            };

            var flowRoles = new FlowLayoutPanel
            {
                Location = new Point(24, 346),
                Size = new Size(475, 64),
                WrapContents = true
            };

            flowRoles.Controls.Add(MakeRoleChip("🌱 Trang trại (farm01)", "farm01", Color.FromArgb(39, 174, 96)));
            flowRoles.Controls.Add(MakeRoleChip("🛡️ QC Dấu mộc (qc01)", "qc01", Color.FromArgb(142, 68, 173)));
            flowRoles.Controls.Add(MakeRoleChip("🏭 Thủ kho (warehouse01)", "warehouse01", Color.FromArgb(41, 128, 185)));
            flowRoles.Controls.Add(MakeRoleChip("🛒 Thu ngân (cashier01)", "cashier01", Color.FromArgb(211, 84, 0)));
            flowRoles.Controls.Add(MakeRoleChip("⚙️ Admin (admin)", "admin", Color.FromArgb(44, 62, 80)));

            Controls.AddRange(new Control[] { flowRoles, lblQuick, _btnLogin, header });
            AcceptButton = _btnLogin;
        }

        private void AddField(string caption, TextBox box, int y)
        {
            var lbl = new Label { Text = caption, AutoSize = true, Location = new Point(45, y + 4), Font = new Font("Segoe UI", 9.5F) };
            box.Location = new Point(165, y);
            Controls.Add(lbl);
            Controls.Add(box);
        }

        private Button MakeRoleChip(string text, string username, Color color)
        {
            var btn = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 28,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                Margin = new Padding(3)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (_, _) =>
            {
                _txtUser.Text = username;
                _txtPass.Text = "123456";
            };
            return btn;
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            EnterpriseSession.ApiBaseUrl = _txtApiUrl.Text.Trim();
            EnterpriseSession.PublicTraceBaseUrl = _txtTraceUrl.Text.Trim();

            _btnLogin.Enabled = false;
            try
            {
                if (await EnterpriseApi.LoginAsync(_txtUser.Text.Trim(), _txtPass.Text.Trim()))
                {
                    using var shell = new FormEnterpriseShell();
                    Hide();
                    shell.ShowDialog();

                    if (shell.IsLogoutRequested)
                    {
                        Show();
                    }
                    else
                    {
                        Close();
                    }
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.LastError, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể kết nối Backend API tại {EnterpriseSession.ApiBaseUrl}:\n{ex.Message}",
                    "Lỗi kết nối máy chủ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) _btnLogin.Enabled = true;
            }
        }
    }
}
