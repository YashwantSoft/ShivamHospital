namespace SPApplication.IPD
{
    partial class IPDNew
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.gbPatientDetails = new System.Windows.Forms.GroupBox();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.btnAddPatient = new System.Windows.Forms.Button();
            this.txtSearchID = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lbSearchPatient = new System.Windows.Forms.ListBox();
            this.rtbPatient = new System.Windows.Forms.RichTextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtPatientSearch = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.txtCasePaperNo = new System.Windows.Forms.TextBox();
            this.lblCaseNumber = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIpdId = new System.Windows.Forms.TextBox();
            this.gbIndoorRegister = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.cmbPatientStatus = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.btnAddTreatment = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.txtTreatment = new System.Windows.Forms.TextBox();
            this.btnAddAdvice = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAdvice = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnAddClinicalDiagnosis = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpDischargeTime = new System.Windows.Forms.DateTimePicker();
            this.dtpDischargeDate = new System.Windows.Forms.DateTimePicker();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpAdmitTime = new System.Windows.Forms.DateTimePicker();
            this.dtpAdmitDate = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.btnAddProcedures = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtProcedures = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label18 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnBill = new System.Windows.Forms.Button();
            this.btnPayment = new System.Windows.Forms.Button();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.cmbWard = new System.Windows.Forms.ComboBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtSearchPatientGrid = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.lblDischarge = new System.Windows.Forms.Label();
            this.lblAdmit = new System.Windows.Forms.Label();
            this.gbPatientDetails.SuspendLayout();
            this.gbIndoorRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(-1, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(1228, 30);
            this.lblHeader.TabIndex = 11467;
            this.lblHeader.Text = "Indoor Patient (IPD)";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbPatientDetails
            // 
            this.gbPatientDetails.Controls.Add(this.btnViewAll);
            this.gbPatientDetails.Controls.Add(this.btnAddPatient);
            this.gbPatientDetails.Controls.Add(this.txtSearchID);
            this.gbPatientDetails.Controls.Add(this.label8);
            this.gbPatientDetails.Controls.Add(this.lbSearchPatient);
            this.gbPatientDetails.Controls.Add(this.rtbPatient);
            this.gbPatientDetails.Controls.Add(this.lblName);
            this.gbPatientDetails.Controls.Add(this.txtPatientSearch);
            this.gbPatientDetails.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPatientDetails.Location = new System.Drawing.Point(7, 71);
            this.gbPatientDetails.Name = "gbPatientDetails";
            this.gbPatientDetails.Size = new System.Drawing.Size(537, 217);
            this.gbPatientDetails.TabIndex = 11468;
            this.gbPatientDetails.TabStop = false;
            this.gbPatientDetails.Text = "Search and New Patient";
            // 
            // btnViewAll
            // 
            this.btnViewAll.BackColor = System.Drawing.Color.White;
            this.btnViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAll.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewAll.ForeColor = System.Drawing.Color.Black;
            this.btnViewAll.Location = new System.Drawing.Point(437, 14);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(37, 22);
            this.btnViewAll.TabIndex = 11542;
            this.btnViewAll.TabStop = false;
            this.btnViewAll.Text = "All";
            this.btnViewAll.UseVisualStyleBackColor = false;
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // btnAddPatient
            // 
            this.btnAddPatient.BackColor = System.Drawing.Color.White;
            this.btnAddPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPatient.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPatient.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddPatient.Location = new System.Drawing.Point(479, 14);
            this.btnAddPatient.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(52, 22);
            this.btnAddPatient.TabIndex = 11541;
            this.btnAddPatient.TabStop = false;
            this.btnAddPatient.Text = "NEW";
            this.btnAddPatient.UseVisualStyleBackColor = false;
            this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click);
            // 
            // txtSearchID
            // 
            this.txtSearchID.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchID.Location = new System.Drawing.Point(384, 15);
            this.txtSearchID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchID.Name = "txtSearchID";
            this.txtSearchID.Size = new System.Drawing.Size(44, 23);
            this.txtSearchID.TabIndex = 5;
            this.txtSearchID.TextChanged += new System.EventHandler(this.txtSearchID_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(363, 19);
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
            this.lbSearchPatient.Location = new System.Drawing.Point(17, 39);
            this.lbSearchPatient.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lbSearchPatient.Name = "lbSearchPatient";
            this.lbSearchPatient.Size = new System.Drawing.Size(514, 169);
            this.lbSearchPatient.TabIndex = 5;
            this.lbSearchPatient.Visible = false;
            this.lbSearchPatient.Click += new System.EventHandler(this.lbSearchPatient_Click);
            this.lbSearchPatient.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lbSearchPatient_KeyDown);
            // 
            // rtbPatient
            // 
            this.rtbPatient.BackColor = System.Drawing.Color.White;
            this.rtbPatient.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbPatient.Location = new System.Drawing.Point(17, 39);
            this.rtbPatient.Name = "rtbPatient";
            this.rtbPatient.ReadOnly = true;
            this.rtbPatient.Size = new System.Drawing.Size(504, 172);
            this.rtbPatient.TabIndex = 5555;
            this.rtbPatient.TabStop = false;
            this.rtbPatient.Text = "";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(14, 18);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(79, 15);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Patient Name";
            // 
            // txtPatientSearch
            // 
            this.txtPatientSearch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientSearch.Location = new System.Drawing.Point(114, 15);
            this.txtPatientSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPatientSearch.Name = "txtPatientSearch";
            this.txtPatientSearch.Size = new System.Drawing.Size(246, 23);
            this.txtPatientSearch.TabIndex = 4;
            this.txtPatientSearch.TextChanged += new System.EventHandler(this.txtPatientSearch_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label13.Location = new System.Drawing.Point(2, 38);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(47, 15);
            this.label13.TabIndex = 11574;
            this.label13.Text = "IPD No.";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(284, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 15);
            this.label4.TabIndex = 11573;
            this.label4.Text = "Time";
            // 
            // dtpTime
            // 
            this.dtpTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTime.Location = new System.Drawing.Point(319, 34);
            this.dtpTime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.ShowUpDown = true;
            this.dtpTime.Size = new System.Drawing.Size(90, 23);
            this.dtpTime.TabIndex = 11572;
            this.dtpTime.TabStop = false;
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(190, 33);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(92, 23);
            this.dtpDate.TabIndex = 11571;
            this.dtpDate.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(156, 37);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(32, 15);
            this.label9.TabIndex = 11570;
            this.label9.Text = "Date";
            // 
            // txtCasePaperNo
            // 
            this.txtCasePaperNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCasePaperNo.Location = new System.Drawing.Point(1124, 33);
            this.txtCasePaperNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCasePaperNo.Name = "txtCasePaperNo";
            this.txtCasePaperNo.Size = new System.Drawing.Size(98, 23);
            this.txtCasePaperNo.TabIndex = 11576;
            // 
            // lblCaseNumber
            // 
            this.lblCaseNumber.AutoSize = true;
            this.lblCaseNumber.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaseNumber.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblCaseNumber.Location = new System.Drawing.Point(1036, 36);
            this.lblCaseNumber.Name = "lblCaseNumber";
            this.lblCaseNumber.Size = new System.Drawing.Size(86, 15);
            this.lblCaseNumber.TabIndex = 11575;
            this.lblCaseNumber.Text = "Case Paper No";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(-1, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1220, 1);
            this.label1.TabIndex = 11577;
            this.label1.Text = "IPD No.";
            // 
            // txtIpdId
            // 
            this.txtIpdId.BackColor = System.Drawing.Color.White;
            this.txtIpdId.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIpdId.Location = new System.Drawing.Point(55, 34);
            this.txtIpdId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtIpdId.Name = "txtIpdId";
            this.txtIpdId.ReadOnly = true;
            this.txtIpdId.Size = new System.Drawing.Size(75, 23);
            this.txtIpdId.TabIndex = 11578;
            // 
            // gbIndoorRegister
            // 
            this.gbIndoorRegister.Controls.Add(this.label17);
            this.gbIndoorRegister.Controls.Add(this.txtRemarks);
            this.gbIndoorRegister.Controls.Add(this.cmbPatientStatus);
            this.gbIndoorRegister.Controls.Add(this.label16);
            this.gbIndoorRegister.Controls.Add(this.cmbReason);
            this.gbIndoorRegister.Controls.Add(this.label15);
            this.gbIndoorRegister.Controls.Add(this.btnAddTreatment);
            this.gbIndoorRegister.Controls.Add(this.label14);
            this.gbIndoorRegister.Controls.Add(this.txtTreatment);
            this.gbIndoorRegister.Controls.Add(this.btnAddAdvice);
            this.gbIndoorRegister.Controls.Add(this.label3);
            this.gbIndoorRegister.Controls.Add(this.txtAdvice);
            this.gbIndoorRegister.Controls.Add(this.cmbStatus);
            this.gbIndoorRegister.Controls.Add(this.label2);
            this.gbIndoorRegister.Controls.Add(this.label10);
            this.gbIndoorRegister.Controls.Add(this.btnAddClinicalDiagnosis);
            this.gbIndoorRegister.Controls.Add(this.label5);
            this.gbIndoorRegister.Controls.Add(this.dtpDischargeTime);
            this.gbIndoorRegister.Controls.Add(this.dtpDischargeDate);
            this.gbIndoorRegister.Controls.Add(this.txtDiagnosis);
            this.gbIndoorRegister.Controls.Add(this.label11);
            this.gbIndoorRegister.Location = new System.Drawing.Point(550, 65);
            this.gbIndoorRegister.Name = "gbIndoorRegister";
            this.gbIndoorRegister.Size = new System.Drawing.Size(666, 318);
            this.gbIndoorRegister.TabIndex = 11579;
            this.gbIndoorRegister.TabStop = false;
            this.gbIndoorRegister.Text = "IPD Details";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(18, 252);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(54, 15);
            this.label17.TabIndex = 11611;
            this.label17.Text = "Remarks";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(102, 248);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtRemarks.Size = new System.Drawing.Size(519, 64);
            this.txtRemarks.TabIndex = 11610;
            // 
            // cmbPatientStatus
            // 
            this.cmbPatientStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatientStatus.FormattingEnabled = true;
            this.cmbPatientStatus.Items.AddRange(new object[] {
            "NA",
            "Patient Cured",
            "Improved",
            "Shifted",
            "Dead"});
            this.cmbPatientStatus.Location = new System.Drawing.Point(102, 200);
            this.cmbPatientStatus.Name = "cmbPatientStatus";
            this.cmbPatientStatus.Size = new System.Drawing.Size(188, 23);
            this.cmbPatientStatus.TabIndex = 11609;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(18, 203);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(82, 15);
            this.label16.TabIndex = 11608;
            this.label16.Text = "Patient Status";
            // 
            // cmbReason
            // 
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.FormattingEnabled = true;
            this.cmbReason.Items.AddRange(new object[] {
            "NA",
            "Discharge on Request",
            "Against Medical Advice"});
            this.cmbReason.Location = new System.Drawing.Point(102, 224);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(188, 23);
            this.cmbReason.TabIndex = 11607;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(18, 227);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(47, 15);
            this.label15.TabIndex = 11606;
            this.label15.Text = "Reason";
            // 
            // btnAddTreatment
            // 
            this.btnAddTreatment.BackColor = System.Drawing.Color.Blue;
            this.btnAddTreatment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTreatment.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTreatment.ForeColor = System.Drawing.Color.White;
            this.btnAddTreatment.Location = new System.Drawing.Point(626, 77);
            this.btnAddTreatment.Name = "btnAddTreatment";
            this.btnAddTreatment.Size = new System.Drawing.Size(20, 20);
            this.btnAddTreatment.TabIndex = 11603;
            this.btnAddTreatment.Text = "+";
            this.btnAddTreatment.UseVisualStyleBackColor = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(18, 83);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(61, 15);
            this.label14.TabIndex = 11605;
            this.label14.Text = "Treatment";
            // 
            // txtTreatment
            // 
            this.txtTreatment.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTreatment.Location = new System.Drawing.Point(102, 78);
            this.txtTreatment.Multiline = true;
            this.txtTreatment.Name = "txtTreatment";
            this.txtTreatment.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTreatment.Size = new System.Drawing.Size(519, 60);
            this.txtTreatment.TabIndex = 11604;
            // 
            // btnAddAdvice
            // 
            this.btnAddAdvice.BackColor = System.Drawing.Color.Blue;
            this.btnAddAdvice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAdvice.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddAdvice.ForeColor = System.Drawing.Color.White;
            this.btnAddAdvice.Location = new System.Drawing.Point(626, 140);
            this.btnAddAdvice.Name = "btnAddAdvice";
            this.btnAddAdvice.Size = new System.Drawing.Size(20, 20);
            this.btnAddAdvice.TabIndex = 11597;
            this.btnAddAdvice.Text = "+";
            this.btnAddAdvice.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 15);
            this.label3.TabIndex = 11599;
            this.label3.Text = "Advice";
            // 
            // txtAdvice
            // 
            this.txtAdvice.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdvice.Location = new System.Drawing.Point(102, 139);
            this.txtAdvice.Multiline = true;
            this.txtAdvice.Name = "txtAdvice";
            this.txtAdvice.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAdvice.Size = new System.Drawing.Size(519, 60);
            this.txtAdvice.TabIndex = 11598;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Admit",
            "Discharge"});
            this.cmbStatus.Location = new System.Drawing.Point(401, 200);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(92, 23);
            this.cmbStatus.TabIndex = 11553;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(309, 203);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 15);
            this.label2.TabIndex = 11552;
            this.label2.Text = "Status";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(495, 228);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(33, 15);
            this.label10.TabIndex = 11551;
            this.label10.Text = "Time";
            // 
            // btnAddClinicalDiagnosis
            // 
            this.btnAddClinicalDiagnosis.BackColor = System.Drawing.Color.Blue;
            this.btnAddClinicalDiagnosis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClinicalDiagnosis.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClinicalDiagnosis.ForeColor = System.Drawing.Color.White;
            this.btnAddClinicalDiagnosis.Location = new System.Drawing.Point(626, 18);
            this.btnAddClinicalDiagnosis.Name = "btnAddClinicalDiagnosis";
            this.btnAddClinicalDiagnosis.Size = new System.Drawing.Size(20, 20);
            this.btnAddClinicalDiagnosis.TabIndex = 11465;
            this.btnAddClinicalDiagnosis.Text = "+";
            this.btnAddClinicalDiagnosis.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 15);
            this.label5.TabIndex = 11467;
            this.label5.Text = "Diagnosis";
            // 
            // dtpDischargeTime
            // 
            this.dtpDischargeTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDischargeTime.Location = new System.Drawing.Point(530, 224);
            this.dtpDischargeTime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDischargeTime.Name = "dtpDischargeTime";
            this.dtpDischargeTime.ShowUpDown = true;
            this.dtpDischargeTime.Size = new System.Drawing.Size(91, 23);
            this.dtpDischargeTime.TabIndex = 11550;
            this.dtpDischargeTime.TabStop = false;
            // 
            // dtpDischargeDate
            // 
            this.dtpDischargeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDischargeDate.Location = new System.Drawing.Point(401, 224);
            this.dtpDischargeDate.Name = "dtpDischargeDate";
            this.dtpDischargeDate.Size = new System.Drawing.Size(92, 23);
            this.dtpDischargeDate.TabIndex = 11549;
            this.dtpDischargeDate.TabStop = false;
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiagnosis.Location = new System.Drawing.Point(102, 17);
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDiagnosis.Size = new System.Drawing.Size(519, 60);
            this.txtDiagnosis.TabIndex = 11466;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(309, 228);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(90, 15);
            this.label11.TabIndex = 11548;
            this.label11.Text = "Discharge Date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(183, 296);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 15);
            this.label6.TabIndex = 11547;
            this.label6.Text = "Time";
            // 
            // dtpAdmitTime
            // 
            this.dtpAdmitTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAdmitTime.Location = new System.Drawing.Point(218, 292);
            this.dtpAdmitTime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpAdmitTime.Name = "dtpAdmitTime";
            this.dtpAdmitTime.ShowUpDown = true;
            this.dtpAdmitTime.Size = new System.Drawing.Size(92, 23);
            this.dtpAdmitTime.TabIndex = 11546;
            this.dtpAdmitTime.TabStop = false;
            // 
            // dtpAdmitDate
            // 
            this.dtpAdmitDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAdmitDate.Location = new System.Drawing.Point(90, 292);
            this.dtpAdmitDate.Name = "dtpAdmitDate";
            this.dtpAdmitDate.Size = new System.Drawing.Size(91, 23);
            this.dtpAdmitDate.TabIndex = 11545;
            this.dtpAdmitDate.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 296);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 15);
            this.label7.TabIndex = 11544;
            this.label7.Text = "Admit Date";
            // 
            // btnAddProcedures
            // 
            this.btnAddProcedures.BackColor = System.Drawing.Color.Blue;
            this.btnAddProcedures.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProcedures.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddProcedures.ForeColor = System.Drawing.Color.White;
            this.btnAddProcedures.Location = new System.Drawing.Point(524, 315);
            this.btnAddProcedures.Name = "btnAddProcedures";
            this.btnAddProcedures.Size = new System.Drawing.Size(20, 20);
            this.btnAddProcedures.TabIndex = 11600;
            this.btnAddProcedures.Text = "+";
            this.btnAddProcedures.UseVisualStyleBackColor = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 320);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(69, 15);
            this.label12.TabIndex = 11602;
            this.label12.Text = "Procedures";
            // 
            // txtProcedures
            // 
            this.txtProcedures.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProcedures.Location = new System.Drawing.Point(90, 316);
            this.txtProcedures.Multiline = true;
            this.txtProcedures.Name = "txtProcedures";
            this.txtProcedures.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtProcedures.Size = new System.Drawing.Size(428, 67);
            this.txtProcedures.TabIndex = 11601;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(416, 390);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 11603;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Location = new System.Drawing.Point(736, 390);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 11605;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(336, 390);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11604;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(816, 390);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 11606;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(7, 426);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1209, 248);
            this.dataGridView1.TabIndex = 11607;
            this.dataGridView1.TabStop = false;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(1123, 394);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(92, 23);
            this.dateTimePicker1.TabIndex = 11609;
            this.dateTimePicker1.TabStop = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(1089, 398);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(32, 15);
            this.label18.TabIndex = 11608;
            this.label18.Text = "Date";
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.White;
            this.btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReport.Enabled = false;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReport.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnReport.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnReport.Location = new System.Drawing.Point(496, 390);
            this.btnReport.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(75, 30);
            this.btnReport.TabIndex = 11543;
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnBill
            // 
            this.btnBill.BackColor = System.Drawing.Color.White;
            this.btnBill.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBill.Enabled = false;
            this.btnBill.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBill.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnBill.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBill.Location = new System.Drawing.Point(576, 390);
            this.btnBill.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnBill.Name = "btnBill";
            this.btnBill.Size = new System.Drawing.Size(75, 30);
            this.btnBill.TabIndex = 11611;
            this.btnBill.UseVisualStyleBackColor = false;
            this.btnBill.Click += new System.EventHandler(this.btnBill_Click);
            // 
            // btnPayment
            // 
            this.btnPayment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPayment.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPayment.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnPayment.Location = new System.Drawing.Point(656, 390);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(75, 30);
            this.btnPayment.TabIndex = 11610;
            this.btnPayment.UseVisualStyleBackColor = true;
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.ForeColor = System.Drawing.Color.Black;
            this.lblTotalCount.Location = new System.Drawing.Point(10, 410);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(34, 15);
            this.lblTotalCount.TabIndex = 11612;
            this.lblTotalCount.Text = "Total";
            // 
            // cmbWard
            // 
            this.cmbWard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWard.FormattingEnabled = true;
            this.cmbWard.Items.AddRange(new object[] {
            "NA",
            "General",
            "Special Room",
            "Semi Special Room",
            "Private Room",
            "Casuality"});
            this.cmbWard.Location = new System.Drawing.Point(373, 291);
            this.cmbWard.Name = "cmbWard";
            this.cmbWard.Size = new System.Drawing.Size(145, 23);
            this.cmbWard.TabIndex = 11613;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(333, 295);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(38, 15);
            this.label19.TabIndex = 11612;
            this.label19.Text = "Ward";
            // 
            // txtSearchPatientGrid
            // 
            this.txtSearchPatientGrid.BackColor = System.Drawing.Color.White;
            this.txtSearchPatientGrid.Location = new System.Drawing.Point(186, 394);
            this.txtSearchPatientGrid.Name = "txtSearchPatientGrid";
            this.txtSearchPatientGrid.Size = new System.Drawing.Size(124, 23);
            this.txtSearchPatientGrid.TabIndex = 11614;
            this.txtSearchPatientGrid.TextChanged += new System.EventHandler(this.txtSearchPatientGrid_TextChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(99, 398);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(85, 15);
            this.label20.TabIndex = 11615;
            this.label20.Text = "Search Patient";
            // 
            // lblDischarge
            // 
            this.lblDischarge.BackColor = System.Drawing.Color.Lime;
            this.lblDischarge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDischarge.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDischarge.Location = new System.Drawing.Point(616, 678);
            this.lblDischarge.Name = "lblDischarge";
            this.lblDischarge.Size = new System.Drawing.Size(100, 15);
            this.lblDischarge.TabIndex = 11617;
            this.lblDischarge.Text = "DISCHARG";
            this.lblDischarge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAdmit
            // 
            this.lblAdmit.BackColor = System.Drawing.Color.Yellow;
            this.lblAdmit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAdmit.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmit.Location = new System.Drawing.Point(510, 678);
            this.lblAdmit.Name = "lblAdmit";
            this.lblAdmit.Size = new System.Drawing.Size(100, 15);
            this.lblAdmit.TabIndex = 11618;
            this.lblAdmit.Text = "ADMIT";
            this.lblAdmit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IPDNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1227, 698);
            this.ControlBox = false;
            this.Controls.Add(this.lblAdmit);
            this.Controls.Add(this.lblDischarge);
            this.Controls.Add(this.txtSearchPatientGrid);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.cmbWard);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.lblTotalCount);
            this.Controls.Add(this.btnBill);
            this.Controls.Add(this.btnPayment);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.gbIndoorRegister);
            this.Controls.Add(this.txtIpdId);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCasePaperNo);
            this.Controls.Add(this.lblCaseNumber);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpTime);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.btnAddProcedures);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.gbPatientDetails);
            this.Controls.Add(this.txtProcedures);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtpAdmitDate);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dtpAdmitTime);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "IPDNew";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.IPDNew_Load);
            this.gbPatientDetails.ResumeLayout(false);
            this.gbPatientDetails.PerformLayout();
            this.gbIndoorRegister.ResumeLayout(false);
            this.gbIndoorRegister.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox gbPatientDetails;
        private System.Windows.Forms.Button btnViewAll;
        private System.Windows.Forms.Button btnAddPatient;
        private System.Windows.Forms.TextBox txtSearchID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ListBox lbSearchPatient;
        private System.Windows.Forms.RichTextBox rtbPatient;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtPatientSearch;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtCasePaperNo;
        private System.Windows.Forms.Label lblCaseNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIpdId;
        private System.Windows.Forms.GroupBox gbIndoorRegister;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnAddClinicalDiagnosis;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpDischargeTime;
        private System.Windows.Forms.DateTimePicker dtpDischargeDate;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.DateTimePicker dtpAdmitTime;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpAdmitDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAddAdvice;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAdvice;
        private System.Windows.Forms.Button btnAddProcedures;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtProcedures;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnAddTreatment;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtTreatment;
        private System.Windows.Forms.ComboBox cmbPatientStatus;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Button btnBill;
        private System.Windows.Forms.Button btnPayment;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.ComboBox cmbWard;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtSearchPatientGrid;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Label lblDischarge;
        private System.Windows.Forms.Label lblAdmit;
    }
}