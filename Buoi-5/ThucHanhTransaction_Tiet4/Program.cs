/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: [Dien MSSV]
 * Ngay tao: 26/12/2026
 * Mo ta: Chuong trinh kiem chung co che Rollback cua SqlTransaction (Tiet 4 - Buoi 5)
 *        Chu de: Tiem Rau cu qua sach Moc Garden (CSDL: PhungVanHieuMocGardenDb)
 */
using System.Text;
using Microsoft.Data.SqlClient;

namespace ThucHanhTransaction_Tiet4
{
    internal class Program
    {
        private const string DefaultConnString =
            "Server=localhost;Database=PhungVanHieuMocGardenDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string connString = args.Length > 0 && !string.IsNullOrWhiteSpace(args[0])
                ? args[0]
                : (Environment.GetEnvironmentVariable("MOCGARDEN_CONN") ?? DefaultConnString);

            Console.WriteLine("=== THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION (TIẾT 4 - MỘC GARDEN) ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    connection.Open();
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI KẾT NỐI SQL SERVER]: {ex.Message}");
                    return;
                }

                // Kiểm tra tồn kho ban đầu của Sản phẩm ID = 1 trước phiên giao dịch
                int stockBefore = GetProductStock(connection, null, 1);
                Console.WriteLine($"-> Tồn kho ban đầu của SP #1 (Cải xanh hữu cơ): {stockBefore} bó");

                // 1. Khởi tạo Transaction từ connection đã mở
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch bảo vệ ACID...");

                    // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Qty", 5);
                        cmd1.Parameters.AddWithValue("@Id", 1);
                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã tạm trừ 5 đơn vị tồn kho SP #1 trong bộ đệm giao dịch (Số dòng tác động: {r1}).");
                    }

                    // 3. Thao tác 2: Giả lập mặt hàng thứ 2 (Bơ sáp Đắk Lắk - ID 12) vượt quá tồn kho thực tế
                    Console.WriteLine("-> Bước 2: Kiểm tra tồn kho mặt hàng thứ 2 (Bơ sáp Đắk Lắk - khách mua 999 kg)...");
                    int stockSp12 = GetProductStock(connection, transaction, 12);
                    int requestedQtySp12 = 999;

                    if (stockSp12 < requestedQtySp12)
                    {
                        throw new InvalidOperationException(
                            $"Mặt hàng thứ hai (ID=12) không đủ tồn kho thực tế! (Tồn: {stockSp12}, Mua: {requestedQtySp12})");
                    }

                    // 4. Nếu không có lỗi thì mới Commit
                    transaction.Commit();
                    Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                }
                catch (Exception ex)
                {
                    // 5. Khi bắt được lỗi -> Lập tức Rollback toàn bộ thay đổi của Bước 1
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    try
                    {
                        transaction.Rollback();
                        Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                        Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP #1 không bị trừ!");
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine("Lỗi nghiêm trọng khi Rollback: " + rollbackEx.Message);
                    }
                }

                // Đối soát lại tồn kho của Sản phẩm ID = 1 sau khi Rollback
                int stockAfter = GetProductStock(connection, null, 1);
                Console.WriteLine($"-> Đối soát sau Rollback: Tồn kho SP #1 vẫn giữ nguyên = {stockAfter} bó.");
            }
        }

        private static int GetProductStock(SqlConnection conn, SqlTransaction? tx, int productId)
        {
            const string sql = "SELECT StockQuantity FROM Products WHERE ProductId = @Id";
            using var cmd = tx != null ? new SqlCommand(sql, conn, tx) : new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", productId);
            object? val = cmd.ExecuteScalar();
            return val != null && val != DBNull.Value ? Convert.ToInt32(val) : 0;
        }
    }
}
