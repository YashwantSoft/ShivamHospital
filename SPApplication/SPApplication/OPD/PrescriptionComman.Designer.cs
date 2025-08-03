namespace SPApplication.OPD
{
    partial class PrescriptionComman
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbMedicine = new System.Windows.Forms.ListBox();
            this.txtCompositions = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cbPrescription = new System.Windows.Forms.CheckBox();
            this.lblMedicineCount = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.btnClearGrid = new System.Windows.Forms.Button();
            this.btnAddGrid = new System.Windows.Forms.Button();
            this.dgvMedicine = new System.Windows.Forms.DataGridView();
            this.clmCheckBox = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.clmSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmMedicineId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmNameOfMedicine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmCompositions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDrugSchedule = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmMedicineType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDelete = new System.Windows.Forms.DataGridViewLinkColumn();
            this.cmbRemark = new System.Windows.Forms.ComboBox();
            this.cmbDuration = new System.Windows.Forms.ComboBox();
            this.cmbDrugSchedule = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtDose = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMedicineType = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMedicine = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMedicineSearch = new System.Windows.Forms.TextBox();
            this.btnAddMedicine = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.gbSearchPatient = new System.Windows.Forms.GroupBox();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.lbSearchPatient = new System.Windows.Forms.ListBox();
            this.rtbPatient = new System.Windows.Forms.RichTextBox();
            this.txtPatientSearch = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtSearchID = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.btnAddPatient = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnPrescription = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.dtpFollowupDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAdvice = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicine)).BeginInit();
            this.gbSearchPatient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbMedicine
            // 
            this.lbMedicine.FormattingEnabled = true;
            this.lbMedicine.ItemHeight = 15;
            this.lbMedicine.Location = new System.Drawing.Point(621, 90);
            this.lbMedicine.Name = "lbMedicine";
            this.lbMedicine.Size = new System.Drawing.Size(417, 139);
            this.lbMedicine.TabIndex = 11571;
            this.lbMedicine.Visible = false;
            // 
            // txtCompositions
            // 
            this.txtCompositions.BackColor = System.Drawing.Color.White;
            this.txtCompositions.Location = new System.Drawing.Point(621, 138);
            this.txtCompositions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCompositions.Name = "txtCompositions";
            this.txtCompositions.ReadOnly = true;
            this.txtCompositions.Size = new System.Drawing.Size(266, 23);
            this.txtCompositions.TabIndex = 11590;
            this.txtCompositions.TabStop = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(508, 141);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(82, 15);
            this.label14.TabIndex = 11591;
            this.label14.Text = "Compositions";
            // 
            // cbPrescription
            // 
            this.cbPrescription.AutoSize = true;
            this.cbPrescription.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPrescription.Location = new System.Drawing.Point(512, 44);
            this.cbPrescription.Name = "cbPrescription";
            this.cbPrescription.Size = new System.Drawing.Size(97, 21);
            this.cbPrescription.TabIndex = 11567;
            this.cbPrescription.TabStop = false;
            this.cbPrescription.Text = "RX in English";
            this.cbPrescription.UseVisualStyleBackColor = true;
            // 
            // lblMedicineCount
            // 
            this.lblMedicineCount.AutoSize = true;
            this.lblMedicineCount.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicineCount.ForeColor = System.Drawing.Color.Black;
            this.lblMedicineCount.Location = new System.Drawing.Point(507, 243);
            this.lblMedicineCount.Name = "lblMedicineCount";
            this.lblMedicineCount.Size = new System.Drawing.Size(12, 17);
            this.lblMedicineCount.TabIndex = 11589;
            this.lblMedicineCount.Text = ":";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(793, 213);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(28, 15);
            this.label13.TabIndex = 11588;
            this.label13.Text = "Qty.";
            // 
            // txtQty
            // 
            this.txtQty.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtQty.Location = new System.Drawing.Point(837, 210);
            this.txtQty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(50, 23);
            this.txtQty.TabIndex = 11575;
            // 
            // btnClearGrid
            // 
            this.btnClearGrid.BackColor = System.Drawing.Color.Blue;
            this.btnClearGrid.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClearGrid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearGrid.ForeColor = System.Drawing.Color.White;
            this.btnClearGrid.Location = new System.Drawing.Point(830, 236);
            this.btnClearGrid.Name = "btnClearGrid";
            this.btnClearGrid.Size = new System.Drawing.Size(55, 22);
            this.btnClearGrid.TabIndex = 11577;
            this.btnClearGrid.Text = "&Clear";
            this.btnClearGrid.UseVisualStyleBackColor = false;
            // 
            // btnAddGrid
            // 
            this.btnAddGrid.BackColor = System.Drawing.Color.Blue;
            this.btnAddGrid.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddGrid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddGrid.ForeColor = System.Drawing.Color.White;
            this.btnAddGrid.Location = new System.Drawing.Point(771, 236);
            this.btnAddGrid.Name = "btnAddGrid";
            this.btnAddGrid.Size = new System.Drawing.Size(55, 22);
            this.btnAddGrid.TabIndex = 11576;
            this.btnAddGrid.Text = "&Add";
            this.btnAddGrid.UseVisualStyleBackColor = false;
            // 
            // dgvMedicine
            // 
            this.dgvMedicine.AllowUserToAddRows = false;
            this.dgvMedicine.AllowUserToDeleteRows = false;
            this.dgvMedicine.AllowUserToResizeColumns = false;
            this.dgvMedicine.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedicine.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMedicine.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvMedicine.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicine.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmCheckBox,
            this.clmSrNo,
            this.clmMedicineId,
            this.clmNameOfMedicine,
            this.clmCompositions,
            this.clmDose,
            this.clmDrugSchedule,
            this.clmRemark,
            this.clmDuration,
            this.clmQty,
            this.clmMedicineType,
            this.clmDelete});
            this.dgvMedicine.Location = new System.Drawing.Point(504, 264);
            this.dgvMedicine.Name = "dgvMedicine";
            this.dgvMedicine.RowHeadersVisible = false;
            this.dgvMedicine.RowHeadersWidth = 51;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedicine.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvMedicine.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedicine.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicine.Size = new System.Drawing.Size(534, 173);
            this.dgvMedicine.TabIndex = 11587;
            this.dgvMedicine.TabStop = false;
            // 
            // clmCheckBox
            // 
            this.clmCheckBox.HeaderText = "";
            this.clmCheckBox.MinimumWidth = 6;
            this.clmCheckBox.Name = "clmCheckBox";
            this.clmCheckBox.Visible = false;
            this.clmCheckBox.Width = 20;
            // 
            // clmSrNo
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmSrNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.clmSrNo.HeaderText = "No";
            this.clmSrNo.MinimumWidth = 6;
            this.clmSrNo.Name = "clmSrNo";
            this.clmSrNo.ReadOnly = true;
            this.clmSrNo.Width = 35;
            // 
            // clmMedicineId
            // 
            this.clmMedicineId.HeaderText = "MedicineId";
            this.clmMedicineId.MinimumWidth = 6;
            this.clmMedicineId.Name = "clmMedicineId";
            this.clmMedicineId.ReadOnly = true;
            this.clmMedicineId.Visible = false;
            this.clmMedicineId.Width = 125;
            // 
            // clmNameOfMedicine
            // 
            this.clmNameOfMedicine.HeaderText = "Medicine";
            this.clmNameOfMedicine.MinimumWidth = 6;
            this.clmNameOfMedicine.Name = "clmNameOfMedicine";
            this.clmNameOfMedicine.ReadOnly = true;
            this.clmNameOfMedicine.Width = 120;
            // 
            // clmCompositions
            // 
            this.clmCompositions.HeaderText = "Compositions";
            this.clmCompositions.Name = "clmCompositions";
            this.clmCompositions.ReadOnly = true;
            this.clmCompositions.Visible = false;
            // 
            // clmDose
            // 
            this.clmDose.HeaderText = "Dose";
            this.clmDose.MinimumWidth = 6;
            this.clmDose.Name = "clmDose";
            this.clmDose.ReadOnly = true;
            this.clmDose.Visible = false;
            this.clmDose.Width = 125;
            // 
            // clmDrugSchedule
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmDrugSchedule.DefaultCellStyle = dataGridViewCellStyle3;
            this.clmDrugSchedule.HeaderText = "Schedule";
            this.clmDrugSchedule.MinimumWidth = 6;
            this.clmDrugSchedule.Name = "clmDrugSchedule";
            this.clmDrugSchedule.ReadOnly = true;
            this.clmDrugSchedule.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmDrugSchedule.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.clmDrugSchedule.Width = 75;
            // 
            // clmRemark
            // 
            this.clmRemark.HeaderText = "Remark";
            this.clmRemark.MinimumWidth = 6;
            this.clmRemark.Name = "clmRemark";
            this.clmRemark.ReadOnly = true;
            // 
            // clmDuration
            // 
            this.clmDuration.HeaderText = "Duration";
            this.clmDuration.MinimumWidth = 6;
            this.clmDuration.Name = "clmDuration";
            this.clmDuration.ReadOnly = true;
            this.clmDuration.Width = 75;
            // 
            // clmQty
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmQty.DefaultCellStyle = dataGridViewCellStyle4;
            this.clmQty.HeaderText = "Qty";
            this.clmQty.MinimumWidth = 6;
            this.clmQty.Name = "clmQty";
            this.clmQty.ReadOnly = true;
            this.clmQty.Width = 40;
            // 
            // clmMedicineType
            // 
            this.clmMedicineType.HeaderText = "Medicine Type";
            this.clmMedicineType.Name = "clmMedicineType";
            this.clmMedicineType.ReadOnly = true;
            this.clmMedicineType.Visible = false;
            // 
            // clmDelete
            // 
            this.clmDelete.HeaderText = "Delete";
            this.clmDelete.Name = "clmDelete";
            this.clmDelete.Width = 60;
            // 
            // cmbRemark
            // 
            this.cmbRemark.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRemark.FormattingEnabled = true;
            this.cmbRemark.Items.AddRange(new object[] {
            "After Breakfast",
            "After Food",
            "After Dinner",
            "After Lunch",
            "Before Breakfast",
            "Before Food",
            "Before Dinner",
            "Before Lunch",
            "On Empty Stomach",
            "One Hour Before Food",
            "One Hour Before Sleep",
            "15 min Before Food",
            "As and When Required",
            "Daily"});
            this.cmbRemark.Location = new System.Drawing.Point(621, 186);
            this.cmbRemark.Name = "cmbRemark";
            this.cmbRemark.Size = new System.Drawing.Size(266, 23);
            this.cmbRemark.TabIndex = 11573;
            // 
            // cmbDuration
            // 
            this.cmbDuration.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDuration.FormattingEnabled = true;
            this.cmbDuration.Items.AddRange(new object[] {
            "X 1 Day.",
            "X 2 Days.",
            "X 3 Days.",
            "X 5 Days.",
            "X 6 Days.",
            "X 7 Days.",
            "X 8 Days.",
            "X 10 Days.",
            "X 15 Days.",
            "X 3 weeks.",
            "X 1 month."});
            this.cmbDuration.Location = new System.Drawing.Point(621, 210);
            this.cmbDuration.Name = "cmbDuration";
            this.cmbDuration.Size = new System.Drawing.Size(159, 23);
            this.cmbDuration.TabIndex = 11574;
            // 
            // cmbDrugSchedule
            // 
            this.cmbDrugSchedule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDrugSchedule.FormattingEnabled = true;
            this.cmbDrugSchedule.Items.AddRange(new object[] {
            "1-0-0",
            "1-0-1",
            "1-1-1",
            "1-1-0",
            "0-0-1",
            "0-1-0",
            "1-1-1-1",
            "1-1-1-1-1",
            "1/2-1/2-1/2",
            "1/2-0-1/2",
            "0-1/2-0",
            "0-0-1/2",
            "1/2-0-0",
            "SOS",
            "Pain",
            "Daily"});
            this.cmbDrugSchedule.Location = new System.Drawing.Point(621, 162);
            this.cmbDrugSchedule.Name = "cmbDrugSchedule";
            this.cmbDrugSchedule.Size = new System.Drawing.Size(266, 23);
            this.cmbDrugSchedule.TabIndex = 11572;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(508, 189);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 15);
            this.label10.TabIndex = 11586;
            this.label10.Text = "Remark";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(508, 213);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(55, 15);
            this.label11.TabIndex = 11585;
            this.label11.Text = "Duration";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(508, 165);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(56, 15);
            this.label12.TabIndex = 11584;
            this.label12.Text = "Schedule";
            // 
            // txtDose
            // 
            this.txtDose.BackColor = System.Drawing.Color.White;
            this.txtDose.Location = new System.Drawing.Point(796, 114);
            this.txtDose.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDose.Name = "txtDose";
            this.txtDose.ReadOnly = true;
            this.txtDose.Size = new System.Drawing.Size(91, 23);
            this.txtDose.TabIndex = 11583;
            this.txtDose.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(755, 117);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(34, 15);
            this.label9.TabIndex = 11582;
            this.label9.Text = "Dose";
            // 
            // txtMedicineType
            // 
            this.txtMedicineType.BackColor = System.Drawing.Color.White;
            this.txtMedicineType.Location = new System.Drawing.Point(621, 114);
            this.txtMedicineType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMedicineType.Name = "txtMedicineType";
            this.txtMedicineType.ReadOnly = true;
            this.txtMedicineType.Size = new System.Drawing.Size(109, 23);
            this.txtMedicineType.TabIndex = 11569;
            this.txtMedicineType.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(508, 117);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 15);
            this.label8.TabIndex = 11581;
            this.label8.Text = "Medicine Type";
            // 
            // txtMedicine
            // 
            this.txtMedicine.BackColor = System.Drawing.Color.White;
            this.txtMedicine.Location = new System.Drawing.Point(621, 90);
            this.txtMedicine.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMedicine.Name = "txtMedicine";
            this.txtMedicine.ReadOnly = true;
            this.txtMedicine.Size = new System.Drawing.Size(266, 23);
            this.txtMedicine.TabIndex = 11568;
            this.txtMedicine.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(508, 93);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 15);
            this.label7.TabIndex = 11580;
            this.label7.Text = "Medicine";
            // 
            // txtMedicineSearch
            // 
            this.txtMedicineSearch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedicineSearch.Location = new System.Drawing.Point(621, 66);
            this.txtMedicineSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMedicineSearch.Name = "txtMedicineSearch";
            this.txtMedicineSearch.Size = new System.Drawing.Size(391, 23);
            this.txtMedicineSearch.TabIndex = 11570;
            // 
            // btnAddMedicine
            // 
            this.btnAddMedicine.BackColor = System.Drawing.Color.Blue;
            this.btnAddMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddMedicine.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMedicine.ForeColor = System.Drawing.Color.White;
            this.btnAddMedicine.Location = new System.Drawing.Point(633, 172);
            this.btnAddMedicine.Name = "btnAddMedicine";
            this.btnAddMedicine.Size = new System.Drawing.Size(20, 20);
            this.btnAddMedicine.TabIndex = 11579;
            this.btnAddMedicine.Text = "+";
            this.btnAddMedicine.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(508, 69);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 15);
            this.label6.TabIndex = 11578;
            this.label6.Text = "Search Medicine";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(46, 34);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(98, 23);
            this.dtpDate.TabIndex = 11604;
            this.dtpDate.TabStop = false;
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDateTime.Location = new System.Drawing.Point(12, 37);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(32, 15);
            this.lblDateTime.TabIndex = 11603;
            this.lblDateTime.Text = "Date";
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(1115, 30);
            this.lblHeader.TabIndex = 11602;
            this.lblHeader.Text = "Prescription";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbSearchPatient
            // 
            this.gbSearchPatient.Controls.Add(this.btnViewAll);
            this.gbSearchPatient.Controls.Add(this.lbSearchPatient);
            this.gbSearchPatient.Controls.Add(this.rtbPatient);
            this.gbSearchPatient.Controls.Add(this.txtPatientSearch);
            this.gbSearchPatient.Controls.Add(this.label25);
            this.gbSearchPatient.Controls.Add(this.txtSearchID);
            this.gbSearchPatient.Controls.Add(this.label27);
            this.gbSearchPatient.Controls.Add(this.btnAddPatient);
            this.gbSearchPatient.Location = new System.Drawing.Point(12, 64);
            this.gbSearchPatient.Name = "gbSearchPatient";
            this.gbSearchPatient.Size = new System.Drawing.Size(465, 291);
            this.gbSearchPatient.TabIndex = 11605;
            this.gbSearchPatient.TabStop = false;
            this.gbSearchPatient.Text = "Search or New Patient";
            // 
            // btnViewAll
            // 
            this.btnViewAll.BackColor = System.Drawing.Color.White;
            this.btnViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAll.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewAll.ForeColor = System.Drawing.Color.Black;
            this.btnViewAll.Location = new System.Drawing.Point(377, 14);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(37, 22);
            this.btnViewAll.TabIndex = 11540;
            this.btnViewAll.TabStop = false;
            this.btnViewAll.Text = "All";
            this.btnViewAll.UseVisualStyleBackColor = false;
            // 
            // lbSearchPatient
            // 
            this.lbSearchPatient.FormattingEnabled = true;
            this.lbSearchPatient.ItemHeight = 15;
            this.lbSearchPatient.Location = new System.Drawing.Point(4, 40);
            this.lbSearchPatient.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lbSearchPatient.Name = "lbSearchPatient";
            this.lbSearchPatient.Size = new System.Drawing.Size(455, 244);
            this.lbSearchPatient.TabIndex = 1;
            this.lbSearchPatient.Visible = false;
            // 
            // rtbPatient
            // 
            this.rtbPatient.BackColor = System.Drawing.Color.White;
            this.rtbPatient.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbPatient.Location = new System.Drawing.Point(4, 40);
            this.rtbPatient.Name = "rtbPatient";
            this.rtbPatient.ReadOnly = true;
            this.rtbPatient.Size = new System.Drawing.Size(455, 208);
            this.rtbPatient.TabIndex = 11540;
            this.rtbPatient.TabStop = false;
            this.rtbPatient.Text = "";
            // 
            // txtPatientSearch
            // 
            this.txtPatientSearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPatientSearch.Location = new System.Drawing.Point(86, 16);
            this.txtPatientSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPatientSearch.Name = "txtPatientSearch";
            this.txtPatientSearch.Size = new System.Drawing.Size(127, 23);
            this.txtPatientSearch.TabIndex = 0;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(3, 20);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(85, 15);
            this.label25.TabIndex = 11339;
            this.label25.Text = "Search Patient";
            // 
            // txtSearchID
            // 
            this.txtSearchID.Location = new System.Drawing.Point(236, 16);
            this.txtSearchID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchID.Name = "txtSearchID";
            this.txtSearchID.Size = new System.Drawing.Size(38, 23);
            this.txtSearchID.TabIndex = 2;
            this.txtSearchID.TabStop = false;
            this.txtSearchID.TextChanged += new System.EventHandler(this.txtSearchID_TextChanged);
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(215, 19);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(19, 15);
            this.label27.TabIndex = 11446;
            this.label27.Text = "ID";
            // 
            // btnAddPatient
            // 
            this.btnAddPatient.BackColor = System.Drawing.Color.White;
            this.btnAddPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPatient.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPatient.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddPatient.Location = new System.Drawing.Point(417, 14);
            this.btnAddPatient.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(42, 22);
            this.btnAddPatient.TabIndex = 11242;
            this.btnAddPatient.TabStop = false;
            this.btnAddPatient.Text = "NEW";
            this.btnAddPatient.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Blue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1018, 66);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(20, 20);
            this.button1.TabIndex = 11606;
            this.button1.Text = "+";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnPrescription
            // 
            this.btnPrescription.BackColor = System.Drawing.Color.White;
            this.btnPrescription.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrescription.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrescription.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPrescription.Location = new System.Drawing.Point(418, 442);
            this.btnPrescription.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPrescription.Name = "btnPrescription";
            this.btnPrescription.Size = new System.Drawing.Size(75, 30);
            this.btnPrescription.TabIndex = 11612;
            this.btnPrescription.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 477);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1043, 144);
            this.dataGridView1.TabIndex = 11611;
            this.dataGridView1.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(339, 442);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 11607;
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.Enabled = false;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(576, 442);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 11609;
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(497, 442);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11608;
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.btnExit.Location = new System.Drawing.Point(655, 442);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 11610;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // dtpFollowupDate
            // 
            this.dtpFollowupDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFollowupDate.Location = new System.Drawing.Point(110, 423);
            this.dtpFollowupDate.Name = "dtpFollowupDate";
            this.dtpFollowupDate.Size = new System.Drawing.Size(92, 23);
            this.dtpFollowupDate.TabIndex = 11616;
            this.dtpFollowupDate.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 427);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 15);
            this.label2.TabIndex = 11615;
            this.label2.Text = "Followup Date";
            // 
            // txtAdvice
            // 
            this.txtAdvice.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdvice.Location = new System.Drawing.Point(110, 359);
            this.txtAdvice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAdvice.Multiline = true;
            this.txtAdvice.Name = "txtAdvice";
            this.txtAdvice.Size = new System.Drawing.Size(367, 63);
            this.txtAdvice.TabIndex = 11613;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 362);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 15);
            this.label1.TabIndex = 11614;
            this.label1.Text = "Advice";
            // 
            // PrescriptionComman
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 632);
            this.ControlBox = false;
            this.Controls.Add(this.dtpFollowupDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtAdvice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnPrescription);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.gbSearchPatient);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDateTime);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lbMedicine);
            this.Controls.Add(this.txtCompositions);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.cbPrescription);
            this.Controls.Add(this.lblMedicineCount);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.btnClearGrid);
            this.Controls.Add(this.btnAddGrid);
            this.Controls.Add(this.dgvMedicine);
            this.Controls.Add(this.cmbRemark);
            this.Controls.Add(this.cmbDuration);
            this.Controls.Add(this.cmbDrugSchedule);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtDose);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtMedicineType);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtMedicine);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtMedicineSearch);
            this.Controls.Add(this.btnAddMedicine);
            this.Controls.Add(this.label6);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "PrescriptionComman";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.PrescriptionComman_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicine)).EndInit();
            this.gbSearchPatient.ResumeLayout(false);
            this.gbSearchPatient.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbMedicine;
        private System.Windows.Forms.TextBox txtCompositions;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.CheckBox cbPrescription;
        private System.Windows.Forms.Label lblMedicineCount;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Button btnClearGrid;
        private System.Windows.Forms.Button btnAddGrid;
        private System.Windows.Forms.DataGridView dgvMedicine;
        private System.Windows.Forms.DataGridViewCheckBoxColumn clmCheckBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmMedicineId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmNameOfMedicine;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmCompositions;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDose;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDrugSchedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRemark;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmMedicineType;
        private System.Windows.Forms.DataGridViewLinkColumn clmDelete;
        private System.Windows.Forms.ComboBox cmbRemark;
        private System.Windows.Forms.ComboBox cmbDuration;
        private System.Windows.Forms.ComboBox cmbDrugSchedule;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtDose;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMedicineType;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMedicine;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMedicineSearch;
        private System.Windows.Forms.Button btnAddMedicine;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox gbSearchPatient;
        private System.Windows.Forms.Button btnViewAll;
        private System.Windows.Forms.ListBox lbSearchPatient;
        private System.Windows.Forms.RichTextBox rtbPatient;
        private System.Windows.Forms.TextBox txtPatientSearch;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtSearchID;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Button btnAddPatient;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnPrescription;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DateTimePicker dtpFollowupDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAdvice;
        private System.Windows.Forms.Label label1;
    }
}