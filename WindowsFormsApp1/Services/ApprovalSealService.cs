using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Génère dynamiquement l'image PNG semi-transparente du sceau d'approbation
    /// à partir du modèle embarqué Filigrane.png, en remplaçant la date par la date du jour.
    /// </summary>
    public static class ApprovalSealService
    {
        public const string TemplateResourceName = "WindowsFormsApp1.Resources.Filigrane.png";

        /// <summary>
        /// Opacité par défaut du sceau (0.0 = invisible, 1.0 = opaque).
        /// 0.48 offre un rendu filigrane/tampon semi-transparent lisible à l'écran,
        /// en PDF, en Word et à l'impression.
        /// </summary>
        public const float DefaultOpacity = 0.48f;

        // Zone intérieure de la bande centrale (contenant la date) dans le modèle 336x210.
        private const int TemplateWidth = 336;
        private const int TemplateHeight = 210;
        private const int DateBoxX = 29;
        private const int DateBoxY = 75;
        private const int DateBoxWidth = 282;
        private const int DateBoxHeight = 61;

        // Facteur de suréchantillonnage pour un texte de date net à l'impression et en PDF.
        private const int RenderScale = 3;

        // Couleur d'encre bleu marine du tampon modèle Filigrane.png.
        private const byte InkRed = 56;
        private const byte InkGreen = 62;
        private const byte InkBlue = 105;

        // Seuils de luminance utilisés pour séparer l'encre du fond clair du modèle.
        private const double BackgroundLuminance = 244.0;
        private const double FullInkLuminance = 58.0;

        private static readonly string[] FrenchMonthAbbreviations =
        {
            "JAN", "FEV", "MAR", "AVR", "MAI", "JUN",
            "JUL", "AOU", "SEP", "OCT", "NOV", "DEC"
        };

        /// <summary>
        /// Formate la date au style du tampon modèle (ex. "13 DEC 2026").
        /// </summary>
        public static string FormatSealDate(DateTime date)
        {
            var monthIndex = date.Month - 1;
            var monthLabel = monthIndex >= 0 && monthIndex < FrenchMonthAbbreviations.Length
                ? FrenchMonthAbbreviations[monthIndex]
                : date.ToString("MMM").ToUpperInvariant();

            return string.Format("{0:00} {1} {2:0000}", date.Day, monthLabel, date.Year);
        }

        /// <summary>
        /// Génère les octets PNG du sceau d'approbation semi-transparent pour la date fournie
        /// (par défaut la date du jour). Le rendu est pré-atténué sur fond blanc avec fond
        /// transparent afin d'être identique dans ReportViewer, PDF, Word et PNG.
        /// </summary>
        public static byte[] GenerateSealPng(DateTime? date = null, float opacity = DefaultOpacity)
        {
            var effectiveDate = date ?? DateTime.Today;
            var clampedOpacity = Math.Max(0.10f, Math.Min(1.0f, opacity));
            var dateText = FormatSealDate(effectiveDate);

            using (var template = LoadTemplateBitmap())
            {
                var scaleX = (float)template.Width / TemplateWidth;
                var scaleY = (float)template.Height / TemplateHeight;

                var clearRect = new RectangleF(
                    DateBoxX * scaleX,
                    DateBoxY * scaleY,
                    DateBoxWidth * scaleX,
                    DateBoxHeight * scaleY);

                // Efface la date statique du modèle avec la couleur de fond du modèle avant agrandissement.
                using (var cleanedTemplate = new Bitmap(template.Width, template.Height, PixelFormat.Format32bppArgb))
                {
                    using (var gClean = Graphics.FromImage(cleanedTemplate))
                    {
                        gClean.DrawImage(template, 0, 0, template.Width, template.Height);
                        using (var bgBrush = new SolidBrush(template.GetPixel(0, 0)))
                        {
                            gClean.FillRectangle(bgBrush, clearRect);
                        }
                    }

                    var targetWidth = template.Width * RenderScale;
                    var targetHeight = template.Height * RenderScale;

                    using (var canvas = new Bitmap(targetWidth, targetHeight, PixelFormat.Format32bppArgb))
                    {
                        using (var g = Graphics.FromImage(canvas))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.CompositingQuality = CompositingQuality.HighQuality;
                            g.DrawImage(cleanedTemplate, 0, 0, targetWidth, targetHeight);
                        }

                        ApplyWatermarkTransparency(canvas, clampedOpacity);

                        var scaledDateBox = new RectangleF(
                            clearRect.X * RenderScale,
                            clearRect.Y * RenderScale,
                            clearRect.Width * RenderScale,
                            clearRect.Height * RenderScale);

                        DrawDynamicDate(canvas, dateText, scaledDateBox, clampedOpacity);

                        using (var stream = new MemoryStream())
                        {
                            canvas.Save(stream, ImageFormat.Png);
                            return stream.ToArray();
                        }
                    }
                }
            }
        }

        private static Bitmap LoadTemplateBitmap()
        {
            var assembly = Assembly.GetExecutingAssembly();
            using (var stream = assembly.GetManifestResourceStream(TemplateResourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException(
                        "La ressource embarquée du sceau est introuvable : " + TemplateResourceName);
                }

                using (var raw = Image.FromStream(stream))
                {
                    return new Bitmap(raw);
                }
            }
        }

        /// <summary>
        /// Rend le fond clair du modèle totalement transparent et pré-atténue l'encre vers le blanc
        /// selon l'opacité demandée. Cela garantit un rendu semi-transparent cohérent même dans le
        /// moteur PDF de ReportViewer (qui ignore l'alpha partiel des PNG).
        /// </summary>
        private static void ApplyWatermarkTransparency(Bitmap bitmap, float opacity)
        {
            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            var data = bitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);

            try
            {
                var byteCount = Math.Abs(data.Stride) * bitmap.Height;
                var pixels = new byte[byteCount];
                Marshal.Copy(data.Scan0, pixels, 0, byteCount);

                var luminanceSpan = BackgroundLuminance - FullInkLuminance;

                for (var i = 0; i < pixels.Length; i += 4)
                {
                    var b = pixels[i];
                    var g = pixels[i + 1];
                    var r = pixels[i + 2];
                    var a = pixels[i + 3];

                    if (a == 0)
                    {
                        pixels[i] = 255;
                        pixels[i + 1] = 255;
                        pixels[i + 2] = 255;
                        continue;
                    }

                    var luminance = 0.299 * r + 0.587 * g + 0.114 * b;
                    var inkStrength = (BackgroundLuminance - luminance) / luminanceSpan;

                    if (inkStrength <= 0.01)
                    {
                        pixels[i] = 255;
                        pixels[i + 1] = 255;
                        pixels[i + 2] = 255;
                        pixels[i + 3] = 0;
                        continue;
                    }

                    if (inkStrength > 1.0)
                    {
                        inkStrength = 1.0;
                    }

                    var effectiveOpacity = (a / 255.0) * inkStrength * opacity;
                    pixels[i] = BlendChannelWithWhite(InkBlue, effectiveOpacity);
                    pixels[i + 1] = BlendChannelWithWhite(InkGreen, effectiveOpacity);
                    pixels[i + 2] = BlendChannelWithWhite(InkRed, effectiveOpacity);
                    pixels[i + 3] = 255;
                }

                Marshal.Copy(pixels, 0, data.Scan0, byteCount);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        private static byte BlendChannelWithWhite(byte channel, double effectiveOpacity)
        {
            var value = (int)Math.Round(255.0 * (1.0 - effectiveOpacity) + channel * effectiveOpacity);
            if (value < 0)
            {
                return 0;
            }

            if (value > 255)
            {
                return 255;
            }

            return (byte)value;
        }

        private static void DrawDynamicDate(Bitmap canvas, string dateText, RectangleF dateBox, float opacity)
        {
            using (var g = Graphics.FromImage(canvas))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.CompositingQuality = CompositingQuality.HighQuality;

                var maxTextWidth = dateBox.Width * 0.92f;
                var maxTextHeight = dateBox.Height * 0.92f;

                var fontFamilyName = ResolveStampFontFamily();
                var fontSize = maxTextHeight;

                using (var format = new StringFormat(StringFormat.GenericTypographic))
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    format.FormatFlags |= StringFormatFlags.NoWrap;

                    Font fittedFont = null;
                    try
                    {
                        while (fontSize > 12f)
                        {
                            fittedFont = new Font(fontFamilyName, fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                            var measured = g.MeasureString(dateText, fittedFont, int.MaxValue, format);
                            if (measured.Width <= maxTextWidth && measured.Height <= maxTextHeight)
                            {
                                break;
                            }

                            fittedFont.Dispose();
                            fittedFont = null;
                            fontSize -= 2f;
                        }

                        if (fittedFont == null)
                        {
                            fittedFont = new Font(fontFamilyName, 12f, FontStyle.Bold, GraphicsUnit.Pixel);
                        }

                        var blendedColor = Color.FromArgb(
                            255,
                            BlendChannelWithWhite(InkRed, opacity),
                            BlendChannelWithWhite(InkGreen, opacity),
                            BlendChannelWithWhite(InkBlue, opacity));

                        using (var brush = new SolidBrush(blendedColor))
                        {
                            var adjustedBox = new RectangleF(
                                dateBox.X,
                                dateBox.Y + dateBox.Height * 0.03f,
                                dateBox.Width,
                                dateBox.Height);

                            g.DrawString(dateText, fittedFont, brush, adjustedBox, format);
                        }
                    }
                    finally
                    {
                        if (fittedFont != null)
                        {
                            fittedFont.Dispose();
                        }
                    }
                }
            }
        }

        private static string ResolveStampFontFamily()
        {
            // Cambria et Times New Roman utilisent des chiffres alignés (lining figures),
            // identiques à la typographie du sceau modèle Filigrane.png.
            string[] candidates = { "Cambria", "Times New Roman", "Georgia" };
            foreach (var name in candidates)
            {
                try
                {
                    using (var family = new FontFamily(name))
                    {
                        if (family.IsStyleAvailable(FontStyle.Bold))
                        {
                            return family.Name;
                        }
                    }
                }
                catch
                {
                    // Police absente sur le poste : essayer la suivante.
                }
            }

            return FontFamily.GenericSerif.Name;
        }
    }
}
