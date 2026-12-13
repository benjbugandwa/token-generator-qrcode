using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace WindowsFormsApp1.Reports
{
    public partial class ReportForm : Form
    {
        private bool _ready;
        private bool _isLoading;

        public ReportForm()
        {
            InitializeComponent();
        }

        private async void ReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                SetBusy(true, "Chargement des sites...");

                var sites = await Task.Run(() => QRCodeReportData.LoadSites());

                cboSite.BeginUpdate();
                cboSite.Items.Clear();
                cboSite.Items.Add("(Tous les sites)");
                foreach (var site in sites)
                {
                    cboSite.Items.Add(site);
                }
                cboSite.EndUpdate();

                cboSite.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Impossible de charger la liste des sites : " + ex.Message,
                    "Rapport",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false, null);
            }

            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            _ready = true;
            await ActualiserRapportAsync();
        }

        private async void cboSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ready && cboSite.SelectedIndex >= 0)
            {
                await ActualiserRapportAsync();
            }
        }

        private async void btnActualiser_Click(object sender, EventArgs e)
        {
            await ActualiserRapportAsync();
        }

        private async void txtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ActualiserRapportAsync();
            }
        }

        private async Task ActualiserRapportAsync()
        {
            if (_isLoading)
            {
                return;
            }

            try
            {
                SetBusy(true, "Chargement du rapport...");

                var site = cboSite.SelectedIndex <= 0 ? null : cboSite.SelectedItem as string;
                var search = txtRecherche.Text;
                var maxRows = (int)numMax.Value;

                var rows = await Task.Run(() => QRCodeReportData.Load(site, search, maxRows));

                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.ReportEmbeddedResource = QRCodeReportData.ReportResourceName;
                reportViewer.LocalReport.DataSources.Add(
                    new ReportDataSource(QRCodeReportData.DataSourceName, rows));
                reportViewer.RefreshReport();

                lblCompte.Text = string.Format("{0} fiche(s) affichée(s)", rows.Count);
            }
            catch (Exception ex)
            {
                lblCompte.Text = "Erreur lors du chargement.";
                MessageBox.Show(
                    this,
                    "Échec du chargement du rapport : " + ex.Message,
                    "Rapport",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        private void SetBusy(bool busy, string message)
        {
            _isLoading = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            btnActualiser.Enabled = !busy;
            cboSite.Enabled = !busy;
            txtRecherche.Enabled = !busy;
            numMax.Enabled = !busy;
            progressLoading.Visible = busy;

            if (message != null)
            {
                lblCompte.Text = message;
            }
        }
    }
}
