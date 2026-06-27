using DemoQR.Enum;
using DemoQR.Models;
using DemoQR.Servicios;

namespace DemoQR.Endpoints
{
    public static class QrEndpoints
    {
        public static IEndpointRouteBuilder MapQrEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/qr")
                           .WithTags("QR");

            group.MapPost("/generate", GenerateQr);

            return app;
        }

        private static IResult GenerateQr(
            QrRequest request,
            IQrContentBuilder contentBuilder,
            IQrCodeService qrCodeService)
        {
            string content = request.Type switch
            {
                QrType.Text => contentBuilder.BuildText(request.Text!),

                QrType.Url => contentBuilder.BuildUrl(request.Url!),

                QrType.Email => contentBuilder.BuildEmail(
                    request.EmailTo!,
                    request.Subject ?? string.Empty,
                    request.Body ?? string.Empty),

                QrType.Wifi => contentBuilder.BuildWifi(
                    request.Ssid!,
                    request.Password!),

                QrType.GeoLocation => contentBuilder.BuildGeoLocation(
                request.Latitude,
                request.Longitude,
                request.LocationName),

                QrType.Custom => request.Data?.ToString()
                    ?? throw new ArgumentException("Los datos personalizados son requeridos."),

                _ => throw new ArgumentOutOfRangeException()
            };

            var qrBytes = qrCodeService.Generate(content);

            return Results.File(qrBytes, "image/png");
        }
    }        
}
