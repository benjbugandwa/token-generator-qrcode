using System.Collections.Generic;
using Microsoft.Reporting.WinForms;
using WindowsFormsApp1.Reports;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Rendu du rapport RDLC hors interface graphique (export PDF, aperçu PNG).
    /// Utilisé par la ligne de commande et par les tests.
    /// </summary>
    public static class ReportRenderer
    {
        /// <summary>
        /// Le moteur de rendu "IMAGE" accepte directement le format PNG : inutile
        /// de passer par un métafichier EMF et GDI+.
        /// </summary>
        private const string PngDeviceInfo =
            "<DeviceInfo><OutputFormat>PNG</OutputFormat><DpiX>150</DpiX><DpiY>150</DpiY></DeviceInfo>";

        public static byte[] RenderPdf(IList<ReportRow> rows)
        {
            using (var report = CreateReport(rows))
            {
                return report.Render("PDF");
            }
        }

        /// <summary>
        /// Rend la première page du rapport au format PNG.
        /// </summary>
        public static byte[] RenderFirstPagePng(IList<ReportRow> rows)
        {
            using (var report = CreateReport(rows))
            {
                string mimeType;
                string encoding;
                string extension;
                string[] streamIds;
                Warning[] warnings;

                return report.Render(
                    "IMAGE",
                    PngDeviceInfo,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings);
            }
        }

        private static LocalReport CreateReport(IList<ReportRow> rows)
        {
            var report = new LocalReport
            {
                ReportEmbeddedResource = QRCodeReportData.ReportResourceName
            };

            report.DataSources.Add(new ReportDataSource(QRCodeReportData.DataSourceName, rows));
            return report;
        }

        public static byte[] RenderBadgesPdf(IList<BadgePairRow> pairs)
        {
            using (var report = CreateBadgeReport(pairs))
            {
                return report.Render("PDF");
            }
        }

        public static byte[] RenderBadgesWord(IList<BadgePairRow> pairs)
        {
            using (var report = CreateBadgeReport(pairs))
            {
                return report.Render("WORDOPENXML");
            }
        }

        public static byte[] RenderBadgesFirstPagePng(IList<BadgePairRow> pairs)
        {
            using (var report = CreateBadgeReport(pairs))
            {
                string mimeType;
                string encoding;
                string extension;
                string[] streamIds;
                Warning[] warnings;

                return report.Render(
                    "IMAGE",
                    PngDeviceInfo,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings);
            }
        }

        public static string[] GetAvailableExportFormats()
        {
            using (var report = new LocalReport
            {
                ReportEmbeddedResource = BadgeReportData.ReportResourceName
            })
            {
                var extensions = report.ListRenderingExtensions();
                var result = new List<string>();
                foreach (var ext in extensions)
                {
                    if (ext.Visible)
                    {
                        result.Add(ext.Name + " (" + ext.LocalizedName + ")");
                    }
                }
                return result.ToArray();
            }
        }

        private static LocalReport CreateBadgeReport(IList<BadgePairRow> pairs)
        {
            var report = new LocalReport
            {
                ReportEmbeddedResource = BadgeReportData.ReportResourceName
            };

            report.DataSources.Add(new ReportDataSource(BadgeReportData.DataSourceName, pairs));
            return report;
        }

        public static byte[] RenderRegistrationTokensPdf(IList<RegistrationTokenTripleRow> rows)
        {
            using (var report = CreateRegistrationTokenReport(rows))
            {
                return report.Render("PDF");
            }
        }

        public static byte[] RenderRegistrationTokensWord(IList<RegistrationTokenTripleRow> rows)
        {
            using (var report = CreateRegistrationTokenReport(rows))
            {
                return report.Render("WORDOPENXML");
            }
        }

        public static byte[] RenderRegistrationTokensExcel(IList<RegistrationTokenTripleRow> rows)
        {
            using (var report = CreateRegistrationTokenReport(rows))
            {
                return report.Render("EXCELOPENXML");
            }
        }

        public static byte[] RenderRegistrationTokensFirstPagePng(IList<RegistrationTokenTripleRow> rows)
        {
            using (var report = CreateRegistrationTokenReport(rows))
            {
                string mimeType;
                string encoding;
                string extension;
                string[] streamIds;
                Warning[] warnings;

                return report.Render(
                    "IMAGE",
                    PngDeviceInfo,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings);
            }
        }

        private static LocalReport CreateRegistrationTokenReport(IList<RegistrationTokenTripleRow> rows)
        {
            var report = new LocalReport
            {
                ReportEmbeddedResource = RegistrationTokenReportData.ReportResourceName
            };

            report.DataSources.Add(new ReportDataSource(RegistrationTokenReportData.DataSourceName, rows));
            return report;
        }

        public static byte[] RenderFactsheetPdf(IList<FactsheetRow> rows)
        {
            using (var report = CreateFactsheetReport(rows))
            {
                return report.Render("PDF");
            }
        }

        public static byte[] RenderFactsheetWord(IList<FactsheetRow> rows)
        {
            using (var report = CreateFactsheetReport(rows))
            {
                return report.Render("WORDOPENXML");
            }
        }

        public static byte[] RenderFactsheetFirstPagePng(IList<FactsheetRow> rows)
        {
            using (var report = CreateFactsheetReport(rows))
            {
                string mimeType;
                string encoding;
                string extension;
                string[] streamIds;
                Warning[] warnings;

                return report.Render(
                    "IMAGE",
                    PngDeviceInfo,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings);
            }
        }

        private static LocalReport CreateFactsheetReport(IList<FactsheetRow> rows)
        {
            var report = new LocalReport
            {
                ReportEmbeddedResource = FactsheetReportConstants.ReportResourceName
            };

            report.DataSources.Add(new ReportDataSource(FactsheetReportConstants.DataSourceName, rows));
            return report;
        }

        public static byte[] RenderRegistrationFormPdf(IList<RegistrationFormRow> rows)
        {
            using (var report = CreateRegistrationFormReport(rows))
            {
                return report.Render("PDF");
            }
        }

        public static byte[] RenderRegistrationFormWord(IList<RegistrationFormRow> rows)
        {
            using (var report = CreateRegistrationFormReport(rows))
            {
                return report.Render("WORDOPENXML");
            }
        }

        public static byte[] RenderRegistrationFormFirstPagePng(IList<RegistrationFormRow> rows)
        {
            using (var report = CreateRegistrationFormReport(rows))
            {
                string mimeType;
                string encoding;
                string extension;
                string[] streamIds;
                Warning[] warnings;

                return report.Render(
                    "IMAGE",
                    PngDeviceInfo,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings);
            }
        }

        private static LocalReport CreateRegistrationFormReport(IList<RegistrationFormRow> rows)
        {
            var report = new LocalReport
            {
                ReportEmbeddedResource = RegistrationFormReportConstants.ReportResourceName
            };

            report.DataSources.Add(new ReportDataSource(RegistrationFormReportConstants.DataSourceName, rows));
            return report;
        }
    }
}
