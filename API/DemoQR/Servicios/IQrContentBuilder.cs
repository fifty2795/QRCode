namespace DemoQR.Servicios
{
    public interface IQrContentBuilder
    {
        string BuildUrl(string url);

        string BuildEmail(
            string to,
            string subject,
            string body);

        string BuildWifi(
            string ssid,
            string password);

        string BuildGeoLocation(
            double latitude,
            double longitude,
            string? locationName);

        string BuildText(string text);
    }
}
