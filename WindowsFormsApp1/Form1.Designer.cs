namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDatabaseConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefreshStats = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQrCodes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGenerateMissing = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRegenerateAll = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQrSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuGenerateFpQrCodes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportList = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportBadges = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportTokens = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportsSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuReportFactsheet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportRegistrationForm = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchFocalPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpQrActions = new System.Windows.Forms.GroupBox();
            this.lblProgress = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnFocalPointSearch = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRegenerateAll = new System.Windows.Forms.Button();
            this.btnGenerateMissing = new System.Windows.Forms.Button();
            this.grpReports = new System.Windows.Forms.GroupBox();
            this.btnRegistrationFormReport = new System.Windows.Forms.Button();
            this.btnFactsheetReport = new System.Windows.Forms.Button();
            this.btnTokenReport = new System.Windows.Forms.Button();
            this.btnBadgeReport = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.lblPreviewCaption = new System.Windows.Forms.Label();
            this.txtPreviewId = new System.Windows.Forms.TextBox();
            this.btnPreview = new System.Windows.Forms.Button();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.lblPreviewInfo = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.grpQrActions.SuspendLayout();
            this.grpReports.SuspendLayout();
            this.grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuQrCodes,
            this.mnuReports,
            this.mnuSearch});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1020, 30);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDatabaseConfig,
            this.mnuRefreshStats,
            this.mnuFileSeparator,
            this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(66, 26);
            this.mnuFile.Text = "&Fichier";
            // 
            // mnuDatabaseConfig
            // 
            this.mnuDatabaseConfig.Name = "mnuDatabaseConfig";
            this.mnuDatabaseConfig.Size = new System.Drawing.Size(298, 26);
            this.mnuDatabaseConfig.Text = "&Paramètres serveur SQL (XML)...";
            this.mnuDatabaseConfig.Click += new System.EventHandler(this.mnuDatabaseConfig_Click);
            // 
            // mnuRefreshStats
            // 
            this.mnuRefreshStats.Name = "mnuRefreshStats";
            this.mnuRefreshStats.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuRefreshStats.Size = new System.Drawing.Size(298, 26);
            this.mnuRefreshStats.Text = "&Actualiser les statistiques";
            this.mnuRefreshStats.Click += new System.EventHandler(this.mnuRefreshStats_Click);
            // 
            // mnuFileSeparator
            // 
            this.mnuFileSeparator.Name = "mnuFileSeparator";
            this.mnuFileSeparator.Size = new System.Drawing.Size(295, 6);
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.mnuExit.Size = new System.Drawing.Size(298, 26);
            this.mnuExit.Text = "&Quitter";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuQrCodes
            // 
            this.mnuQrCodes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGenerateMissing,
            this.mnuRegenerateAll,
            this.mnuQrSeparator,
            this.mnuGenerateFpQrCodes});
            this.mnuQrCodes.Name = "mnuQrCodes";
            this.mnuQrCodes.Size = new System.Drawing.Size(88, 26);
            this.mnuQrCodes.Text = "&QR Codes";
            // 
            // mnuGenerateMissing
            // 
            this.mnuGenerateMissing.Name = "mnuGenerateMissing";
            this.mnuGenerateMissing.Size = new System.Drawing.Size(381, 26);
            this.mnuGenerateMissing.Text = "Générer les &manquants (identification_data)";
            this.mnuGenerateMissing.Click += new System.EventHandler(this.btnGenerateMissing_Click);
            // 
            // mnuRegenerateAll
            // 
            this.mnuRegenerateAll.Name = "mnuRegenerateAll";
            this.mnuRegenerateAll.Size = new System.Drawing.Size(381, 26);
            this.mnuRegenerateAll.Text = "&Tout régénérer (identification_data)";
            this.mnuRegenerateAll.Click += new System.EventHandler(this.btnRegenerateAll_Click);
            // 
            // mnuQrSeparator
            // 
            this.mnuQrSeparator.Name = "mnuQrSeparator";
            this.mnuQrSeparator.Size = new System.Drawing.Size(378, 6);
            // 
            // mnuGenerateFpQrCodes
            // 
            this.mnuGenerateFpQrCodes.Name = "mnuGenerateFpQrCodes";
            this.mnuGenerateFpQrCodes.Size = new System.Drawing.Size(381, 26);
            this.mnuGenerateFpQrCodes.Text = "Générer QR &Registration Form (focalpoint)";
            this.mnuGenerateFpQrCodes.Click += new System.EventHandler(this.mnuGenerateFpQrCodes_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuReportList,
            this.mnuReportBadges,
            this.mnuReportTokens,
            this.mnuReportsSeparator,
            this.mnuReportFactsheet,
            this.mnuReportRegistrationForm});
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Size = new System.Drawing.Size(83, 26);
            this.mnuReports.Text = "&Rapports";
            // 
            // mnuReportList
            // 
            this.mnuReportList.Name = "mnuReportList";
            this.mnuReportList.Size = new System.Drawing.Size(351, 26);
            this.mnuReportList.Text = "Liste des &QR codes (RDLC)";
            this.mnuReportList.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // mnuReportBadges
            // 
            this.mnuReportBadges.Name = "mnuReportBadges";
            this.mnuReportBadges.Size = new System.Drawing.Size(351, 26);
            this.mnuReportBadges.Text = "Rapport des &badges CBI (A4)";
            this.mnuReportBadges.Click += new System.EventHandler(this.btnBadgeReport_Click);
            // 
            // mnuReportTokens
            // 
            this.mnuReportTokens.Name = "mnuReportTokens";
            this.mnuReportTokens.Size = new System.Drawing.Size(351, 26);
            this.mnuReportTokens.Text = "&Jetons d\'enregistrement (A4 - 36/page)";
            this.mnuReportTokens.Click += new System.EventHandler(this.btnTokenReport_Click);
            // 
            // mnuReportsSeparator
            // 
            this.mnuReportsSeparator.Name = "mnuReportsSeparator";
            this.mnuReportsSeparator.Size = new System.Drawing.Size(348, 6);
            // 
            // mnuReportFactsheet
            // 
            this.mnuReportFactsheet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.mnuReportFactsheet.Name = "mnuReportFactsheet";
            this.mnuReportFactsheet.Size = new System.Drawing.Size(351, 26);
            this.mnuReportFactsheet.Text = "&Factsheet ménage PDI (A4 Paysage)";
            this.mnuReportFactsheet.Click += new System.EventHandler(this.btnFactsheetReport_Click);
            // 
            // mnuReportRegistrationForm
            // 
            this.mnuReportRegistrationForm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.mnuReportRegistrationForm.Name = "mnuReportRegistrationForm";
            this.mnuReportRegistrationForm.Size = new System.Drawing.Size(351, 26);
            this.mnuReportRegistrationForm.Text = "&Registration Form PDI (A4 Paysage)";
            this.mnuReportRegistrationForm.Click += new System.EventHandler(this.btnRegistrationFormReport_Click);
            // 
            // mnuSearch
            // 
            this.mnuSearch.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSearchFocalPoint});
            this.mnuSearch.Name = "mnuSearch";
            this.mnuSearch.Size = new System.Drawing.Size(91, 26);
            this.mnuSearch.Text = "Re&cherche";
            // 
            // mnuSearchFocalPoint
            // 
            this.mnuSearchFocalPoint.Name = "mnuSearchFocalPoint";
            this.mnuSearchFocalPoint.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.mnuSearchFocalPoint.Size = new System.Drawing.Size(423, 26);
            this.mnuSearchFocalPoint.Text = "Rechercher un &Point Focal (NomComplet)...";
            this.mnuSearchFocalPoint.Click += new System.EventHandler(this.btnFocalPointSearch_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.panelHeader.Controls.Add(this.lblStats);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 30);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1020, 68);
            this.panelHeader.TabIndex = 1;
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(226)))), ((int)(((byte)(243)))));
            this.lblStats.Location = new System.Drawing.Point(20, 40);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(204, 20);
            this.lblStats.TabIndex = 1;
            this.lblStats.Text = "Chargement des statistiques...";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(527, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Gestion des QR codes, Jetons & Factsheets PDI";
            // 
            // grpQrActions
            // 
            this.grpQrActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpQrActions.Controls.Add(this.lblProgress);
            this.grpQrActions.Controls.Add(this.progressBar);
            this.grpQrActions.Controls.Add(this.btnFocalPointSearch);
            this.grpQrActions.Controls.Add(this.btnCancel);
            this.grpQrActions.Controls.Add(this.btnRegenerateAll);
            this.grpQrActions.Controls.Add(this.btnGenerateMissing);
            this.grpQrActions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpQrActions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.grpQrActions.Location = new System.Drawing.Point(18, 104);
            this.grpQrActions.Name = "grpQrActions";
            this.grpQrActions.Size = new System.Drawing.Size(984, 102);
            this.grpQrActions.TabIndex = 2;
            this.grpQrActions.TabStop = false;
            this.grpQrActions.Text = "Génération des QR codes (dbo.identification_data)";
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblProgress.Location = new System.Drawing.Point(14, 83);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(0, 19);
            this.lblProgress.TabIndex = 4;
            // 
            // progressBar
            // 
            this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar.Location = new System.Drawing.Point(14, 66);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(956, 14);
            this.progressBar.TabIndex = 3;
            // 
            // btnFocalPointSearch
            // 
            this.btnFocalPointSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFocalPointSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.btnFocalPointSearch.FlatAppearance.BorderSize = 0;
            this.btnFocalPointSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFocalPointSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFocalPointSearch.ForeColor = System.Drawing.Color.White;
            this.btnFocalPointSearch.Location = new System.Drawing.Point(710, 24);
            this.btnFocalPointSearch.Name = "btnFocalPointSearch";
            this.btnFocalPointSearch.Size = new System.Drawing.Size(260, 34);
            this.btnFocalPointSearch.TabIndex = 3;
            this.btnFocalPointSearch.Text = "Rechercher un Point Focal (Ctrl+F)";
            this.btnFocalPointSearch.UseVisualStyleBackColor = false;
            this.btnFocalPointSearch.Click += new System.EventHandler(this.btnFocalPointSearch_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCancel.Location = new System.Drawing.Point(336, 24);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 34);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Annuler";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnRegenerateAll
            // 
            this.btnRegenerateAll.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRegenerateAll.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnRegenerateAll.Location = new System.Drawing.Point(196, 24);
            this.btnRegenerateAll.Name = "btnRegenerateAll";
            this.btnRegenerateAll.Size = new System.Drawing.Size(130, 34);
            this.btnRegenerateAll.TabIndex = 1;
            this.btnRegenerateAll.Text = "Tout régénérer";
            this.btnRegenerateAll.UseVisualStyleBackColor = true;
            this.btnRegenerateAll.Click += new System.EventHandler(this.btnRegenerateAll_Click);
            // 
            // btnGenerateMissing
            // 
            this.btnGenerateMissing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnGenerateMissing.FlatAppearance.BorderSize = 0;
            this.btnGenerateMissing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateMissing.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGenerateMissing.ForeColor = System.Drawing.Color.White;
            this.btnGenerateMissing.Location = new System.Drawing.Point(14, 24);
            this.btnGenerateMissing.Name = "btnGenerateMissing";
            this.btnGenerateMissing.Size = new System.Drawing.Size(172, 34);
            this.btnGenerateMissing.TabIndex = 0;
            this.btnGenerateMissing.Text = "Générer les manquants";
            this.btnGenerateMissing.UseVisualStyleBackColor = false;
            this.btnGenerateMissing.Click += new System.EventHandler(this.btnGenerateMissing_Click);
            // 
            // grpReports
            // 
            this.grpReports.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpReports.Controls.Add(this.btnRegistrationFormReport);
            this.grpReports.Controls.Add(this.btnFactsheetReport);
            this.grpReports.Controls.Add(this.btnTokenReport);
            this.grpReports.Controls.Add(this.btnBadgeReport);
            this.grpReports.Controls.Add(this.btnReport);
            this.grpReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.grpReports.Location = new System.Drawing.Point(18, 214);
            this.grpReports.Name = "grpReports";
            this.grpReports.Size = new System.Drawing.Size(984, 70);
            this.grpReports.TabIndex = 3;
            this.grpReports.TabStop = false;
            this.grpReports.Text = "Rapports & Impressions (ReportViewer — Export PDF / Word / Excel)";
            // 
            // btnRegistrationFormReport
            // 
            this.btnRegistrationFormReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.btnRegistrationFormReport.FlatAppearance.BorderSize = 0;
            this.btnRegistrationFormReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrationFormReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrationFormReport.ForeColor = System.Drawing.Color.White;
            this.btnRegistrationFormReport.Location = new System.Drawing.Point(766, 24);
            this.btnRegistrationFormReport.Name = "btnRegistrationFormReport";
            this.btnRegistrationFormReport.Size = new System.Drawing.Size(206, 34);
            this.btnRegistrationFormReport.TabIndex = 4;
            this.btnRegistrationFormReport.Text = "Registration Form (A4)";
            this.btnRegistrationFormReport.UseVisualStyleBackColor = false;
            this.btnRegistrationFormReport.Click += new System.EventHandler(this.btnRegistrationFormReport_Click);
            // 
            // btnFactsheetReport
            // 
            this.btnFactsheetReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnFactsheetReport.FlatAppearance.BorderSize = 0;
            this.btnFactsheetReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFactsheetReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFactsheetReport.ForeColor = System.Drawing.Color.White;
            this.btnFactsheetReport.Location = new System.Drawing.Point(556, 24);
            this.btnFactsheetReport.Name = "btnFactsheetReport";
            this.btnFactsheetReport.Size = new System.Drawing.Size(202, 34);
            this.btnFactsheetReport.TabIndex = 3;
            this.btnFactsheetReport.Text = "Factsheet ménage (A4)";
            this.btnFactsheetReport.UseVisualStyleBackColor = false;
            this.btnFactsheetReport.Click += new System.EventHandler(this.btnFactsheetReport_Click);
            // 
            // btnTokenReport
            // 
            this.btnTokenReport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTokenReport.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnTokenReport.Location = new System.Drawing.Point(358, 24);
            this.btnTokenReport.Name = "btnTokenReport";
            this.btnTokenReport.Size = new System.Drawing.Size(190, 34);
            this.btnTokenReport.TabIndex = 2;
            this.btnTokenReport.Text = "Jetons d\'enregistrement (A4)";
            this.btnTokenReport.UseVisualStyleBackColor = true;
            this.btnTokenReport.Click += new System.EventHandler(this.btnTokenReport_Click);
            // 
            // btnBadgeReport
            // 
            this.btnBadgeReport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBadgeReport.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBadgeReport.Location = new System.Drawing.Point(185, 24);
            this.btnBadgeReport.Name = "btnBadgeReport";
            this.btnBadgeReport.Size = new System.Drawing.Size(165, 34);
            this.btnBadgeReport.TabIndex = 1;
            this.btnBadgeReport.Text = "Rapport des badges (A4)";
            this.btnBadgeReport.UseVisualStyleBackColor = true;
            this.btnBadgeReport.Click += new System.EventHandler(this.btnBadgeReport_Click);
            // 
            // btnReport
            // 
            this.btnReport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReport.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnReport.Location = new System.Drawing.Point(12, 24);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(165, 34);
            this.btnReport.TabIndex = 0;
            this.btnReport.Text = "Liste QR codes (RDLC)";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.SystemColors.Window;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtLog.Location = new System.Drawing.Point(18, 294);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(656, 336);
            this.txtLog.TabIndex = 4;
            // 
            // grpPreview
            // 
            this.grpPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPreview.Controls.Add(this.lblPreviewCaption);
            this.grpPreview.Controls.Add(this.txtPreviewId);
            this.grpPreview.Controls.Add(this.btnPreview);
            this.grpPreview.Controls.Add(this.picPreview);
            this.grpPreview.Controls.Add(this.lblPreviewInfo);
            this.grpPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.grpPreview.Location = new System.Drawing.Point(690, 294);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(312, 336);
            this.grpPreview.TabIndex = 5;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Aperçu du QR code enregistré";
            // 
            // lblPreviewCaption
            // 
            this.lblPreviewCaption.AutoSize = true;
            this.lblPreviewCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPreviewCaption.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPreviewCaption.Location = new System.Drawing.Point(12, 29);
            this.lblPreviewCaption.Name = "lblPreviewCaption";
            this.lblPreviewCaption.Size = new System.Drawing.Size(80, 20);
            this.lblPreviewCaption.TabIndex = 0;
            this.lblPreviewCaption.Text = "unique_id :";
            // 
            // txtPreviewId
            // 
            this.txtPreviewId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPreviewId.Location = new System.Drawing.Point(86, 26);
            this.txtPreviewId.Name = "txtPreviewId";
            this.txtPreviewId.Size = new System.Drawing.Size(124, 27);
            this.txtPreviewId.TabIndex = 1;
            // 
            // btnPreview
            // 
            this.btnPreview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPreview.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPreview.Location = new System.Drawing.Point(216, 24);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(84, 27);
            this.btnPreview.TabIndex = 2;
            this.btnPreview.Text = "Afficher";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // picPreview
            // 
            this.picPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picPreview.BackColor = System.Drawing.Color.White;
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Location = new System.Drawing.Point(12, 60);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(288, 230);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 3;
            this.picPreview.TabStop = false;
            // 
            // lblPreviewInfo
            // 
            this.lblPreviewInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPreviewInfo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPreviewInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPreviewInfo.Location = new System.Drawing.Point(12, 296);
            this.lblPreviewInfo.Name = "lblPreviewInfo";
            this.lblPreviewInfo.Size = new System.Drawing.Size(288, 32);
            this.lblPreviewInfo.TabIndex = 4;
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 638);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1020, 26);
            this.statusStrip.TabIndex = 6;
            this.statusStrip.Text = "statusStrip";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(35, 20);
            this.statusLabel.Text = "Prêt";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1020, 664);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.grpReports);
            this.Controls.Add(this.grpQrActions);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Générateur de QR codes, Jetons & Factsheets - TOKEN_GEN_DB";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.grpQrActions.ResumeLayout(false);
            this.grpQrActions.PerformLayout();
            this.grpReports.ResumeLayout(false);
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuDatabaseConfig;
        private System.Windows.Forms.ToolStripMenuItem mnuRefreshStats;
        private System.Windows.Forms.ToolStripSeparator mnuFileSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuQrCodes;
        private System.Windows.Forms.ToolStripMenuItem mnuGenerateMissing;
        private System.Windows.Forms.ToolStripMenuItem mnuRegenerateAll;
        private System.Windows.Forms.ToolStripSeparator mnuQrSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuGenerateFpQrCodes;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuReportList;
        private System.Windows.Forms.ToolStripMenuItem mnuReportBadges;
        private System.Windows.Forms.ToolStripMenuItem mnuReportTokens;
        private System.Windows.Forms.ToolStripSeparator mnuReportsSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuReportFactsheet;
        private System.Windows.Forms.ToolStripMenuItem mnuReportRegistrationForm;
        private System.Windows.Forms.ToolStripMenuItem mnuSearch;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchFocalPoint;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.GroupBox grpQrActions;
        private System.Windows.Forms.Button btnGenerateMissing;
        private System.Windows.Forms.Button btnRegenerateAll;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnFocalPointSearch;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.GroupBox grpReports;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnBadgeReport;
        private System.Windows.Forms.Button btnTokenReport;
        private System.Windows.Forms.Button btnFactsheetReport;
        private System.Windows.Forms.Button btnRegistrationFormReport;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.Label lblPreviewCaption;
        private System.Windows.Forms.TextBox txtPreviewId;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Label lblPreviewInfo;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}
