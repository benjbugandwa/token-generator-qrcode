using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using WindowsFormsApp1.Reports;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        private const int AttachParentProcess = -1;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        /// <summary>
        /// Point d'entrée de l'application.
        /// Sans argument : lance l'interface graphique.
        /// --generate-qrcodes : génère les images QR code (ajouter --all pour tout régénérer).
        /// --render-report : rend le rapport RDLC en PDF + PNG (ajouter --max N pour limiter).
        /// </summary>
        [STAThread]
        private static int Main(string[] args)
        {
            TryLoadSqlServerSpatial();

            if (args.Any(a => string.Equals(a, "--generate-qrcodes", StringComparison.OrdinalIgnoreCase)))
            {
                return RunQrCodeGeneration(args);
            }

            if (args.Any(a => string.Equals(a, "--render-report", StringComparison.OrdinalIgnoreCase)))
            {
                return RunReportRendering(args);
            }

            if (args.Any(a => string.Equals(a, "--render-badges", StringComparison.OrdinalIgnoreCase)))
            {
                return RunBadgeReportRendering(args);
            }

            if (args.Any(a => string.Equals(a, "--render-tokens", StringComparison.OrdinalIgnoreCase)))
            {
                return RunRegistrationTokenReportRendering(args);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Any(a => string.Equals(a, "--show-report", StringComparison.OrdinalIgnoreCase)))
            {
                Application.Run(new ReportForm());
                return 0;
            }

            if (args.Any(a => string.Equals(a, "--show-badges", StringComparison.OrdinalIgnoreCase)))
            {
                Application.Run(new BadgeReportForm());
                return 0;
            }

            if (args.Any(a => string.Equals(a, "--show-tokens", StringComparison.OrdinalIgnoreCase)))
            {
                Application.Run(new RegistrationTokenReportForm());
                return 0;
            }

            Application.Run(new Form1());
            return 0;
        }

        private static int RunQrCodeGeneration(string[] args)
        {
            AttachConsole(AttachParentProcess);

            var regenerateExisting = args.Any(a => string.Equals(a, "--all", StringComparison.OrdinalIgnoreCase));
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "qrcode-generation.log");

            try
            {
                Console.WriteLine("Génération des QR codes à partir de qrcode_source...");

                var result = QRCodeBatchGenerator.Generate(
                    new QRCodeGenerationOptions { RegenerateExisting = regenerateExisting },
                    new ConsoleProgress());

                var summary = new StringBuilder();
                summary.AppendLine("Date     : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                summary.AppendLine("Mode     : " + (regenerateExisting ? "régénération complète" : "images manquantes uniquement"));
                summary.AppendLine("Lignes   : " + result.Total);
                summary.AppendLine("Générées : " + result.Generated);
                summary.AppendLine("Erreurs  : " + result.Failed);

                foreach (var error in result.Errors)
                {
                    summary.AppendLine("  " + error);
                }

                File.WriteAllText(logPath, summary.ToString(), Encoding.UTF8);
                Console.WriteLine(summary.ToString());

                return result.Failed == 0 ? 0 : 2;
            }
            catch (Exception ex)
            {
                var message = "Échec : " + ex;
                File.WriteAllText(logPath, message, Encoding.UTF8);
                Console.Error.WriteLine(message);
                return 1;
            }
        }

        private static int RunReportRendering(string[] args)
        {
            AttachConsole(AttachParentProcess);

            var maxRows = QRCodeReportData.DefaultMaxRows;
            var maxIndex = Array.FindIndex(args, a => string.Equals(a, "--max", StringComparison.OrdinalIgnoreCase));

            if (maxIndex >= 0 && maxIndex + 1 < args.Length)
            {
                int parsed;
                if (int.TryParse(args[maxIndex + 1], out parsed) && parsed > 0)
                {
                    maxRows = parsed;
                }
            }

            var outputDir = AppDomain.CurrentDomain.BaseDirectory;
            var baseName = "rapport-qrcodes-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            var logPath = Path.Combine(outputDir, "rapport-rendu.log");

            try
            {
                if (File.Exists(logPath))
                {
                    File.Delete(logPath);
                }

                var rows = QRCodeReportData.Load(null, null, maxRows);

                var pdfPath = Path.Combine(outputDir, baseName + ".pdf");
                var pngPath = Path.Combine(outputDir, baseName + "-page1.png");

                File.WriteAllBytes(pdfPath, ReportRenderer.RenderPdf(rows));
                File.WriteAllBytes(pngPath, ReportRenderer.RenderFirstPagePng(rows));

                Console.WriteLine("Rapport rendu : {0} fiche(s)", rows.Count);
                Console.WriteLine("PDF : " + pdfPath);
                Console.WriteLine("PNG : " + pngPath);

                return 0;
            }
            catch (Exception ex)
            {
                var details = "Échec du rendu du rapport - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                              + Environment.NewLine + ex;

                File.WriteAllText(logPath, details, Encoding.UTF8);
                Console.Error.WriteLine(details);
                return 1;
            }
        }

        private static int RunBadgeReportRendering(string[] args)
        {
            AttachConsole(AttachParentProcess);

            string projectCode = null;
            var projectIndex = Array.FindIndex(args, a => string.Equals(a, "--project", StringComparison.OrdinalIgnoreCase));
            if (projectIndex >= 0 && projectIndex + 1 < args.Length)
            {
                projectCode = args[projectIndex + 1];
            }

            int? maxBadges = null;
            var maxIndex = Array.FindIndex(args, a => string.Equals(a, "--max", StringComparison.OrdinalIgnoreCase));
            if (maxIndex >= 0 && maxIndex + 1 < args.Length)
            {
                int parsed;
                if (int.TryParse(args[maxIndex + 1], out parsed) && parsed > 0)
                {
                    maxBadges = parsed;
                }
            }

            var outputDir = AppDomain.CurrentDomain.BaseDirectory;
            var logPath = Path.Combine(outputDir, "badges-rendu.log");

            try
            {
                if (File.Exists(logPath))
                {
                    File.Delete(logPath);
                }

                if (string.IsNullOrWhiteSpace(projectCode))
                {
                    var projects = BadgeReportData.LoadProjectCodes();
                    if (projects.Count == 0)
                    {
                        throw new InvalidOperationException("Aucun projet trouvé dans la base de données.");
                    }

                    projectCode = projects[0];
                }

                var result = BadgeReportData.LoadByProject(projectCode, maxBadges);
                var baseName = "badges-" + projectCode + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");

                var pdfPath = Path.Combine(outputDir, baseName + ".pdf");
                var docxPath = Path.Combine(outputDir, baseName + ".docx");
                var pngPath = Path.Combine(outputDir, baseName + "-page1.png");

                File.WriteAllBytes(pdfPath, ReportRenderer.RenderBadgesPdf(result.Pairs));
                File.WriteAllBytes(docxPath, ReportRenderer.RenderBadgesWord(result.Pairs));
                File.WriteAllBytes(pngPath, ReportRenderer.RenderBadgesFirstPagePng(result.Pairs));

                var formats = string.Join(", ", ReportRenderer.GetAvailableExportFormats());
                var summary = new StringBuilder();
                summary.AppendLine("Projet  : " + projectCode);
                summary.AppendLine("Badges  : " + result.BadgeCount);
                summary.AppendLine("Pages   : " + result.PageCount);
                summary.AppendLine("Formats : " + formats);
                summary.AppendLine("PDF     : " + pdfPath);
                summary.AppendLine("Word    : " + docxPath);
                summary.AppendLine("PNG     : " + pngPath);

                File.WriteAllText(logPath, summary.ToString(), Encoding.UTF8);
                Console.WriteLine(summary.ToString());
                return 0;
            }
            catch (Exception ex)
            {
                var details = "Échec du rendu des badges - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                              + Environment.NewLine + ex;

                File.WriteAllText(logPath, details, Encoding.UTF8);
                Console.Error.WriteLine(details);
                return 1;
            }
        }

        private static int RunRegistrationTokenReportRendering(string[] args)
        {
            AttachConsole(AttachParentProcess);

            string projectCode = null;
            var projectIndex = Array.FindIndex(args, a => string.Equals(a, "--project", StringComparison.OrdinalIgnoreCase));
            if (projectIndex >= 0 && projectIndex + 1 < args.Length)
            {
                projectCode = args[projectIndex + 1];
            }

            int? maxTokens = null;
            var maxIndex = Array.FindIndex(args, a => string.Equals(a, "--max", StringComparison.OrdinalIgnoreCase));
            if (maxIndex >= 0 && maxIndex + 1 < args.Length)
            {
                int parsed;
                if (int.TryParse(args[maxIndex + 1], out parsed) && parsed > 0)
                {
                    maxTokens = parsed;
                }
            }

            var outputDir = AppDomain.CurrentDomain.BaseDirectory;
            var logPath = Path.Combine(outputDir, "tokens-rendu.log");

            try
            {
                if (File.Exists(logPath))
                {
                    File.Delete(logPath);
                }

                if (string.IsNullOrWhiteSpace(projectCode))
                {
                    var projects = RegistrationTokenReportData.LoadProjectCodes();
                    if (projects.Count == 0)
                    {
                        throw new InvalidOperationException("Aucun projet trouvé dans la base de données.");
                    }

                    projectCode = projects[0];
                }

                var result = RegistrationTokenReportData.LoadByProject(projectCode, maxTokens);
                var baseName = "jetons-" + projectCode + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");

                var pdfPath = Path.Combine(outputDir, baseName + ".pdf");
                var docxPath = Path.Combine(outputDir, baseName + ".docx");
                var xlsxPath = Path.Combine(outputDir, baseName + ".xlsx");
                var pngPath = Path.Combine(outputDir, baseName + "-page1.png");

                File.WriteAllBytes(pdfPath, ReportRenderer.RenderRegistrationTokensPdf(result.Rows));
                File.WriteAllBytes(docxPath, ReportRenderer.RenderRegistrationTokensWord(result.Rows));
                File.WriteAllBytes(xlsxPath, ReportRenderer.RenderRegistrationTokensExcel(result.Rows));
                File.WriteAllBytes(pngPath, ReportRenderer.RenderRegistrationTokensFirstPagePng(result.Rows));

                var formats = string.Join(", ", ReportRenderer.GetAvailableExportFormats());
                var summary = new StringBuilder();
                summary.AppendLine("Projet  : " + projectCode);
                summary.AppendLine("Jetons  : " + result.TokenCount);
                summary.AppendLine("Pages   : " + result.PageCount);
                summary.AppendLine("Formats : " + formats);
                summary.AppendLine("PDF     : " + pdfPath);
                summary.AppendLine("Word    : " + docxPath);
                summary.AppendLine("Excel   : " + xlsxPath);
                summary.AppendLine("PNG     : " + pngPath);

                File.WriteAllText(logPath, summary.ToString(), Encoding.UTF8);
                Console.WriteLine(summary.ToString());
                return 0;
            }
            catch (Exception ex)
            {
                var details = "Échec du rendu des jetons d'enregistrement - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                              + Environment.NewLine + ex;

                File.WriteAllText(logPath, details, Encoding.UTF8);
                Console.Error.WriteLine(details);
                return 1;
            }
        }

        /// <summary>
        /// Charge les binaires natifs de Microsoft.SqlServer.Types (types spatiaux).
        /// Le rapport actuel ne les utilise pas : l'échec est donc toléré.
        /// </summary>
        private static void TryLoadSqlServerSpatial()
        {
            var directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SqlServerTypes");

            if (!Directory.Exists(directory))
            {
                return;
            }

            try
            {
                SqlServerTypes.Utilities.LoadNativeAssemblies(AppDomain.CurrentDomain.BaseDirectory);
            }
            catch
            {
                // Les types géographiques/geometry ne sont pas utilisés par le rapport.
            }
        }

        private sealed class ConsoleProgress : IProgress<QRCodeGenerationProgress>
        {
            public void Report(QRCodeGenerationProgress value)
            {
                if (value.Processed % 100 == 0 || value.Processed == value.Total)
                {
                    Console.WriteLine(
                        "{0} / {1} traités ({2} générés, {3} en erreur)",
                        value.Processed,
                        value.Total,
                        value.Generated,
                        value.Failed);
                }
            }
        }
    }
}
