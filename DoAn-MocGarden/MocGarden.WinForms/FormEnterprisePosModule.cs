using System.Net.Http.Json;
using System.Text.Json;

namespace MocGarden.WinForms
{
    public class FormEnterprisePosModule : Form
    {
        private readonly TextBox _txtScannerInput = new() { Width = 285, Font = new Font("Segoe UI", 11F), PlaceholderText = "Quét Tem Serial / Lô / PLU + Enter..." };
        private readonly NumericUpDown _nudScaleKg = new() { DecimalPlaces = 3, Increment = 0.150m, Minimum = 0.050m, Maximum = 500m, Value = 0.850m, Width = 105, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
        private readonly DataGridView _dgvCart = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

        private readonly TextBox _txtPhone = new() { Width = 195, Font = new Font("Segoe UI", 10F), PlaceholderText = "VD: 0901122334" };
        private readonly Label _lblCustomerInfo = new() { Text = "Khách vãng lai (ID #15)", ForeColor = Color.DimGray, AutoSize = true };
        private readonly Label _lblTotal = new() { Text = "0 đ", Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Color.FromArgb(22, 128, 72), TextAlign = ContentAlignment.MiddleRight, BackColor = Color.FromArgb(236, 250, 242), Size = new Size(305, 56) };
        private readonly TextBox _txtCash = new() { Width = 305, Font = new Font("Segoe UI", 12F) };
        private readonly Label _lblChange = new() { Text = "0 đ", Font = new Font("Segoe UI", 13F, FontStyle.Bold), AutoSize = true };

        private readonly List<PosCartLineVm> _cart = new();
        private int _customerId = 15;
        private int _lastOrderId = 0;
        private readonly Label _lblCacheStatus = new() { Text = "Bộ đệm DataTable: Đang nạp...", ForeColor = Color.FromArgb(22, 128, 72), Font = new Font("Segoe UI", 8.5F, FontStyle.Italic), AutoSize = true };
        private readonly Random _rng = new();

        public FormEnterprisePosModule()
        {
            BackColor = Color.FromArgb(242, 246, 243);
            KeyPreview = true;
            bool isCashier = EnterpriseSession.Role == "Cashier";

            // KHU VUC PHAI: THANH TOAN & KHACH HANG
            var panelRight = new Panel { Dock = DockStyle.Right, Width = 340, BackColor = Color.White, Padding = new Padding(16) };
            var lblPayHead = new Label { Text = "THANH TOÁN QUẦY POS TẦNG 1", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 14) };

            var lblPh = new Label { Text = "SĐT Khách hàng tích điểm:", AutoSize = true, Location = new Point(16, 52), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _txtPhone.Location = new Point(16, 74);
            var btnFindCust = new Button { Text = "Tra cứu", Location = new Point(218, 73), Size = new Size(102, 28), BackColor = Color.FromArgb(52, 73, 94), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnFindCust.FlatAppearance.BorderSize = 0;
            btnFindCust.Click += async (_, _) => await LookupCustomerAsync();
            _lblCustomerInfo.Location = new Point(16, 108);

            var lblTotHead = new Label { Text = "TỔNG TIỀN THANH TOÁN:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 148) };
            _lblTotal.Location = new Point(16, 172);

            var lblCashHead = new Label { Text = "Tiền khách đưa (VNĐ):", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 244) };
            _txtCash.Location = new Point(16, 268);
            _txtCash.TextChanged += (_, _) => RecalcTotal();

            var lblChgHead = new Label { Text = "Tiền thừa trả khách:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 310) };
            _lblChange.Location = new Point(16, 334);

            var btnCheckout = new Button
            {
                Text = isCashier ? "✅ THANH TOÁN ACID (F9)" : "🔒 CHỈ THU NGÂN ĐƯỢC THANH TOÁN",
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(16, 510),
                Size = new Size(305, 52),
                BackColor = isCashier ? Color.FromArgb(22, 138, 76) : Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                Enabled = isCashier
            };
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Click += BtnCheckout_Click;

            var btnClear = new Button
            {
                Text = "🗑️ Hủy giỏ hàng",
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(16, 570),
                Size = new Size(305, 36),
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (_, _) => { _cart.Clear(); RefreshCartGrid(); };

            panelRight.Controls.AddRange(new Control[]
            {
                lblPayHead, lblPh, _txtPhone, btnFindCust, _lblCustomerInfo,
                lblTotHead, _lblTotal, lblCashHead, _txtCash, lblChgHead, _lblChange,
                btnCheckout, btnClear
            });

            // KHU VUC TRAI: MAY QUET HID + CAN DIEN TU + KICH BAN TEST NHANH
            var panelLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 8, 0) };
            var scanPanel = new Panel { Dock = DockStyle.Top, Height = 112, BackColor = Color.White, Padding = new Padding(10) };

            var lblScan = new Label { Text = "🔫 Quét HID:", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Location = new Point(10, 16) };
            _txtScannerInput.Location = new Point(102, 12);
            _txtScannerInput.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(_txtScannerInput.Text))
                {
                    e.SuppressKeyPress = true;
                    string code = _txtScannerInput.Text.Trim();
                    _txtScannerInput.Clear();
                    await ScanAndAddCodeAsync(code);
                }
            };

            var lblWeight = new Label { Text = "⚖️ Cân (Kg):", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), AutoSize = true, Location = new Point(398, 16) };
            _nudScaleKg.Location = new Point(488, 12);

