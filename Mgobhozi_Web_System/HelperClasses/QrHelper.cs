using QRCoder;
using System;

namespace Mgobhozi_Web_System.HelperClasses
{
    /// <summary>
    /// Turns the signed card text (see QrPayload) into a PNG returned as a data URI,
    /// so the image goes straight into the page. Nothing is saved to disk and no
    /// outside service is called.
    /// </summary>
    public static class QrHelper
    {
        // Navy modules on white. Contrast is high enough for webcams; switch to
        // black ({ 0, 0, 0 }) if a scan is ever unreliable.
        private static readonly byte[] Navy = { 10, 31, 61 };
        private static readonly byte[] White = { 255, 255, 255 };

        public static string ToDataUri(string payload)
        {
            var generator = new QRCodeGenerator();
            QRCodeData data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);

            var png = new PngByteQRCode(data);
            byte[] bytes = png.GetGraphic(10, Navy, White);

            return "data:image/png;base64," + Convert.ToBase64String(bytes);
        }
    }
}