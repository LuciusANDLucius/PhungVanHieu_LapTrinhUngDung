using System.Diagnostics;
using System.Drawing.Imaging;
using System.Net.Http.Json;

namespace MocGarden.WinForms
{
    public class FormMultiTierWarehouseModule : Form
    {
        // Tab 1: Tiep nhan Lo Thu mua Noi dia & Nhap khau chinh ngach
        private readonly ComboBox _cboSource = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 290 };
        private readonly ComboBox _cboProd = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 290 };
        private readonly ComboBox _cboCert = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 290 };
        private readonly ComboBox _cboZone = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 290 };
        private readonly TextBox _txtContract = new() { Text = "HD-DLX-2026/205", Width = 290 };
        private readonly TextBox _txtAreaCode = new() { Text = "VN-68-DALAT-DL09", Width = 290 };
        private readonly TextBox _txtCountry = new() { Text = "New Zealand", Width = 290 };
        private readonly TextBox _txtCustoms = new() { Text = "TK-105992001/NK", Width = 290 };
        private readonly TextBox _txtPhyto = new() { Text = "PHYTO-NZ-2026-88901", Width = 290 };
        private readonly TextBox _txtPlu = new() { Text = "93616", Width = 290 };
        private readonly NumericUpDown _nudInQty = new() { Value = 40, Minimum = 1, Maximum = 50000, DecimalPlaces = 2, Width = 140 };
        private readonly DateTimePicker _dtpInExpiry = new() { Value = DateTime.Today.AddDays(15), Width = 140, Format = DateTimePickerFormat.Short };

        // Tab 2: Kho Da Tang (Tang 2 -> Tang 1 FEFO) & Xuat huy Hao hut (StockDisposal)
        private readonly DataGridView _dgvInventory = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        private readonly ComboBox _cboFefoBatch = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 440 };
        private readonly NumericUpDown _nudTransferQty = new() { Value = 5, Minimum = 0.1m, Maximum = 10000, DecimalPlaces = 2, Width = 110 };
        private readonly TextBox _txtDisposeReason = new() { Text = "Hàng dập nát / quá hạn kiểm kê cuối ca", Width = 270 };
        private readonly ComboBox _cboDisposeTier = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };

        // Tab 3: Sinh & In Tem QR + Barcode 1D Phan mau 3 Nguon goc
        private readonly ComboBox _cboStampBatch = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 430 };
        private readonly NumericUpDown _nudStampCount = new() { Value = 5, Minimum = 1, Maximum = 50, Width = 80 };
        private readonly ListBox _lstStamps = new() { Dock = DockStyle.Fill, Font = new Font("Consolas", 10F) };
        private readonly PictureBox _picLabelPreview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(235, 240, 237) };

        private List<ProductVm> _products = new();
        private List<CertificateVm> _certs = new();
        private List<BatchVm> _batches = new();
        private Bitmap? _currentLabelBitmap;
        private string _currentPreviewCode = "";

        public FormMultiTierWarehouseModule()
        {
            BackColor = Color.White;
            bool isWarehouse = EnterpriseSession.Role == "Warehouse";

            var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.6F) };
            var tabReceive = new TabPage("1. Tiếp nhận Lô Đối tác Nội địa & Nhập khẩu (Kiểm soát Nhiệt độ & Kiểm dịch)");
            var tabFefo = new TabPage("2. Điều chuyển Tầng 2 ➔ Tầng 1 (FEFO) & Xuất hủy / Thu hồi (StockDisposal)");
            var tabStamps = new TabPage("3. Đóng gói & In Tem QR + Barcode 3 Màu Nguồn gốc");

            BuildReceiveTab(tabReceive, isWarehouse);
            BuildFefoAndDisposalTab(tabFefo, isWarehouse);
            BuildStampPrinterTab(tabStamps, isWarehouse);

            tabs.TabPages.AddRange(new[] { tabReceive, tabFefo, tabStamps });
            Controls.Add(tabs);

            Load += async (_, _) => await ReloadDataAsync();
        }

        private void BuildReceiveTab(TabPage page, bool isWarehouse)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18), BackColor = Color.FromArgb(247, 250, 252), AutoScroll = true };
            _cboSource.Items.AddRange(new object[] { "Domestic_Partner", "Imported_Official" });
            _cboSource.SelectedIndex = 0;

            _cboZone.Items.AddRange(new object[] { "Cool_VietGAP", "DeepCold_Import" });
            _cboZone.SelectedIndex = 0;

            int yL = 14;
            PutField(panel, "Loại nguồn hàng nhập:", _cboSource, 20, ref yL);
            PutField(panel, "Sản phẩm nhập kho:", _cboProd, 20, ref yL);
            PutField(panel, "Hồ sơ Giấy chứng nhận (VietGAP / GlobalG.A.P.):", _cboCert, 20, ref yL);
            PutField(panel, "Vùng nhiệt độ Kho Tầng 2:", _cboZone, 20, ref yL);

            var lblQty = new Label { Text = "Số lượng / Số Kg & Hạn sử dụng:", AutoSize = true, Location = new Point(20, yL), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _nudInQty.Location = new Point(20, yL + 22);
            _dtpInExpiry.Location = new Point(170, yL + 22);
            panel.Controls.AddRange(new Control[] { lblQty, _nudInQty, _dtpInExpiry });

            int yR = 14;
            PutField(panel, "Số Hợp đồng đối tác (Nội địa):", _txtContract, 360, ref yR);
            PutField(panel, "Mã số vùng trồng:", _txtAreaCode, 360, ref yR);
            PutField(panel, "Quốc gia xuất xứ (Nhập khẩu):", _txtCountry, 360, ref yR);
            PutField(panel, "Số Tờ khai Hải quan:", _txtCustoms, 360, ref yR);
            PutField(panel, "Số Giấy Kiểm dịch Thực vật (Bắt buộc NK):", _txtPhyto, 360, ref yR);
            PutField(panel, "Mã PLU Trái cây Nhập khẩu (Đầu 9 = Organic):", _txtPlu, 360, ref yR);

            var btnCreate = MakeButton("📥 Lập Phiếu Nhập Lô Hàng Gửi QC Thẩm Định", Color.FromArgb(22, 138, 76), 340);
            btnCreate.Location = new Point(20, 345);
            btnCreate.Enabled = isWarehouse;
            if (!isWarehouse) btnCreate.Text = "🔒 Chỉ Thủ kho (Warehouse) được lập phiếu nhập";
            btnCreate.Click += BtnCreateInbound_Click;

            var btnTestExpiredCert = MakeButton("🧪 Test Khóa: Giấy phép Hết hạn", Color.FromArgb(192, 57, 43), 230);
            btnTestExpiredCert.Location = new Point(375, 345);
            btnTestExpiredCert.Click += (_, _) =>
            {
                _cboSource.SelectedItem = "Domestic_Partner";
                int idx = _certs.FindIndex(c => c.Status != "Active");
                if (idx >= 0) _cboCert.SelectedIndex = idx;
                MessageBox.Show("Đã chọn Giấy chứng nhận Quacert ĐÃ HẾT HẠN.\nBấm 'Lập Phiếu Nhập' để kiểm chứng chốt chặn tự động khóa nhập kho!", "Kịch bản kiểm thử", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            var btnTestWrongTemp = MakeButton("🧪 Test Khóa: Nhập khẩu sai Nhiệt độ", Color.FromArgb(211, 84, 0), 255);
            btnTestWrongTemp.Location = new Point(615, 345);
            btnTestWrongTemp.Click += (_, _) =>
            {
                _cboSource.SelectedItem = "Imported_Official";
                int pIdx = _products.FindIndex(p => p.DefaultSourceType == "Imported_Official");
                if (pIdx >= 0) _cboProd.SelectedIndex = pIdx;
                int cIdx = _certs.FindIndex(c => c.SourceType == "Imported_Official");
                if (cIdx >= 0) _cboCert.SelectedIndex = cIdx;
                _cboZone.SelectedItem = "Cool_VietGAP"; // Cố tình chọn sai Kho mát thường thay vì Kho lạnh sâu!
                MessageBox.Show("Đã chọn Táo Nhập khẩu nhưng cố tình xếp vào Kho mát thường (Cool_VietGAP) thay vì Kho lạnh sâu (0-4°C).\nBấm 'Lập Phiếu Nhập' để kiểm chứng khóa nhiệt độ!", "Kịch bản kiểm thử", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            panel.Controls.AddRange(new Control[] { btnCreate, btnTestExpiredCert, btnTestWrongTemp });
            page.Controls.Add(panel);
        }

        private void BuildFefoAndDisposalTab(TabPage page, bool isWarehouse)
        {
            var topControls = new Panel { Dock = DockStyle.Top, Height = 152, BackColor = Color.FromArgb(247, 251, 248), Padding = new Padding(12) };

            var lblBatch = new Label { Text = "Chọn Lô hàng thao tác (Sắp xếp ưu tiên HSD sớm nhất - FEFO):", AutoSize = true, Location = new Point(14, 10), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _cboFefoBatch.Location = new Point(14, 30);

            var lblQty = new Label { Text = "SL / Số Kg:", AutoSize = true, Location = new Point(468, 10), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _nudTransferQty.Location = new Point(468, 30);

            var btnTransferFefo = MakeButton("⬇️ Xuất Tầng 2 ➔ Quầy Tầng 1 (Kiểm tra FEFO)", Color.FromArgb(41, 100, 180), 335);
            btnTransferFefo.Location = new Point(592, 24);
            btnTransferFefo.Enabled = isWarehouse;
            btnTransferFefo.Click += BtnTransferFefo_Click;

            _cboDisposeTier.Items.AddRange(new object[] { "Tier1", "Tier2" });
            _cboDisposeTier.SelectedIndex = 0;
            _cboDisposeTier.Location = new Point(14, 96);

            _txtDisposeReason.Location = new Point(134, 96);

            var btnDispose = MakeButton("🗑️ Xuất hủy Hao hụt / Quá hạn", Color.FromArgb(211, 84, 0), 235);
            btnDispose.Location = new Point(416, 90);
            btnDispose.Enabled = isWarehouse || EnterpriseSession.Role == "QC";
            btnDispose.Click += (_, _) => ExecuteDisposalAsync(false);

            var btnRecall = MakeButton("🚨 THU HỒI TOÀN LÔ & KHÓA QR", Color.FromArgb(180, 30, 30), 265);
            btnRecall.Location = new Point(662, 90);
            btnRecall.Enabled = isWarehouse || EnterpriseSession.Role == "QC";
            btnRecall.Click += (_, _) => ExecuteDisposalAsync(true);

            var lblDispTitle = new Label { Text = "Quản lý Hao hụt & Thu hồi (StockDisposal — Từ Tầng + Lý do hủy/thu hồi):", AutoSize = true, Location = new Point(14, 74), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };

            topControls.Controls.AddRange(new Control[]
            {
                lblBatch, _cboFefoBatch, lblQty, _nudTransferQty, btnTransferFefo,
                lblDispTitle, _cboDisposeTier, _txtDisposeReason, btnDispose, btnRecall
            });

            page.Controls.Add(_dgvInventory);
            page.Controls.Add(topControls);
        }

        private void BuildStampPrinterTab(TabPage page, bool isWarehouse)
        {
            var topBar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White, Padding = new Padding(12) };
            var lblB = new Label { Text = "Chọn Lô đã có Dấu mộc số QC:", AutoSize = true, Location = new Point(12, 8), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            _cboStampBatch.Location = new Point(12, 28);
            _cboStampBatch.SelectedIndexChanged += async (_, _) => await LoadStampsForSelectedBatchAsync();

            var lblCnt = new Label { Text = "Số tem:", AutoSize = true, Location = new Point(452, 8) };
            _nudStampCount.Location = new Point(452, 28);

            var btnGen = MakeButton("🏷️ Sinh Tem QR / Bảng Kệ", Color.FromArgb(22, 138, 76), 205);
            btnGen.Location = new Point(542, 20);
            btnGen.Enabled = isWarehouse;
            btnGen.Click += BtnGenerateStamps_Click;

            var btnPrint = MakeButton("🖨️ Xem & In Tem", Color.FromArgb(41, 100, 180), 145);
            btnPrint.Location = new Point(756, 20);
            btnPrint.Click += (_, _) =>
            {
                if (_currentLabelBitmap != null)
                    LabelAndBarcodeGenerator.PreviewAndPrintLabel(_currentLabelBitmap, this);
            };

            var btnSavePng = MakeButton("💾 Lưu PNG", Color.FromArgb(52, 73, 94), 105);
            btnSavePng.Location = new Point(908, 20);
            btnSavePng.Click += BtnSavePng_Click;

            topBar.Controls.AddRange(new Control[] { lblB, _cboStampBatch, lblCnt, _nudStampCount, btnGen, btnPrint, btnSavePng });

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 310 };
            var leftFooter = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                Text = "📱 Mở thử Trang Mobile Web QR của mã này",
                BackColor = Color.FromArgb(108, 52, 131),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold)
            };
            leftFooter.FlatAppearance.BorderSize = 0;
            leftFooter.Click += (_, _) =>
            {
                if (string.IsNullOrEmpty(_currentPreviewCode)) return;
                string url = $"{EnterpriseSession.ApiBaseUrl.TrimEnd('/')}/trace/{Uri.EscapeDataString(_currentPreviewCode)}";
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            };

            _lstStamps.SelectedIndexChanged += LstStamps_SelectedIndexChanged;
            split.Panel1.Controls.Add(_lstStamps);
            split.Panel1.Controls.Add(leftFooter);
            split.Panel2.Controls.Add(_picLabelPreview);

            page.Controls.Add(split);
            page.Controls.Add(topBar);
        }

        private static void PutField(Panel p, string label, Control ctrl, int x, ref int y)
        {
            var lbl = new Label { Text = label, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            ctrl.Location = new Point(x, y + 20);
            p.Controls.Add(lbl);
            p.Controls.Add(ctrl);
            y += 54;
        }

        private static Button MakeButton(string text, Color bg, int width)
        {
            var b = new Button { Text = text, Width = width, Height = 36, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private async Task ReloadDataAsync()
        {
            try
            {
                using var client = EnterpriseApi.CreateClient();
                _products = await client.GetFromJsonAsync<List<ProductVm>>("master/products") ?? new();
                _cboProd.DataSource = _products.ToList();
                _cboProd.DisplayMember = "DisplayLabel";
                _cboProd.ValueMember = "ProductId";

                _certs = await client.GetFromJsonAsync<List<CertificateVm>>("master/certificates") ?? new();
                _cboCert.DataSource = _certs.ToList();
                _cboCert.DisplayMember = "DisplayLabel";
                _cboCert.ValueMember = "CertificateId";

                _batches = await client.GetFromJsonAsync<List<BatchVm>>("batches") ?? new();
                _dgvInventory.DataSource = _batches.Select(b => new
                {
                    b.BatchCode,
                    b.ProductName,
                    HinhThuc = b.SaleMode,
                    VungKhoTang2 = b.Tier2StorageZone,
                    TonTang2 = b.Tier2Qty,
                    TonKeTang1 = b.Tier1Qty,
                    DaBan = b.SoldQty,
                    DaHuy = b.DisposedQty,
                    HanDungFEFO = b.ExpiryDate.ToString("dd/MM/yyyy"),
                    TrangThai = b.ApprovalStatus
                }).ToList();

                _cboFefoBatch.DataSource = _batches.ToList();
                _cboFefoBatch.DisplayMember = "DisplayLabel";
                _cboFefoBatch.ValueMember = "BatchId";

                _cboStampBatch.DataSource = _batches.ToList();
                _cboStampBatch.DisplayMember = "DisplayLabel";
                _cboStampBatch.ValueMember = "BatchId";

                await LoadStampsForSelectedBatchAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Kho đa tầng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCreateInbound_Click(object? sender, EventArgs e)
        {
            if (_cboProd.SelectedValue is not int prodId || _cboCert.SelectedValue is not int certId) return;
            string src = _cboSource.SelectedItem?.ToString() ?? "Domestic_Partner";
            string zone = _cboZone.SelectedItem?.ToString() ?? "Cool_VietGAP";

            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("batches/create-draft", new
                {
                    ProductId = prodId,
                    SourceType = src,
                    CertificateId = certId,
                    ContractNo = _txtContract.Text.Trim(),
                    GrowingAreaCode = _txtAreaCode.Text.Trim(),
                    OriginCountry = src == "Imported_Official" ? _txtCountry.Text.Trim() : null,
                    CustomsDeclarationNo = src == "Imported_Official" ? _txtCustoms.Text.Trim() : null,
                    PhytosanitaryNo = src == "Imported_Official" ? _txtPhyto.Text.Trim() : null,
                    PluCode = src == "Imported_Official" ? _txtPlu.Text.Trim() : null,
                    HarvestOrImportDate = DateTime.Today,
                    ExpiryDate = _dtpInExpiry.Value.Date,
                    InitialQty = _nudInQty.Value,
                    Tier2StorageZone = zone
                });

                string raw = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Đã tạo hồ sơ nhập lô chờ QC duyệt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ReloadDataAsync();
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "CHỐT CHẶN KHÓA NHẬP KHO TỰ ĐỘNG", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnTransferFefo_Click(object? sender, EventArgs e)
        {
            if (_cboFefoBatch.SelectedItem is not BatchVm batch) return;
            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("warehouse/transfer-fefo", new
                {
                    BatchId = batch.BatchId,
                    Quantity = _nudTransferQty.Value,
                    ForceOverrideFefo = false
                });

                string raw = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Xuất kho FEFO xuống Tầng 1 thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ReloadDataAsync();
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "KIỂM SOÁT NGUYÊN TẮC FEFO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ExecuteDisposalAsync(bool fullRecall)
        {
            if (_cboFefoBatch.SelectedItem is not BatchVm batch) return;
            if (fullRecall && MessageBox.Show(
                $"XÁC NHẬN THU HỒI KHẨN CẤP toàn bộ lô '{batch.BatchCode}'?\nHệ thống sẽ tự động khóa bán trên POS và bật cảnh báo Đỏ trên mọi mã QR của lô này!",
                "Xác nhận Thu hồi & Khóa QR", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("warehouse/dispose-or-recall", new
                {
                    BatchId = batch.BatchId,
                    FromTier = _cboDisposeTier.SelectedItem?.ToString() ?? "Tier1",
                    Quantity = _nudTransferQty.Value,
                    FullBatchRecall = fullRecall,
                    Reason = _txtDisposeReason.Text.Trim()
                });

                string raw = await res.Content.ReadAsStringAsync();
                MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Kết quả Xuất hủy / Thu hồi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ReloadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadStampsForSelectedBatchAsync()
        {
            if (_cboStampBatch.SelectedItem is not BatchVm batch) return;
            _lstStamps.Items.Clear();

            if (batch.ApprovalStatus != "Approved" || string.IsNullOrEmpty(batch.DigitalStampHash))
            {
                _lstStamps.Items.Add($"[CHƯA CÓ DẤU MỘC SỐ QC - {batch.ApprovalStatus}]");
                _picLabelPreview.Image = null;
                _currentLabelBitmap = null;
                _currentPreviewCode = "";
                return;
            }

            if (batch.SaleMode == "BulkByWeight")
            {
                _lstStamps.Items.Add($"{batch.BatchCode} (Bảng QR Kệ Hàng Cân)");
                _lstStamps.SelectedIndex = 0;
                RenderPreview(batch, batch.BatchCode, true);
                return;
            }

            try
            {
                using var client = EnterpriseApi.CreateClient();
                var stamps = await client.GetFromJsonAsync<List<PackageStampVm>>($"warehouse/stamps/{batch.BatchId}") ?? new();
                foreach (var s in stamps)
                {
                    _lstStamps.Items.Add($"{s.StampCode}  [{s.Status}]");
                }

                if (_lstStamps.Items.Count > 0)
                {
                    _lstStamps.SelectedIndex = 0;
                }
                else
                {
                    RenderPreview(batch, batch.BatchCode, false);
                }
            }
            catch { }
        }

        private void LstStamps_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cboStampBatch.SelectedItem is not BatchVm batch || _lstStamps.SelectedItem == null) return;
            string rawText = _lstStamps.SelectedItem.ToString() ?? "";
            if (rawText.StartsWith("[")) return;

            string code = rawText.Split(' ')[0].Trim();
            RenderPreview(batch, code, batch.SaleMode == "BulkByWeight");
        }

        private void RenderPreview(BatchVm batch, string code, bool isShelfBoard)
        {
            _currentLabelBitmap?.Dispose();
            _currentPreviewCode = code;
            _currentLabelBitmap = LabelAndBarcodeGenerator.RenderFullLabel(batch, code, isShelfBoard);
            _picLabelPreview.Image = _currentLabelBitmap;
        }

        private async void BtnGenerateStamps_Click(object? sender, EventArgs e)
        {
            if (_cboStampBatch.SelectedItem is not BatchVm batch) return;
            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("warehouse/generate-stamps", new
                {
                    BatchId = batch.BatchId,
                    Count = (int)_nudStampCount.Value
                });

                string raw = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Đã cấp Tem định danh QR & Barcode", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadStampsForSelectedBatchAsync();
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "CHẶN IN TEM KHI CHƯA CÓ DẤU MỘC SỐ QC", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSavePng_Click(object? sender, EventArgs e)
        {
            if (_currentLabelBitmap == null) return;
            using var sfd = new SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png",
                FileName = $"Tem-MocGarden-{_currentPreviewCode}.png"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _currentLabelBitmap.Save(sfd.FileName, ImageFormat.Png);
                MessageBox.Show("Đã lưu ảnh tem nhãn QR & Barcode thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
