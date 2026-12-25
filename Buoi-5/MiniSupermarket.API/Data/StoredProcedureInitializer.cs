using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Tu dong khoi tao 3 Stored Procedures cua Buoi 5 neu CSDL PhungVanHieuMocGardenDb da san sang
    /// Giup he thong chay ngay ca khi sinh vien chi chay Update-Database ma chua chay script SSMS thu cong.
    /// </summary>
    public static class StoredProcedureInitializer
    {
        private static readonly string[] ProcedureScripts =
        {
            @"CREATE OR ALTER PROCEDURE sp_GetRevenueByCashier
              AS
              BEGIN
                  SET NOCOUNT ON;
                  SELECT
                      CashierUsername,
                      COUNT(OrderId) AS TotalOrders,
                      SUM(FinalAmount) AS TotalRevenue,
                      SUM(RewardPoints) AS TotalPointsAwarded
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
                      SUM(FinalAmount) AS TotalRevenue,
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
                      p.Barcode,
                      p.ProductName,
                      SUM(od.Quantity) AS TotalQuantitySold,
                      SUM(od.LineTotal) AS TotalRevenue
                  FROM OrderDetails od
                  INNER JOIN Products p ON od.ProductId = p.ProductId
                  GROUP BY p.ProductId, p.Barcode, p.ProductName
                  ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
              END"
        };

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

                logger.LogInformation("Đã kiểm tra và đồng bộ 3 Stored Procedures Buổi 5 trên SQL Server.");
            }
            catch (Exception ex)
            {
                logger.LogWarning("Chưa thể tự động đồng bộ Stored Procedures khi khởi động (hãy kiểm tra SQL Server hoặc chạy Buoi5_StoredProcedures.sql): {Msg}", ex.Message);
            }
        }
    }
}
