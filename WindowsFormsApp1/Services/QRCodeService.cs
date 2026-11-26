using System;
using QRCoder;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Génère l'image PNG d'un QR code à partir d'une chaîne de caractères.
    /// </summary>
    public static class QRCodeService
    {
        /// <summary>
        /// Taille par défaut d'un module (carré élémentaire) en pixels.
        /// 10 px donne une image d'environ 300 x 300 px, adaptée à l'impression.
        /// </summary>
        public const int DefaultPixelsPerModule = 10;

        /// <summary>
        /// Niveau de correction d'erreur utilisé (Q : 25 % de la surface peut être dégradée).
        /// </summary>
        public const QRCodeGenerator.ECCLevel DefaultEccLevel = QRCodeGenerator.ECCLevel.Q;

        /// <summary>
        /// Convertit le contenu fourni en image QR code au format PNG.
        /// </summary>
        /// <param name="content">Contenu à encoder (colonne qrcode_source).</param>
        /// <param name="pixelsPerModule">Taille d'un module en pixels.</param>
        /// <returns>Les octets du fichier PNG, prêts à être stockés en varbinary(max).</returns>
        public static byte[] GeneratePng(string content, int pixelsPerModule = DefaultPixelsPerModule)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Le contenu du QR code ne peut pas être vide.", nameof(content));
            }

            if (pixelsPerModule < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pixelsPerModule),
                    "La taille d'un module doit être au minimum de 1 pixel.");
            }

            using (var generator = new QRCodeGenerator())
            using (var qrCodeData = generator.CreateQrCode(content, DefaultEccLevel))
            {
                var qrCode = new PngByteQRCode(qrCodeData);
                return qrCode.GetGraphic(pixelsPerModule, true);
            }
        }
    }
}
