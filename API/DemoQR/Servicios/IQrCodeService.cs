namespace DemoQR.Servicios
{
    public interface IQrCodeService
    {
        byte[] Generate(string content);
    }
}
