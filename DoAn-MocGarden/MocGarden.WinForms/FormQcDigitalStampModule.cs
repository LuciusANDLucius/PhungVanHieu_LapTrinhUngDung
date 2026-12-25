using System.Diagnostics;
using System.Net.Http.Json;

namespace MocGarden.WinForms
{
    public class FormQcDigitalStampModule : Form
    {
        private readonly DataGridView _dgvBatches = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        private readonly CheckBox _chkOnlyPending = new() { Text = "Chỉ hiện lô đang chờ QC duyệt (Pending_QC)", Checked = true, AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

        private readonly Label _lblDossierSummary = new() { Dock = DockStyle.Top, Height = 190, Font = new Font("Segoe UI", 9.2F), BackColor = Color.FromArgb(245, 249, 246), Padding = new Padding(10) };
        private readonly CheckBox _chk1Expiry = new() { Text = "1. Đã kiểm tra Hạn dùng Giấy chứng nhận còn hiệu lực", AutoSize = true };
        private readonly CheckBox _chk2Scope = new() { Text = "2. Đã đối chiếu Sản phẩm nằm trong Phạm vi được cấp phép", AutoSize = true };
        private readonly CheckBox _chk3Acreage = new() { Text = "3. Đã kiểm chứng Mã vùng trồng & Diện tích / Thời gian cách ly", AutoSize = true };
        private readonly CheckBox _chk4Org = new() { Text = "4. Đã tra cứu Tổ chức cấp (TQC / Vinacontrol / Quacert / GlobalG.A.P.)", AutoSize = true };
        private readonly TextBox _txtQcNotes = new() { Width = 385, Height = 54, Multiline = true, Text = "Hồ sơ chứng từ gốc hợp lệ, đạt đủ 4 tiêu chí chất lượng Mộc Garden." };

        private List<BatchVm> _batches = new();
        private BatchVm? _selected;

        public FormQcDigitalStampModule()
        {
            BackColor = Color.White;
            bool isStrictQc = EnterpriseSession.Role == "QC";

            var topBar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.White, Padding = new Padding(12, 10, 12, 6) };
            _chkOnlyPending.Location = new Point(14, 12);
            _chkOnlyPending.CheckedChanged += async (_, _) => await LoadBatchesAsync();

            var btnRefresh = new Button { Text = "🔄 Tải lại hồ sơ", Location = new Point(365, 8), Size = new Size(130, 30) };
            btnRefresh.Click += async (_, _) => await LoadBatchesAsync();
            topBar.Controls.AddRange(new Control[] { _chkOnlyPending, btnRefresh });

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 630 };
            split.Panel1.Controls.Add(_dgvBatches);

            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14), BackColor = Color.White, AutoScroll = true };
            _lblDossierSummary.Text = "Chọn một lô hàng bên trái để xem hồ sơ chứng từ gốc và thực hiện ký Dấu mộc số QC...";

            var btnOpenCertScan = new Button
            {
                Text = "🖼️ Xem Ảnh Chứng Từ Gốc",
                Size = new Size(188, 34),
                Location = new Point(14, 204),
                BackColor = Color.FromArgb(41, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOpenCertScan.FlatAppearance.BorderSize = 0;
            btnOpenCertScan.Click += (_, _) =>
            {
                if (_selected == null || string.IsNullOrEmpty(_selected.CertificateImageUrl)) return;
                string url = EnterpriseSession.ApiBaseUrl.TrimEnd('/') + _selected.CertificateImageUrl;
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            };

            var btnOpenPortal = new Button
            {
                Text = "🔗 Cổng Tổ chức Chứng nhận",
                Size = new Size(192, 34),
                Location = new Point(208, 204),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOpenPortal.FlatAppearance.BorderSize = 0;
            btnOpenPortal.Click += (_, _) =>
            {
                if (_selected == null || string.IsNullOrEmpty(_selected.VerifyPortalUrl)) return;
                Process.Start(new ProcessStartInfo(_selected.VerifyPortalUrl) { UseShellExecute = true });
            };

            var lblCriteria = new Label
            {
                Text = "ĐỐI CHIẾU 4 TIÊU CHÍ BẮT BUỘC TRƯỚC KHI KÝ MỘC SỐ:",
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(110, 44, 140),
                AutoSize = true,
                Location = new Point(14, 250)
            };

            _chk1Expiry.Location = new Point(16, 276);
            _chk2Scope.Location = new Point(16, 302);
            _chk3Acreage.Location = new Point(16, 328);
            _chk4Org.Location = new Point(16, 354);

            var lblNote = new Label { Text = "Nhận xét thẩm định của QC:", AutoSize = true, Location = new Point(14, 386), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _txtQcNotes.Location = new Point(14, 408);

            var btnApproveStamp = new Button
            {
                Text = isStrictQc
                    ? "🛡️ ĐÓNG DẤU MỘC SỐ PHÊ DUYỆT (APPROVED)"
                    : "🔒 CHỈ VAI TRÒ [QC] MỚI ĐƯỢC KÝ DẤU MỘC SỐ (CHỐNG GIAN LẬN)",
                Location = new Point(14, 474),
                Size = new Size(385, 44),
                BackColor = isStrictQc ? Color.FromArgb(22, 138, 76) : Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Enabled = isStrictQc
            };
            btnApproveStamp.FlatAppearance.BorderSize = 0;
            btnApproveStamp.Click += BtnApproveStamp_Click;

            var btnReject = new Button
            {
                Text = "❌ Từ chối Lô hàng (Rejected)",
                Location = new Point(14, 526),
                Size = new Size(385, 34),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = isStrictQc
            };
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.Click += BtnReject_Click;

            rightPanel.Controls.AddRange(new Control[]
            {
                btnReject, btnApproveStamp, _txtQcNotes, lblNote,
                _chk4Org, _chk3Acreage, _chk2Scope, _chk1Expiry, lblCriteria,
                btnOpenPortal, btnOpenCertScan, _lblDossierSummary
            });
            split.Panel2.Controls.Add(rightPanel);

            Controls.Add(split);
            Controls.Add(topBar);

            _dgvBatches.CellClick += DgvBatches_CellClick;
            Load += async (_, _) => await LoadBatchesAsync();
        }

        private async Task LoadBatchesAsync()
        {
            try
            {
                using var client = EnterpriseApi.CreateClient();
                string endpoint = _chkOnlyPending.Checked ? "batches?status=Pending_QC" : "batches";
                _batches = await client.GetFromJsonAsync<List<BatchVm>>(endpoint) ?? new();

                _dgvBatches.DataSource = _batches.Select(b => new
                {
                    b.BatchId,
                    b.BatchCode,
                    b.ProductName,
                    Nguon = b.SourceType,
                    SoLuong = $"{b.InitialQty:0.##} {b.UnitName}",
                    ChungNhan = b.CertificateNo,
                    ToChuc = b.CertOrganization,
                    TrangThai = b.ApprovalStatus,
                    NguoiTao = b.CreatedByUsername
                }).ToList();

                if (_batches.Count > 0)
                {
                    SelectBatch(_batches[0]);
                }
                else
                {
                    _selected = null;
                    _lblDossierSummary.Text = "Hiện không có lô hàng nào ở trạng thái Pending_QC.\n(Bỏ tích ô lọc phía trên để xem toàn bộ các lô đã đóng dấu mộc số).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách thẩm định QC: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvBatches_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _batches.Count)
            {
                SelectBatch(_batches[e.RowIndex]);
            }
        }

        private void SelectBatch(BatchVm b)
        {
            _selected = b;
            string extra = b.SourceType switch
            {
                "SelfGrown_VietGAP" => $"Luống canh tác: {b.PlotCode} | Mã vùng: {b.GrowingAreaCode}",
                "Domestic_Partner" => $"Hợp đồng: {b.ContractNo} | Mã vùng: {b.GrowingAreaCode}",
                _ => $"Xuất xứ: {b.OriginCountry} | Hải quan: {b.CustomsDeclarationNo} | Kiểm dịch: {b.PhytosanitaryNo}"
            };

            _lblDossierSummary.Text =
                $"📦 LÔ HÀNG: {b.BatchCode} — {b.ProductName}\n" +
                $"• Nguồn: {b.SourceType} | Khối lượng: {b.InitialQty:0.###} {b.UnitName}\n" +
                $"• Giấy chứng nhận: {b.CertificateNo} ({b.CertOrganization} - HSD: {b.CertExpiryDate:dd/MM/yyyy})\n" +
                $"• Chủ sở hữu: {b.HolderName} ({b.AreaHectares} ha)\n" +
                $"• Phạm vi cấp phép: {b.AllowedProductScope}\n" +
                $"• Chi tiết nguồn: {extra}\n" +
                $"• Dấu mộc số: {b.DigitalStampHash ?? "[CHƯA KÝ DUYỆT]"}";
        }

        private async void BtnApproveStamp_Click(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync($"batches/{_selected.BatchId}/qc-approve", new
                {
                    CheckedExpiry = _chk1Expiry.Checked,
                    CheckedScope = _chk2Scope.Checked,
                    CheckedAcreage = _chk3Acreage.Checked,
                    CheckedOrganization = _chk4Org.Checked,
                    ReviewNotes = _txtQcNotes.Text.Trim()
                });

                string raw = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "ĐÃ ĐÓNG DẤU MỘC SỐ QC THÀNH CÔNG", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _chk1Expiry.Checked = _chk2Scope.Checked = _chk3Acreage.Checked = _chk4Org.Checked = false;
                    await LoadBatchesAsync();
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Chưa đủ điều kiện đóng dấu mộc số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnReject_Click(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync($"batches/{_selected.BatchId}/qc-reject", new
                {
                    Reason = _txtQcNotes.Text.Trim()
                });
                string raw = await res.Content.ReadAsStringAsync();
                MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Kết quả từ chối lô", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadBatchesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
