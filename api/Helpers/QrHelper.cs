using System.Text;
using DevOne.Security.Cryptography.BCrypt;
using Microsoft.AspNetCore.Identity;
using QRCoder;

namespace api.Helpers
{
    public static class QrHelper
    {
        public static byte[] GenerateEventQr(Guid EventId)
        {
            var weburl=Environment.GetEnvironmentVariable("WEB_URL");
            string FileUrl= $"{weburl}/qr/{EventId}";
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(FileUrl,QRCodeGenerator.ECCLevel.H);
            var qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrBytes = qrCode.GetGraphic(pixelsPerModule:20);
            return qrBytes;

        }
        
    }
}