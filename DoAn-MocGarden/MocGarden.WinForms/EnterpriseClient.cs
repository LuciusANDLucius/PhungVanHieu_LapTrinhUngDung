/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Mo ta: Quan ly phien 5 vai tro, ket noi REST API trung tam va cac lop ViewModel cho MocGarden.WinForms
 */
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;

namespace MocGarden.WinForms
{
    public static class EnterpriseSession
    {
        public static string ApiBaseUrl { get; set; } = "http://localhost:5250";
        public static string PublicTraceBaseUrl { get; set; } = DetectLanTraceBaseUrl(5250);
        public static string JwtToken { get; set; } = string.Empty;
        public static int UserId { get; set; }
        public static string Username { get; set; } = string.Empty;
        public static string FullName { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;

        public static void Clear()
        {
            JwtToken = string.Empty;
            UserId = 0;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }

        public static string DetectLanTraceBaseUrl(int port)
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                    {
                        string s = ip.ToString();
                        if (s.StartsWith("192.168.") || s.StartsWith("10.") || s.StartsWith("172."))
                        {
                            return $"http://{s}:{port}";
                        }
                    }
                }
            }
            catch { }
            return $"http://localhost:{port}";
        }
    }

    public static class EnterpriseApi
    {
        public static string LastError { get; private set; } = string.Empty;

        public static HttpClient CreateClient()
        {
            string baseUri = EnterpriseSession.ApiBaseUrl.TrimEnd('/') + "/api/";
            var client = new HttpClient { BaseAddress = new Uri(baseUri) };
            if (!string.IsNullOrEmpty(EnterpriseSession.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", EnterpriseSession.JwtToken);
            }
            return client;
        }

        public static async Task<bool> LoginAsync(string username, string password)
        {
            LastError = string.Empty;
            using var client = CreateClient();
            var res = await client.PostAsJsonAsync("auth/login", new { Username = username, Password = password });
            string raw = await res.Content.ReadAsStringAsync();

            if (res.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(raw);
                var r = doc.RootElement;
                EnterpriseSession.JwtToken = r.GetProperty("token").GetString() ?? "";
                EnterpriseSession.UserId = r.TryGetProperty("userId", out var uid) ? uid.GetInt32() : 0;
                EnterpriseSession.Username = r.GetProperty("username").GetString() ?? username;
                EnterpriseSession.FullName = r.GetProperty("fullName").GetString() ?? username;
                EnterpriseSession.Role = r.GetProperty("role").GetString() ?? "";
                return true;
            }

            LastError = ExtractMessage(raw);
            return false;
        }

        public static async Task<string?> UploadCertificateImageAsync(string localFilePath)
        {
            using var client = CreateClient();
            using var form = new MultipartFormDataContent();
            byte[] bytes = await File.ReadAllBytesAsync(localFilePath);
            var fileContent = new ByteArrayContent(bytes);
            form.Add(fileContent, "file", Path.GetFileName(localFilePath));

            var res = await client.PostAsync("master/upload-certificate-image", form);
            string raw = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(ExtractMessage(raw));
            }

            using var doc = JsonDocument.Parse(raw);
            return doc.RootElement.GetProperty("imageUrl").GetString();
        }

        public static string ExtractMessage(string rawJson)
        {
            if (string.IsNullOrWhiteSpace(rawJson)) return "Lỗi không xác định từ máy chủ.";
            try
            {
                using var doc = JsonDocument.Parse(rawJson);
                var root = doc.RootElement;
                string msg = root.TryGetProperty("message", out var m) ? (m.GetString() ?? rawJson) : rawJson;
                if (root.TryGetProperty("errorDetail", out var ed) && !string.IsNullOrWhiteSpace(ed.GetString()))
                {
                    msg += "\nChi tiết: " + ed.GetString();
                }
                return msg;
            }
            catch
            {
                return rawJson;
            }
        }
    }

    // VIEW MODELS CHO WINFORMS
    public class CategoryVm
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string? Description { get; set; }
        public string RequiredTempZone { get; set; } = "Cool_VietGAP";
    }

    public class ProductVm
    {
        public int ProductId { get; set; }
        public string SkuBarcode { get; set; } = "";
        public string ProductName { get; set; } = "";
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string SaleMode { get; set; } = "PrePacked";
        public string UnitName { get; set; } = "";
        public decimal Price { get; set; }
        public string DefaultSourceType { get; set; } = "";
        public string RequiredTempZone { get; set; } = "";
        public string? PluCode { get; set; }
        public string DisplayLabel => $"{ProductName} ({SaleMode} - {Price:N0}đ/{UnitName})" + (string.IsNullOrEmpty(PluCode) ? "" : $" [PLU:{PluCode}]");
    }

    public class CertificateVm
    {
        public int CertificateId { get; set; }
        public string CertificateNo { get; set; } = "";
        public string SourceType { get; set; } = "";
        public string HolderName { get; set; } = "";
        public string StandardName { get; set; } = "";
        public string CertOrganization { get; set; } = "";
        public string VerifyPortalUrl { get; set; } = "";
        public string? GrowingAreaCode { get; set; }
        public decimal AreaHectares { get; set; }
        public string AllowedProductScope { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; } = "";
        public string? CertificateImageUrl { get; set; }
        public string DisplayLabel => $"[{Status}] {CertificateNo} - {HolderName} (HSD: {ExpiryDate:dd/MM/yyyy})";
    }

    public class FarmingLogVm
    {
        public int FarmingLogId { get; set; }
        public string PlotCode { get; set; } = "";
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string SeedVariety { get; set; } = "";
        public DateTime SowingDate { get; set; }
        public string LastInputUsed { get; set; } = "";
        public DateTime LastApplicationDate { get; set; }
        public int IsolationDays { get; set; }
        public DateTime SafeHarvestDate { get; set; }
        public bool IsSafeToHarvestToday { get; set; }
        public string RecordedByUsername { get; set; } = "";
        public string? CareNotes { get; set; }
        public string DisplayLabel => $"{PlotCode} - {ProductName} (An toàn từ {SafeHarvestDate:dd/MM/yyyy} - {(IsSafeToHarvestToday ? "ĐỦ CÁCH LY" : "ĐANG CÁCH LY")})";
    }

    public class BatchVm
    {
        public int BatchId { get; set; }
        public string BatchCode { get; set; } = "";
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string SaleMode { get; set; } = "";
        public string UnitName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public string SourceType { get; set; } = "";
        public int CertificateId { get; set; }
        public string CertificateNo { get; set; } = "";
        public string CertOrganization { get; set; } = "";
        public string StandardName { get; set; } = "";
        public string HolderName { get; set; } = "";
        public string AllowedProductScope { get; set; } = "";
        public decimal AreaHectares { get; set; }
        public DateTime CertExpiryDate { get; set; }
        public string VerifyPortalUrl { get; set; } = "";
        public string? CertificateImageUrl { get; set; }
        public int? FarmingLogId { get; set; }
        public string PlotCode { get; set; } = "";
        public string? ContractNo { get; set; }
        public string? GrowingAreaCode { get; set; }
        public string? OriginCountry { get; set; }
        public string? CustomsDeclarationNo { get; set; }
        public string? PhytosanitaryNo { get; set; }
        public string? PhytosanitaryImageUrl { get; set; }
        public string? PluCode { get; set; }
        public DateTime HarvestOrImportDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsExpired { get; set; }
        public decimal InitialQty { get; set; }
        public decimal Tier2Qty { get; set; }
        public string Tier2StorageZone { get; set; } = "";
        public decimal Tier1Qty { get; set; }
        public decimal SoldQty { get; set; }
        public decimal DisposedQty { get; set; }
        public string ApprovalStatus { get; set; } = "";
        public string CreatedByUsername { get; set; } = "";
        public string? ApprovedByUsername { get; set; }
        public string? ApprovedByFullName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? DigitalStampHash { get; set; }
        public string? QcReviewNotes { get; set; }
        public string? RecallOrDisposalReason { get; set; }
        public string DisplayLabel => $"{BatchCode} | {ProductName} | T2:{Tier2Qty:0.##} - T1:{Tier1Qty:0.##} {UnitName} | HSD:{ExpiryDate:dd/MM/yyyy} [{ApprovalStatus}]";
    }

    public class PackageStampVm
    {
        public int StampId { get; set; }
        public string StampCode { get; set; } = "";
        public int BatchId { get; set; }
        public DateTime PrintedAt { get; set; }
        public string PrintedByUsername { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime? SoldAt { get; set; }
        public int CustomerScanCount { get; set; }
    }

    public class PosScanResultVm
    {
        public string ScanKind { get; set; } = "";
        public string? StampCode { get; set; }
        public int BatchId { get; set; }
        public string BatchCode { get; set; } = "";
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string SaleMode { get; set; } = "";
        public string UnitName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public string SourceType { get; set; } = "";
        public string? PluCode { get; set; }
        public string ExpiryDate { get; set; } = "";
        public decimal AvailableTier1Qty { get; set; }
        public decimal DefaultQuantity { get; set; }
    }

    public class PosCartLineVm
    {
        public int ProductId { get; set; }
        public int BatchId { get; set; }
        public string BatchCode { get; set; } = "";
        public string? StampCode { get; set; }
        public string DisplayCode => string.IsNullOrEmpty(StampCode) ? BatchCode : StampCode;
        public string ProductName { get; set; } = "";
        public string SaleMode { get; set; } = "";
        public string UnitName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal LineTotal => Math.Round(UnitPrice * Quantity, 0);
    }

    public class UserVm
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class CustomerVm
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "";
    }
}
