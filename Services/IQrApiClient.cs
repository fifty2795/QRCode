namespace DemoQR.UI.Services
{
    public interface IQrApiClient
    {
        Task<string> GenerateFromUrlAsync(string url);
        Task<string> GenerateFromTextAsync(string text);
        Task<string> GenerateFromEmailAsync(string to, string subject, string body);
        Task<string> GenerateFromWifiAsync(string ssid, string password);
        Task<string> GenerateFromGeoLocationAsync(double latitude, double longitude, string? locationName);
    }
}
