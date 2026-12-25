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
            // Bảo vệ phân quyền hai lớp (Defense-in-Depth)
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            dtpFromDate.Value = new DateTime(2026, 12, 1);
            dtpToDate.Value = DateTime.Now.Date;
            await LoadStoredProcedureReportsAsync();
        }

        private void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {
            bool enableRange = !chkAllDates.Checked;
            dtpFromDate.Enabled = enableRange;
            dtpToDate.Enabled = enableRange;
        }

        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            await LoadStoredProcedureReportsAsync();
        }

        // Gọi trực tiếp các Stored Procedures của Tiết 3 (sp_GetRevenueByCashier, sp_GetRevenueByDateRange, sp_GetTop5SellingProducts)
        private async Task LoadStoredProcedureReportsAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();

                string cashierEndpoint = chkAllDates.Checked
                    ? "reports/revenue-by-cashier"
                    : $"reports/revenue-by-date-range?fromDate={dtpFromDate.Value:yyyy-MM-dd}&toDate={dtpToDate.Value:yyyy-MM-dd}";

                var revenueRes = await client.GetFromJsonAsync<CashierRevenueReportResponseDto>(cashierEndpoint);
                if (revenueRes != null)
                {
                    int ordersCount = revenueRes.TotalOrders > 0
                        ? revenueRes.TotalOrders
                        : revenueRes.Data.Sum(x => x.TotalOrders);
                    lblTotalOrders.Text = $"{ordersCount} đơn ({revenueRes.TotalCashiers} thu ngân)";
                    lblTotalRevenue.Text = $"{revenueRes.GrandTotalRevenue:N0} đ";
                    dgvCashierRevenue.DataSource = revenueRes.Data;
                }

                var top5Res = await client.GetFromJsonAsync<TopSellingReportResponseDto>("reports/top5-selling-products");
                if (top5Res != null)
                {
                    lblBestSeller.Text = top5Res.BestSeller;
                    dgvTopProducts.DataSource = top5Res.Data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi Stored Procedure Báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
