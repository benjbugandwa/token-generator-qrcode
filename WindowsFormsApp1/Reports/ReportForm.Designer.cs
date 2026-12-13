namespace WindowsFormsApp1.Reports
{
    partial class ReportForm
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
            this.panelFiltres = new System.Windows.Forms.Panel();
            this.lblSite = new System.Windows.Forms.Label();
            this.cboSite = new System.Windows.Forms.ComboBox();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.lblMax = new System.Windows.Forms.Label();
            this.numMax = new System.Windows.Forms.NumericUpDown();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.lblCompte = new System.Windows.Forms.Label();
            this.progressLoading = new System.Windows.Forms.ProgressBar();
            this.reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panelFiltres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFiltres
            // 
            this.panelFiltres.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelFiltres.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltres.Controls.Add(this.progressLoading);
            this.panelFiltres.Controls.Add(this.lblSite);
            this.panelFiltres.Controls.Add(this.cboSite);
            this.panelFiltres.Controls.Add(this.lblRecherche);
            this.panelFiltres.Controls.Add(this.txtRecherche);
            this.panelFiltres.Controls.Add(this.lblMax);
            this.panelFiltres.Controls.Add(this.numMax);
            this.panelFiltres.Controls.Add(this.btnActualiser);
            this.panelFiltres.Controls.Add(this.lblCompte);
            this.panelFiltres.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltres.Location = new System.Drawing.Point(0, 0);
            this.panelFiltres.Name = "panelFiltres";
            this.panelFiltres.Size = new System.Drawing.Size(1100, 60);
            this.panelFiltres.TabIndex = 0;
            // 
            // lblSite
            // 
            this.lblSite.AutoSize = true;
            this.lblSite.Location = new System.Drawing.Point(12, 18);
            this.lblSite.Name = "lblSite";
            this.lblSite.Size = new System.Drawing.Size(33, 15);
            this.lblSite.TabIndex = 0;
            this.lblSite.Text = "Site :";
            // 
            // cboSite
            // 
            this.cboSite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSite.FormattingEnabled = true;
            this.cboSite.Location = new System.Drawing.Point(51, 15);
            this.cboSite.Name = "cboSite";
            this.cboSite.Size = new System.Drawing.Size(190, 23);
            this.cboSite.TabIndex = 1;
            this.cboSite.SelectedIndexChanged += new System.EventHandler(this.cboSite_SelectedIndexChanged);
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Location = new System.Drawing.Point(255, 18);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(70, 15);
            this.lblRecherche.TabIndex = 2;
            this.lblRecherche.Text = "Recherche :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(331, 15);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(200, 23);
            this.txtRecherche.TabIndex = 3;
            this.txtRecherche.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRecherche_KeyDown);
            // 
            // lblMax
            // 
            this.lblMax.AutoSize = true;
            this.lblMax.Location = new System.Drawing.Point(547, 18);
            this.lblMax.Name = "lblMax";
            this.lblMax.Size = new System.Drawing.Size(69, 15);
            this.lblMax.TabIndex = 4;
            this.lblMax.Text = "Lignes max :";
            // 
            // numMax
            // 
            this.numMax.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numMax.Location = new System.Drawing.Point(622, 15);
            this.numMax.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numMax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMax.Name = "numMax";
            this.numMax.Size = new System.Drawing.Size(70, 23);
            this.numMax.TabIndex = 5;
            this.numMax.Value = new decimal(new int[] { 200, 0, 0, 0 });
            // 
            // btnActualiser
            // 
            this.btnActualiser.Location = new System.Drawing.Point(708, 13);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(110, 28);
            this.btnActualiser.TabIndex = 6;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // 
            // lblCompte
            // 
            this.lblCompte.AutoSize = true;
            this.lblCompte.Location = new System.Drawing.Point(834, 12);
            this.lblCompte.Name = "lblCompte";
            this.lblCompte.Size = new System.Drawing.Size(0, 15);
            this.lblCompte.TabIndex = 7;
            // 
            // progressLoading
            // 
            this.progressLoading.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressLoading.Location = new System.Drawing.Point(834, 34);
            this.progressLoading.MarqueeAnimationSpeed = 28;
            this.progressLoading.Name = "progressLoading";
            this.progressLoading.Size = new System.Drawing.Size(250, 14);
            this.progressLoading.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressLoading.TabIndex = 8;
            this.progressLoading.Visible = false;
            // 
            // reportViewer
            // 
            this.reportViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer.Location = new System.Drawing.Point(0, 60);
            this.reportViewer.Name = "reportViewer";
            this.reportViewer.Size = new System.Drawing.Size(1100, 690);
            this.reportViewer.TabIndex = 1;
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 750);
            this.Controls.Add(this.reportViewer);
            this.Controls.Add(this.panelFiltres);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Rapport - Fiches d'identification avec QR codes";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.panelFiltres.ResumeLayout(false);
            this.panelFiltres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMax)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelFiltres;
        private System.Windows.Forms.Label lblSite;
        private System.Windows.Forms.ComboBox cboSite;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.NumericUpDown numMax;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.Label lblCompte;
        private System.Windows.Forms.ProgressBar progressLoading;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
    }
}
