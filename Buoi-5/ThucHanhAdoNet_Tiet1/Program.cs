/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Ngay tao: 26/12/2026
 * Mo ta: 3 Bai tap thuc hanh nen tang ADO.NET (Tiet 1 - Buoi 5)
 *        Chu de: Tiem Rau cu qua sach Moc Garden (CSDL: PhungVanHieuMocGardenDb)
 */
using System.Text;
using Microsoft.Data.SqlClient;

namespace ThucHanhAdoNet_Tiet1
{
    internal class Program
    {
        private const string DefaultConnString =
            "Server=localhost;Database=PhungVanHieuMocGardenDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool runAllOnce = args.Any(a => string.Equals(a, "--all", StringComparison.OrdinalIgnoreCase));
            string? connArg = args.FirstOrDefault(a => !string.Equals(a, "--all", StringComparison.OrdinalIgnoreCase));
            string connString = !string.IsNullOrWhiteSpace(connArg)
                ? connArg
                : (Environment.GetEnvironmentVariable("MOCGARDEN_CONN") ?? DefaultConnString);

            if (runAllOnce)
            {
                RunExercise1_ExecuteScalar(connString);
                Console.WriteLine();
                RunExercise2_ExecuteNonQuery(connString);
                Console.WriteLine();
                RunExercise3_SqlDataReader(connString);
                return;
            }

            while (true)
            {
                Console.WriteLine("======================================================================");
                Console.WriteLine("   BUỔI 5 - TIẾT 1: KIẾN TRÚC ADO.NET CĂN BẢN - TIỆM MỘC GARDEN");
                Console.WriteLine("======================================================================");
                Console.WriteLine("1. Bài tập 1: Đếm tổng số mặt hàng rau củ quả bằng ExecuteScalar()");
                Console.WriteLine("2. Bài tập 2: Cập nhật tồn kho an toàn bằng ExecuteNonQuery() & SqlParameter");
                Console.WriteLine("3. Bài tập 3: Duyệt danh sách sản phẩm Mộc Garden bằng SqlDataReader");
                Console.WriteLine("4. Chạy tuần tự cả 3 bài tập");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn bài tập (0-4): ");

                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RunExercise1_ExecuteScalar(connString);
                        break;
                    case "2":
                        RunExercise2_ExecuteNonQuery(connString);
                        break;
                    case "3":
                        RunExercise3_SqlDataReader(connString);
                        break;
                    case "4":
                        RunExercise1_ExecuteScalar(connString);
                        Console.WriteLine();
                        RunExercise2_ExecuteNonQuery(connString);
                        Console.WriteLine();
                        RunExercise3_SqlDataReader(connString);
                        break;
                    case "0":
                    case null:
                        return;
                    default:
                        Console.WriteLine("-> Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine();
            }
        }

        // BÀI TẬP THỰC HÀNH 1: Đếm tổng số mặt hàng bằng ExecuteScalar()
        private static void RunExercise1_ExecuteScalar(string connString)
        {
            Console.WriteLine("=== BÀI TẬP 1: ĐẾM TỔNG SỐ LƯỢNG MẶT HÀNG MỘC GARDEN ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string query = "SELECT COUNT(*) FROM Products";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        Console.WriteLine("-> Đã kết nối thành công tới SQL Server (PhungVanHieuMocGardenDb)!");

                        object result = command.ExecuteScalar();
                        int totalCount = Convert.ToInt32(result);

                        Console.WriteLine($"-> Tổng số mặt hàng rau củ quả hiện có trong kho Mộc Garden: {totalCount} sản phẩm.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: Không thể truy vấn CSDL. Chi tiết: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LỖI HỆ THỐNG]: {ex.Message}");
                }
            }
        }

        // BÀI TẬP THỰC HÀNH 2: Cập nhật tồn kho sản phẩm bằng ExecuteNonQuery() và SqlParameter
        private static void RunExercise2_ExecuteNonQuery(string connString)
        {
            Console.WriteLine("=== BÀI TẬP 2: CẬP NHẬT TỒN KHO AN TOÀN VỚI SQLPARAMETER ===");

            int maSanPhamCanSua = 1;    // ID = 1: Cải xanh hữu cơ (bó 500g)
            int soLuongTonKhoMoi = 65;  // Số lượng kiểm kê mới nhập kho sáng sớm

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string updateSql = @"UPDATE Products
                                         SET StockQuantity = @Stock
                                         WHERE ProductId = @Id";

                    using (SqlCommand command = new SqlCommand(updateSql, connection))
                    {
                        // Gán giá trị an toàn qua AddWithValue để triệt tiêu 100% lỗi SQL Injection
                        command.Parameters.AddWithValue("@Stock", soLuongTonKhoMoi);
                        command.Parameters.AddWithValue("@Id", maSanPhamCanSua);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"-> THÀNH CÔNG: Đã cập nhật tồn kho cho Sản phẩm ID = {maSanPhamCanSua} thành {soLuongTonKhoMoi} đơn vị.");
                            Console.WriteLine($"-> Số dòng dữ liệu bị ảnh hưởng: {rowsAffected} dòng.");
                        }
                        else
                        {
                            Console.WriteLine($"-> CẢNH BÁO: Không tìm thấy sản phẩm có ID = {maSanPhamCanSua} để cập nhật.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }
        }

        // BÀI TẬP THỰC HÀNH 3: Đọc danh sách sản phẩm bằng SqlDataReader
        private static void RunExercise3_SqlDataReader(string connString)
        {
            Console.WriteLine("=== BÀI TẬP 3: DUYỆT DANH SÁCH RAU CỦ QUẢ BẰNG SQLDATAREADER ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine(new string('-', 92));
                            Console.WriteLine(string.Format("{0,-6} | {1,-15} | {2,-40} | {3,12} | {4,8}",
                                "MÃ SP", "MÃ VẠCH", "TÊN SẢN PHẨM MỘC GARDEN", "ĐƠN GIÁ", "TỒN KHO"));
                            Console.WriteLine(new string('-', 92));

                            int stt = 0;
                            while (reader.Read())
                            {
                                stt++;
                                int id = Convert.ToInt32(reader["ProductId"]);
                                string barcode = reader["Barcode"].ToString() ?? "";
                                string name = reader["ProductName"].ToString() ?? "";
                                decimal price = Convert.ToDecimal(reader["Price"]);
                                int stock = Convert.ToInt32(reader["StockQuantity"]);

                                Console.WriteLine(string.Format("{0,-6} | {1,-15} | {2,-40} | {3,10:N0} đ | {4,8}",
                                    id, barcode, name, price, stock));
                            }

                            Console.WriteLine(new string('-', 92));
                            Console.WriteLine($"-> Tổng cộng đã đọc thành công: {stt} mặt hàng từ SQL Server.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }
        }
    }
}
