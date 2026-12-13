using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class DatabaseConfigForm : Form
    {
        private bool _isTesting;

        public bool ConfigurationSaved { get; private set; }

        public DatabaseConfigForm()
        {
            InitializeComponent();
        }

        private void DatabaseConfigForm_Load(object sender, EventArgs e)
        {
            var config = DatabaseConfigService.Load();

            txtServer.Text = config.Server;
            txtPort.Text = config.Port;
            txtDatabase.Text = config.Database;
            rbWindowsAuth.Checked = config.IntegratedSecurity;
            rbSqlAuth.Checked = !config.IntegratedSecurity;
            txtUsername.Text = config.Username;
            txtPassword.Text = config.Password;
            chkTrustCert.Checked = config.TrustServerCertificate;
            numTimeout.Value = Math.Max(numTimeout.Minimum, Math.Min(numTimeout.Maximum, config.ConnectTimeout));

            txtConfigPath.Text = DatabaseConfigService.GetActiveConfigPath();
            UpdateAuthInputs();
        }

        private void AuthMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAuthInputs();
        }

        private void UpdateAuthInputs()
        {
            var sqlAuth = rbSqlAuth.Checked;
            lblUsername.Enabled = sqlAuth;
            txtUsername.Enabled = sqlAuth;
            lblPassword.Enabled = sqlAuth;
            txtPassword.Enabled = sqlAuth;
        }

        private DatabaseConfig ReadFormConfig()
        {
            return new DatabaseConfig
            {
                Server = txtServer.Text.Trim(),
                Port = txtPort.Text.Trim(),
                Database = txtDatabase.Text.Trim(),
                IntegratedSecurity = rbWindowsAuth.Checked,
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                TrustServerCertificate = chkTrustCert.Checked,
                ConnectTimeout = (int)numTimeout.Value
            };
        }

        private bool ValidateInput(DatabaseConfig config)
        {
            if (string.IsNullOrWhiteSpace(config.Server))
            {
                MessageBox.Show(this, "Veuillez saisir l'adresse IP ou le nom du serveur SQL.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServer.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(config.Port))
            {
                int port;
                if (!int.TryParse(config.Port, out port) || port < 1 || port > 65535)
                {
                    MessageBox.Show(this, "Le port TCP doit être un nombre compris entre 1 et 65535 (ou vide).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPort.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(config.Database))
            {
                MessageBox.Show(this, "Veuillez saisir le nom de la base de données.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDatabase.Focus();
                return false;
            }

            if (!config.IntegratedSecurity && string.IsNullOrWhiteSpace(config.Username))
            {
                MessageBox.Show(this, "Veuillez saisir l'identifiant SQL Server.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            return true;
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            if (_isTesting)
            {
                return;
            }

            var config = ReadFormConfig();
            if (!ValidateInput(config))
            {
                return;
            }

            try
            {
                SetBusy(true, "Test de connexion vers " + config.GetDisplayEndpoint() + "...");
                var result = await Task.Run(() => DatabaseConfigService.TestConnection(config));

                lblStatus.ForeColor = result.Success
                    ? System.Drawing.Color.FromArgb(20, 110, 45)
                    : System.Drawing.Color.FromArgb(180, 30, 30);
                lblStatus.Text = result.Message;
            }
            finally
            {
                SetBusy(false, null);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var config = ReadFormConfig();
            if (!ValidateInput(config))
            {
                return;
            }

            try
            {
                var savedPath = DatabaseConfigService.Save(config);
                txtConfigPath.Text = savedPath;
                ConfigurationSaved = true;

                MessageBox.Show(
                    this,
                    "Configuration enregistrée avec succès dans :\n" + savedPath,
                    "Paramètres serveur SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Impossible d'enregistrer le fichier XML : " + ex.Message,
                    "Erreur d'enregistrement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            try
            {
                var path = DatabaseConfigService.GetActiveConfigPath();
                if (File.Exists(path))
                {
                    Process.Start("explorer.exe", "/select,\"" + path + "\"");
                }
                else
                {
                    var dir = Path.GetDirectoryName(path);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                    {
                        Process.Start("explorer.exe", "\"" + dir + "\"");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Impossible d'ouvrir le dossier : " + ex.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetBusy(bool busy, string message)
        {
            _isTesting = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            btnTest.Enabled = !busy;
            btnSave.Enabled = !busy;
            btnCancel.Enabled = !busy;
            progressTest.Visible = busy;

            if (message != null)
            {
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
                lblStatus.Text = message;
            }
        }
    }
}
