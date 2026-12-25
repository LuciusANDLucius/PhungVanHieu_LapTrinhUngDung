using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private List<ProductDto> _allProducts = new();
        private int _selectedCustomerId = 15; // Mặc định khách vãng lai (CustomerId = 15)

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
                Width = 65
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Barcode",
                HeaderText = "Mã vạch",
                Width = 120
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên Rau Củ Quả (Mộc Garden)",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "SL",
                Width = 60
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        private async void FormPOS_Load(object sender, EventArgs e)
        {
            await LoadQuickProductCatalogAsync();
            txtBarcode.Focus();
        }

        private async Task LoadQuickProductCatalogAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var list = await client.GetFromJsonAsync<List<ProductDto>>("products");
                if (list != null)
                {
                    _allProducts = list;
                    cboQuickProduct.DataSource = _allProducts;
                    cboQuickProduct.DisplayMember = "ProductName";
                    cboQuickProduct.ValueMember = "Barcode";
                }
            }
            catch
            {
                // Bỏ qua nếu danh mục chọn nhanh chưa tải được, vẫn quét mã vạch bình thường
            }
        }

        // Phím tắt F9 để thanh toán nhanh tại quầy thu ngân
        private void FormPOS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.SuppressKeyPress = true;
                btnCheckout.PerformClick();
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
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

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var response = await client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch: {barcode}", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                response.EnsureSuccessStatusCode();
                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null) return;

                if (product.StockQuantity <= 0)
                {
                    MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết tồn kho!", "Hết hàng",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIncreaseQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                item.Quantity++;
                UpdateCartDisplay();
            }
        }

        private void btnDecreaseQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    _cart.Remove(item);
                }
                UpdateCartDisplay();
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                _cart.Remove(item);
                UpdateCartDisplay();
            }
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
                lblCustomerName.Text = "Khách vãng lai (Mặc định ID #15)";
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
                        lblCustomerName.Text = $"{cust.CustomerName} | Hạng: {cust.MembershipRank} ({cust.RewardPoints} điểm)";
                        lblCustomerName.ForeColor = Color.FromArgb(25, 115, 70);
                        return;
                    }
                }

                _selectedCustomerId = 15;
                lblCustomerName.Text = "Không tìm thấy SĐT - Tính cho Khách vãng lai";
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
            dgvCart.DataSource = _cart.ToList();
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

        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerId = _selectedCustomerId,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var response = await client.PostAsJsonAsync("orders/checkout", orderRequest);
                string body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(body);
                    var root = doc.RootElement;
                    string orderCode = root.TryGetProperty("orderCode", out var oc) ? oc.GetString() ?? "" : "";
                    decimal amount = root.TryGetProperty("finalAmount", out var fa) ? fa.GetDecimal() : _cart.Sum(x => x.TotalPrice);
                    int pts = root.TryGetProperty("rewardPointsAdded", out var rp) ? rp.GetInt32() : 0;

                    MessageBox.Show(
                        $"Thanh toán thành công và đã in hóa đơn!\n\n" +
                        $"• Mã hóa đơn: {orderCode}\n" +
                        $"• Tổng thanh toán: {amount:N0} đ\n" +
                        $"• Điểm tích lũy cộng thêm: +{pts} điểm",
                        "Thanh toán POS thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ResetCartAndForm();
                    await LoadQuickProductCatalogAsync();
                }
                else
                {
                    string errDetail = body;
                    try
                    {
                        using var doc = JsonDocument.Parse(body);
                        if (doc.RootElement.TryGetProperty("message", out var mp))
                            errDetail = mp.GetString() ?? body;
                    }
                    catch { }

                    MessageBox.Show($"Thanh toán thất bại từ máy chủ:\n{errDetail}", "Lỗi thanh toán",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối khi thanh toán: " + ex.Message, "Lỗi",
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
            lblCustomerName.Text = "Khách vãng lai (Mặc định ID #15)";
            lblCustomerName.ForeColor = Color.DimGray;
            txtBarcode.Focus();
        }
    }
}
