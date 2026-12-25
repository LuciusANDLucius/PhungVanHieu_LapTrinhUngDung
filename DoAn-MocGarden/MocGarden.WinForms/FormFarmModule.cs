using System.Net.Http.Json;

namespace MocGarden.WinForms
{
    public class FormFarmModule : Form
    {
        private readonly DataGridView _dgvLogs = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        private readonly ComboBox _cboLogProd = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
        private readonly TextBox _txtPlot = new() { Text = "LUONG-A02", Width = 280 };
        private readonly TextBox _txtSeed = new() { Text = "Cải ngọt hữu cơ F1", Width = 280 };
        private readonly TextBox _txtInput = new() { Text = "Phân trùn quế & Vi sinh IMO", Width = 280 };
        private readonly DateTimePicker _dtpLastApply = new() { Value = DateTime.Today.AddDays(-8), Width = 280, Format = DateTimePickerFormat.Short };
        private readonly NumericUpDown _nudIsoDays = new() { Value = 7, Minimum = 0, Maximum = 90, Width = 280 };
        private readonly TextBox _txtNotes = new() { Text = "Tưới phun sương sạch, đủ điều kiện VietGAP", Width = 280 };

        private readonly ComboBox _cboHarvestLog = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420 };
        private readonly ComboBox _cboHarvestCert = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420 };
        private readonly DateTimePicker _dtpHarvestDate = new() { Value = DateTime.Today, Width = 200, Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker _dtpExpiryDate = new() { Value = DateTime.Today.AddDays(7), Width = 200, Format = DateTimePickerFormat.Short };
        private readonly NumericUpDown _nudHarvestQty = new() { Value = 30, Minimum = 1, Maximum = 10000, DecimalPlaces = 0, Width = 200 };
        private readonly DataGridView _dgvFarmBatches = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false };

        private List<FarmingLogVm> _logs = new();

        public FormFarmModule()
        {
            BackColor = Color.White;
            bool isFarmStaff = EnterpriseSession.Role == "FarmStaff";

            var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.8F) };
            var tabDiary = new TabPage("1. Nhật ký Canh tác tại Luống (VietGAP)");
            var tabHarvest = new TabPage("2. Tạo Lệnh Thu hoạch Nháp gửi QC (Kiểm soát Cách ly)");

            // TAB 1: NHAT KY CANH TAC
            var split1 = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 340 };
            var formPanel1 = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12), BackColor = Color.FromArgb(247, 251, 248) };

            int y = 12;
            AddLabelAndControl(formPanel1, "Sản phẩm canh tác:", _cboLogProd, ref y);
            AddLabelAndControl(formPanel1, "Mã luống / Nhà màng:", _txtPlot, ref y);
            AddLabelAndControl(formPanel1, "Giống cây trồng:", _txtSeed, ref y);
            AddLabelAndControl(formPanel1, "Phân bón / Thuốc sinh học:", _txtInput, ref y);
            AddLabelAndControl(formPanel1, "Ngày phun / bón gần nhất:", _dtpLastApply, ref y);
            AddLabelAndControl(formPanel1, "Thời gian cách ly bắt buộc (ngày):", _nudIsoDays, ref y);
            AddLabelAndControl(formPanel1, "Ghi chú chăm sóc:", _txtNotes, ref y);

            var btnSaveLog = MakeBtn("🌱 Ghi Nhật ký Canh tác", Color.FromArgb(22, 138, 76), 280);
            btnSaveLog.Location = new Point(14, y + 8);
            btnSaveLog.Enabled = isFarmStaff;
            if (!isFarmStaff) btnSaveLog.Text = "🔒 Chỉ Kỹ thuật viên Trang trại được ghi";
            btnSaveLog.Click += BtnSaveLog_Click;
            formPanel1.Controls.Add(btnSaveLog);

            split1.Panel1.Controls.Add(formPanel1);
            split1.Panel2.Controls.Add(_dgvLogs);
            tabDiary.Controls.Add(split1);

            // TAB 2: LENH THU HOACH NHAP PENDING_QC
            var topHarvest = new Panel { Dock = DockStyle.Top, Height = 215, BackColor = Color.FromArgb(247, 251, 248), Padding = new Padding(14) };
            var lblH1 = new Label { Text = "Chọn Sổ Nhật ký Luống trồng (Hệ thống tự khóa nếu chưa đủ ngày cách ly):", AutoSize = true, Location = new Point(16, 12), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            _cboHarvestLog.Location = new Point(16, 34);

            var lblH2 = new Label { Text = "Giấy chứng nhận VietGAP của Trang trại Mộc Garden:", AutoSize = true, Location = new Point(455, 12), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            _cboHarvestCert.Location = new Point(455, 34);

            var lblH3 = new Label { Text = "Ngày cắt thu hoạch:", AutoSize = true, Location = new Point(16, 74) };
            _dtpHarvestDate.Location = new Point(16, 96);

            var lblH4 = new Label { Text = "Hạn sử dụng dự kiến:", AutoSize = true, Location = new Point(236, 74) };
            _dtpExpiryDate.Location = new Point(236, 96);

            var lblH5 = new Label { Text = "Số lượng thu hoạch:", AutoSize = true, Location = new Point(455, 74) };
            _nudHarvestQty.Location = new Point(455, 96);

            var btnCreateHarvest = MakeBtn("✂️ Tạo Lệnh Thu hoạch Nháp (Gửi QC duyệt Dấu mộc số)", Color.FromArgb(22, 138, 76), 370);
            btnCreateHarvest.Location = new Point(16, 145);
            btnCreateHarvest.Enabled = isFarmStaff;
            if (!isFarmStaff) btnCreateHarvest.Text = "🔒 Chỉ Kỹ thuật viên Trang trại (FarmStaff) được tạo lệnh";
            btnCreateHarvest.Click += BtnCreateHarvest_Click;

            var btnTestLock = MakeBtn("🧪 Chọn nhanh Luống Đang Cách Ly (LUONG-C05) để test Khóa tự động", Color.FromArgb(211, 84, 0), 450);
            btnTestLock.Location = new Point(400, 145);
            btnTestLock.Click += (_, _) =>
            {
                var idx = _logs.FindIndex(l => !l.IsSafeToHarvestToday);
                if (idx >= 0) _cboHarvestLog.SelectedIndex = idx;
                MessageBox.Show("Đã chọn luống LUONG-C05-CACHLY (vừa phun sinh học ngày 24/12, cách ly 10 ngày).\nHãy bấm nút 'Tạo Lệnh Thu hoạch' để kiểm chứng Hệ thống tự động khóa thu hoạch!",
                    "Kịch bản kiểm thử Khóa cách ly", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            topHarvest.Controls.AddRange(new Control[] { lblH1, _cboHarvestLog, lblH2, _cboHarvestCert, lblH3, _dtpHarvestDate, lblH4, _dtpExpiryDate, lblH5, _nudHarvestQty, btnCreateHarvest, btnTestLock });
            tabHarvest.Controls.Add(_dgvFarmBatches);
            tabHarvest.Controls.Add(topHarvest);

            tabs.TabPages.Add(tabDiary);
            tabs.TabPages.Add(tabHarvest);
            Controls.Add(tabs);

            Load += async (_, _) => await ReloadAllAsync();
        }

        private static void AddLabelAndControl(Panel p, string text, Control c, ref int y)
        {
            var lbl = new Label { Text = text, AutoSize = true, Location = new Point(14, y), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            c.Location = new Point(14, y + 20);
            p.Controls.Add(lbl);
            p.Controls.Add(c);
            y += 54;
        }

        private static Button MakeBtn(string text, Color bg, int width)
        {
            var b = new Button { Text = text, Width = width, Height = 38, BackColor = bg, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold) };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private async Task ReloadAllAsync()
        {
            try
            {
                using var client = EnterpriseApi.CreateClient();
                var prods = await client.GetFromJsonAsync<List<ProductVm>>("master/products") ?? new();
                var selfProds = prods.Where(p => p.DefaultSourceType == "SelfGrown_VietGAP").ToList();
                _cboLogProd.DataSource = selfProds.Count > 0 ? selfProds : prods;
                _cboLogProd.DisplayMember = "DisplayLabel";
                _cboLogProd.ValueMember = "ProductId";

                var certs = await client.GetFromJsonAsync<List<CertificateVm>>("master/certificates") ?? new();
                _cboHarvestCert.DataSource = certs.Where(c => c.SourceType == "SelfGrown_VietGAP").ToList();
                _cboHarvestCert.DisplayMember = "DisplayLabel";
                _cboHarvestCert.ValueMember = "CertificateId";

                _logs = await client.GetFromJsonAsync<List<FarmingLogVm>>("farm/logs") ?? new();
                _dgvLogs.DataSource = _logs;
                _cboHarvestLog.DataSource = _logs.ToList();
                _cboHarvestLog.DisplayMember = "DisplayLabel";
                _cboHarvestLog.ValueMember = "FarmingLogId";

                var batches = await client.GetFromJsonAsync<List<BatchVm>>("batches") ?? new();
                _dgvFarmBatches.DataSource = batches.Where(b => b.SourceType == "SelfGrown_VietGAP")
                    .Select(b => new
                    {
                        b.BatchCode,
                        b.ProductName,
                        b.PlotCode,
                        ThuHoach = b.HarvestOrImportDate.ToString("dd/MM/yyyy"),
                        HanDung = b.ExpiryDate.ToString("dd/MM/yyyy"),
                        SoLuong = b.InitialQty,
                        TrangThaiQC = b.ApprovalStatus,
                        DauMocSoQC = b.DigitalStampHash ?? "Chờ QC duyệt"
                    }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Trang trại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSaveLog_Click(object? sender, EventArgs e)
        {
            if (_cboLogProd.SelectedValue is not int prodId) return;
            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("farm/logs", new
                {
                    PlotCode = _txtPlot.Text.Trim(),
                    ProductId = prodId,
                    SeedVariety = _txtSeed.Text.Trim(),
                    SowingDate = DateTime.Today.AddDays(-25),
                    LastInputUsed = _txtInput.Text.Trim(),
                    LastApplicationDate = _dtpLastApply.Value.Date,
                    IsolationDays = (int)_nudIsoDays.Value,
                    CareNotes = _txtNotes.Text.Trim()
                });
                string raw = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Đã lưu sổ canh tác VietGAP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ReloadAllAsync();
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnCreateHarvest_Click(object? sender, EventArgs e)
        {
            if (_cboHarvestLog.SelectedItem is not FarmingLogVm selectedLog || _cboHarvestCert.SelectedValue is not int certId)
                return;

            try
            {
                using var client = EnterpriseApi.CreateClient();
                var res = await client.PostAsJsonAsync("batches/create-draft", new
                {
                    ProductId = selectedLog.ProductId,
                    SourceType = "SelfGrown_VietGAP",
                    CertificateId = certId,
                    FarmingLogId = selectedLog.FarmingLogId,
                    HarvestOrImportDate = _dtpHarvestDate.Value.Date,
                    ExpiryDate = _dtpExpiryDate.Value.Date,
                    InitialQty = _nudHarvestQty.Value,
                    Tier2StorageZone = "Cool_VietGAP"
                });

                string raw = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "Đã gửi Lệnh thu hoạch sang QC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await ReloadAllAsync();
                }
                else
                {
                    MessageBox.Show(EnterpriseApi.ExtractMessage(raw), "CHỐT CHẶN KHÓA THU HOẠCH TỰ ĐỘNG", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
