namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelFilter;
        private Panel panelKpiRow;
        private SplitContainer splitTables;
        private Panel cardOrders;
        private Panel cardRevenue;
        private Panel cardBestSeller;
        private Label lblFromPrompt;
        private DateTimePicker dtpFromDate;
        private Label lblToPrompt;
        private DateTimePicker dtpToDate;
        private CheckBox chkAllDates;
        private Button btnRunReport;
        private Label lblCardOrdersTitle;
        private Label lblTotalOrders;
        private Label lblCardRevenueTitle;
        private Label lblTotalRevenue;
        private Label lblCardBestTitle;
        private Label lblBestSeller;
        private Label lblCashierTableTitle;
        private DataGridView dgvCashierRevenue;
        private Label lblTop5TableTitle;
        private DataGridView dgvTopProducts;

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
            panelFilter = new Panel();
            panelKpiRow = new Panel();
            splitTables = new SplitContainer();
            cardOrders = new Panel();
            cardRevenue = new Panel();
            cardBestSeller = new Panel();
            lblFromPrompt = new Label();
            dtpFromDate = new DateTimePicker();
            lblToPrompt = new Label();
            dtpToDate = new DateTimePicker();
            chkAllDates = new CheckBox();
            btnRunReport = new Button();
            lblCardOrdersTitle = new Label();
            lblTotalOrders = new Label();
            lblCardRevenueTitle = new Label();
            lblTotalRevenue = new Label();
            lblCardBestTitle = new Label();
            lblBestSeller = new Label();
            lblCashierTableTitle = new Label();
            dgvCashierRevenue = new DataGridView();
            lblTop5TableTitle = new Label();
            dgvTopProducts = new DataGridView();

            panelFilter.SuspendLayout();
            panelKpiRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitTables).BeginInit();
            splitTables.Panel1.SuspendLayout();
            splitTables.Panel2.SuspendLayout();
            splitTables.SuspendLayout();
            cardOrders.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardBestSeller.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCashierRevenue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            SuspendLayout();

            // panelFilter
            panelFilter.BackColor = Color.White;
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 56;

            chkAllDates.AutoSize = true;
            chkAllDates.Checked = true;
            chkAllDates.CheckState = CheckState.Checked;
            chkAllDates.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkAllDates.Location = new Point(16, 17);
            chkAllDates.Name = "chkAllDates";
            chkAllDates.Text = "Toàn bộ ca bán (sp_GetRevenueByCashier)";
            chkAllDates.CheckedChanged += chkAllDates_CheckedChanged;

            lblFromPrompt.AutoSize = true;
            lblFromPrompt.Location = new Point(320, 19);
            lblFromPrompt.Text = "Từ ngày:";

            dtpFromDate.Enabled = false;
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(380, 15);
            dtpFromDate.Size = new Size(115, 23);

            lblToPrompt.AutoSize = true;
            lblToPrompt.Location = new Point(505, 19);
            lblToPrompt.Text = "Đến:";

            dtpToDate.Enabled = false;
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(545, 15);
            dtpToDate.Size = new Size(115, 23);

            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(680, 12);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(175, 32);
            btnRunReport.Text = "Thực thi Báo cáo SP";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(dtpToDate);
            panelFilter.Controls.Add(lblToPrompt);
            panelFilter.Controls.Add(dtpFromDate);
            panelFilter.Controls.Add(lblFromPrompt);
            panelFilter.Controls.Add(chkAllDates);

            // panelKpiRow
            panelKpiRow.Dock = DockStyle.Top;
            panelKpiRow.Height = 120;

            cardOrders.BackColor = Color.FromArgb(41, 100, 180);
            cardOrders.Location = new Point(4, 10);
            cardOrders.Size = new Size(295, 100);
            lblCardOrdersTitle.AutoSize = true;
            lblCardOrdersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardOrdersTitle.ForeColor = Color.FromArgb(215, 232, 255);
            lblCardOrdersTitle.Location = new Point(14, 12);
            lblCardOrdersTitle.Text = "TỔNG HÓA ĐƠN & CA THU NGÂN";
            lblTotalOrders.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Location = new Point(14, 42);
            lblTotalOrders.Size = new Size(268, 44);
            lblTotalOrders.Text = "0 đơn";
            cardOrders.Controls.Add(lblTotalOrders);
            cardOrders.Controls.Add(lblCardOrdersTitle);

            cardRevenue.BackColor = Color.FromArgb(22, 138, 76);
            cardRevenue.Location = new Point(310, 10);
            cardRevenue.Size = new Size(320, 100);
            lblCardRevenueTitle.AutoSize = true;
            lblCardRevenueTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardRevenueTitle.ForeColor = Color.FromArgb(210, 250, 225);
            lblCardRevenueTitle.Location = new Point(14, 12);
            lblCardRevenueTitle.Text = "TỔNG DOANH THU (STORED PROC)";
            lblTotalRevenue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(14, 40);
            lblTotalRevenue.Size = new Size(292, 46);
            lblTotalRevenue.Text = "0 đ";
            cardRevenue.Controls.Add(lblTotalRevenue);
            cardRevenue.Controls.Add(lblCardRevenueTitle);

            cardBestSeller.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardBestSeller.BackColor = Color.FromArgb(211, 84, 0);
            cardBestSeller.Location = new Point(642, 10);
            cardBestSeller.Size = new Size(380, 100);
            lblCardBestTitle.AutoSize = true;
            lblCardBestTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCardBestTitle.ForeColor = Color.FromArgb(255, 235, 215);
            lblCardBestTitle.Location = new Point(14, 12);
            lblCardBestTitle.Text = "QUÁN QUÂN BÁN CHẠY (sp_GetTop5SellingProducts)";
            lblBestSeller.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBestSeller.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Location = new Point(14, 40);
            lblBestSeller.Size = new Size(350, 48);
            lblBestSeller.Text = "---";
            cardBestSeller.Controls.Add(lblBestSeller);
            cardBestSeller.Controls.Add(lblCardBestTitle);

            panelKpiRow.Controls.Add(cardBestSeller);
            panelKpiRow.Controls.Add(cardRevenue);
            panelKpiRow.Controls.Add(cardOrders);

            // splitTables: Bên trái là Doanh thu theo Thu ngân, bên phải là Top 5 Sản phẩm bán chạy
            splitTables.Dock = DockStyle.Fill;
            splitTables.Location = new Point(4, 180);
            splitTables.Size = new Size(1022, 451);
            splitTables.SplitterDistance = 510;

            lblCashierTableTitle.BackColor = Color.White;
            lblCashierTableTitle.Dock = DockStyle.Top;
            lblCashierTableTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashierTableTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblCashierTableTitle.Height = 32;
            lblCashierTableTitle.Padding = new Padding(8, 6, 0, 0);
            lblCashierTableTitle.Text = "📊 Doanh thu theo Thu ngân (sp_GetRevenueByCashier)";

            dgvCashierRevenue.AllowUserToAddRows = false;
            dgvCashierRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCashierRevenue.BackgroundColor = Color.White;
            dgvCashierRevenue.BorderStyle = BorderStyle.None;
            dgvCashierRevenue.Dock = DockStyle.Fill;
            dgvCashierRevenue.ReadOnly = true;
            dgvCashierRevenue.RowHeadersVisible = false;
            dgvCashierRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            splitTables.Panel1.Controls.Add(dgvCashierRevenue);
            splitTables.Panel1.Controls.Add(lblCashierTableTitle);

            lblTop5TableTitle.BackColor = Color.White;
            lblTop5TableTitle.Dock = DockStyle.Top;
            lblTop5TableTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTop5TableTitle.ForeColor = Color.FromArgb(22, 115, 65);
            lblTop5TableTitle.Height = 32;
            lblTop5TableTitle.Padding = new Padding(8, 6, 0, 0);
            lblTop5TableTitle.Text = "🥬 Top 5 Rau củ quả bán chạy nhất (sp_GetTop5SellingProducts)";

            dgvTopProducts.AllowUserToAddRows = false;
            dgvTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopProducts.BackgroundColor = Color.White;
            dgvTopProducts.BorderStyle = BorderStyle.None;
            dgvTopProducts.Dock = DockStyle.Fill;
            dgvTopProducts.ReadOnly = true;
            dgvTopProducts.RowHeadersVisible = false;
            dgvTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            splitTables.Panel2.Controls.Add(dgvTopProducts);
            splitTables.Panel2.Controls.Add(lblTop5TableTitle);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1030, 635);
            Controls.Add(splitTables);
            Controls.Add(panelKpiRow);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Padding = new Padding(4);
            Text = "Báo cáo Doanh thu & Top Sản phẩm (Stored Procedures) - Mộc Garden";
            Load += FormQuickReport_Load;

            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelKpiRow.ResumeLayout(false);
            splitTables.Panel1.ResumeLayout(false);
            splitTables.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitTables).EndInit();
            splitTables.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardOrders.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            cardBestSeller.ResumeLayout(false);
            cardBestSeller.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCashierRevenue).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            ResumeLayout(false);
        }
    }
}
