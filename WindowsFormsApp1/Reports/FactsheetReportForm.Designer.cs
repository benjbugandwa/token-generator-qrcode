namespace WindowsFormsApp1.Reports
{
    partial class FactsheetReportForm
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
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.lblMenageId = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtMenageIds = new System.Windows.Forms.TextBox();
            this.btnExecute = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblIdCount = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressLoading = new System.Windows.Forms.ProgressBar();
            this.reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panelToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelToolbar
            // 
            this.panelToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelToolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelToolbar.Controls.Add(this.progressLoading);
            this.panelToolbar.Controls.Add(this.lblStatus);
            this.panelToolbar.Controls.Add(this.lblIdCount);
            this.panelToolbar.Controls.Add(this.btnClear);
            this.panelToolbar.Controls.Add(this.btnExecute);
            this.panelToolbar.Controls.Add(this.txtMenageIds);
            this.panelToolbar.Controls.Add(this.lblHint);
            this.panelToolbar.Controls.Add(this.lblMenageId);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1180, 108);
            this.panelToolbar.TabIndex = 0;
            // 
            // lblMenageId
            // 
            this.lblMenageId.AutoSize = true;
            this.lblMenageId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMenageId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.lblMenageId.Location = new System.Drawing.Point(14, 10);
            this.lblMenageId.Name = "lblMenageId";
            this.lblMenageId.Size = new System.Drawing.Size(214, 15);
            this.lblMenageId.TabIndex = 0;
            this.lblMenageId.Text = "Numéro(s) de ménage (MenageID) :";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(125)))));
            this.lblHint.Location = new System.Drawing.Point(232, 11);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(375, 13);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "(un ou plusieurs IDs collés par ligne, virgule ou espace — Ctrl+Entrée pour exécuter)";
            // 
            // txtMenageIds
            // 
            this.txtMenageIds.AcceptsReturn = true;
            this.txtMenageIds.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtMenageIds.Location = new System.Drawing.Point(16, 30);
            this.txtMenageIds.Multiline = true;
            this.txtMenageIds.Name = "txtMenageIds";
            this.txtMenageIds.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMenageIds.Size = new System.Drawing.Size(370, 66);
            this.txtMenageIds.TabIndex = 2;
            this.txtMenageIds.TextChanged += new System.EventHandler(this.txtMenageIds_TextChanged);
            this.txtMenageIds.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMenageIds_KeyDown);
            // 
            // btnExecute
            // 
            this.btnExecute.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(44)))), ((int)(((byte)(81)))));
            this.btnExecute.FlatAppearance.BorderSize = 0;
            this.btnExecute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExecute.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExecute.ForeColor = System.Drawing.Color.White;
            this.btnExecute.Location = new System.Drawing.Point(400, 30);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.Size = new System.Drawing.Size(172, 34);
            this.btnExecute.TabIndex = 3;
            this.btnExecute.Text = "Exécuter le rapport";
            this.btnExecute.UseVisualStyleBackColor = false;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(400, 69);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(172, 27);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Effacer la saisie";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblIdCount
            // 
            this.lblIdCount.AutoSize = true;
            this.lblIdCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIdCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblIdCount.Location = new System.Drawing.Point(590, 32);
            this.lblIdCount.Name = "lblIdCount";
            this.lblIdCount.Size = new System.Drawing.Size(134, 15);
            this.lblIdCount.TabIndex = 5;
            this.lblIdCount.Text = "Aucun MenageID saisi";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblStatus.Location = new System.Drawing.Point(590, 53);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(574, 20);
            this.lblStatus.TabIndex = 6;
            // 
            // progressLoading
            // 
            this.progressLoading.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressLoading.Location = new System.Drawing.Point(590, 79);
            this.progressLoading.MarqueeAnimationSpeed = 28;
            this.progressLoading.Name = "progressLoading";
            this.progressLoading.Size = new System.Drawing.Size(574, 16);
            this.progressLoading.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressLoading.TabIndex = 7;
            this.progressLoading.Visible = false;
            // 
            // reportViewer
            // 
            this.reportViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer.Location = new System.Drawing.Point(0, 108);
            this.reportViewer.Name = "reportViewer";
            this.reportViewer.Size = new System.Drawing.Size(1180, 692);
            this.reportViewer.TabIndex = 1;
            // 
            // FactsheetReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 800);
            this.Controls.Add(this.reportViewer);
            this.Controls.Add(this.panelToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Name = "FactsheetReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Factsheet Ménage PDI - KATANIKA 2 (A4 Paysage)";
            this.Load += new System.EventHandler(this.FactsheetReportForm_Load);
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Label lblMenageId;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.TextBox txtMenageIds;
        private System.Windows.Forms.Button btnExecute;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblIdCount;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressLoading;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
    }
}
