namespace SPApplication.OPD
{
    partial class History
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.clmId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmVisitDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmComplaints = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmMenstrualHistory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmPhysicalExamination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmInvestigation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmAdvice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmMedicine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalVisit = new System.Windows.Forms.Label();
            this.dgvBaby = new System.Windows.Forms.DataGridView();
            this.clmSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmBaby = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTubeckomy = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAbortion = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.txtLD = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtYearsBack = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPreviousHistory = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaby)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(1343, 31);
            this.lblHeader.TabIndex = 11341;
            this.lblHeader.Text = "Patient\'s History";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnReport
            // 
            this.btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReport.Enabled = false;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReport.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReport.Location = new System.Drawing.Point(1164, 561);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(75, 26);
            this.btnReport.TabIndex = 1;
            this.btnReport.Text = "REPORT";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(1244, 561);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 26);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmId,
            this.clmVisitDate,
            this.clmComplaints,
            this.clmMenstrualHistory,
            this.clmPhysicalExamination,
            this.clmDiagnosis,
            this.clmInvestigation,
            this.clmAdvice,
            this.clmMedicine,
            this.clmRemarks});
            this.dataGridView1.Location = new System.Drawing.Point(7, 197);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1320, 348);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // clmId
            // 
            this.clmId.HeaderText = "ID";
            this.clmId.MinimumWidth = 6;
            this.clmId.Name = "clmId";
            this.clmId.ReadOnly = true;
            this.clmId.Visible = false;
            this.clmId.Width = 125;
            // 
            // clmVisitDate
            // 
            this.clmVisitDate.HeaderText = "Visit Date";
            this.clmVisitDate.MinimumWidth = 6;
            this.clmVisitDate.Name = "clmVisitDate";
            this.clmVisitDate.ReadOnly = true;
            // 
            // clmComplaints
            // 
            this.clmComplaints.HeaderText = "Complaints";
            this.clmComplaints.MinimumWidth = 6;
            this.clmComplaints.Name = "clmComplaints";
            this.clmComplaints.ReadOnly = true;
            this.clmComplaints.Width = 150;
            // 
            // clmMenstrualHistory
            // 
            this.clmMenstrualHistory.HeaderText = "Menstrual History";
            this.clmMenstrualHistory.MinimumWidth = 6;
            this.clmMenstrualHistory.Name = "clmMenstrualHistory";
            this.clmMenstrualHistory.ReadOnly = true;
            this.clmMenstrualHistory.Width = 150;
            // 
            // clmPhysicalExamination
            // 
            this.clmPhysicalExamination.HeaderText = "Physical Examination";
            this.clmPhysicalExamination.Name = "clmPhysicalExamination";
            this.clmPhysicalExamination.ReadOnly = true;
            this.clmPhysicalExamination.Width = 150;
            // 
            // clmDiagnosis
            // 
            this.clmDiagnosis.HeaderText = "Diagnosis";
            this.clmDiagnosis.Name = "clmDiagnosis";
            this.clmDiagnosis.ReadOnly = true;
            this.clmDiagnosis.Width = 150;
            // 
            // clmInvestigation
            // 
            this.clmInvestigation.HeaderText = "Investigation";
            this.clmInvestigation.MinimumWidth = 6;
            this.clmInvestigation.Name = "clmInvestigation";
            this.clmInvestigation.ReadOnly = true;
            this.clmInvestigation.Width = 150;
            // 
            // clmAdvice
            // 
            this.clmAdvice.HeaderText = "Advice";
            this.clmAdvice.MinimumWidth = 6;
            this.clmAdvice.Name = "clmAdvice";
            this.clmAdvice.ReadOnly = true;
            this.clmAdvice.Width = 150;
            // 
            // clmMedicine
            // 
            this.clmMedicine.HeaderText = "Medicine";
            this.clmMedicine.MinimumWidth = 6;
            this.clmMedicine.Name = "clmMedicine";
            this.clmMedicine.ReadOnly = true;
            this.clmMedicine.Width = 150;
            // 
            // clmRemarks
            // 
            this.clmRemarks.HeaderText = "Remarks";
            this.clmRemarks.Name = "clmRemarks";
            this.clmRemarks.ReadOnly = true;
            this.clmRemarks.Width = 140;
            // 
            // lblTotalVisit
            // 
            this.lblTotalVisit.AutoSize = true;
            this.lblTotalVisit.Location = new System.Drawing.Point(11, 181);
            this.lblTotalVisit.Name = "lblTotalVisit";
            this.lblTotalVisit.Size = new System.Drawing.Size(69, 15);
            this.lblTotalVisit.TabIndex = 11357;
            this.lblTotalVisit.Text = "TOTAL VISIT";
            // 
            // dgvBaby
            // 
            this.dgvBaby.AllowUserToAddRows = false;
            this.dgvBaby.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaby.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmSrNo,
            this.clmDelivery,
            this.clmBaby,
            this.clmAge,
            this.dataGridViewTextBoxColumn1});
            this.dgvBaby.Location = new System.Drawing.Point(5, 41);
            this.dgvBaby.Name = "dgvBaby";
            this.dgvBaby.RowHeadersVisible = false;
            this.dgvBaby.Size = new System.Drawing.Size(377, 99);
            this.dgvBaby.TabIndex = 11496;
            this.dgvBaby.TabStop = false;
            // 
            // clmSrNo
            // 
            this.clmSrNo.HeaderText = "Sr.No";
            this.clmSrNo.Name = "clmSrNo";
            this.clmSrNo.ReadOnly = true;
            this.clmSrNo.Width = 40;
            // 
            // clmDelivery
            // 
            this.clmDelivery.HeaderText = "Delivery";
            this.clmDelivery.Name = "clmDelivery";
            this.clmDelivery.ReadOnly = true;
            // 
            // clmBaby
            // 
            this.clmBaby.HeaderText = "Baby";
            this.clmBaby.Name = "clmBaby";
            this.clmBaby.ReadOnly = true;
            // 
            // clmAge
            // 
            this.clmAge.HeaderText = "Age";
            this.clmAge.Name = "clmAge";
            this.clmAge.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Id";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtTubeckomy);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtAbortion);
            this.groupBox1.Controls.Add(this.label36);
            this.groupBox1.Controls.Add(this.txtLD);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtYearsBack);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dgvBaby);
            this.groupBox1.Location = new System.Drawing.Point(7, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(834, 145);
            this.groupBox1.TabIndex = 11497;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Obstetric History";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(404, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 15);
            this.label4.TabIndex = 11505;
            this.label4.Text = "Tubeckomy";
            // 
            // txtTubeckomy
            // 
            this.txtTubeckomy.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTubeckomy.Location = new System.Drawing.Point(483, 103);
            this.txtTubeckomy.Name = "txtTubeckomy";
            this.txtTubeckomy.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTubeckomy.Size = new System.Drawing.Size(340, 23);
            this.txtTubeckomy.TabIndex = 11502;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(404, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 15);
            this.label3.TabIndex = 11504;
            this.label3.Text = "H/o Abortion";
            // 
            // txtAbortion
            // 
            this.txtAbortion.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAbortion.Location = new System.Drawing.Point(483, 16);
            this.txtAbortion.Multiline = true;
            this.txtAbortion.Name = "txtAbortion";
            this.txtAbortion.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAbortion.Size = new System.Drawing.Size(340, 62);
            this.txtAbortion.TabIndex = 11500;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(404, 82);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(20, 15);
            this.label36.TabIndex = 11503;
            this.label36.Text = "LD";
            // 
            // txtLD
            // 
            this.txtLD.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLD.Location = new System.Drawing.Point(483, 79);
            this.txtLD.Name = "txtLD";
            this.txtLD.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLD.Size = new System.Drawing.Size(340, 23);
            this.txtLD.TabIndex = 11501;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(317, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 15);
            this.label1.TabIndex = 11499;
            this.label1.Text = "Years Back";
            // 
            // txtYearsBack
            // 
            this.txtYearsBack.Location = new System.Drawing.Point(93, 15);
            this.txtYearsBack.Name = "txtYearsBack";
            this.txtYearsBack.Size = new System.Drawing.Size(222, 23);
            this.txtYearsBack.TabIndex = 11497;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 15);
            this.label2.TabIndex = 11498;
            this.label2.Text = "Marital Status";
            // 
            // txtPreviousHistory
            // 
            this.txtPreviousHistory.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreviousHistory.Location = new System.Drawing.Point(6, 17);
            this.txtPreviousHistory.Multiline = true;
            this.txtPreviousHistory.Name = "txtPreviousHistory";
            this.txtPreviousHistory.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtPreviousHistory.Size = new System.Drawing.Size(467, 121);
            this.txtPreviousHistory.TabIndex = 11522;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtPreviousHistory);
            this.groupBox2.Location = new System.Drawing.Point(846, 33);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(481, 144);
            this.groupBox2.TabIndex = 11524;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Previous History";
            // 
            // History
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1339, 596);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblTotalVisit);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "History";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.History_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaby)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblTotalVisit;
        private System.Windows.Forms.DataGridView dgvBaby;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBaby;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtYearsBack;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTubeckomy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAbortion;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox txtLD;
        private System.Windows.Forms.TextBox txtPreviousHistory;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmVisitDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmComplaints;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmMenstrualHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPhysicalExamination;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDiagnosis;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmInvestigation;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAdvice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmMedicine;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRemarks;
    }
}