using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token, Tài khoản & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentFullName { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        public static readonly Uri ApiBaseUri = new("http://localhost:5238/api/");

        private static readonly HttpClient _authClient = new()
        {
            BaseAddress = ApiBaseUri
        };

        public static string LastLoginError { get; private set; } = string.Empty;

        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = ApiBaseUri
            };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Hàm gọi API đăng nhập lấy Token và thông tin phiên 3 vai trò (Admin / Cashier / Warehouse)
        public static async Task<bool> LoginAsync(string username, string password)
        {
            LastLoginError = string.Empty;
            var loginObj = new { Username = username, Password = password };
            var response = await _authClient.PostAsJsonAsync("auth/login", loginObj);
            var jsonString = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(jsonString);
                var root = doc.RootElement;
                SessionManager.JwtToken = root.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = root.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = root.TryGetProperty("username", out var uProp)
                    ? (uProp.GetString() ?? username)
                    : username;
                SessionManager.CurrentFullName = root.TryGetProperty("fullName", out var fProp)
                    ? (fProp.GetString() ?? SessionManager.CurrentUsername)
                    : SessionManager.CurrentUsername;
                return true;
            }

            try
            {
                using var doc = JsonDocument.Parse(jsonString);
                if (doc.RootElement.TryGetProperty("message", out var msgProp))
                {
                    LastLoginError = msgProp.GetString() ?? "Sai tài khoản hoặc mật khẩu!";
                }
            }
            catch
            {
                LastLoginError = "Sai tài khoản hoặc mật khẩu!";
            }

            return false;
        }
    }
}
