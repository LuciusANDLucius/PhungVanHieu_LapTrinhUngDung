/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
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

            Console.WriteLine("=== THá»¬ NGHIá»†M ÄIá»€U KHIá»‚N SQLTRANSACTION (TIáº¾T 4 - Má»˜C GARDEN) ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    connection.Open();
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[Lá»–I Káº¾T Ná»I SQL SERVER]: {ex.Message}");
                    return;
                }

                // Kiá»ƒm tra tá»“n kho ban Ä‘áº§u cá»§a Sáº£n pháº©m ID = 1 trÆ°á»›c phiÃªn giao dá»‹ch
                int stockBefore = GetProductStock(connection, null, 1);
                Console.WriteLine($"-> Tá»“n kho ban Ä‘áº§u cá»§a SP #1 (Cáº£i xanh há»¯u cÆ¡): {stockBefore} bÃ³");

                // 1. Khá»Ÿi táº¡o Transaction tá»« connection Ä‘Ã£ má»Ÿ
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Báº¯t Ä‘áº§u phiÃªn giao dá»‹ch báº£o vá»‡ ACID...");

                    // 2. Thao tÃ¡c 1: Trá»« 5 Ä‘Æ¡n vá»‹ tá»“n kho cá»§a Sáº£n pháº©m ID = 1 (Há»£p lá»‡)
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Qty", 5);
                        cmd1.Parameters.AddWithValue("@Id", 1);
                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> BÆ°á»›c 1: ÄÃ£ táº¡m trá»« 5 Ä‘Æ¡n vá»‹ tá»“n kho SP #1 trong bá»™ Ä‘á»‡m giao dá»‹ch (Sá»‘ dÃ²ng tÃ¡c Ä‘á»™ng: {r1}).");
                    }

                    // 3. Thao tÃ¡c 2: Giáº£ láº­p máº·t hÃ ng thá»© 2 (BÆ¡ sÃ¡p Äáº¯k Láº¯k - ID 12) vÆ°á»£t quÃ¡ tá»“n kho thá»±c táº¿
                    Console.WriteLine("-> BÆ°á»›c 2: Kiá»ƒm tra tá»“n kho máº·t hÃ ng thá»© 2 (BÆ¡ sÃ¡p Äáº¯k Láº¯k - khÃ¡ch mua 999 kg)...");
                    int stockSp12 = GetProductStock(connection, transaction, 12);
                    int requestedQtySp12 = 999;

                    if (stockSp12 < requestedQtySp12)
                    {
                        throw new InvalidOperationException(
                            $"Máº·t hÃ ng thá»© hai (ID=12) khÃ´ng Ä‘á»§ tá»“n kho thá»±c táº¿! (Tá»“n: {stockSp12}, Mua: {requestedQtySp12})");
                    }

                    // 4. Náº¿u khÃ´ng cÃ³ lá»—i thÃ¬ má»›i Commit
                    transaction.Commit();
                    Console.WriteLine("-> GIAO Dá»ŠCH COMMIT THÃ€NH CÃ”NG!");
                }
                catch (Exception ex)
                {
                    // 5. Khi báº¯t Ä‘Æ°á»£c lá»—i -> Láº­p tá»©c Rollback toÃ n bá»™ thay Ä‘á»•i cá»§a BÆ°á»›c 1
                    Console.WriteLine($"\n[PHÃT SINH Lá»–I]: {ex.Message}");
                    try
                    {
                        transaction.Rollback();
                        Console.WriteLine("-> [Há»† THá»NG]: ÄÃ£ kÃ­ch hoáº¡t transaction.Rollback()!");
                        Console.WriteLine("-> ToÃ n bá»™ thay Ä‘á»•i cá»§a BÆ°á»›c 1 Ä‘Ã£ Ä‘Æ°á»£c hoÃ n tráº£, tá»“n kho SP #1 khÃ´ng bá»‹ trá»«!");
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine("Lá»—i nghiÃªm trá»ng khi Rollback: " + rollbackEx.Message);
                    }
                }

                // Äá»‘i soÃ¡t láº¡i tá»“n kho cá»§a Sáº£n pháº©m ID = 1 sau khi Rollback
                int stockAfter = GetProductStock(connection, null, 1);
                Console.WriteLine($"-> Äá»‘i soÃ¡t sau Rollback: Tá»“n kho SP #1 váº«n giá»¯ nguyÃªn = {stockAfter} bÃ³.");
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
