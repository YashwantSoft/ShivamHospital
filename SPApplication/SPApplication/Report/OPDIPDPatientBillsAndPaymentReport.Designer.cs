namespace SPApplication.Report
{
    partial class OPDIPDPatientBillsAndPaymentReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblEmailId = new System.Windows.Forms.Label();
            this.cbEmail = new System.Windows.Forms.CheckBox();
            this.btnReport = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPendingAmount = new System.Windows.Forms.TextBox();
            this.cbToday = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.btnClear = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPaymentTotal = new System.Windows.Forms.TextBox();
            this.lblTotalCountReceipt = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvPayment = new System.Windows.Forms.DataGridView();
            this.clmSrNoPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDatePayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmParticularsPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmPaymentModePayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmAmountPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtTreatmentTotal = new System.Windows.Forms.TextBox();
            this.dgvTreatment = new System.Windows.Forms.DataGridView();
            this.clmSrNoTreatment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDateTreatment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmParticularsTreatment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmPaymentModeTreatment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmAmountTreatment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbDetails = new System.Windows.Forms.GroupBox();
            this.txtSearchID = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lbSearchPatient = new System.Windows.Forms.ListBox();
            this.rtbDetails = new System.Windows.Forms.RichTextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtPatientSearch = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatment)).BeginInit();
            this.gbDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.DarkViolet;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(1, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHeader.Size = new System.Drawing.Size(1233, 28);
            this.lblHeader.TabIndex = 11364;
            this.lblHeader.Text = "Patient Payment Report";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmailId
            // 
            this.lblEmailId.AutoSize = true;
            this.lblEmailId.Location = new System.Drawing.Point(124, 588);
            this.lblEmailId.Name = "lblEmailId";
            this.lblEmailId.Size = new System.Drawing.Size(52, 15);
            this.lblEmailId.TabIndex = 11420;
            this.lblEmailId.Text = "Email Id";
            this.lblEmailId.Visible = false;
            // 
            // cbEmail
            // 
            this.cbEmail.AutoSize = true;
            this.cbEmail.Location = new System.Drawing.Point(22, 587);
            this.cbEmail.Name = "cbEmail";
            this.cbEmail.Size = new System.Drawing.Size(96, 19);
            this.cbEmail.TabIndex = 10;
            this.cbEmail.Text = "Email Report";
            this.cbEmail.UseVisualStyleBackColor = true;
            this.cbEmail.Visible = false;
            this.cbEmail.CheckedChanged += new System.EventHandler(this.cbEmail_CheckedChanged);
            // 
            // btnReport
            // 
            this.btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReport.Location = new System.Drawing.Point(580, 580);
            this.btnReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(75, 30);
            this.btnReport.TabIndex = 8;
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(987, 220);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 15);
            this.label7.TabIndex = 11417;
            this.label7.Text = "Pending Amount";
            // 
            // txtPendingAmount
            // 
            this.txtPendingAmount.BackColor = System.Drawing.Color.Cyan;
            this.txtPendingAmount.Location = new System.Drawing.Point(1085, 217);
            this.txtPendingAmount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPendingAmount.Name = "txtPendingAmount";
            this.txtPendingAmount.ReadOnly = true;
            this.txtPendingAmount.Size = new System.Drawing.Size(103, 23);
            this.txtPendingAmount.TabIndex = 11416;
            this.txtPendingAmount.TabStop = false;
            this.txtPendingAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cbToday
            // 
            this.cbToday.AutoSize = true;
            this.cbToday.Location = new System.Drawing.Point(748, 34);
            this.cbToday.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbToday.Name = "cbToday";
            this.cbToday.Size = new System.Drawing.Size(58, 19);
            this.cbToday.TabIndex = 2;
            this.cbToday.Text = "Today";
            this.cbToday.UseVisualStyleBackColor = true;
            this.cbToday.CheckedChanged += new System.EventHandler(this.cbToday_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1006, 557);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 15);
            this.label6.TabIndex = 11413;
            this.label6.Text = "Payment Total";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(402, 557);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 15);
            this.label3.TabIndex = 11412;
            this.label3.Text = "Treatment Total";
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(660, 236);
            this.btnExit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 9;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnView
            // 
            this.btnView.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnView.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.Location = new System.Drawing.Point(500, 236);
            this.btnView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(75, 30);
            this.btnView.TabIndex = 6;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(581, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 15);
            this.label2.TabIndex = 11405;
            this.label2.Text = "To Date";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(630, 32);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(106, 23);
            this.dtpToDate.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(402, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 15);
            this.label1.TabIndex = 11404;
            this.label1.Text = "From Date";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(467, 32);
            this.dtpFromDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(106, 23);
            this.dtpFromDate.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(580, 236);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 7;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(262, 253);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 15);
            this.label5.TabIndex = 11411;
            this.label5.Text = "Treatment Details";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(899, 250);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 15);
            this.label4.TabIndex = 11410;
            this.label4.Text = "Paid Amount Details";
            // 
            // txtPaymentTotal
            // 
            this.txtPaymentTotal.BackColor = System.Drawing.Color.Chartreuse;
            this.txtPaymentTotal.Location = new System.Drawing.Point(1092, 554);
            this.txtPaymentTotal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPaymentTotal.Name = "txtPaymentTotal";
            this.txtPaymentTotal.ReadOnly = true;
            this.txtPaymentTotal.Size = new System.Drawing.Size(103, 23);
            this.txtPaymentTotal.TabIndex = 11409;
            this.txtPaymentTotal.TabStop = false;
            this.txtPaymentTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTotalCountReceipt
            // 
            this.lblTotalCountReceipt.AutoSize = true;
            this.lblTotalCountReceipt.BackColor = System.Drawing.Color.White;
            this.lblTotalCountReceipt.Location = new System.Drawing.Point(626, 558);
            this.lblTotalCountReceipt.Name = "lblTotalCountReceipt";
            this.lblTotalCountReceipt.Size = new System.Drawing.Size(69, 15);
            this.lblTotalCountReceipt.TabIndex = 11408;
            this.lblTotalCountReceipt.Text = "Total Count";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.BackColor = System.Drawing.Color.White;
            this.lblCount.Location = new System.Drawing.Point(19, 559);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(69, 15);
            this.lblCount.TabIndex = 11406;
            this.lblCount.Text = "Total Count";
            // 
            // dgvPayment
            // 
            this.dgvPayment.AllowUserToAddRows = false;
            this.dgvPayment.AllowUserToDeleteRows = false;
            this.dgvPayment.AllowUserToResizeRows = false;
            this.dgvPayment.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmSrNoPayment,
            this.clmDatePayment,
            this.clmParticularsPayment,
            this.clmPaymentModePayment,
            this.clmAmountPayment});
            this.dgvPayment.Location = new System.Drawing.Point(619, 270);
            this.dgvPayment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvPayment.Name = "dgvPayment";
            this.dgvPayment.RowHeadersVisible = false;
            this.dgvPayment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayment.Size = new System.Drawing.Size(600, 281);
            this.dgvPayment.TabIndex = 11403;
            // 
            // clmSrNoPayment
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmSrNoPayment.DefaultCellStyle = dataGridViewCellStyle1;
            this.clmSrNoPayment.HeaderText = "Sr.No.";
            this.clmSrNoPayment.Name = "clmSrNoPayment";
            this.clmSrNoPayment.ReadOnly = true;
            this.clmSrNoPayment.Width = 50;
            // 
            // clmDatePayment
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.clmDatePayment.DefaultCellStyle = dataGridViewCellStyle2;
            this.clmDatePayment.HeaderText = "Date";
            this.clmDatePayment.Name = "clmDatePayment";
            this.clmDatePayment.ReadOnly = true;
            // 
            // clmParticularsPayment
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.clmParticularsPayment.DefaultCellStyle = dataGridViewCellStyle3;
            this.clmParticularsPayment.HeaderText = "Particulars";
            this.clmParticularsPayment.Name = "clmParticularsPayment";
            this.clmParticularsPayment.ReadOnly = true;
            this.clmParticularsPayment.Width = 220;
            // 
            // clmPaymentModePayment
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmPaymentModePayment.DefaultCellStyle = dataGridViewCellStyle4;
            this.clmPaymentModePayment.HeaderText = "Payment Mode";
            this.clmPaymentModePayment.Name = "clmPaymentModePayment";
            this.clmPaymentModePayment.ReadOnly = true;
            this.clmPaymentModePayment.Width = 120;
            // 
            // clmAmountPayment
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmAmountPayment.DefaultCellStyle = dataGridViewCellStyle5;
            this.clmAmountPayment.HeaderText = "Amount";
            this.clmAmountPayment.Name = "clmAmountPayment";
            this.clmAmountPayment.ReadOnly = true;
            this.clmAmountPayment.Width = 80;
            // 
            // lblBalance
            // 
            this.lblBalance.BackColor = System.Drawing.Color.White;
            this.lblBalance.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBalance.Location = new System.Drawing.Point(12, 35);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(181, 19);
            this.lblBalance.TabIndex = 11415;
            this.lblBalance.Text = "Opening Balance";
            this.lblBalance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTreatmentTotal
            // 
            this.txtTreatmentTotal.BackColor = System.Drawing.Color.OrangeRed;
            this.txtTreatmentTotal.Location = new System.Drawing.Point(495, 554);
            this.txtTreatmentTotal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTreatmentTotal.Name = "txtTreatmentTotal";
            this.txtTreatmentTotal.ReadOnly = true;
            this.txtTreatmentTotal.Size = new System.Drawing.Size(95, 23);
            this.txtTreatmentTotal.TabIndex = 11407;
            this.txtTreatmentTotal.TabStop = false;
            this.txtTreatmentTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // dgvTreatment
            // 
            this.dgvTreatment.AllowUserToAddRows = false;
            this.dgvTreatment.AllowUserToDeleteRows = false;
            this.dgvTreatment.AllowUserToResizeRows = false;
            this.dgvTreatment.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvTreatment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTreatment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmSrNoTreatment,
            this.clmDateTreatment,
            this.clmParticularsTreatment,
            this.clmPaymentModeTreatment,
            this.clmAmountTreatment});
            this.dgvTreatment.Location = new System.Drawing.Point(15, 270);
            this.dgvTreatment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvTreatment.Name = "dgvTreatment";
            this.dgvTreatment.RowHeadersVisible = false;
            this.dgvTreatment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTreatment.Size = new System.Drawing.Size(600, 281);
            this.dgvTreatment.TabIndex = 11402;
            // 
            // clmSrNoTreatment
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmSrNoTreatment.DefaultCellStyle = dataGridViewCellStyle6;
            this.clmSrNoTreatment.HeaderText = "Sr.No.";
            this.clmSrNoTreatment.Name = "clmSrNoTreatment";
            this.clmSrNoTreatment.ReadOnly = true;
            this.clmSrNoTreatment.Width = 50;
            // 
            // clmDateTreatment
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.clmDateTreatment.DefaultCellStyle = dataGridViewCellStyle7;
            this.clmDateTreatment.HeaderText = "Date";
            this.clmDateTreatment.Name = "clmDateTreatment";
            this.clmDateTreatment.ReadOnly = true;
            // 
            // clmParticularsTreatment
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.clmParticularsTreatment.DefaultCellStyle = dataGridViewCellStyle8;
            this.clmParticularsTreatment.HeaderText = "Particulars";
            this.clmParticularsTreatment.Name = "clmParticularsTreatment";
            this.clmParticularsTreatment.ReadOnly = true;
            this.clmParticularsTreatment.Width = 220;
            // 
            // clmPaymentModeTreatment
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmPaymentModeTreatment.DefaultCellStyle = dataGridViewCellStyle9;
            this.clmPaymentModeTreatment.HeaderText = "Payment Mode";
            this.clmPaymentModeTreatment.Name = "clmPaymentModeTreatment";
            this.clmPaymentModeTreatment.ReadOnly = true;
            this.clmPaymentModeTreatment.Width = 120;
            // 
            // clmAmountTreatment
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmAmountTreatment.DefaultCellStyle = dataGridViewCellStyle10;
            this.clmAmountTreatment.HeaderText = "Amount";
            this.clmAmountTreatment.Name = "clmAmountTreatment";
            this.clmAmountTreatment.ReadOnly = true;
            this.clmAmountTreatment.Width = 80;
            // 
            // gbDetails
            // 
            this.gbDetails.Controls.Add(this.txtSearchID);
            this.gbDetails.Controls.Add(this.label8);
            this.gbDetails.Controls.Add(this.lbSearchPatient);
            this.gbDetails.Controls.Add(this.rtbDetails);
            this.gbDetails.Controls.Add(this.lblName);
            this.gbDetails.Controls.Add(this.txtPatientSearch);
            this.gbDetails.Location = new System.Drawing.Point(351, 56);
            this.gbDetails.Name = "gbDetails";
            this.gbDetails.Size = new System.Drawing.Size(553, 175);
            this.gbDetails.TabIndex = 3;
            this.gbDetails.TabStop = false;
            this.gbDetails.Text = "Search Patient";
            // 
            // txtSearchID
            // 
            this.txtSearchID.Location = new System.Drawing.Point(463, 15);
            this.txtSearchID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchID.Name = "txtSearchID";
            this.txtSearchID.Size = new System.Drawing.Size(58, 23);
            this.txtSearchID.TabIndex = 5;
            this.txtSearchID.TextChanged += new System.EventHandler(this.txtSearchID_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(442, 19);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(19, 15);
            this.label8.TabIndex = 11448;
            this.label8.Text = "ID";
            // 
            // lbSearchPatient
            // 
            this.lbSearchPatient.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSearchPatient.FormattingEnabled = true;
            this.lbSearchPatient.ItemHeight = 15;
            this.lbSearchPatient.Location = new System.Drawing.Point(114, 39);
            this.lbSearchPatient.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lbSearchPatient.Name = "lbSearchPatient";
            this.lbSearchPatient.Size = new System.Drawing.Size(407, 124);
            this.lbSearchPatient.TabIndex = 5;
            this.lbSearchPatient.Visible = false;
            this.lbSearchPatient.Click += new System.EventHandler(this.lbSearchPatient_Click);
            this.lbSearchPatient.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lbSearchPatient_KeyDown);
            // 
            // rtbDetails
            // 
            this.rtbDetails.BackColor = System.Drawing.Color.White;
            this.rtbDetails.Location = new System.Drawing.Point(14, 42);
            this.rtbDetails.Name = "rtbDetails";
            this.rtbDetails.ReadOnly = true;
            this.rtbDetails.Size = new System.Drawing.Size(507, 127);
            this.rtbDetails.TabIndex = 5555;
            this.rtbDetails.TabStop = false;
            this.rtbDetails.Text = "";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(14, 18);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(79, 15);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Patient Name";
            // 
            // txtPatientSearch
            // 
            this.txtPatientSearch.Location = new System.Drawing.Point(114, 15);
            this.txtPatientSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPatientSearch.Name = "txtPatientSearch";
            this.txtPatientSearch.Size = new System.Drawing.Size(296, 23);
            this.txtPatientSearch.TabIndex = 4;
            this.txtPatientSearch.TextChanged += new System.EventHandler(this.txtPatientSearch_TextChanged);
            // 
            // OPDIPDPatientBillsAndPaymentReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1234, 613);
            this.ControlBox = false;
            this.Controls.Add(this.gbDetails);
            this.Controls.Add(this.lblEmailId);
            this.Controls.Add(this.cbEmail);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtPendingAmount);
            this.Controls.Add(this.cbToday);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtPaymentTotal);
            this.Controls.Add(this.lblTotalCountReceipt);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dgvPayment);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.txtTreatmentTotal);
            this.Controls.Add(this.dgvTreatment);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "OPDIPDPatientBillsAndPaymentReport";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.PatientPaymentReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatment)).EndInit();
            this.gbDetails.ResumeLayout(false);
            this.gbDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblEmailId;
        private System.Windows.Forms.CheckBox cbEmail;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPendingAmount;
        private System.Windows.Forms.CheckBox cbToday;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPaymentTotal;
        private System.Windows.Forms.Label lblTotalCountReceipt;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvPayment;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.TextBox txtTreatmentTotal;
        private System.Windows.Forms.DataGridView dgvTreatment;
        private System.Windows.Forms.GroupBox gbDetails;
        private System.Windows.Forms.TextBox txtSearchID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ListBox lbSearchPatient;
        private System.Windows.Forms.RichTextBox rtbDetails;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtPatientSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNoPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDatePayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmParticularsPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPaymentModePayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAmountPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNoTreatment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDateTreatment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmParticularsTreatment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPaymentModeTreatment;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAmountTreatment;
    }
}