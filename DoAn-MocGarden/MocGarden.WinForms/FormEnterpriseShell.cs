using System.Diagnostics;

namespace MocGarden.WinForms
{
    public class FormEnterpriseShell : Form
    {
        private readonly Panel _panelSidebar = new() { Dock = DockStyle.Left, Width = 248, BackColor = Color.FromArgb(20, 38, 28) };
        private readonly Panel _panelTop = new() { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
        private readonly Panel _panelWorkspace = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(242, 246, 243), Padding = new Padding(8) };

        private readonly Label _lblScreenTitle = new() { AutoSize = true, Font = new Font("Segoe UI", 12.5F, FontStyle.Bold), Location = new Point(16, 17), ForeColor = Color.FromArgb(20, 38, 28) };
        private readonly Label _lblUserBadge = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(22, 115, 65) };

        private Button _btnFarm = null!;
        private Button _btnQcStamp = null!;
        private Button _btnWarehouse = null!;
        private Button _btnPos = null!;
        private Button _btnAdmin = null!;
        private Form? _activeChild;

        public bool IsLogoutRequested { get; private set; }

        public FormEnterpriseShell()
        {
            Text = "Mộc Garden Enterprise — Quản lý Kho hàng đa tầng FEFO, Dấu mộc số QC & Truy xuất QR";
            ClientSize = new Size(1340, 760);
            MinimumSize = new Size(1180, 680);
            StartPosition = FormStartPosition.CenterScreen;

            BuildSidebar();
            BuildTopHeader();

            // Thứ tự Add chuẩn WinForms Docking: Fill -> Top -> Left
            Controls.Add(_panelWorkspace);
            Controls.Add(_panelTop);
            Controls.Add(_panelSidebar);

            Load += FormEnterpriseShell_Load;
        }

        private void BuildSidebar()
        {
            var lblBrand = new Label
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(14, 28, 20),
                ForeColor = Color.FromArgb(130, 240, 170),
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                Text = "🌿 MỘC GARDEN ERP",
                TextAlign = ContentAlignment.MiddleCenter
            };

            _btnFarm = CreateNavButton("  🌱  Tầng Trang Trại (VietGAP)", (_, _) =>
                OpenModule(new FormFarmModule(), "TẦNG TRANG TRẠI — NHẬT KÝ CANH TÁC & LỆNH THU HOẠCH", _btnFarm));

            _btnQcStamp = CreateNavButton("  🛡️  Thẩm định & Dấu Mộc Số QC", (_, _) =>
                OpenModule(new FormQcDigitalStampModule(), "BỘ PHẬN QC ĐỘC LẬP — THẨM ĐỊNH 3 NGUỒN & ĐÓNG DẤU MỘC SỐ", _btnQcStamp));

            _btnWarehouse = CreateNavButton("  🏭  Kho Đa Tầng FEFO & In Tem", (_, _) =>
                OpenModule(new FormMultiTierWarehouseModule(), "KHO ĐA TẦNG (TẦNG 2 ➔ TẦNG 1 FEFO), TEM QR & XUẤT HỦY", _btnWarehouse));

            _btnPos = CreateNavButton("  🛒  Quầy Thu Ngân POS Tầng 1", (_, _) =>
                OpenModule(new FormEnterprisePosModule(), "QUẦY BÁN LẺ TẦNG 1 — QUÉT TEM SERIAL & BÁN HÀNG CÂN (KG)", _btnPos));

            _btnAdmin = CreateNavButton("  📊  Quản Trị Pháp Lý & Báo Cáo", (_, _) =>
                OpenModule(new FormAdminAndDashboardModule(), "QUẢN TRỊ HỒ SƠ CHỨNG NHẬN, SẢN PHẨM PLU & BÁO CÁO ĐA TẦNG", _btnAdmin));

