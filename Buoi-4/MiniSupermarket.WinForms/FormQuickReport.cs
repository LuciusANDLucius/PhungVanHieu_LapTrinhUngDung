using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object sender, EventArgs e)
        {
            // Bảo vệ phân quyền hai lớp (Defense-in-Depth) ngay khi mở Form
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            dtpReportDate.Value = new DateTime(2026, 12, 1);
            await LoadReportAsync();
        }

        private void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {
            dtpReportDate.Enabled = !chkAllDates.Checked;
        }

        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                string dateParam = dtpReportDate.Value.ToString("yyyy-MM-dd");
                bool allDates = chkAllDates.Checked;

                var report = await client.GetFromJsonAsync<QuickReportResponseDto>(
                    $"orders/quick-report?date={dateParam}&allDates={allDates}");

                if (report != null)
                {
                    lblTotalOrders.Text = $"{report.TotalOrders} đơn";
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSeller;
                    dgvReportOrders.DataSource = report.Orders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo doanh thu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
