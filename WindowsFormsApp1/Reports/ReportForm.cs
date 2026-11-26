using System;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace WindowsFormsApp1.Reports
{
    public partial class ReportForm : Form
    {
        private bool _ready;

        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                cboSite.Items.Add("(Tous les sites)");
                foreach (var site in QRCodeReportData.LoadSites())
                {
                    cboSite.Items.Add(site);
                }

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
                Cursor = Cursors.Default;
            }

            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            _ready = true;
            ActualiserRapport();
        }

        private void cboSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ready && cboSite.SelectedIndex >= 0)
            {
                ActualiserRapport();
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ActualiserRapport();
        }

        private void txtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ActualiserRapport();
            }
        }

        private void ActualiserRapport()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnActualiser.Enabled = false;

                var site = cboSite.SelectedIndex <= 0 ? null : cboSite.SelectedItem as string;
                var rows = QRCodeReportData.Load(site, txtRecherche.Text, (int)numMax.Value);

                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.ReportEmbeddedResource = QRCodeReportData.ReportResourceName;
                reportViewer.LocalReport.DataSources.Add(
                    new ReportDataSource(QRCodeReportData.DataSourceName, rows));
                reportViewer.RefreshReport();

                lblCompte.Text = string.Format("{0} fiche(s) affichée(s)", rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Échec du chargement du rapport : " + ex.Message,
                    "Rapport",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnActualiser.Enabled = true;
            }
        }
    }
}
