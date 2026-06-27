using DemoQR.UI.Enums;

namespace DemoQR.UI.Models
{
    public class QrRequest
    {
        public QrType Type { get; set; }

        public string? Text { get; set; }

        public string? Url { get; set; }

        public string? EmailTo { get; set; }

        public string? Subject { get; set; }

        public string? Body { get; set; }

        public string? Ssid { get; set; }

        public string? Password { get; set; }

        public object? Data { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string? LocationName { get; set; }
    }
}
