namespace WindowsFormsApp1.Reports
{
    partial class RegistrationFormReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.lblMenageId = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtMenageIds = new System.Windows.Forms.TextBox();
            this.btnExecute = new System.Windows.Forms.Button();
            this.btnClearReset = new System.Windows.Forms.Button();
            this.btnRemoveDuplicates = new System.Windows.Forms.Button();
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
            this.panelToolbar.Controls.Add(this.btnRemoveDuplicates);
            this.panelToolbar.Controls.Add(this.btnClearReset);
            this.panelToolbar.Controls.Add(this.btnExecute);
            this.panelToolbar.Controls.Add(this.txtMenageIds);
            this.panelToolbar.Controls.Add(this.lblHint);
            this.panelToolbar.Controls.Add(this.lblMenageId);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Size = new System.Drawing.Size(1200, 120);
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
            this.lblHint.Size = new System.Drawing.Size(425, 13);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "(un ou plusieurs IDs collés par ligne, virgule ou espace — doublons détectés — Ctrl+Entrée)";
            // 
            // txtMenageIds
            // 
            this.txtMenageIds.AcceptsReturn = true;
            this.txtMenageIds.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtMenageIds.Location = new System.Drawing.Point(16, 30);
            this.txtMenageIds.Multiline = true;
            this.txtMenageIds.Name = "txtMenageIds";
            this.txtMenageIds.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMenageIds.Size = new System.Drawing.Size(370, 78);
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
            this.btnExecute.Size = new System.Drawing.Size(186, 32);
            this.btnExecute.TabIndex = 3;
            this.btnExecute.Text = "Afficher le rapport";
            this.btnExecute.UseVisualStyleBackColor = false;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // btnClearReset
            // 
            this.btnClearReset.Location = new System.Drawing.Point(400, 66);
            this.btnClearReset.Name = "btnClearReset";
            this.btnClearReset.Size = new System.Drawing.Size(186, 22);
            this.btnClearReset.TabIndex = 4;
            this.btnClearReset.Text = "Vider et réinitialiser";
            this.btnClearReset.UseVisualStyleBackColor = true;
            this.btnClearReset.Click += new System.EventHandler(this.btnClearReset_Click);
            // 
            // btnRemoveDuplicates
            // 
            this.btnRemoveDuplicates.Enabled = false;
            this.btnRemoveDuplicates.Location = new System.Drawing.Point(400, 90);
            this.btnRemoveDuplicates.Name = "btnRemoveDuplicates";
            this.btnRemoveDuplicates.Size = new System.Drawing.Size(186, 22);
            this.btnRemoveDuplicates.TabIndex = 5;
            this.btnRemoveDuplicates.Text = "Supprimer les doublons";
            this.btnRemoveDuplicates.UseVisualStyleBackColor = true;
            this.btnRemoveDuplicates.Click += new System.EventHandler(this.btnRemoveDuplicates_Click);
            // 
            // lblIdCount
            // 
            this.lblIdCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIdCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIdCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblIdCount.Location = new System.Drawing.Point(602, 32);
            this.lblIdCount.Name = "lblIdCount";
            this.lblIdCount.Size = new System.Drawing.Size(580, 20);
            this.lblIdCount.TabIndex = 6;
            this.lblIdCount.Text = "Aucun MenageID saisi";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblStatus.Location = new System.Drawing.Point(602, 56);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(580, 22);
            this.lblStatus.TabIndex = 7;
            // 
            // progressLoading
            // 
            this.progressLoading.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressLoading.Location = new System.Drawing.Point(602, 86);
            this.progressLoading.MarqueeAnimationSpeed = 28;
            this.progressLoading.Name = "progressLoading";
            this.progressLoading.Size = new System.Drawing.Size(580, 18);
            this.progressLoading.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressLoading.TabIndex = 8;
            this.progressLoading.Visible = false;
            // 
            // reportViewer
            // 
            this.reportViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer.Location = new System.Drawing.Point(0, 120);
            this.reportViewer.Name = "reportViewer";
            this.reportViewer.Size = new System.Drawing.Size(1200, 680);
            this.reportViewer.TabIndex = 1;
            // 
            // RegistrationFormReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.reportViewer);
            this.Controls.Add(this.panelToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(980, 640);
            this.Name = "RegistrationFormReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "REGISTRATION FORM - Formulaire d'Enregistrement PDI (A4 Paysage)";
            this.Load += new System.EventHandler(this.RegistrationFormReportForm_Load);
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
        private System.Windows.Forms.Button btnClearReset;
        private System.Windows.Forms.Button btnRemoveDuplicates;
        private System.Windows.Forms.Label lblIdCount;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressLoading;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
    }
}
