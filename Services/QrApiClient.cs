using DemoQR.UI.Enums;
using DemoQR.UI.Models;

namespace DemoQR.UI.Services
{
    public class QrApiClient : IQrApiClient
    {
        private readonly HttpClient _httpClient;

        public QrApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateFromUrlAsync(string url)
        {
            var request = new QrRequest
            {
                Type = QrType.Url,
                Url = url
            };

            var response = await _httpClient.PostAsJsonAsync("api/qr/generate", request);

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            return Convert.ToBase64String(bytes);
        }

        public async Task<string> GenerateFromTextAsync(string text)
        {
            var request = new QrRequest
            {
                Type = QrType.Text,
                Text = text
            };

            var response = await _httpClient.PostAsJsonAsync("api/qr/generate", request);

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            return Convert.ToBase64String(bytes);
        }

        public async Task<string> GenerateFromEmailAsync(
            string to,
            string subject,
            string body)
        {
            var request = new QrRequest
            {
                Type = QrType.Email,
                EmailTo = to,
                Subject = subject,
                Body = body
            };

            var response = await _httpClient.PostAsJsonAsync("api/qr/generate", request);

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            return Convert.ToBase64String(bytes);
        }

        public async Task<string> GenerateFromWifiAsync(
            string ssid,
            string password)
        {
            var request = new QrRequest
            {
                Type = QrType.Wifi,
                Ssid = ssid,
                Password = password
            };

            var response = await _httpClient.PostAsJsonAsync("api/qr/generate", request);

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            return Convert.ToBase64String(bytes);
        }

        public async Task<string> GenerateFromGeoLocationAsync(
           double latitude,
           double longitude,
           string? locationName)
        {
            var request = new QrRequest
            {
                Type = QrType.GeoLocation,
                Latitude = latitude,
                Longitude = longitude,
                LocationName = locationName
            };

            var response = await _httpClient.PostAsJsonAsync("api/qr/generate", request);

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            return Convert.ToBase64String(bytes);
        }
    }
}
