using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Reports;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource _cancellation;

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await RefreshStatisticsAsync();
        }

        private async void btnGenerateMissing_Click(object sender, EventArgs e)
        {
            await RunGenerationAsync(regenerateExisting: false);
        }

        private async void btnRegenerateAll_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show(
                this,
                "Toutes les images QR code existantes seront remplacées. Continuer ?",
                "Régénération complète",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            await RunGenerationAsync(regenerateExisting: true);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_cancellation != null)
            {
                _cancellation.Cancel();
                btnCancel.Enabled = false;
                AppendLog("Annulation demandée...");
            }
        }

        private async void mnuRefreshStats_Click(object sender, EventArgs e)
        {
            await RefreshStatisticsAsync();
        }

        private async void mnuDatabaseConfig_Click(object sender, EventArgs e)
        {
            if (_cancellation != null)
            {
                return;
            }

            using (var form = new DatabaseConfigForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ConfigurationSaved)
                {
                    AppendLog("Configuration serveur SQL mise à jour : " + DatabaseConfigService.Load().GetDisplayEndpoint());
                    await RefreshStatisticsAsync();
                }
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            OpenDialogForm(() => new ReportForm());
        }

        private void btnBadgeReport_Click(object sender, EventArgs e)
        {
            OpenDialogForm(() => new BadgeReportForm());
        }

        private void btnTokenReport_Click(object sender, EventArgs e)
        {
            OpenDialogForm(() => new RegistrationTokenReportForm());
        }

        private void btnFactsheetReport_Click(object sender, EventArgs e)
        {
            OpenDialogForm(() => new FactsheetReportForm());
        }

        private void btnRegistrationFormReport_Click(object sender, EventArgs e)
        {
            OpenDialogForm(() => new RegistrationFormReportForm());
        }

        private void btnFocalPointSearch_Click(object sender, EventArgs e)
        {
            OpenDialogForm(() => new FocalPointSearchForm());
        }

        private async void mnuGenerateFpQrCodes_Click(object sender, EventArgs e)
        {
            if (_cancellation != null)
            {
                return;
            }

            SetBusy(true);
            _cancellation = new CancellationTokenSource();
            var token = _cancellation.Token;

            AppendLog("Génération des QR codes manquants (data_focalpoint_katanika)...");
            var progress = new Progress<QRCodeGenerationProgress>(OnProgressChanged);

            try
            {
                var result = await Task.Run(
                    () => RegistrationFormService.GenerateQrCodes(false, progress, token),
                    token);

                progressBar.Maximum = Math.Max(1, result.Total);
                progressBar.Value = Math.Min(result.Generated + result.Failed, progressBar.Maximum);

                AppendLog($"Registration Form terminé : {result.Generated} image(s) QR générée(s) sur {result.Total} ligne(s), {result.Failed} erreur(s).");

                foreach (var error in result.Errors.Take(20))
                {
                    AppendLog("  Erreur - " + error);
                }
            }
            catch (OperationCanceledException)
            {
                AppendLog("Génération annulée (data_focalpoint_katanika). Les images déjà créées ont été enregistrées.");
            }
            catch (Exception ex)
            {
                AppendLog("Échec de la génération (data_focalpoint_katanika) : " + ex.Message);
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cancellation.Dispose();
                _cancellation = null;
                SetBusy(false);
                await RefreshStatisticsAsync();
            }
        }

        private void OpenDialogForm<TForm>(Func<TForm> factory) where TForm : Form
        {
            if (_cancellation != null)
            {
                return;
            }

            using (var form = factory())
            {
                form.ShowDialog(this);
            }
        }

        private async Task RunGenerationAsync(bool regenerateExisting)
        {
            if (_cancellation != null)
            {
                return;
            }

            SetBusy(true);
            _cancellation = new CancellationTokenSource();
            var token = _cancellation.Token;

            AppendLog(regenerateExisting
                ? "Génération de tous les QR codes (remplacement des images existantes)..."
                : "Génération des QR codes manquants...");

            var progress = new Progress<QRCodeGenerationProgress>(OnProgressChanged);

            try
            {
                var options = new QRCodeGenerationOptions { RegenerateExisting = regenerateExisting };

                var result = await Task.Run(
                    () => QRCodeBatchGenerator.Generate(options, progress, token),
                    token);

                progressBar.Maximum = Math.Max(1, result.Total);
                progressBar.Value = Math.Min(result.Generated + result.Failed, progressBar.Maximum);

                AppendLog($"Terminé : {result.Generated} image(s) générée(s) sur {result.Total} ligne(s) traitée(s), {result.Failed} erreur(s).");

                foreach (var error in result.Errors.Take(20))
                {
                    AppendLog("  Erreur - " + error);
                }

                if (result.Errors.Count > 20)
                {
                    AppendLog($"  ... et {result.Errors.Count - 20} autre(s) erreur(s).");
                }

                if (result.LastGeneratedImage != null)
                {
                    ShowImage(result.LastGeneratedImage);
                    txtPreviewId.Text = result.LastGeneratedId;
                    lblPreviewInfo.Text = "Dernière image générée et enregistrée.";
                }
            }
            catch (OperationCanceledException)
            {
                AppendLog("Opération annulée. Les images déjà générées ont été enregistrées.");
            }
            catch (Exception ex)
            {
                AppendLog("Échec de la génération : " + ex.Message);
                MessageBox.Show(this, ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cancellation.Dispose();
                _cancellation = null;
                SetBusy(false);
                await RefreshStatisticsAsync();
            }
        }

        private void OnProgressChanged(QRCodeGenerationProgress progress)
        {
            progressBar.Maximum = Math.Max(1, progress.Total);
            progressBar.Value = Math.Min(progress.Processed, progressBar.Maximum);

            lblProgress.Text = string.Format(
                "{0} / {1} traités  -  {2} générés, {3} en erreur  -  {4}",
                progress.Processed,
                progress.Total,
                progress.Generated,
                progress.Failed,
                progress.CurrentUniqueId);
        }

        private async void btnPreview_Click(object sender, EventArgs e)
        {
            var uniqueId = txtPreviewId.Text.Trim();

            if (uniqueId.Length == 0)
            {
                MessageBox.Show(this, "Saisissez un unique_id à afficher.", "Aperçu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnPreview.Enabled = false;

            try
            {
                var row = await Task.Run(() =>
                {
                    using (var db = TOKEN_GEN_DBEntities.Create())
                    {
                        return db.identification_data
                            .AsNoTracking()
                            .Where(r => r.unique_id == uniqueId)
                            .Select(r => new { r.qrcode_source, r.QRCode_Image })
                            .FirstOrDefault();
                    }
                });

                if (row == null)
                {
                    ShowImage(null);
                    lblPreviewInfo.Text = "Aucun enregistrement pour unique_id = " + uniqueId;
                    return;
                }

                if (row.QRCode_Image != null && row.QRCode_Image.Length > 0)
                {
                    ShowImage(row.QRCode_Image);
                    lblPreviewInfo.Text = "Image lue depuis QRCode_Image.";
                }
                else if (!string.IsNullOrWhiteSpace(row.qrcode_source))
                {
                    ShowImage(QRCodeService.GeneratePng(row.qrcode_source));
                    lblPreviewInfo.Text = "Aucune image en base : aperçu calculé depuis qrcode_source.";
                }
                else
                {
                    ShowImage(null);
                    lblPreviewInfo.Text = "qrcode_source est vide pour cet enregistrement.";
                }
            }
            catch (Exception ex)
            {
                ShowImage(null);
                lblPreviewInfo.Text = "Erreur : " + ex.Message;
            }
            finally
            {
                btnPreview.Enabled = true;
            }
        }

        private async Task RefreshStatisticsAsync()
        {
            statusLabel.Text = "Actualisation des statistiques en cours...";

            try
            {
                var stats = await Task.Run(() =>
                {
                    int total;
                    int withSource;
                    int withImage;
                    int missing;

                    using (var db = TOKEN_GEN_DBEntities.Create())
                    {
                        total = db.identification_data.Count();
                        withSource = db.identification_data.Count(r => r.qrcode_source != null && r.qrcode_source != "");
                        withImage = db.identification_data.Count(r => r.QRCode_Image != null);
                        missing = db.identification_data.Count(r => r.qrcode_source != null && r.qrcode_source != "" && r.QRCode_Image == null);
                    }

                    Tuple<int, int> factsheetSummary = null;
                    try
                    {
                        factsheetSummary = FactsheetService.GetDatabaseSummary();
                    }
                    catch
                    {
                        // La table factsheet peut être absente dans d'autres environnements.
                    }

                    return new
                    {
                        Total = total,
                        WithSource = withSource,
                        WithImage = withImage,
                        Missing = missing,
                        FactsheetHouseholds = factsheetSummary != null ? factsheetSummary.Item1 : -1,
                        FactsheetIndividuals = factsheetSummary != null ? factsheetSummary.Item2 : -1
                    };
                });

                lblStats.Text = string.Format(
                    "Identification : {0:N0} lignes   |   avec qrcode_source : {1:N0}   |   avec image QR : {2:N0}   |   à générer : {3:N0}",
                    stats.Total,
                    stats.WithSource,
                    stats.WithImage,
                    stats.Missing);

                var endpoint = DatabaseConfigService.Load().GetDisplayEndpoint();

                if (stats.FactsheetHouseholds >= 0)
                {
                    statusLabel.Text = string.Format(
                        "Serveur : {0}  |  Factsheet PDI : {1:N0} ménages ({2:N0} individus)",
                        endpoint,
                        stats.FactsheetHouseholds,
                        stats.FactsheetIndividuals);
                }
                else
                {
                    statusLabel.Text = "Connecté à : " + endpoint;
                }
            }
            catch (Exception ex)
            {
                var endpoint = DatabaseConfigService.Load().GetDisplayEndpoint();
                lblStats.Text = "Base de données indisponible (" + endpoint + ") : " + ex.Message;
                statusLabel.Text = "Serveur indisponible : " + endpoint + " (Fichier > Paramètres serveur SQL)";
            }
        }

        private void SetBusy(bool busy)
        {
            btnGenerateMissing.Enabled = !busy;
            btnRegenerateAll.Enabled = !busy;
            btnReport.Enabled = !busy;
            btnBadgeReport.Enabled = !busy;
            btnTokenReport.Enabled = !busy;
            btnFactsheetReport.Enabled = !busy;
            btnRegistrationFormReport.Enabled = !busy;
            btnFocalPointSearch.Enabled = !busy;
            btnPreview.Enabled = !busy;
            btnCancel.Enabled = busy;

            mnuGenerateMissing.Enabled = !busy;
            mnuRegenerateAll.Enabled = !busy;
            mnuGenerateFpQrCodes.Enabled = !busy;
            mnuReports.Enabled = !busy;
            mnuSearch.Enabled = !busy;
            mnuRefreshStats.Enabled = !busy;
            mnuDatabaseConfig.Enabled = !busy;

            if (busy)
            {
                progressBar.Value = 0;
                lblProgress.Text = "Préparation...";
                statusLabel.Text = "Génération des QR codes en cours...";
            }
        }

        private void ShowImage(byte[] png)
        {
            var previous = picPreview.Image;

            if (png == null || png.Length == 0)
            {
                picPreview.Image = null;
            }
            else
            {
                using (var stream = new MemoryStream(png))
                using (var image = Image.FromStream(stream))
                {
                    picPreview.Image = new Bitmap(image);
                }
            }

            if (previous != null)
            {
                previous.Dispose();
            }
        }

        private void AppendLog(string message)
        {
            txtLog.AppendText(string.Format("[{0:HH:mm:ss}] {1}{2}", DateTime.Now, message, Environment.NewLine));
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }
    }
}
