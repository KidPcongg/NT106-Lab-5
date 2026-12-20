using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Bai5.Models;

namespace Bai5.Services
{
    public class FoodApiClient
    {
        private readonly HttpClient _client;
        public string BaseUrl { get; set; }
        public string AccessToken { get; private set; }
        public string TokenType { get; private set; } = "Bearer";
        public User CurrentUser { get; private set; }

        public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

        public FoodApiClient(string baseUrl = "http://localhost:5000")
        {
            BaseUrl = baseUrl.TrimEnd('/');
            _client = new HttpClient();
            _client.Timeout = TimeSpan.FromSeconds(120);
        }

        public void SetToken(string token, string tokenType = "Bearer")
        {
            AccessToken = token;
            TokenType = string.IsNullOrEmpty(tokenType) ? "Bearer" : tokenType;
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(TokenType, AccessToken);
        }

        public void Logout()
        {
            AccessToken = null;
            CurrentUser = null;
            _client.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<string> LoginAsync(string username, string password)
        {
            string url = $"{BaseUrl}/auth/token";
            var payload = new { username = username, password = password };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(url, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using (var doc = JsonDocument.Parse(responseString))
                    {
                        if (doc.RootElement.TryGetProperty("detail", out var detail))
                            throw new Exception(detail.GetString());
                    }
                }
                catch when (!responseString.Contains("detail")) { }
                throw new Exception($"Đăng nhập thất bại ({response.StatusCode}): {responseString}");
            }

            var tokenResp = JsonSerializer.Deserialize<AuthTokenResponse>(responseString);
            if (tokenResp == null || string.IsNullOrEmpty(tokenResp.AccessToken))
            {
                throw new Exception("Không nhận được access_token từ API.");
            }

            SetToken(tokenResp.AccessToken, tokenResp.TokenType);
            await RefreshCurrentUserAsync();

            return tokenResp.AccessToken;
        }

        public async Task<string> SignUpAsync(SignUpRequest req)
        {
            string url = $"{BaseUrl}/api/v1/user/signup";
            var content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(url, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using (var doc = JsonDocument.Parse(responseString))
                    {
                        if (doc.RootElement.TryGetProperty("detail", out var detail))
                            throw new Exception(detail.GetString());
                    }
                }
                catch when (!responseString.Contains("detail")) { }
                throw new Exception($"Đăng ký thất bại ({response.StatusCode}): {responseString}");
            }

            return responseString;
        }

        public async Task<User> RefreshCurrentUserAsync()
        {
            if (!IsAuthenticated) return null;

            string url = $"{BaseUrl}/api/v1/user/me";
            var response = await _client.GetAsync(url);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Logout();
                throw new Exception($"Không thể lấy thông tin người dùng: {responseString}");
            }

            CurrentUser = JsonSerializer.Deserialize<User>(responseString);
            return CurrentUser;
        }

        public async Task<PagedDishResponse> GetDishesAsync(bool myDishesOnly, int page, int pageSize)
        {
            string endpoint = myDishesOnly ? "my-dishes" : "all";
            string url = $"{BaseUrl}/api/v1/mon-an/{endpoint}?page={page}&pageSize={pageSize}";

            var response = await _client.GetAsync(url);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Lỗi tải danh sách món ăn ({response.StatusCode}): {responseString}");
            }

            return JsonSerializer.Deserialize<PagedDishResponse>(responseString) ?? new PagedDishResponse();
        }

        public async Task<List<Dish>> GetAllDishesForRandomAsync(bool myDishesOnly)
        {
            var paged = await GetDishesAsync(myDishesOnly, 1, 1000);
            return paged.Data ?? new List<Dish>();
        }

        public async Task<Dish> AddDishAsync(AddDishRequest req)
        {
            string url = $"{BaseUrl}/api/v1/mon-an/add";
            var content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(url, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using (var doc = JsonDocument.Parse(responseString))
                    {
                        if (doc.RootElement.TryGetProperty("detail", out var detail))
                            throw new Exception(detail.GetString());
                    }
                }
                catch when (!responseString.Contains("detail")) { }
                throw new Exception($"Thêm món ăn thất bại: {responseString}");
            }

            return JsonSerializer.Deserialize<Dish>(responseString);
        }

        public async Task<bool> DeleteDishAsync(int dishId)
        {
            string url = $"{BaseUrl}/api/v1/mon-an/{dishId}";
            var response = await _client.DeleteAsync(url);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using (var doc = JsonDocument.Parse(responseString))
                    {
                        if (doc.RootElement.TryGetProperty("detail", out var detail))
                            throw new Exception(detail.GetString());
                    }
                }
                catch when (!responseString.Contains("detail")) { }
                throw new Exception($"Xóa món ăn thất bại: {responseString}");
            }

            return true;
        }

        public async Task<EmailSyncResponse> SyncEmailContributionsAsync(EmailSyncRequest req)
        {
            string url = $"{BaseUrl}/api/v1/mon-an/sync-email";
            var content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(url, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using (var doc = JsonDocument.Parse(responseString))
                    {
                        if (doc.RootElement.TryGetProperty("detail", out var detail))
                            throw new Exception(detail.GetString());
                    }
                }
                catch when (!responseString.Contains("detail")) { }
                throw new Exception($"Đồng bộ Email thất bại ({response.StatusCode}): {responseString}");
            }

            return JsonSerializer.Deserialize<EmailSyncResponse>(responseString) ?? new EmailSyncResponse();
        }

        public async Task<EmailSendResponse> SendEmailContributionAsync(EmailSendContributionRequest req)
        {
            string url = $"{BaseUrl}/api/v1/mon-an/send-email";
            var content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(url, content);
            string responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    using (var doc = JsonDocument.Parse(responseString))
                    {
                        if (doc.RootElement.TryGetProperty("detail", out var detail))
                            throw new Exception(detail.GetString());
                    }
                }
                catch when (!responseString.Contains("detail")) { }
                throw new Exception($"Gửi Email đóng góp thất bại ({response.StatusCode}): {responseString}");
            }

            return JsonSerializer.Deserialize<EmailSendResponse>(responseString) ?? new EmailSendResponse
            {
                Success = false,
                Message = "Không thể đọc phản hồi từ máy chủ."
            };
        }
    }
}
