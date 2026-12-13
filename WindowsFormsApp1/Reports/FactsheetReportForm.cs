using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1.Reports
{
    public partial class FactsheetReportForm : Form
    {
        private bool _isLoading;
        private readonly bool _autoExecuteOnLoad;

        public FactsheetReportForm()
        {
            InitializeComponent();
        }

        public FactsheetReportForm(IEnumerable<string> initialMenageIds, bool autoExecute = false)
            : this()
        {
            _autoExecuteOnLoad = autoExecute;
            if (initialMenageIds != null)
            {
                txtMenageIds.Text = string.Join(Environment.NewLine, initialMenageIds.Where(id => !string.IsNullOrWhiteSpace(id)));
            }
        }

        private async void FactsheetReportForm_Load(object sender, EventArgs e)
        {
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.ShowExportButton = true;
            reportViewer.ShowPrintButton = true;
            reportViewer.ShowPageNavigationControls = true;
            reportViewer.ShowZoomControl = true;
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.PageWidth;

            UpdateDetectedCount();
            await LoadSummaryAsync();

            if (_autoExecuteOnLoad && !string.IsNullOrWhiteSpace(txtMenageIds.Text))
            {
                await ExecuteReportAsync();
            }
        }

        private async Task LoadSummaryAsync()
        {
            try
            {
                SetBusy(true, "Connexion à la table data_katanika_factsheet...");
                var summary = await Task.Run(() => FactsheetService.GetDatabaseSummary());
                lblStatus.Text = string.Format(
                    "Table prête : {0:N0} ménage(s) ({1:N0} individu(s)). Saisissez ou collez un ou plusieurs MenageID.",
                    summary.Item1,
                    summary.Item2);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Impossible d'accéder à la table data_katanika_factsheet.";
                MessageBox.Show(
                    this,
                    "Erreur de connexion à la base de données : " + ex.Message,
                    "Factsheet ménage",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        private void txtMenageIds_TextChanged(object sender, EventArgs e)
        {
            UpdateDetectedCount();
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMenageIds.Clear();
            txtMenageIds.Focus();
            UpdateDetectedCount();
        }

        private async Task ExecuteReportAsync()
        {
            if (_isLoading)
            {
                return;
            }

            var menageIds = FactsheetService.ParseMenageIds(txtMenageIds.Text);
            if (menageIds.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "Veuillez saisir ou coller au moins un numéro de ménage (MenageID).",
                    "Factsheet ménage",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtMenageIds.Focus();
                return;
            }

            try
            {
                SetBusy(
                    true,
                    menageIds.Count == 1
                        ? "Chargement du factsheet pour le ménage " + menageIds[0] + "..."
                        : string.Format("Chargement de {0} factsheet(s) ménage(s)...", menageIds.Count));

                var result = await Task.Run(() => FactsheetService.LoadFactsheets(menageIds));

                if (result.HouseholdCount == 0)
                {
                    reportViewer.Reset();
                    lblStatus.Text = "Aucun ménage trouvé pour les identifiants saisis.";
                    MessageBox.Show(
                        this,
                        "Aucun ménage trouvé dans data_katanika_factsheet pour : "
                            + FormatIdPreview(result.NotFoundMenageIds),
                        "Factsheet ménage",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                reportViewer.ProcessingMode = ProcessingMode.Local;
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.ReportEmbeddedResource = FactsheetReportConstants.ReportResourceName;
                reportViewer.LocalReport.DisplayName = BuildExportFileName(result.FoundMenageIds);
                reportViewer.LocalReport.DataSources.Add(
                    new ReportDataSource(FactsheetReportConstants.DataSourceName, result.Rows));

                reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer.ZoomMode = ZoomMode.PageWidth;
                reportViewer.RefreshReport();

                var status = string.Format(
                    "{0} factsheet(s) affiché(s)  |  {1} individu(s)  |  Format A4 Paysage (export PDF / Word disponible)",
                    result.HouseholdCount,
                    result.MemberCount);

                if (result.NotFoundMenageIds.Count > 0)
                {
                    status += string.Format("  |  {0} MenageID introuvable(s)", result.NotFoundMenageIds.Count);
                }

                lblStatus.Text = status;

                if (result.NotFoundMenageIds.Count > 0)
                {
                    MessageBox.Show(
                        this,
                        string.Format(
                            "{0} factsheet(s) ont été générés, mais {1} MenageID n'ont pas été trouvés :\n\n{2}",
                            result.HouseholdCount,
                            result.NotFoundMenageIds.Count,
                            FormatIdPreview(result.NotFoundMenageIds)),
                        "Certains MenageID sont introuvables",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Échec de la génération du rapport Factsheet.";
                MessageBox.Show(
                    this,
                    "Échec de l'exécution du rapport : " + ex.Message,
                    "Factsheet ménage",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        private void UpdateDetectedCount()
        {
            var count = FactsheetService.ParseMenageIds(txtMenageIds.Text).Count;
            lblIdCount.Text = count == 0
                ? "Aucun MenageID saisi"
                : string.Format("{0} MenageID unique(s) détecté(s)", count);
            btnExecute.Enabled = !_isLoading && count > 0;
            btnClear.Enabled = !_isLoading && txtMenageIds.TextLength > 0;
        }

        private void SetBusy(bool busy, string statusMessage)
        {
            _isLoading = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            txtMenageIds.Enabled = !busy;
            btnExecute.Enabled = !busy && FactsheetService.ParseMenageIds(txtMenageIds.Text).Count > 0;
            btnClear.Enabled = !busy && txtMenageIds.TextLength > 0;
            progressLoading.Visible = busy;

            if (statusMessage != null)
            {
                lblStatus.Text = statusMessage;
            }
        }

        private static string BuildExportFileName(IList<string> foundIds)
        {
            if (foundIds.Count == 1)
            {
                return "Factsheet_" + SanitizeFileName(foundIds[0]);
            }

            return string.Format("Factsheets_{0}_menages_{1:yyyyMMdd}", foundIds.Count, DateTime.Now);
        }

        private static string FormatIdPreview(IList<string> ids)
        {
            const int maxShown = 15;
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