            var btnReadScale = new Button
            {
                Text = "⚖️ Đọc cân điện tử",
                Location = new Point(600, 11),
                Size = new Size(138, 30),
                BackColor = Color.FromArgb(108, 52, 131),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold)
            };
            btnReadScale.FlatAppearance.BorderSize = 0;
            btnReadScale.Click += (_, _) =>
            {
                decimal simulatedKg = Math.Round(0.450m + (decimal)_rng.NextDouble() * 1.850m, 3);
                _nudScaleKg.Value = simulatedKg;
            };

            // Cac nut mo phong quet nhanh ngay tai quay
            var flowDemo = new FlowLayoutPanel { Location = new Point(10, 52), Size = new Size(730, 54), WrapContents = true };
            flowDemo.Controls.Add(MakeQuickScanChip("🥬 Quét Tem Khay Cải Xanh (MG-VG01-0003)", "MG-VG01-0003", Color.FromArgb(22, 138, 76)));
            flowDemo.Controls.Add(MakeQuickScanChip("🍅 Quét Tem Cà Chua Bi (MG-ND01-0001)", "MG-ND01-0001", Color.FromArgb(41, 100, 180)));
            flowDemo.Controls.Add(MakeQuickScanChip("🍎 Bán Cân Táo Envy Organic (PLU 93616)", "93616", Color.FromArgb(108, 52, 131)));
            flowDemo.Controls.Add(MakeQuickScanChip("⚠️ Test Quét Tem ĐÃ BÁN (MG-VG01-0001)", "MG-VG01-0001", Color.FromArgb(211, 84, 0)));
            flowDemo.Controls.Add(MakeQuickScanChip("🚨 Test Lô QUÁ HẠN / THU HỒI", "LOT-ND-OLD-EXPIRED", Color.FromArgb(180, 30, 30)));

            scanPanel.Controls.AddRange(new Control[] { lblScan, _txtScannerInput, lblWeight, _nudScaleKg, btnReadScale, flowDemo });

