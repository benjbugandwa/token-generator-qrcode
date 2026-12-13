using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace WindowsFormsApp1.Reports
{
    public partial class RegistrationTokenReportForm : Form
    {
        private bool _isLoading;

        public RegistrationTokenReportForm()
        {
            InitializeComponent();
        }

        private async void RegistrationTokenReportForm_Load(object sender, EventArgs e)
        {
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.ShowExportButton = true;
            reportViewer.ShowPrintButton = true;
            reportViewer.ShowPageNavigationControls = true;
            reportViewer.ShowZoomControl = true;
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.PageWidth;

            await LoadProjectsAsync();
        }

        private async Task LoadProjectsAsync()
        {
            try
            {
                SetBusy(true, "Chargement des projets...");

                var projects = await Task.Run(() => RegistrationTokenReportData.LoadProjectCodes());

                cboProject.BeginUpdate();
                cboProject.Items.Clear();
                foreach (var project in projects)
                {
                    cboProject.Items.Add(project);
                }
                cboProject.EndUpdate();

                if (cboProject.Items.Count > 0)
                {
                    cboProject.SelectedIndex = 0;
                    lblStatus.Text = string.Format(
                        "{0} projet(s) disponible(s). Cliquez sur « Exécuter le rapport » pour afficher les jetons.",
                        projects.Count);
                }
                else
                {
                    lblStatus.Text = "Aucun projet trouvé dans la base de données.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Erreur lors du chargement des projets.";
                MessageBox.Show(
                    this,
                    "Impossible de charger la liste des projets : " + ex.Message,
                    "Rapport des jetons d'enregistrement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            await ExecuteReportAsync();
        }

        private async Task ExecuteReportAsync()
        {
            if (_isLoading)
            {
                return;
            }

            var projectCode = cboProject.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(projectCode))
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner un projet dans la liste déroulante.",
                    "Rapport des jetons d'enregistrement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                SetBusy(true, "Chargement et génération des jetons pour le projet " + projectCode + "...");

                var result = await Task.Run(() => RegistrationTokenReportData.LoadByProject(projectCode));

                if (result.TokenCount == 0)
                {
                    reportViewer.Reset();
                    lblStatus.Text = "Aucun jeton trouvé pour le projet : " + projectCode;
                    MessageBox.Show(
                        this,
                        "Aucun enregistrement trouvé pour le projet « " + projectCode + " ».",
                        "Rapport des jetons d'enregistrement",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                reportViewer.ProcessingMode = ProcessingMode.Local;
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.ReportEmbeddedResource = RegistrationTokenReportData.ReportResourceName;
                reportViewer.LocalReport.DisplayName = "Jetons_Enregistrement_" + SanitizeFileName(projectCode);
                reportViewer.LocalReport.DataSources.Add(
                    new ReportDataSource(RegistrationTokenReportData.DataSourceName, result.Rows));

                reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer.ZoomMode = ZoomMode.PageWidth;
                reportViewer.RefreshReport();

                lblStatus.Text = string.Format(
                    "Projet : {0}  |  {1} jeton(s)  |  {2} page(s) A4 ({3} jetons/page)",
                    projectCode,
                    result.TokenCount,
                    result.PageCount,
                    RegistrationTokenReportData.TokensPerPage);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Échec de la génération du rapport.";
                MessageBox.Show(
                    this,
                    "Échec de l'exécution du rapport : " + ex.Message,
                    "Rapport des jetons d'enregistrement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        private void SetBusy(bool busy, string statusMessage)
        {
            _isLoading = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            cboProject.Enabled = !busy;
            btnExecute.Enabled = !busy && cboProject.Items.Count > 0;
            progressLoading.Visible = busy;

            if (statusMessage != null)
            {
                lblStatus.Text = statusMessage;
            }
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
