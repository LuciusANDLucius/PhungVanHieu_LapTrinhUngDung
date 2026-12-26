/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Mo ta: Tu dong khoi tao 3 Stored Procedures Buoi 5 tren CSDL PhungVanHieuMocGardenEnterpriseDb
 */
using Microsoft.Data.SqlClient;

namespace MocGarden.API.Data
{
    public static class EnterpriseStoredProcedureInitializer
    {
        public static readonly string[] ProcedureScripts =
        {
            @"CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
              AS
              BEGIN
                  SET NOCOUNT ON;
                  SELECT
                      CashierUsername,
                      COUNT(OrderId) AS TotalOrders,
                      ISNULL(SUM(FinalAmount), 0) AS TotalRevenue,
                      ISNULL(SUM(RewardPoints), 0) AS TotalPointsAwarded
                  FROM Orders
                  GROUP BY CashierUsername
                  ORDER BY TotalRevenue DESC;
              END",

            @"CREATE OR ALTER PROCEDURE sp_GetRevenueByDateRange
                  @FromDate DATETIME,
                  @ToDate DATETIME
              AS
              BEGIN
                  SET NOCOUNT ON;
                  SELECT
                      CashierUsername,
                      COUNT(OrderId) AS TotalOrders,
                      ISNULL(SUM(FinalAmount), 0) AS TotalRevenue,
                      ISNULL(SUM(RewardPoints), 0) AS TotalPointsAwarded
                  FROM Orders
                  WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
                  GROUP BY CashierUsername
                  ORDER BY TotalRevenue DESC;
              END",

            @"CREATE OR ALTER PROCEDURE sp_GetTop5SellingProducts
              AS
              BEGIN
                  SET NOCOUNT ON;
                  SELECT TOP 5
                      p.ProductId,
                      p.SkuBarcode AS Barcode,
                      p.ProductName,
                      p.SaleMode,
                      p.UnitName,
                      ISNULL(SUM(od.Quantity), 0) AS TotalQuantitySold,
                      ISNULL(SUM(od.LineTotal), 0) AS TotalRevenue
                  FROM OrderDetails od
                  INNER JOIN Products p ON od.ProductId = p.ProductId
                  GROUP BY p.ProductId, p.SkuBarcode, p.ProductName, p.SaleMode, p.UnitName
                  ORDER BY TotalRevenue DESC, TotalQuantitySold DESC;
              END"
        };

        public static string BuildSqlFooter()
        {
            return "\r\n-- =============================================================================\r\n" +
                   "-- BUOI 5: STORED PROCEDURES BAO CAO DOANH THU CA BAN & TOP 5 SAN PHAM MOC GARDEN\r\n" +
                   "-- =============================================================================\r\n" +
                   string.Join("\r\nGO\r\n\r\n", ProcedureScripts) + "\r\nGO\r\n";
        }

        public static void EnsureStoredProcedures(string? connectionString, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) return;

            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString)
                {
                    ConnectTimeout = 3
                };

                using var connection = new SqlConnection(builder.ConnectionString);
                connection.Open();

                foreach (var sql in ProcedureScripts)
                {
                    using var cmd = new SqlCommand(sql, connection);
                    cmd.ExecuteNonQuery();
                }

                logger.LogInformation("Đã đồng bộ 3 Stored Procedures Buổi 5 trên PhungVanHieuMocGardenEnterpriseDb.");
            }
            catch (Exception ex)
            {
                logger.LogWarning("Chưa thể tự động đồng bộ Stored Procedures khi khởi chạy: {Message}", ex.Message);
            }
        }
    }
}
