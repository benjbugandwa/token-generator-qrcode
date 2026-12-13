using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Reports
{
    public partial class RegistrationFormReportForm : Form
    {
        private bool _isLoading;
        private string _databaseSummaryText = string.Empty;
        private readonly bool _autoExecuteOnLoad;
        private readonly HashSet<string> _receivedMenageIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Ensemble des MenageID dont le statut a été mis à jour à "received" au cours de cette session.
        /// </summary>
        public IReadOnlyCollection<string> ReceivedMenageIds
        {
            get { return _receivedMenageIds; }
        }

        public RegistrationFormReportForm()
        {
            InitializeComponent();
        }

        public RegistrationFormReportForm(IEnumerable<string> initialMenageIds, bool autoExecute = false)
            : this()
        {
            _autoExecuteOnLoad = autoExecute;
            if (initialMenageIds != null)
            {
                txtMenageIds.Text = string.Join(Environment.NewLine, initialMenageIds.Where(id => !string.IsNullOrWhiteSpace(id)));
            }
        }

        private async void RegistrationFormReportForm_Load(object sender, EventArgs e)
        {
            ConfigureReportViewer();
            UpdateInputState();
            await LoadSummaryAsync();

            if (_autoExecuteOnLoad && !string.IsNullOrWhiteSpace(txtMenageIds.Text))
            {
                await ExecuteReportAsync();
            }
        }

        private void ConfigureReportViewer()
        {
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.ShowExportButton = true;
            reportViewer.ShowPrintButton = true;
            reportViewer.ShowPageNavigationControls = true;
            reportViewer.ShowZoomControl = true;
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.PageWidth;
        }

        private async Task LoadSummaryAsync()
        {
            try
            {
                SetBusy(true, "Connexion à la table data_focalpoint_katanika...", marquee: true);
                var summary = await Task.Run(() => RegistrationFormService.GetDatabaseSummary());

                _databaseSummaryText = string.Format(
                    "Table prête : {0:N0} point(s) focal(aux)  |  QR codes prêts : {1:N0}  |  manquants : {2:N0}.",
                    summary.TotalRows,
                    summary.WithQrImage,
                    summary.MissingQrImage);

                lblStatus.Text = _databaseSummaryText;
            }
            catch (Exception ex)
            {
                _databaseSummaryText = "Impossible d'accéder à la table data_focalpoint_katanika.";
                lblStatus.Text = _databaseSummaryText;
                MessageBox.Show(
                    this,
                    "Erreur de connexion à la base de données : " + ex.Message,
                    "Registration Form",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null, marquee: true);
            }
        }

        private void txtMenageIds_TextChanged(object sender, EventArgs e)
        {
            UpdateInputState();
        }

        private async void txtMenageIds_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ExecuteReportAsync();
            }
        }

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            await ExecuteReportAsync();
        }

        private void btnClearReset_Click(object sender, EventArgs e)
        {
            if (_isLoading)
            {
                return;
            }

            txtMenageIds.Clear();
            reportViewer.Reset();
            ConfigureReportViewer();
            lblStatus.Text = string.IsNullOrEmpty(_databaseSummaryText)
                ? "Saisie vidée et rapport réinitialisé."
                : _databaseSummaryText;
            UpdateInputState();
            txtMenageIds.Focus();
        }

        private void btnRemoveDuplicates_Click(object sender, EventArgs e)
        {
            if (_isLoading)
            {
                return;
            }

            var parsed = RegistrationFormService.ParseMenageIdsWithDuplicates(txtMenageIds.Text);
            if (parsed.DuplicateOccurrenceCount == 0)
            {
                return;
            }

            txtMenageIds.Text = string.Join(Environment.NewLine, parsed.UniqueIds);
            txtMenageIds.SelectionStart = txtMenageIds.TextLength;
            lblStatus.Text = string.Format(
                "{0} doublon(s) supprimé(s) — {1} MenageID unique(s) conservé(s).",
                parsed.DuplicateOccurrenceCount,
                parsed.UniqueIds.Count);
            UpdateInputState();
        }

        private async Task ExecuteReportAsync()
        {
            if (_isLoading)
            {
                return;
            }

            var parsed = RegistrationFormService.ParseMenageIdsWithDuplicates(txtMenageIds.Text);
            if (parsed.UniqueIds.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "Veuillez saisir ou coller au moins un numéro de ménage (MenageID).",
                    "Registration Form",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtMenageIds.Focus();
                return;
            }

            try
            {
                SetBusy(
                    true,
                    string.Format("Chargement de {0} formulaire(s) depuis SQL Server...", parsed.UniqueIds.Count),
                    marquee: parsed.UniqueIds.Count <= 500);

                var progress = new Progress<int>(percent =>
                {
                    if (!progressLoading.IsDisposed && progressLoading.Style == ProgressBarStyle.Continuous)
                    {
                        progressLoading.Value = Math.Max(0, Math.Min(100, percent));
                        lblStatus.Text = string.Format(
                            "Chargement des données SQL ({0} %) pour {1} MenageID...",
                            percent,
                            parsed.UniqueIds.Count);
                    }
                });

                var result = await Task.Run(() =>
                    RegistrationFormService.LoadRegistrationForms(parsed.UniqueIds, progress));

                if (result.FormCount == 0)
                {
                    reportViewer.Reset();
                    ConfigureReportViewer();
                    lblStatus.Text = "Aucun MenageID trouvé dans data_focalpoint_katanika.";
                    MessageBox.Show(
                        this,
                        "Aucun enregistrement trouvé dans data_focalpoint_katanika pour : "
                            + FormatIdPreview(result.NotFoundMenageIds),
                        "Registration Form",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Rendu ReportViewer
                progressLoading.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = string.Format("Rendu de {0} page(s) dans ReportViewer...", result.FormCount);
                Application.DoEvents();

                reportViewer.ProcessingMode = ProcessingMode.Local;
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.ReportEmbeddedResource = RegistrationFormReportConstants.ReportResourceName;
                reportViewer.LocalReport.DisplayName = BuildExportFileName(result.FoundMenageIds);
                reportViewer.LocalReport.DataSources.Add(
                    new ReportDataSource(RegistrationFormReportConstants.DataSourceName, result.Rows));

                reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer.ZoomMode = ZoomMode.PageWidth;
                reportViewer.RefreshReport();

                // Met à jour le statut des ménages affichés dans dbo.data_focalpoint_katanika ("received").
                await Task.Run(() => RegistrationFormService.MarkMenagesAsReceived(result.FoundMenageIds));
                foreach (var foundId in result.FoundMenageIds)
                {
                    _receivedMenageIds.Add(foundId);
                }

                var status = string.Format(
                    "{0} formulaire(s) généré(s) (A4 Paysage — statut : {1})",
                    result.FormCount,
                    RegistrationFormService.StatusReceived);

                if (parsed.DuplicateOccurrenceCount > 0)
                {
                    status += string.Format("  |  {0} doublon(s) ignoré(s)", parsed.DuplicateOccurrenceCount);
                }

                if (result.NotFoundMenageIds.Count > 0)
                {
                    status += string.Format("  |  {0} introuvable(s)", result.NotFoundMenageIds.Count);
                }

                lblStatus.Text = status;

                if (result.NotFoundMenageIds.Count > 0 || parsed.DuplicateOccurrenceCount > 0)
                {
                    var notes = new List<string>();
                    if (parsed.DuplicateOccurrenceCount > 0)
                    {
                        notes.Add(string.Format(
                            "• {0} doublon(s) détecté(s) et ignoré(s) : {1}",
                            parsed.DuplicateOccurrenceCount,
                            FormatIdPreview(parsed.DuplicateIds)));
                    }

                    if (result.NotFoundMenageIds.Count > 0)
                    {
                        notes.Add(string.Format(
                            "• {0} MenageID introuvable(s) en base : {1}",
                            result.NotFoundMenageIds.Count,
                            FormatIdPreview(result.NotFoundMenageIds)));
                    }

                    MessageBox.Show(
                        this,
                        string.Format(
                            "{0} formulaire(s) d'enregistrement ont été générés.\n\nAvertissements :\n{1}",
                            result.FormCount,
                            string.Join("\n", notes)),
                        "Registration Form - Avertissement",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Échec de la génération du rapport Registration Form.";
                MessageBox.Show(
                    this,
                    "Échec de l'exécution du rapport : " + ex.Message,
                    "Registration Form",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null, marquee: true);
            }
        }

        private void UpdateInputState()
        {
            var parsed = RegistrationFormService.ParseMenageIdsWithDuplicates(txtMenageIds.Text);

            if (parsed.UniqueIds.Count == 0)
            {
                lblIdCount.ForeColor = Color.FromArgb(31, 78, 121);
                lblIdCount.Text = "Aucun MenageID saisi";
            }
            else if (parsed.DuplicateOccurrenceCount > 0)
            {
                lblIdCount.ForeColor = Color.FromArgb(180, 75, 0);
                lblIdCount.Text = string.Format(
                    "{0} MenageID unique(s)  —  {1} doublon(s) détecté(s) : {2}",
                    parsed.UniqueIds.Count,
                    parsed.DuplicateOccurrenceCount,
                    FormatIdPreview(parsed.DuplicateIds, maxShown: 5));
            }
            else
            {
                lblIdCount.ForeColor = Color.FromArgb(31, 78, 121);
                lblIdCount.Text = string.Format("{0} MenageID unique(s) détecté(s) (aucun doublon)", parsed.UniqueIds.Count);
            }

            btnExecute.Enabled = !_isLoading && parsed.UniqueIds.Count > 0;
            btnRemoveDuplicates.Enabled = !_isLoading && parsed.DuplicateOccurrenceCount > 0;
            btnClearReset.Enabled = !_isLoading;
        }

        private void SetBusy(bool busy, string statusMessage, bool marquee)
        {
            _isLoading = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            txtMenageIds.Enabled = !busy;
            btnClearReset.Enabled = !busy;

            if (busy)
            {
                btnExecute.Enabled = false;
                btnRemoveDuplicates.Enabled = false;
                progressLoading.Style = marquee ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
                if (!marquee)
                {
                    progressLoading.Value = 0;
                }
                progressLoading.Visible = true;
            }
            else
            {
                progressLoading.Visible = false;
                UpdateInputState();
            }

            if (statusMessage != null)
            {
                lblStatus.Text = statusMessage;
            }
        }

        private static string BuildExportFileName(IList<string> foundIds)
        {
            if (foundIds.Count == 1)
            {
                return "RegistrationForm_" + SanitizeFileName(foundIds[0]);
            }

            return string.Format("RegistrationForms_{0}_menages_{1:yyyyMMdd}", foundIds.Count, DateTime.Now);
        }

        private static string FormatIdPreview(IList<string> ids, int maxShown = 15)
        {
            var preview = string.Join(", ", ids.Take(maxShown));
            if (ids.Count > maxShown)
            {
                preview += string.Format(" ... (+{0} autre(s))", ids.Count - maxShown);
            }

            return preview;
        }

        private static string SanitizeFileName(string value)
        {
            var invalid = System.IO.Path.GetInvalidFileNameChars();
            var chars = value.Trim().ToCharArray();

            for (var i = 0; i < chars.Length; i++)
            {
                if (Array.IndexOf(invalid, chars[i]) >= 0)
                {
                    chars[i] = '_';
                }
            }

            return new string(chars);
        }
    }
}