            var panelFooter = new Panel { Dock = DockStyle.Bottom, Height = 96, BackColor = Color.FromArgb(14, 28, 20), Padding = new Padding(10, 6, 10, 8) };
            var btnOpenTraceWeb = new Button
            {
                Dock = DockStyle.Top,
                Height = 36,
                Text = "📱 Mở Mobile Web QR (/trace)",
                BackColor = Color.FromArgb(41, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnOpenTraceWeb.FlatAppearance.BorderSize = 0;
            btnOpenTraceWeb.Click += (_, _) =>
            {
                string url = EnterpriseSession.ApiBaseUrl.TrimEnd('/') + "/trace";
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            };

            var btnLogout = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                Text = "🚪 Đăng xuất đổi vai trò",
                BackColor = Color.FromArgb(170, 45, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (_, _) =>
            {
                _activeChild?.Close();
                EnterpriseSession.Clear();
                IsLogoutRequested = true;
                Close();
            };

            panelFooter.Controls.Add(btnOpenTraceWeb);
            panelFooter.Controls.Add(btnLogout);

            _panelSidebar.Controls.Add(_btnAdmin);
            _panelSidebar.Controls.Add(_btnPos);
            _panelSidebar.Controls.Add(_btnWarehouse);
            _panelSidebar.Controls.Add(_btnQcStamp);
            _panelSidebar.Controls.Add(_btnFarm);
            _panelSidebar.Controls.Add(lblBrand);
            _panelSidebar.Controls.Add(panelFooter);
        }

        private void BuildTopHeader()
        {
            _lblUserBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _lblUserBadge.Location = new Point(620, 20);
            _panelTop.Controls.Add(_lblScreenTitle);
            _panelTop.Controls.Add(_lblUserBadge);
            _panelTop.Resize += (_, _) =>
            {
                _lblUserBadge.Left = Math.Max(450, _panelTop.Width - _lblUserBadge.Width - 22);
            };
        }

        private Button CreateNavButton(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Dock = DockStyle.Top,
                Height = 48,
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 38, 28),
                Font = new Font("Segoe UI", 9.8F, FontStyle.Regular)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void FormEnterpriseShell_Load(object? sender, EventArgs e)
        {
            _lblUserBadge.Text = $"👤 {EnterpriseSession.FullName} ({EnterpriseSession.Username})  |  VAI TRÒ: [{EnterpriseSession.Role}]";
            _lblUserBadge.Left = Math.Max(450, _panelTop.Width - _lblUserBadge.Width - 22);

            ApplyStrictRoleSeparation(EnterpriseSession.Role);
        }

        // Tách bạch 5 vai trò độc lập để chống gian lận nội bộ
        private void ApplyStrictRoleSeparation(string role)
        {
            _btnFarm.Visible = role is "FarmStaff" or "Admin";
            _btnQcStamp.Visible = role is "QC" or "Admin";
            _btnWarehouse.Visible = role is "Warehouse" or "Admin";
            _btnPos.Visible = role is "Cashier" or "Admin";
            _btnAdmin.Visible = role is "Admin" or "QC" or "Warehouse";

            switch (role)
            {
                case "FarmStaff":
                    _btnFarm.PerformClick();
                    break;
                case "QC":
                    _btnQcStamp.PerformClick();
                    break;
                case "Warehouse":
                    _btnWarehouse.PerformClick();
                    break;
                case "Cashier":
                    _btnPos.PerformClick();
                    break;
                default:
                    _btnAdmin.PerformClick();
                    break;
            }
        }

        private void OpenModule(Form child, string title, Button activeBtn)
        {
            if (_activeChild != null)
            {
                _activeChild.Close();
                _activeChild.Dispose();
            }

            foreach (Control c in _panelSidebar.Controls)
            {
                if (c is Button b) b.BackColor = Color.FromArgb(20, 38, 28);
            }
            activeBtn.BackColor = Color.FromArgb(28, 125, 72);

            _activeChild = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            _panelWorkspace.Controls.Clear();
            _panelWorkspace.Controls.Add(child);
            _lblScreenTitle.Text = title;
            child.Show();
        }
    }
}
