namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelSidebar;
        private Panel panelUserFooter;
        private Panel panelTopHeader;
        private Panel panelMainContent;
        private Label lblLogo;
        private Label lblTitle;
        private Label lblUserInfo;
        private Button btnPOS;
        private Button btnCategory;
        private Button btnProduct;
        private Button btnCustomer;
        private Button btnReports;
        private Button btnUserManage;
        private Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            btnUserManage = new Button();
            btnReports = new Button();
            btnCustomer = new Button();
            btnProduct = new Button();
            btnCategory = new Button();
            btnPOS = new Button();
            lblLogo = new Label();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();

            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // lblLogo
            lblLogo.BackColor = Color.FromArgb(18, 24, 38);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(120, 230, 160);
            lblLogo.Height = 60;
            lblLogo.Name = "lblLogo";
            lblLogo.Text = "🌿 Mộc Garden POS";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // Các nút điều hướng trên Sidebar (lưu ý thứ tự DockStyle.Top thêm ngược từ dưới lên)
            ConfigureSidebarButton(btnPOS, "btnPOS", "  🛒  Bán hàng (POS)", 1, btnPOS_Click);
            ConfigureSidebarButton(btnCategory, "btnCategory", "  📁  Quản lý Danh mục", 2, btnCategory_Click);
            ConfigureSidebarButton(btnProduct, "btnProduct", "  🥬  Quản lý Sản phẩm", 3, btnProduct_Click);
            ConfigureSidebarButton(btnCustomer, "btnCustomer", "  👥  Quản lý Khách hàng", 4, btnCustomer_Click);
            ConfigureSidebarButton(btnReports, "btnReports", "  📊  Báo cáo Doanh thu", 5, btnReports_Click);
            ConfigureSidebarButton(btnUserManage, "btnUserManage", "  🛡️  Quản trị Tài khoản", 6, btnUserManage_Click);

            // btnLogout trong panelUserFooter
            btnLogout.BackColor = Color.FromArgb(165, 42, 42);
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "🚪  Đăng xuất phiên";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // panelUserFooter
            panelUserFooter.BackColor = Color.FromArgb(18, 24, 38);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 56;
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 8, 12, 8);

            // panelSidebar (Dock = Left, Width = 230)
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Width = 230;

            // lblTitle trên Header
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Location = new Point(20, 17);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";

            // lblUserInfo sát bên phải Header
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(45, 85, 65);
            lblUserInfo.Location = new Point(540, 20);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(490, 22);
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // panelTopHeader (Dock = Top, Height = 60)
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.Name = "panelTopHeader";

            // panelMainContent (Dock = Fill)
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Padding = new Padding(8);

            // FormMainShell (Thứ tự Add chuẩn WinForms: Fill trước -> Top -> Left sau cùng)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            MinimumSize = new Size(1120, 660);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho - Tiệm Rau củ quả sạch Mộc Garden";
            Load += FormMainShell_Load;

            panelSidebar.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(Button btn, string name, string text, int tabIndex, EventHandler onClick)
        {
            btn.BackColor = Color.FromArgb(24, 30, 48);
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 48, 76);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btn.ForeColor = Color.White;
            btn.Height = 46;
            btn.Name = name;
            btn.Padding = new Padding(8, 0, 0, 0);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
            btn.Click += onClick;
        }
    }
}
