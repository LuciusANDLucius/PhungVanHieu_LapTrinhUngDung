/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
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

            string connString = args.Length > 0 && !string.IsNullOrWhiteSpace(args[0])
                ? args[0]
                : (Environment.GetEnvironmentVariable("MOCGARDEN_CONN") ?? DefaultConnString);

            while (true)
            {
                Console.WriteLine("======================================================================");
                Console.WriteLine("   BUá»”I 5 - TIáº¾T 1: KIáº¾N TRÃšC ADO.NET CÄ‚N Báº¢N - TIá»†M Má»˜C GARDEN");
                Console.WriteLine("======================================================================");
                Console.WriteLine("1. BÃ i táº­p 1: Äáº¿m tá»•ng sá»‘ máº·t hÃ ng rau cá»§ quáº£ báº±ng ExecuteScalar()");
                Console.WriteLine("2. BÃ i táº­p 2: Cáº­p nháº­t tá»“n kho an toÃ n báº±ng ExecuteNonQuery() & SqlParameter");
                Console.WriteLine("3. BÃ i táº­p 3: Duyá»‡t danh sÃ¡ch sáº£n pháº©m Má»™c Garden báº±ng SqlDataReader");
                Console.WriteLine("4. Cháº¡y tuáº§n tá»± cáº£ 3 bÃ i táº­p");
                Console.WriteLine("0. ThoÃ¡t");
                Console.Write("Chá»n bÃ i táº­p (0-4): ");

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
                        Console.WriteLine("-> Lá»±a chá»n khÃ´ng há»£p lá»‡!");
                        break;
                }

                Console.WriteLine();
            }
        }

        // BÃ€I Táº¬P THá»°C HÃ€NH 1: Äáº¿m tá»•ng sá»‘ máº·t hÃ ng báº±ng ExecuteScalar()
        private static void RunExercise1_ExecuteScalar(string connString)
        {
            Console.WriteLine("=== BÃ€I Táº¬P 1: Äáº¾M Tá»”NG Sá» LÆ¯á»¢NG Máº¶T HÃ€NG Má»˜C GARDEN ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string query = "SELECT COUNT(*) FROM Products";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        Console.WriteLine("-> ÄÃ£ káº¿t ná»‘i thÃ nh cÃ´ng tá»›i SQL Server (PhungVanHieuMocGardenDb)!");

                        object result = command.ExecuteScalar();
                        int totalCount = Convert.ToInt32(result);

                        Console.WriteLine($"-> Tá»•ng sá»‘ máº·t hÃ ng rau cá»§ quáº£ hiá»‡n cÃ³ trong kho Má»™c Garden: {totalCount} sáº£n pháº©m.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[Lá»–I SQL]: KhÃ´ng thá»ƒ truy váº¥n CSDL. Chi tiáº¿t: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Lá»–I Há»† THá»NG]: {ex.Message}");
                }
            }
        }

        // BÃ€I Táº¬P THá»°C HÃ€NH 2: Cáº­p nháº­t tá»“n kho sáº£n pháº©m báº±ng ExecuteNonQuery() vÃ  SqlParameter
        private static void RunExercise2_ExecuteNonQuery(string connString)
        {
            Console.WriteLine("=== BÃ€I Táº¬P 2: Cáº¬P NHáº¬T Tá»’N KHO AN TOÃ€N Vá»šI SQLPARAMETER ===");

            int maSanPhamCanSua = 1;    // ID = 1: Cáº£i xanh há»¯u cÆ¡ (bÃ³ 500g)
            int soLuongTonKhoMoi = 65;  // Sá»‘ lÆ°á»£ng kiá»ƒm kÃª má»›i nháº­p kho sÃ¡ng sá»›m

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string updateSql = @"UPDATE Products
                                         SET StockQuantity = @Stock
                                         WHERE ProductId = @Id";

                    using (SqlCommand command = new SqlCommand(updateSql, connection))
                    {
                        // GÃ¡n giÃ¡ trá»‹ an toÃ n qua AddWithValue Ä‘á»ƒ triá»‡t tiÃªu 100% lá»—i SQL Injection
                        command.Parameters.AddWithValue("@Stock", soLuongTonKhoMoi);
                        command.Parameters.AddWithValue("@Id", maSanPhamCanSua);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"-> THÃ€NH CÃ”NG: ÄÃ£ cáº­p nháº­t tá»“n kho cho Sáº£n pháº©m ID = {maSanPhamCanSua} thÃ nh {soLuongTonKhoMoi} Ä‘Æ¡n vá»‹.");
                            Console.WriteLine($"-> Sá»‘ dÃ²ng dá»¯ liá»‡u bá»‹ áº£nh hÆ°á»Ÿng: {rowsAffected} dÃ²ng.");
                        }
                        else
                        {
                            Console.WriteLine($"-> Cáº¢NH BÃO: KhÃ´ng tÃ¬m tháº¥y sáº£n pháº©m cÃ³ ID = {maSanPhamCanSua} Ä‘á»ƒ cáº­p nháº­t.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[Lá»–I SQL]: {ex.Message}");
                }
            }
        }

        // BÃ€I Táº¬P THá»°C HÃ€NH 3: Äá»c danh sÃ¡ch sáº£n pháº©m báº±ng SqlDataReader
        private static void RunExercise3_SqlDataReader(string connString)
        {
            Console.WriteLine("=== BÃ€I Táº¬P 3: DUYá»†T DANH SÃCH RAU Cá»¦ QUáº¢ Báº°NG SQLDATAREADER ===");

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
                                "MÃƒ SP", "MÃƒ Váº CH", "TÃŠN Sáº¢N PHáº¨M Má»˜C GARDEN", "ÄÆ N GIÃ", "Tá»’N KHO"));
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

                                Console.WriteLine(string.Format("{0,-6} | {1,-15} | {2,-40} | {3,10:N0} Ä‘ | {4,8}",
                                    id, barcode, name, price, stock));
                            }

                            Console.WriteLine(new string('-', 92));
                            Console.WriteLine($"-> Tá»•ng cá»™ng Ä‘Ã£ Ä‘á»c thÃ nh cÃ´ng: {stt} máº·t hÃ ng tá»« SQL Server.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[Lá»–I SQL]: {ex.Message}");
                }
            }
        }
    }
}
