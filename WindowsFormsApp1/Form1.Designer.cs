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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStats = new System.Windows.Forms.Label();
            this.btnGenerateMissing = new System.Windows.Forms.Button();
            this.btnRegenerateAll = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnBadgeReport = new System.Windows.Forms.Button();
            this.btnTokenReport = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.lblPreviewCaption = new System.Windows.Forms.Label();
            this.txtPreviewId = new System.Windows.Forms.TextBox();
            this.btnPreview = new System.Windows.Forms.Button();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.lblPreviewInfo = new System.Windows.Forms.Label();
            this.grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Génération des QR codes";
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Location = new System.Drawing.Point(22, 50);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(160, 15);
            this.lblStats.TabIndex = 1;
            this.lblStats.Text = "Chargement des statistiques...";
            // 
            // btnGenerateMissing
            // 
            this.btnGenerateMissing.Location = new System.Drawing.Point(22, 80);
            this.btnGenerateMissing.Name = "btnGenerateMissing";
            this.btnGenerateMissing.Size = new System.Drawing.Size(155, 36);
            this.btnGenerateMissing.TabIndex = 2;
            this.btnGenerateMissing.Text = "Générer les manquants";
            this.btnGenerateMissing.UseVisualStyleBackColor = true;
            this.btnGenerateMissing.Click += new System.EventHandler(this.btnGenerateMissing_Click);
            // 
            // btnRegenerateAll
            // 
            this.btnRegenerateAll.Location = new System.Drawing.Point(185, 80);
            this.btnRegenerateAll.Name = "btnRegenerateAll";
            this.btnRegenerateAll.Size = new System.Drawing.Size(115, 36);
            this.btnRegenerateAll.TabIndex = 3;
            this.btnRegenerateAll.Text = "Tout régénérer";
            this.btnRegenerateAll.UseVisualStyleBackColor = true;
            this.btnRegenerateAll.Click += new System.EventHandler(this.btnRegenerateAll_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Location = new System.Drawing.Point(308, 80);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 36);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Annuler";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(391, 80);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(172, 36);
            this.btnReport.TabIndex = 5;
            this.btnReport.Text = "Afficher le rapport RDLC";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnBadgeReport
            // 
            this.btnBadgeReport.Location = new System.Drawing.Point(571, 80);
            this.btnBadgeReport.Name = "btnBadgeReport";
            this.btnBadgeReport.Size = new System.Drawing.Size(175, 36);
            this.btnBadgeReport.TabIndex = 6;
            this.btnBadgeReport.Text = "Rapport des badges (A4)";
            this.btnBadgeReport.UseVisualStyleBackColor = true;
            this.btnBadgeReport.Click += new System.EventHandler(this.btnBadgeReport_Click);
            // 
            // btnTokenReport
            // 
            this.btnTokenReport.Location = new System.Drawing.Point(754, 80);
            this.btnTokenReport.Name = "btnTokenReport";
            this.btnTokenReport.Size = new System.Drawing.Size(204, 36);
            this.btnTokenReport.TabIndex = 7;
            this.btnTokenReport.Text = "Jetons d'enregistrement (A4)";
            this.btnTokenReport.UseVisualStyleBackColor = true;
            this.btnTokenReport.Click += new System.EventHandler(this.btnTokenReport_Click);
            // 
            // progressBar
            // 
            this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar.Location = new System.Drawing.Point(22, 128);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(936, 16);
            this.progressBar.TabIndex = 8;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(22, 148);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(0, 15);
            this.lblProgress.TabIndex = 6;
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.SystemColors.Window;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 8.25F);
            this.txtLog.Location = new System.Drawing.Point(22, 176);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(610, 422);
            this.txtLog.TabIndex = 10;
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
            this.grpPreview.Location = new System.Drawing.Point(648, 176);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(310, 422);
            this.grpPreview.TabIndex = 8;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Aperçu du QR code enregistré";
            // 
            // lblPreviewCaption
            // 
            this.lblPreviewCaption.AutoSize = true;
            this.lblPreviewCaption.Location = new System.Drawing.Point(12, 29);
            this.lblPreviewCaption.Name = "lblPreviewCaption";
            this.lblPreviewCaption.Size = new System.Drawing.Size(63, 15);
            this.lblPreviewCaption.TabIndex = 0;
            this.lblPreviewCaption.Text = "unique_id :";
            // 
            // txtPreviewId
            // 
            this.txtPreviewId.Location = new System.Drawing.Point(88, 26);
            this.txtPreviewId.Name = "txtPreviewId";
            this.txtPreviewId.Size = new System.Drawing.Size(205, 23);
            this.txtPreviewId.TabIndex = 1;
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(12, 58);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(110, 30);
            this.btnPreview.TabIndex = 2;
            this.btnPreview.Text = "Afficher";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // picPreview
            // 
            this.picPreview.BackColor = System.Drawing.Color.White;
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Location = new System.Drawing.Point(12, 98);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(286, 270);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 3;
            this.picPreview.TabStop = false;
            // 
            // lblPreviewInfo
            // 
            this.lblPreviewInfo.Location = new System.Drawing.Point(12, 376);
            this.lblPreviewInfo.Name = "lblPreviewInfo";
            this.lblPreviewInfo.Size = new System.Drawing.Size(286, 36);
            this.lblPreviewInfo.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 620);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnTokenReport);
            this.Controls.Add(this.btnBadgeReport);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnRegenerateAll);
            this.Controls.Add(this.btnGenerateMissing);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(980, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Générateur de QR codes - TOKEN_GEN_DB";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Button btnGenerateMissing;
        private System.Windows.Forms.Button btnRegenerateAll;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnBadgeReport;
        private System.Windows.Forms.Button btnTokenReport;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.Label lblPreviewCaption;
        private System.Windows.Forms.TextBox txtPreviewId;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Label lblPreviewInfo;
    }
}
