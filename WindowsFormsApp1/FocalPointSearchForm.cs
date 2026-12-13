using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Reports;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class FocalPointSearchForm : Form
    {
        private bool _isSearching;
        private Font _boldGridFont;

        public FocalPointSearchForm()
        {
            InitializeComponent();
            _boldGridFont = new Font(dgvResults.Font, FontStyle.Bold);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_boldGridFont != null)
            {
                _boldGridFont.Dispose();
                _boldGridFont = null;
            }

            base.OnFormClosed(e);
        }

        private void FocalPointSearchForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Saisissez tout ou une partie du nom complet, puis cliquez sur « Rechercher ».";
            UpdateSelectionActions();
            txtSearch.Focus();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await ExecuteSearchAsync();
        }

        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ExecuteSearchAsync();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (_isSearching)
            {
                return;
            }

            txtSearch.Clear();
            dgvResults.DataSource = null;
            lblStatus.Text = "Recherche réinitialisée. Saisissez tout ou une partie du nom complet.";
            UpdateSelectionActions();
            txtSearch.Focus();
        }

        private void dgvResults_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectionActions();
        }

        private async void dgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                await OpenRegistrationFormForSelectionAsync();
            }
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            await OpenRegistrationFormForSelectionAsync();
        }

        private async void btnReceive_Click(object sender, EventArgs e)
        {
            await MarkSelectionAsReceivedAsync();
        }

        private void dgvResults_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colStatutMenage.Index || e.Value == null)
            {
                return;
            }

            var status = e.Value.ToString().Trim();
            if (string.Equals(status, RegistrationFormService.StatusReceived, StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.FromArgb(30, 126, 52);
                if (_boldGridFont != null)
                {
                    e.CellStyle.Font = _boldGridFont;
                }
            }
            else if (string.Equals(status, RegistrationFormService.StatusPending, StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
            }
        }

        private void btnCopyMenageIds_Click(object sender, EventArgs e)
        {
            var ids = GetSelectedMenageIds();
            if (ids.Count == 0)
            {
                return;
            }

            Clipboard.SetText(string.Join(Environment.NewLine, ids));
            lblStatus.Text = string.Format("{0} MenageID copié(s) dans le presse-papiers.", ids.Count);
        }

        private void btnOpenFactsheet_Click(object sender, EventArgs e)
        {
            var ids = GetSelectedMenageIds();
            if (ids.Count == 0)
            {
                return;
            }

            using (var form = new FactsheetReportForm(ids))
            {
                form.ShowDialog(this);
            }
        }

        private async Task MarkSelectionAsReceivedAsync()
        {
            if (_isSearching)
            {
                return;
            }

            var ids = GetSelectedMenageIds();
            if (ids.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner au moins une ligne dans les résultats.",
                    "Receive",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var updated = await TryMarkMenagesAsReceivedAsync(ids, "Receive");
            if (updated)
            {
                lblStatus.Text = string.Format(
                    "Statut mis à jour à « {0} » pour {1} ménage(s).",
                    RegistrationFormService.StatusReceived,
                    ids.Count);
            }
        }

        private async Task OpenRegistrationFormForSelectionAsync()
        {
            if (_isSearching)
            {
                return;
            }

            var ids = GetSelectedMenageIds();
            if (ids.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "Veuillez sélectionner au moins une ligne dans les résultats.",
                    "Générer Registration Form",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var updated = await TryMarkMenagesAsReceivedAsync(ids, "Générer Registration Form");
            if (!updated)
            {
                return;
            }

            using (var form = new RegistrationFormReportForm(ids, autoExecute: true))
            {
                form.ShowDialog(this);

                if (form.ReceivedMenageIds.Count > 0)
                {
                    ApplyReceivedStatusInGrid(form.ReceivedMenageIds);
                }
            }

            lblStatus.Text = string.Format(
                "Statut mis à jour à « {0} » pour {1} ménage(s).",
                RegistrationFormService.StatusReceived,
                ids.Count);
        }

        private async Task<bool> TryMarkMenagesAsReceivedAsync(IList<string> ids, string dialogTitle)
        {
            try
            {
                SetBusy(true, "Mise à jour du statut ménage (received)...");
                await Task.Run(() => RegistrationFormService.MarkMenagesAsReceived(ids));
                ApplyReceivedStatusInGrid(ids);
                return true;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Échec de la mise à jour du statut ménage.";
                MessageBox.Show(
                    this,
                    "Impossible de mettre à jour statut_menage : " + ex.Message,
                    dialogTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                SetBusy(false, null);
                UpdateSelectionActions();
            }
        }

        private void ApplyReceivedStatusInGrid(IEnumerable<string> menageIds)
        {
            var items = dgvResults.DataSource as IList<FocalPointSearchItem>;
            if (items == null || items.Count == 0 || menageIds == null)
            {
                return;
            }

            var updatedSet = new HashSet<string>(menageIds, StringComparer.OrdinalIgnoreCase);
            if (updatedSet.Count == 0)
            {
                return;
            }

            var changed = false;
            foreach (var item in items)
            {
                if (!string.IsNullOrWhiteSpace(item.MenageID) && updatedSet.Contains(item.MenageID))
                {
                    item.StatutMenage = RegistrationFormService.StatusReceived;
                    changed = true;
                }
            }

            if (changed)
            {
                dgvResults.Refresh();
            }
        }

        private async Task ExecuteSearchAsync()
        {
            if (_isSearching)
            {
                return;
            }

            var query = txtSearch.Text.Trim();

            try
            {
                SetBusy(true, query.Length == 0
                    ? "Chargement de tous les points focaux (ordre alphabétique)..."
                    : "Recherche en cours pour « " + query + " »...");

                var results = await Task.Run(() => RegistrationFormService.SearchByNomComplet(query));

                dgvResults.DataSource = results;

                if (results.Count == 0)
                {
                    lblStatus.Text = "Aucun résultat trouvé pour « " + query + " ».";
                }
                else if (query.Length == 0)
                {
                    lblStatus.Text = string.Format(
                        "{0:N0} point(s) focal(aux) affiché(s) par ordre alphabétique. Sélectionnez une ligne puis cliquez sur « Générer ».",
                        results.Count);
                }
                else
                {
                    lblStatus.Text = string.Format(
                        "{0:N0} résultat(s) trouvé(s) pour « {1} » (ordre alphabétique). Sélectionnez une ligne puis cliquez sur « Générer ».",
                        results.Count,
                        query);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Erreur lors de la recherche.";
                MessageBox.Show(
                    this,
                    "Impossible d'exécuter la recherche dans data_focalpoint_katanika : " + ex.Message,
                    "Recherche Point Focal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, null);
                UpdateSelectionActions();
            }
        }

        private List<string> GetSelectedMenageIds()
        {
            var ids = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var selectedRows = dgvResults.SelectedRows
                .Cast<DataGridViewRow>()
                .OrderBy(r => r.Index);

            foreach (var row in selectedRows)
            {
                var item = row.DataBoundItem as FocalPointSearchItem;
                if (item != null && !string.IsNullOrWhiteSpace(item.MenageID) && seen.Add(item.MenageID))
                {
                    ids.Add(item.MenageID);
                }
            }

            return ids;
        }

        private void UpdateSelectionActions()
        {
            var count = _isSearching ? 0 : dgvResults.SelectedRows.Count;
            var hasSelection = count > 0;

            btnGenerate.Enabled = hasSelection;
            btnReceive.Enabled = hasSelection;
            btnCopyMenageIds.Enabled = hasSelection;
            btnOpenFactsheet.Enabled = hasSelection;

            lblSelectionInfo.Text = hasSelection
                ? string.Format("{0} ménage(s) sélectionné(s)", count)
                : "Aucune ligne sélectionnée";
        }

        private void SetBusy(bool busy, string message)
        {
            _isSearching = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            txtSearch.Enabled = !busy;
            btnSearch.Enabled = !busy;
            btnClear.Enabled = !busy;
            progressLoading.Visible = busy;

            if (message != null)
            {
                lblStatus.Text = message;
            }
        }
    }
}
