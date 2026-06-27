namespace DemoQR.Servicios
{
    public class QrContentBuilder : IQrContentBuilder
    {
        public string BuildUrl(string url)
        => url;

        public string BuildText(string text)
            => text;

        public string BuildEmail(
            string to,
            string subject,
            string body)
        {
            return
                $"mailto:{to}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(body)}";
        }

        public string BuildWifi(
            string ssid,
            string password)
        {
            return $"WIFI:T:WPA;S:{ssid};P:{password};;";
        }

        public string BuildGeoLocation(
            double latitude,
            double longitude,
            string? locationName)
        {
            if (string.IsNullOrWhiteSpace(locationName))
            {
                return $"geo:{latitude},{longitude}";
            }

            return $"geo:{latitude},{longitude}?q={Uri.EscapeDataString(locationName)}";
        }
    }
}
