using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

namespace MocGarden.WinForms
{
    public class FormAdminAndDashboardModule : Form
    {
        private readonly Label _lblKpiRevenue = new() { Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 38) };
        private readonly Label _lblKpiTiers = new() { Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 40) };
        private readonly Label _lblKpiWaste = new() { Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(14, 38) };
        private readonly DataGridView _dgvNearExpiry = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false };
        private readonly DataGridView _dgvCashierRev = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false };

        private readonly DataGridView _dgvCerts = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        private readonly DataGridView _dgvUsers = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

        private List<CertificateVm> _certs = new();

        public FormAdminAndDashboardModule()
        {
            BackColor = Color.White;
            bool isAdmin = EnterpriseSession.Role == "Admin";

            var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.6F) };
            var tabDash = new TabPage("1. Dashboard Báo cáo Doanh thu, Tồn kho Đa tầng & Cảnh báo Hạn dùng FEFO");
            var tabCerts = new TabPage("2. Hồ sơ Pháp lý Chứng nhận (VietGAP / GlobalG.A.P.) & Upload Ảnh gốc");
            var tabUsers = new TabPage("3. Quản trị Tài khoản 5 Vai trò Độc lập");

            BuildDashboardTab(tabDash);
            BuildCertificatesTab(tabCerts, isAdmin || EnterpriseSession.Role == "QC");
            if (isAdmin)
            {
                BuildUsersTab(tabUsers);
                tabs.TabPages.AddRange(new[] { tabDash, tabCerts, tabUsers });
            }
            else
            {
                tabs.TabPages.AddRange(new[] { tabDash, tabCerts });
            }

            Controls.Add(tabs);
            Load += async (_, _) => await ReloadAllAsync();
        }

        private void BuildDashboardTab(TabPage page)
        {
            var kpiPanel = new Panel { Dock = DockStyle.Top, Height = 106, Padding = new Padding(6) };

            var card1 = MakeKpiCard("TỔNG DOANH THU & ĐƠN POS", Color.FromArgb(22, 138, 76), 8, 320);
            card1.Controls.Add(_lblKpiRevenue);

            var card2 = MakeKpiCard("TỒN KHO ĐA TẦNG (TẦNG 2 LẠNH/MÁT ➔ KỆ TẦNG 1)", Color.FromArgb(41, 100, 180), 338, 410);
            card2.Controls.Add(_lblKpiTiers);

            var card3 = MakeKpiCard("CHỜ QC DUYỆT & TỔNG HỦY HAO HỤT", Color.FromArgb(211, 84, 0), 758, 300);
            card3.Controls.Add(_lblKpiWaste);

            kpiPanel.Controls.AddRange(new Control[] { card1, card2, card3 });

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 540 };
            var lblLeft = new Label { Text = "⚠️ Các Lô hàng cần ưu tiên đẩy bán FEFO (Sắp hết hạn trong 5 ngày):", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Padding = new Padding(6) };
            split.Panel1.Controls.Add(_dgvNearExpiry);
            split.Panel1.Controls.Add(lblLeft);

            var lblRight = new Label { Text = "💰 Doanh thu theo Thu ngân (Stored Procedure sp_GetRevenueByCashier):", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Padding = new Padding(6) };
            split.Panel2.Controls.Add(_dgvCashierRev);
            split.Panel2.Controls.Add(lblRight);

            page.Controls.Add(split);
            page.Controls.Add(kpiPanel);
        }

        private void BuildCertificatesTab(TabPage page, bool canEdit)
        {
            var topBar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.FromArgb(247, 250, 252), Padding = new Padding(10) };

            var btnUploadImg = new Button
            {
                Text = "📤 Upload Ảnh Chứng Từ Gốc cho Hồ sơ đang chọn",
                Location = new Point(12, 10),
                Size = new Size(330, 34),
                BackColor = Color.FromArgb(22, 138, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = canEdit
            };
            btnUploadImg.FlatAppearance.BorderSize = 0;
            btnUploadImg.Click += BtnUploadCertImage_Click;

            var btnViewImg = new Button
            {
                Text = "🖼️ Xem Bản Chụp Chứng Từ",
                Location = new Point(352, 10),
                Size = new Size(200, 34),
                BackColor = Color.FromArgb(41, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnViewImg.FlatAppearance.BorderSize = 0;
            btnViewImg.Click += (_, _) =>
            {
                if (_dgvCerts.CurrentRow == null || _dgvCerts.CurrentRow.Index >= _certs.Count) return;
                var c = _certs[_dgvCerts.CurrentRow.Index];
                if (!string.IsNullOrEmpty(c.CertificateImageUrl))
                {
                    Process.Start(new ProcessStartInfo(EnterpriseSession.ApiBaseUrl.TrimEnd('/') + c.CertificateImageUrl) { UseShellExecute = true });
                }
            };

            var btnToggleSuspend = new Button
            {
                Text = "⏸️ Đình chỉ / Kích hoạt lại Giấy phép",
                Location = new Point(562, 10),
                Size = new Size(255, 34),
                BackColor = Color.FromArgb(211, 84, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = canEdit
            };
            btnToggleSuspend.FlatAppearance.BorderSize = 0;
            btnToggleSuspend.Click += BtnToggleCertSuspend_Click;

            topBar.Controls.AddRange(new Control[] { btnUploadImg, btnViewImg, btnToggleSuspend });
            page.Controls.Add(_dgvCerts);
            page.Controls.Add(topBar);
        }

        private void BuildUsersTab(TabPage page)
        {
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(247, 250, 252) };
            var txtU = new TextBox { PlaceholderText = "Username mới...", Location = new Point(12, 16), Width = 140 };
            var txtName = new TextBox { PlaceholderText = "Họ và tên nhân viên...", Location = new Point(160, 16), Width = 200 };
            var txtPass = new TextBox { Text = "123456", Location = new Point(368, 16), Width = 110 };
            var cboRole = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(486, 16), Width = 140 };
            cboRole.Items.AddRange(new object[] { "FarmStaff", "QC", "Warehouse", "Cashier", "Admin" });
            cboRole.SelectedIndex = 0;

            var btnAdd = new Button { Text = "+ Tạo Nhân sự", Location = new Point(636, 14), Size = new Size(135, 30), BackColor = Color.FromArgb(22, 138, 76), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += async (_, _) =>
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("master/users", new
                {
                    Username = txtU.Text.Trim(),
                    Password = txtPass.Text.Trim(),
                    FullName = txtName.Text.Trim(),
                    Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
                });
                MessageBox.Show(EnterpriseApi.ExtractMessage(await res.Content.ReadAsStringAsync()), "Quản trị tài khoản");
                await ReloadAllAsync();
            };

            var btnLock = new Button { Text = "🔒 Khóa / Mở TK chọn", Location = new Point(780, 14), Size = new Size(165, 30), BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnLock.FlatAppearance.BorderSize = 0;
            btnLock.Click += async (_, _) =>
            {
                if (_dgvUsers.CurrentRow?.DataBoundItem is not UserVm u) return;
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PutAsync($"master/users/{u.UserId}/toggle-lock", null);
                MessageBox.Show(EnterpriseApi.ExtractMessage(await res.Content.ReadAsStringAsync()), "Trạng thái tài khoản");
                await ReloadAllAsync();
            };

            topPanel.Controls.AddRange(new Control[] { txtU, txtName, txtPass, cboRole, btnAdd, btnLock });
            page.Controls.Add(_dgvUsers);
            page.Controls.Add(topPanel);
        }

        private static Panel MakeKpiCard(string title, Color bg, int x, int w)
        {
            var p = new Panel { BackColor = bg, Location = new Point(x, 6), Size = new Size(w, 88) };
            var lbl = new Label { Text = title, ForeColor = Color.FromArgb(230, 245, 235), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), AutoSize = true, Location = new Point(14, 12) };
            p.Controls.Add(lbl);
            return p;
        }

        private async Task ReloadAllAsync()
        {
            try
            {
                using var client = EnterpriseApi.CreateClient();
                string dashRaw = await client.GetStringAsync("reports/dashboard");
                using (var doc = JsonDocument.Parse(dashRaw))
                {
                    var r = doc.RootElement;
                    decimal rev = r.GetProperty("totalRevenue").GetDecimal();
                    int ord = r.GetProperty("totalOrders").GetInt32();
                    _lblKpiRevenue.Text = $"{rev:N0} đ ({ord} đơn)";

                    decimal t2Cool = r.GetProperty("tier2CoolTotal").GetDecimal();
                    decimal t2Cold = r.GetProperty("tier2DeepColdTotal").GetDecimal();
                    decimal t1 = r.GetProperty("tier1ShelfTotal").GetDecimal();
                    _lblKpiTiers.Text = $"T2 Mát: {t2Cool:0.#} | T2 Lạnh sâu: {t2Cold:0.#} | Kệ T1: {t1:0.#}";

                    int pending = r.GetProperty("pendingQcBatches").GetInt32();
                    decimal disp = r.GetProperty("totalDisposedQty").GetDecimal();
                    _lblKpiWaste.Text = $"Chờ QC: {pending} lô | Đã hủy: {disp:0.#}";

                    _dgvNearExpiry.DataSource = JsonSerializer.Deserialize<List<NearExpiryRow>>(r.GetProperty("nearExpiryBatches").GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    _dgvCashierRev.DataSource = JsonSerializer.Deserialize<List<CashierRevRow>>(r.GetProperty("cashierStats").GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                // Uu tien nap bang Doanh thu Thu ngan truc tiep tu Stored Procedure sp_GetRevenueByCashier (Buoi 5 - Tiet 3)
                try
                {
                    var spResp = await client.GetAsync("reports/revenue-by-cashier");
                    if (spResp.IsSuccessStatusCode)
                    {
                        using var spDoc = JsonDocument.Parse(await spResp.Content.ReadAsStringAsync());
                        if (spDoc.RootElement.TryGetProperty("data", out var spData))
                        {
                            _dgvCashierRev.DataSource = JsonSerializer.Deserialize<List<SpCashierRevRow>>(spData.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        }
                    }
                }
                catch { }

                _certs = await client.GetFromJsonAsync<List<CertificateVm>>("master/certificates") ?? new();
                _dgvCerts.DataSource = _certs.Select(c => new
                {
                    c.CertificateId,
                    c.CertificateNo,
                    c.StandardName,
                    c.CertOrganization,
                    c.HolderName,
                    c.AllowedProductScope,
                    HanDung = c.ExpiryDate.ToString("dd/MM/yyyy"),
                    c.Status,
                    c.CertificateImageUrl
                }).ToList();

                if (EnterpriseSession.Role == "Admin")
                {
                    _dgvUsers.DataSource = await client.GetFromJsonAsync<List<UserVm>>("master/users");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải Dashboard quản trị: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnUploadCertImage_Click(object? sender, EventArgs e)
        {
            if (_dgvCerts.CurrentRow == null || _dgvCerts.CurrentRow.Index >= _certs.Count) return;
            var cert = _certs[_dgvCerts.CurrentRow.Index];

            using var ofd = new OpenFileDialog
            {
                Filter = "Hình ảnh chứng từ (*.jpg;*.jpeg;*.png;*.webp;*.svg)|*.jpg;*.jpeg;*.png;*.webp;*.svg"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string? url = await EnterpriseApi.UploadCertificateImageAsync(ofd.FileName);
                using var client = EnterpriseApi.CreateClient();
                await client.PutAsJsonAsync($"master/certificates/{cert.CertificateId}/status", new
                {
                    Status = cert.Status,
                    CertificateImageUrl = url
                });
                MessageBox.Show($"Đã tải lên và gắn ảnh chứng từ gốc ({url}) cho giấy phép {cert.CertificateNo}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ReloadAllAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi upload ảnh chứng từ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnToggleCertSuspend_Click(object? sender, EventArgs e)
        {
            if (_dgvCerts.CurrentRow == null || _dgvCerts.CurrentRow.Index >= _certs.Count) return;
            var cert = _certs[_dgvCerts.CurrentRow.Index];
            string nextStatus = cert.Status == "Active" ? "Suspended" : "Active";

            using var client = EnterpriseApi.CreateClient();
            var res = await client.PutAsJsonAsync($"master/certificates/{cert.CertificateId}/status", new { Status = nextStatus });
            MessageBox.Show(EnterpriseApi.ExtractMessage(await res.Content.ReadAsStringAsync()), "Cập nhật hiệu lực chứng nhận");
            await ReloadAllAsync();
        }

        private class NearExpiryRow
        {
            public string BatchCode { get; set; } = "";
            public string ProductName { get; set; } = "";
            public string SourceType { get; set; } = "";
            public string ExpiryDate { get; set; } = "";
            public decimal Tier2Qty { get; set; }
            public decimal Tier1Qty { get; set; }
        }

        private class CashierRevRow
        {
            public string CashierUsername { get; set; } = "";
            public int TotalOrders { get; set; }
            public decimal TotalRevenue { get; set; }
            public int TotalPoints { get; set; }
        }

        private class SpCashierRevRow
        {
            public string CashierUsername { get; set; } = "";
            public int TotalOrders { get; set; }
            public decimal TotalRevenue { get; set; }
            public int TotalPointsAwarded { get; set; }
        }
    }
}
