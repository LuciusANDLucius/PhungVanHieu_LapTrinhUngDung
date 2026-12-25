using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private List<ProductDto> _cachedProducts = new();
        private int _selectedCustomerId = 15; // Mặc định khách vãng lai (CustomerId = 15)
        private int _lastOrderId = 0;

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                Width = 65,
                ReadOnly = true
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Barcode",
                HeaderText = "Mã vạch",
                Width = 120,
                ReadOnly = true
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên Rau Củ Quả (Mộc Garden)",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 105,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "SL (Sửa được)",
                Width = 95,
                ReadOnly = false
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 120,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvCart.ReadOnly = false;
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
        }

        private void dgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _cart.Count)
            {
                if (_cart[e.RowIndex].Quantity <= 0)
                {
                    _cart[e.RowIndex].Quantity = 1;
                }
                BeginInvoke(new Action(UpdateCartDisplay));
            }
        }

        private async void FormPOS_Load(object sender, EventArgs e)
        {
            await LoadDisconnectedProductCacheAsync();
            txtBarcode.Focus();
        }

        // Gọi API Tiết 2 (Disconnected Mode - DataTable & SqlDataAdapter) để nạp danh mục đệm trên RAM
        private async Task LoadDisconnectedProductCacheAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var cacheRes = await client.GetFromJsonAsync<DisconnectedCacheResponseDto>("ado-products/disconnected-cache");
                if (cacheRes != null && cacheRes.Data.Count > 0)
                {
                    _cachedProducts = cacheRes.Data;
                    cboQuickProduct.DataSource = _cachedProducts;
                    cboQuickProduct.DisplayMember = "ProductName";
                    cboQuickProduct.ValueMember = "Barcode";
                    lblCacheStatus.Text = $"Bộ đệm DataTable: {cacheRes.TotalLoaded} SP ({cacheRes.CachedAt})";
                }
            }
            catch
            {
                lblCacheStatus.Text = "Chưa nạp được bộ đệm DataTable";
            }
        }

        private void FormPOS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.SuppressKeyPress = true;
                btnCheckout.PerformClick();
            }
        }

        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnScanBarcode_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
            else if (cboQuickProduct.SelectedItem is ProductDto selected)
            {
                await AddProductToCartByBarcodeAsync(selected.Barcode);
            }
            txtBarcode.Focus();
        }

        // Gọi API Tiết 2 (Connected Mode - SqlDataReader) tra cứu Barcode siêu tốc < 100ms
        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var response = await client.GetAsync($"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch: {barcode}", "404 Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                response.EnsureSuccessStatusCode();
                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null) return;

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        Barcode = product.Barcode,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ ADO.NET: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIncreaseQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                var cartItem = _cart.FirstOrDefault(x => x.ProductId == item.ProductId);
                if (cartItem != null)
                {
                    cartItem.Quantity++;
                    UpdateCartDisplay();
                }
            }
        }

        private void btnDecreaseQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                var cartItem = _cart.FirstOrDefault(x => x.ProductId == item.ProductId);
                if (cartItem != null)
                {
                    if (cartItem.Quantity > 1) cartItem.Quantity--;
                    else _cart.Remove(cartItem);
                    UpdateCartDisplay();
                }
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                _cart.RemoveAll(x => x.ProductId == item.ProductId);
                UpdateCartDisplay();
            }
        }

        // Bài tập mở rộng Tiết 5: Hủy hóa đơn và hoàn trả tồn kho tự động bằng SqlTransaction
        private async void btnCancelOrder_Click(object sender, EventArgs e)
        {
            string defaultId = _lastOrderId > 0 ? _lastOrderId.ToString() : "15";
            string? input = PromptOrderIdDialog(defaultId);
            if (string.IsNullOrWhiteSpace(input)) return;

            if (!int.TryParse(input.Trim(), out int orderId) || orderId <= 0)
            {
                MessageBox.Show("Mã ID hóa đơn phải là số nguyên dương!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                $"Xác nhận hủy hóa đơn #{orderId}?\nHệ thống sẽ thực thi SqlTransaction để hoàn trả tồn kho và khấu trừ lại điểm thưởng.",
                "Xác nhận Hủy đơn & Hoàn kho (ACID)",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var res = await client.DeleteAsync($"checkout/cancel/{orderId}");
                string body = await res.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                string msg = root.TryGetProperty("message", out var mp) ? mp.GetString() ?? body : body;

                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show(msg, "Hoàn tất Hủy đơn & Hoàn kho",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (_lastOrderId == orderId) _lastOrderId = 0;
                    await LoadDisconnectedProductCacheAsync();
                }
                else
                {
                    string detail = root.TryGetProperty("errorDetail", out var ed) ? ed.GetString() ?? "" : "";
                    MessageBox.Show($"{msg}\nChi tiết: {detail}", "Rollback an toàn",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối khi hủy đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string? PromptOrderIdDialog(string defaultOrderId)
        {
            using var prompt = new Form
            {
                Width = 380,
                Height = 165,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Hủy đơn hàng & Hoàn trả tồn kho (SqlTransaction)",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var lbl = new Label { Left = 18, Top = 18, Width = 330, Text = "Nhập mã OrderId cần hủy và hoàn trả kho:" };
            var txt = new TextBox { Left = 18, Top = 46, Width = 325, Text = defaultOrderId };
            var btnOk = new Button { Text = "Thực thi Hủy đơn", Left = 115, Width = 125, Top = 84, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Đóng", Left = 248, Width = 95, Top = 84, DialogResult = DialogResult.Cancel };
            prompt.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
            prompt.AcceptButton = btnOk;
            prompt.CancelButton = btnCancel;
            return prompt.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }

        private async void txtCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerByPhoneAsync();
            }
        }

        private async void btnLookupCustomer_Click(object sender, EventArgs e)
        {
            await LookupCustomerByPhoneAsync();
        }

        private async Task LookupCustomerByPhoneAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                _selectedCustomerId = 15;
                lblCustomerName.Text = "Khách vãng lai (CustomerId = 15)";
                lblCustomerName.ForeColor = Color.DimGray;
                return;
            }

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var res = await client.GetAsync($"customers/by-phone/{Uri.EscapeDataString(phone)}");
                if (res.IsSuccessStatusCode)
                {
                    var cust = await res.Content.ReadFromJsonAsync<CustomerDto>();
                    if (cust != null)
                    {
                        _selectedCustomerId = cust.CustomerId;
                        lblCustomerName.Text = $"KH #{cust.CustomerId}: {cust.CustomerName} | Hạng {cust.MembershipRank} ({cust.RewardPoints} điểm)";
                        lblCustomerName.ForeColor = Color.FromArgb(25, 115, 70);
                        return;
                    }
                }

                _selectedCustomerId = 15;
                lblCustomerName.Text = "Không tìm thấy SĐT - Tính cho Khách vãng lai (ID #15)";
                lblCustomerName.ForeColor = Color.DarkOrange;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu khách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart;
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            string cleanCash = txtCashReceived.Text.Replace(",", "").Replace(".", "").Trim();
            if (decimal.TryParse(cleanCash, out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.FromArgb(25, 115, 70) : Color.Crimson;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ResetCartAndForm();
            }
        }

        // Gọi POST /api/checkout (Tiết 5 - SqlTransaction chuẩn ACID)
        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var checkoutRequest = new
            {
                CashierUsername = string.IsNullOrWhiteSpace(SessionManager.CurrentUsername)
                    ? "cashier01"
                    : SessionManager.CurrentUsername,
                CustomerId = _selectedCustomerId,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var response = await client.PostAsJsonAsync("checkout", checkoutRequest);
                string body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(body);
                    var root = doc.RootElement;
                    _lastOrderId = root.TryGetProperty("orderId", out var oid) ? oid.GetInt32() : 0;
                    string orderCode = root.TryGetProperty("orderCode", out var oc) ? oc.GetString() ?? "" : "";
                    decimal amount = root.TryGetProperty("finalAmount", out var fa) ? fa.GetDecimal() : _cart.Sum(x => x.TotalPrice);
                    int pts = root.TryGetProperty("rewardPointsAdded", out var rp) ? rp.GetInt32() : 0;

                    MessageBox.Show(
                        $"Thanh toán hóa đơn POS (SqlTransaction Commit) thành công!\n\n" +
                        $"• Mã OrderId: #{_lastOrderId} ({orderCode})\n" +
                        $"• Tổng tiền: {amount:N0} đ\n" +
                        $"• Điểm tích lũy cộng thêm: +{pts} điểm",
                        "Giao dịch ACID Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ResetCartAndForm();
                    await LoadDisconnectedProductCacheAsync();
                }
                else
                {
                    string message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!";
                    string errorDetail = body;
                    try
                    {
                        using var doc = JsonDocument.Parse(body);
                        if (doc.RootElement.TryGetProperty("message", out var mp))
                            message = mp.GetString() ?? message;
                        if (doc.RootElement.TryGetProperty("errorDetail", out var ed))
                            errorDetail = ed.GetString() ?? "";
                    }
                    catch { }

                    MessageBox.Show(
                        $"{message}\n\nChi tiết kiểm soát ACID:\n{errorDetail}",
                        "Đã kích hoạt SqlTransaction.Rollback()",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối khi thanh toán POS: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetCartAndForm()
        {
            _cart.Clear();
            _selectedCustomerId = 15;
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai (CustomerId = 15)";
            lblCustomerName.ForeColor = Color.DimGray;
            txtBarcode.Focus();
        }
    }
}
