namespace SPApplication.IPD
{
    partial class FollowUp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rtbDetails = new System.Windows.Forms.RichTextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.dgvPatientList = new System.Windows.Forms.DataGridView();
            this.lblOPDNo = new System.Windows.Forms.Label();
            this.lblCaseNumber = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.gbIPD = new System.Windows.Forms.GroupBox();
            this.btnExitBig = new System.Windows.Forms.Button();
            this.btnIPDAdmission = new System.Windows.Forms.Button();
            this.btnExamination = new System.Windows.Forms.Button();
            this.btnPrescription = new System.Windows.Forms.Button();
            this.btnCertificate = new System.Windows.Forms.Button();
            this.btnFollowUp = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnDownloadReport = new System.Windows.Forms.Button();
            this.btnDischarge = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientList)).BeginInit();
            this.gbIPD.SuspendLayout();
            this.SuspendLayout();
            // 
            // rtbDetails
            // 
            this.rtbDetails.BackColor = System.Drawing.Color.White;
            this.rtbDetails.Location = new System.Drawing.Point(12, 93);
            this.rtbDetails.Name = "rtbDetails";
            this.rtbDetails.ReadOnly = true;
            this.rtbDetails.Size = new System.Drawing.Size(504, 207);
            this.rtbDetails.TabIndex = 5557;
            this.rtbDetails.TabStop = false;
            this.rtbDetails.Text = "";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(16, 76);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(79, 15);
            this.lblName.TabIndex = 5556;
            this.lblName.Text = "Patient Name";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(1040, 35);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(191, 23);
            this.dtpDate.TabIndex = 11461;
            this.dtpDate.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(973, 38);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(64, 15);
            this.label9.TabIndex = 11460;
            this.label9.Text = "Date & Time";
            // 
            // dgvPatientList
            // 
            this.dgvPatientList.AllowUserToAddRows = false;
            this.dgvPatientList.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvPatientList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatientList.Location = new System.Drawing.Point(522, 91);
            this.dgvPatientList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvPatientList.Name = "dgvPatientList";
            this.dgvPatientList.ReadOnly = true;
            this.dgvPatientList.RowHeadersWidth = 51;
            this.dgvPatientList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatientList.Size = new System.Drawing.Size(709, 209);
            this.dgvPatientList.TabIndex = 11462;
            this.dgvPatientList.TabStop = false;
            // 
            // lblOPDNo
            // 
            this.lblOPDNo.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOPDNo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblOPDNo.Location = new System.Drawing.Point(112, 35);
            this.lblOPDNo.Name = "lblOPDNo";
            this.lblOPDNo.Size = new System.Drawing.Size(38, 22);
            this.lblOPDNo.TabIndex = 11464;
            this.lblOPDNo.Text = "1";
            // 
            // lblCaseNumber
            // 
            this.lblCaseNumber.AutoSize = true;
            this.lblCaseNumber.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaseNumber.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCaseNumber.Location = new System.Drawing.Point(7, 35);
            this.lblCaseNumber.Name = "lblCaseNumber";
            this.lblCaseNumber.Size = new System.Drawing.Size(99, 19);
            this.lblCaseNumber.TabIndex = 11463;
            this.lblCaseNumber.Text = "Follow Up No.";
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(2, 1);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(1246, 30);
            this.lblHeader.TabIndex = 11467;
            this.lblHeader.Text = "Patient Follow Up ";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbIPD
            // 
            this.gbIPD.Controls.Add(this.btnExitBig);
            this.gbIPD.Controls.Add(this.btnIPDAdmission);
            this.gbIPD.Controls.Add(this.btnExamination);
            this.gbIPD.Controls.Add(this.btnPrescription);
            this.gbIPD.Controls.Add(this.btnCertificate);
            this.gbIPD.Controls.Add(this.btnFollowUp);
            this.gbIPD.Controls.Add(this.btnHistory);
            this.gbIPD.Controls.Add(this.btnDownloadReport);
            this.gbIPD.Controls.Add(this.btnDischarge);
            this.gbIPD.Location = new System.Drawing.Point(14, 338);
            this.gbIPD.Name = "gbIPD";
            this.gbIPD.Size = new System.Drawing.Size(1206, 237);
            this.gbIPD.TabIndex = 11472;
            this.gbIPD.TabStop = false;
            this.gbIPD.Text = "Follow Up Information";
            // 
            // btnExitBig
            // 
            this.btnExitBig.BackColor = System.Drawing.Color.White;
            this.btnExitBig.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExitBig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExitBig.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnExitBig.Location = new System.Drawing.Point(1093, 22);
            this.btnExitBig.Name = "btnExitBig";
            this.btnExitBig.Size = new System.Drawing.Size(100, 100);
            this.btnExitBig.TabIndex = 33;
            this.btnExitBig.UseVisualStyleBackColor = false;
            // 
            // btnIPDAdmission
            // 
            this.btnIPDAdmission.BackColor = System.Drawing.Color.Transparent;
            this.btnIPDAdmission.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnIPDAdmission.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIPDAdmission.Location = new System.Drawing.Point(13, 22);
            this.btnIPDAdmission.Name = "btnIPDAdmission";
            this.btnIPDAdmission.Size = new System.Drawing.Size(100, 100);
            this.btnIPDAdmission.TabIndex = 37;
            this.btnIPDAdmission.UseVisualStyleBackColor = false;
            this.btnIPDAdmission.Click += new System.EventHandler(this.btnIPDAdmission_Click);
            // 
            // btnExamination
            // 
            this.btnExamination.BackColor = System.Drawing.Color.Transparent;
            this.btnExamination.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExamination.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExamination.Location = new System.Drawing.Point(283, 22);
            this.btnExamination.Name = "btnExamination";
            this.btnExamination.Size = new System.Drawing.Size(100, 100);
            this.btnExamination.TabIndex = 25;
            this.btnExamination.UseVisualStyleBackColor = false;
            // 
            // btnPrescription
            // 
            this.btnPrescription.BackColor = System.Drawing.Color.Transparent;
            this.btnPrescription.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrescription.Location = new System.Drawing.Point(418, 22);
            this.btnPrescription.Name = "btnPrescription";
            this.btnPrescription.Size = new System.Drawing.Size(100, 100);
            this.btnPrescription.TabIndex = 26;
            this.btnPrescription.UseVisualStyleBackColor = false;
            // 
            // btnCertificate
            // 
            this.btnCertificate.BackColor = System.Drawing.Color.Transparent;
            this.btnCertificate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCertificate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCertificate.Location = new System.Drawing.Point(823, 22);
            this.btnCertificate.Name = "btnCertificate";
            this.btnCertificate.Size = new System.Drawing.Size(100, 100);
            this.btnCertificate.TabIndex = 27;
            this.btnCertificate.UseVisualStyleBackColor = false;
            // 
            // btnFollowUp
            // 
            this.btnFollowUp.BackColor = System.Drawing.Color.Transparent;
            this.btnFollowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnFollowUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFollowUp.Location = new System.Drawing.Point(553, 22);
            this.btnFollowUp.Name = "btnFollowUp";
            this.btnFollowUp.Size = new System.Drawing.Size(100, 100);
            this.btnFollowUp.TabIndex = 28;
            this.btnFollowUp.UseVisualStyleBackColor = false;
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.Transparent;
            this.btnHistory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnHistory.Location = new System.Drawing.Point(148, 22);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(100, 100);
            this.btnHistory.TabIndex = 31;
            this.btnHistory.UseVisualStyleBackColor = false;
            // 
            // btnDownloadReport
            // 
            this.btnDownloadReport.BackColor = System.Drawing.Color.Transparent;
            this.btnDownloadReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDownloadReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDownloadReport.Location = new System.Drawing.Point(688, 22);
            this.btnDownloadReport.Name = "btnDownloadReport";
            this.btnDownloadReport.Size = new System.Drawing.Size(100, 100);
            this.btnDownloadReport.TabIndex = 30;
            this.btnDownloadReport.UseVisualStyleBackColor = false;
            // 
            // btnDischarge
            // 
            this.btnDischarge.BackColor = System.Drawing.Color.Transparent;
            this.btnDischarge.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDischarge.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDischarge.Location = new System.Drawing.Point(958, 22);
            this.btnDischarge.Name = "btnDischarge";
            this.btnDischarge.Size = new System.Drawing.Size(100, 100);
            this.btnDischarge.TabIndex = 34;
            this.btnDischarge.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(460, 307);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 11468;
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.Enabled = false;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(620, 307);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 11470;
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(540, 307);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11469;
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnExit.Location = new System.Drawing.Point(700, 307);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 11471;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(3, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1244, 1);
            this.label1.TabIndex = 11473;
            this.label1.Text = "IPD No.";
            // 
            // FollowUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1243, 598);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbIPD);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblOPDNo);
            this.Controls.Add(this.lblCaseNumber);
            this.Controls.Add(this.dgvPatientList);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.rtbDetails);
            this.Controls.Add(this.lblName);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FollowUp";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FollowUp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientList)).EndInit();
            this.gbIPD.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbDetails;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgvPatientList;
        private System.Windows.Forms.Label lblOPDNo;
        private System.Windows.Forms.Label lblCaseNumber;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox gbIPD;
        private System.Windows.Forms.Button btnExitBig;
        private System.Windows.Forms.Button btnIPDAdmission;
        private System.Windows.Forms.Button btnExamination;
        private System.Windows.Forms.Button btnPrescription;
        private System.Windows.Forms.Button btnCertificate;
        private System.Windows.Forms.Button btnFollowUp;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnDownloadReport;
        private System.Windows.Forms.Button btnDischarge;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label1;
    }
}