            var bottomActions = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.White };
            var btnRemoveRow = new Button { Text = "Xóa dòng chọn khỏi giỏ", Location = new Point(10, 7), Size = new Size(165, 30) };
            btnRemoveRow.Click += (_, _) =>
            {
                if (_dgvCart.CurrentRow?.DataBoundItem != null && _dgvCart.CurrentRow.Index >= 0 && _dgvCart.CurrentRow.Index < _cart.Count)
                {
                    _cart.RemoveAt(_dgvCart.CurrentRow.Index);
                    RefreshCartGrid();
                }
            };

            var btnCancelOrder = new Button
            {
                Text = "↩️ Hủy đơn & Hoàn kho/Tem (ACID)",
                Location = new Point(185, 7),
                Size = new Size(235, 30),
                BackColor = Color.FromArgb(211, 84, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold)
            };
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.Click += BtnCancelOrder_Click;

            _lblCacheStatus.Location = new Point(432, 14);
            bottomActions.Controls.AddRange(new Control[] { btnRemoveRow, btnCancelOrder, _lblCacheStatus });

            panelLeft.Controls.Add(_dgvCart);
            panelLeft.Controls.Add(bottomActions);
            panelLeft.Controls.Add(scanPanel);

            Controls.Add(panelLeft);
            Controls.Add(panelRight);

            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.F9 && btnCheckout.Enabled)
                {
                    e.SuppressKeyPress = true;
                    btnCheckout.PerformClick();
                }
            };

            Load += async (_, _) => await LoadDisconnectedDataTableCacheAsync();
        }

        private async Task LoadDisconnectedDataTableCacheAsync()
        {
            try
            {
                using var client = EnterpriseApi.CreateClient();
                string raw = await client.GetStringAsync("ado-products/disconnected-cache");
                using var doc = JsonDocument.Parse(raw);
                int count = doc.RootElement.GetProperty("totalLoaded").GetInt32();
                string at = doc.RootElement.GetProperty("cachedAt").GetString() ?? "";
                _lblCacheStatus.Text = $"⚡ Bộ đệm DataTable (Disconnected): {count} SP ({at})";
            }
            catch
            {
                _lblCacheStatus.Text = "Bộ đệm DataTable: Chưa kết nối API";
            }
        }

        private async void BtnCancelOrder_Click(object? sender, EventArgs e)
        {
            string defaultOrderId = _lastOrderId > 0 ? _lastOrderId.ToString() : "1";
            using var prompt = new Form
            {
                Width = 400,
                Height = 165,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Hủy hóa đơn & Hoàn kệ Tầng 1 + Mở khóa Tem (ACID)",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var lbl = new Label { Left = 18, Top = 18, Width = 350, Text = "Nhập mã OrderId cần hủy (SqlTransaction):" };
            var txt = new TextBox { Left = 18, Top = 46, Width = 345, Text = defaultOrderId };
            var btnOk = new Button { Text = "Thực thi Hủy đơn", Left = 130, Width = 130, Top = 84, DialogResult = DialogResult.OK };
            var btnClose = new Button { Text = "Đóng", Left = 268, Width = 95, Top = 84, DialogResult = DialogResult.Cancel };
            prompt.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnClose });
            prompt.AcceptButton = btnOk;
            prompt.CancelButton = btnClose;

            if (prompt.ShowDialog() != DialogResult.OK || !int.TryParse(txt.Text.Trim(), out int orderId) || orderId <= 0)
                return;

            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.DeleteAsync($"pos/cancel/{orderId}");
                string raw = await res.Content.ReadAsStringAsync();
                MessageBox.Show(EnterpriseApi.ExtractMessage(raw),
                    res.IsSuccessStatusCode ? "Hủy đơn & Hoàn kho/Tem Thành công" : "Đã Rollback Giao dịch Hủy đơn",
                    MessageBoxButtons.OK,
                    res.IsSuccessStatusCode ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (res.IsSuccessStatusCode)
                {
                    if (_lastOrderId == orderId) _lastOrderId = 0;
                    await LoadDisconnectedDataTableCacheAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối khi hủy đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Button MakeQuickScanChip(string caption, string scanCode, Color bg)
        {
            var b = new Button
            {
                Text = caption,
                AutoSize = true,
                Height = 25,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Margin = new Padding(2)
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += async (_, _) => await ScanAndAddCodeAsync(scanCode);
            return b;
        }

        private async Task ScanAndAddCodeAsync(string code)
        {
            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.GetAsync($"pos/scan/{Uri.EscapeDataString(code)}");
                string raw = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "CHỐT CHẶN AN TOÀN QUẦY THU NGÂN POS",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                var item = JsonSerializer.Deserialize<PosScanResultVm>(raw, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (item == null) return;

                // Chan quet trung 2 lan cung 1 ma Tem Serial trong gio hang
                if (!string.IsNullOrEmpty(item.StampCode) && _cart.Any(c => c.StampCode == item.StampCode))
                {
                    MessageBox.Show($"Tem Serial '{item.StampCode}' đã có trong giỏ hàng hiện tại (1 tem chỉ gắn trên 1 khay duy nhất)!",
                        "Trùng tem Serial", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (item.SaleMode == "BulkByWeight")
                {
                    decimal kg = _nudScaleKg.Value;
                    var existingBulk = _cart.FirstOrDefault(c => c.BatchId == item.BatchId && string.IsNullOrEmpty(c.StampCode));
                    if (existingBulk != null)
                    {
                        existingBulk.Quantity += kg;
                    }
                    else
                    {
                        _cart.Add(new PosCartLineVm
                        {
                            ProductId = item.ProductId,
                            BatchId = item.BatchId,
                            BatchCode = item.BatchCode,
                            ProductName = item.ProductName + (string.IsNullOrEmpty(item.PluCode) ? "" : $" [PLU {item.PluCode}]"),
                            SaleMode = item.SaleMode,
                            UnitName = item.UnitName,
                            UnitPrice = item.UnitPrice,
                            Quantity = kg
                        });
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(item.StampCode))
                    {
                        _cart.Add(new PosCartLineVm
                        {
                            ProductId = item.ProductId,
                            BatchId = item.BatchId,
                            BatchCode = item.BatchCode,
                            StampCode = item.StampCode,
                            ProductName = item.ProductName,
                            SaleMode = item.SaleMode,
                            UnitName = item.UnitName,
                            UnitPrice = item.UnitPrice,
                            Quantity = 1m
                        });
                    }
                    else
                    {
                        var existing = _cart.FirstOrDefault(c => c.BatchId == item.BatchId && string.IsNullOrEmpty(c.StampCode));
                        if (existing != null) existing.Quantity += 1m;
                        else _cart.Add(new PosCartLineVm
                        {
                            ProductId = item.ProductId,
                            BatchId = item.BatchId,
                            BatchCode = item.BatchCode,
                            ProductName = item.ProductName,
                            SaleMode = item.SaleMode,
                            UnitName = item.UnitName,
                            UnitPrice = item.UnitPrice,
                            Quantity = 1m
                        });
                    }
                }

                RefreshCartGrid();
                _txtScannerInput.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quét mã POS: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCartGrid()
        {
            _dgvCart.DataSource = null;
            _dgvCart.DataSource = _cart.Select(c => new
            {
                MaTemHoacLo = c.DisplayCode,
                TenSanPham = c.ProductName,
                HinhThuc = c.SaleMode == "BulkByWeight" ? "Bán cân (Kg)" : "Đóng gói sẵn",
                DonGia = $"{c.UnitPrice:N0} đ",
                SoLuong_Kg = c.SaleMode == "BulkByWeight" ? $"{c.Quantity:0.000} kg" : $"{c.Quantity:0} {c.UnitName}",
                ThanhTien = $"{c.LineTotal:N0} đ"
            }).ToList();

            RecalcTotal();
        }

        private void RecalcTotal()
        {
            decimal total = _cart.Sum(x => x.LineTotal);
            _lblTotal.Text = $"{total:N0} đ";

            string rawCash = _txtCash.Text.Replace(",", "").Replace(".", "").Trim();
            if (decimal.TryParse(rawCash, out decimal cash))
            {
                decimal change = cash - total;
                _lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                _lblChange.ForeColor = change >= 0 ? Color.FromArgb(22, 128, 72) : Color.Crimson;
            }
            else
            {
                _lblChange.Text = "0 đ";
                _lblChange.ForeColor = Color.Black;
            }
        }

        private async Task LookupCustomerAsync()
        {
            string ph = _txtPhone.Text.Trim();
            if (string.IsNullOrEmpty(ph))
            {
                _customerId = 15;
                _lblCustomerInfo.Text = "Khách vãng lai (ID #15)";
                return;
            }

            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.GetAsync($"master/customers/by-phone/{Uri.EscapeDataString(ph)}");
                if (res.IsSuccessStatusCode)
                {
                    var c = await res.Content.ReadFromJsonAsync<CustomerVm>();
                    if (c != null)
                    {
                        _customerId = c.CustomerId;
                        _lblCustomerInfo.Text = $"{c.CustomerName} | Hạng {c.MembershipRank} ({c.RewardPoints} điểm)";
                        _lblCustomerInfo.ForeColor = Color.FromArgb(22, 128, 72);
                        return;
                    }
                }
                _customerId = 15;
                _lblCustomerInfo.Text = "Không tìm thấy SĐT — Tính khách lẻ";
                _lblCustomerInfo.ForeColor = Color.DarkOrange;
            }
            catch { }
        }

        private async void BtnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("pos/checkout", new
                {
                    CashierUsername = EnterpriseSession.Username,
                    CustomerId = _customerId,
                    CustomerPhone = _txtPhone.Text.Trim(),
                    Items = _cart.Select(c => new
                    {
                        c.ProductId,
                        c.BatchId,
                        c.StampCode,
                        c.SaleMode,
                        c.Quantity,
                        c.UnitPrice
                    }).ToList()
                });

                string raw = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(raw);
                    var r = doc.RootElement;
                    _lastOrderId = r.TryGetProperty("orderId", out var oidEl) ? oidEl.GetInt32() : 0;
                    string oc = r.GetProperty("orderCode").GetString() ?? "";
                    decimal amt = r.GetProperty("finalAmount").GetDecimal();
                    int pts = r.GetProperty("rewardPointsAdded").GetInt32();

                    MessageBox.Show(
                        $"Thanh toán POS thành công (SqlTransaction ACID)!\n\n" +
                        $"• Mã hóa đơn: #{_lastOrderId} ({oc})\n" +
                        $"• Tổng tiền: {amt:N0} đ\n" +
                        $"• Đã trừ tồn Kệ Tầng 1 và khóa trạng thái các Tem Serial sang 'Đã bán'!\n" +
                        $"• Điểm thưởng cộng thêm: +{pts} điểm",
                        "Hoàn tất Thanh toán Mộc Garden", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _cart.Clear();
                    _txtCash.Clear();
                    RefreshCartGrid();
                    await LoadDisconnectedDataTableCacheAsync();
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Đã Rollback Giao dịch POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
