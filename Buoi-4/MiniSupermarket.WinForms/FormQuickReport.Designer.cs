namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelFilter;
        private Panel panelKpiRow;
        private Panel cardOrders;
        private Panel cardRevenue;
        private Panel cardBestSeller;
        private Label lblDatePrompt;
        private DateTimePicker dtpReportDate;
        private CheckBox chkAllDates;
        private Button btnRunReport;
        private Label lblCardOrdersTitle;
        private Label lblTotalOrders;
        private Label lblCardRevenueTitle;
        private Label lblTotalRevenue;
        private Label lblCardBestTitle;
        private Label lblBestSeller;
        private DataGridView dgvReportOrders;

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
            cardOrders = new Panel();
            cardRevenue = new Panel();
            cardBestSeller = new Panel();
            lblDatePrompt = new Label();
            dtpReportDate = new DateTimePicker();
            chkAllDates = new CheckBox();
            btnRunReport = new Button();
            lblCardOrdersTitle = new Label();
            lblTotalOrders = new Label();
            lblCardRevenueTitle = new Label();
            lblTotalRevenue = new Label();
            lblCardBestTitle = new Label();
            lblBestSeller = new Label();
            dgvReportOrders = new DataGridView();

            panelFilter.SuspendLayout();
            panelKpiRow.SuspendLayout();
            cardOrders.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardBestSeller.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).BeginInit();
            SuspendLayout();

            // panelFilter
            panelFilter.BackColor = Color.White;
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 56;

            lblDatePrompt.AutoSize = true;
            lblDatePrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDatePrompt.Location = new Point(16, 18);
            lblDatePrompt.Text = "Ngày báo cáo:";

            dtpReportDate.Enabled = false;
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(122, 15);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(140, 23);

            chkAllDates.AutoSize = true;
            chkAllDates.Checked = true;
            chkAllDates.CheckState = CheckState.Checked;
            chkAllDates.Location = new Point(280, 17);
            chkAllDates.Name = "chkAllDates";
            chkAllDates.Text = "Tổng hợp toàn bộ các ca bán";
            chkAllDates.CheckedChanged += chkAllDates_CheckedChanged;

            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(505, 12);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(145, 31);
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(chkAllDates);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(lblDatePrompt);

            // panelKpiRow (3 Thẻ tóm tắt KPI nền màu nổi bật)
            panelKpiRow.Dock = DockStyle.Top;
            panelKpiRow.Height = 122;
            panelKpiRow.Padding = new Padding(0, 8, 0, 8);

            // Card 1: Tổng số hóa đơn
            cardOrders.BackColor = Color.FromArgb(41, 100, 180);
            cardOrders.Location = new Point(4, 10);
            cardOrders.Size = new Size(290, 102);
            lblCardOrdersTitle.AutoSize = true;
            lblCardOrdersTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardOrdersTitle.ForeColor = Color.FromArgb(215, 232, 255);
            lblCardOrdersTitle.Location = new Point(16, 14);
            lblCardOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";
            lblTotalOrders.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Location = new Point(16, 42);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(260, 46);
            lblTotalOrders.Text = "0 đơn";
            cardOrders.Controls.Add(lblTotalOrders);
            cardOrders.Controls.Add(lblCardOrdersTitle);

            // Card 2: Tổng doanh thu
            cardRevenue.BackColor = Color.FromArgb(22, 138, 76);
            cardRevenue.Location = new Point(308, 10);
            cardRevenue.Size = new Size(325, 102);
            lblCardRevenueTitle.AutoSize = true;
            lblCardRevenueTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardRevenueTitle.ForeColor = Color.FromArgb(210, 250, 225);
            lblCardRevenueTitle.Location = new Point(16, 14);
            lblCardRevenueTitle.Text = "TỔNG DOANH THU THỰC TẾ";
            lblTotalRevenue.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(16, 42);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(295, 46);
            lblTotalRevenue.Text = "0 đ";
            cardRevenue.Controls.Add(lblTotalRevenue);
            cardRevenue.Controls.Add(lblCardRevenueTitle);

            // Card 3: Mặt hàng bán chạy nhất
            cardBestSeller.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardBestSeller.BackColor = Color.FromArgb(211, 84, 0);
            cardBestSeller.Location = new Point(647, 10);
            cardBestSeller.Size = new Size(375, 102);
            lblCardBestTitle.AutoSize = true;
            lblCardBestTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardBestTitle.ForeColor = Color.FromArgb(255, 235, 215);
            lblCardBestTitle.Location = new Point(16, 14);
            lblCardBestTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            lblBestSeller.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBestSeller.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Location = new Point(16, 42);
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Size = new Size(345, 50);
            lblBestSeller.Text = "---";
            cardBestSeller.Controls.Add(lblBestSeller);
            cardBestSeller.Controls.Add(lblCardBestTitle);

            panelKpiRow.Controls.Add(cardBestSeller);
            panelKpiRow.Controls.Add(cardRevenue);
            panelKpiRow.Controls.Add(cardOrders);

            // dgvReportOrders
            dgvReportOrders.AllowUserToAddRows = false;
            dgvReportOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportOrders.BackgroundColor = Color.White;
            dgvReportOrders.BorderStyle = BorderStyle.None;
            dgvReportOrders.ColumnHeadersHeight = 35;
            dgvReportOrders.Dock = DockStyle.Fill;
            dgvReportOrders.MultiSelect = false;
            dgvReportOrders.Name = "dgvReportOrders";
            dgvReportOrders.ReadOnly = true;
            dgvReportOrders.RowHeadersVisible = false;
            dgvReportOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1030, 635);
            Controls.Add(dgvReportOrders);
            Controls.Add(panelKpiRow);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Padding = new Padding(4);
            Text = "Báo cáo Doanh thu nhanh - Mộc Garden";
            Load += FormQuickReport_Load;

            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelKpiRow.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardOrders.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            cardBestSeller.ResumeLayout(false);
            cardBestSeller.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).EndInit();
            ResumeLayout(false);
        }
    }
}
