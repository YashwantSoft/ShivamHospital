namespace SEApplication
{
    partial class Prescription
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Prescription));
            this.btnGridClear = new System.Windows.Forms.Button();
            this.btnAddToList = new System.Windows.Forms.Button();
            this.dgvMedicine = new System.Windows.Forms.DataGridView();
            this.clmCheckBox = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.clmSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmNameOfMedicine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDrugSchedule = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDose = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSearchMedicine = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbDrugSchedule = new System.Windows.Forms.ComboBox();
            this.cmbDuration = new System.Windows.Forms.ComboBox();
            this.cmbRemark = new System.Windows.Forms.ComboBox();
            this.cbSelectAll = new System.Windows.Forms.CheckBox();
            this.lbNameOfMedicine = new System.Windows.Forms.ListBox();
            this.txtNameOfMedicine = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMedicineType = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnGridDelete = new System.Windows.Forms.Button();
            this.btnAddMedicine = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtProvisionalDiagnosis = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtAdvice = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cbEnglish = new System.Windows.Forms.CheckBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicine)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGridClear
            // 
            this.btnGridClear.BackColor = System.Drawing.Color.Blue;
            this.btnGridClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGridClear.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGridClear.ForeColor = System.Drawing.Color.White;
            this.btnGridClear.Location = new System.Drawing.Point(657, 184);
            this.btnGridClear.Name = "btnGridClear";
            this.btnGridClear.Size = new System.Drawing.Size(60, 23);
            this.btnGridClear.TabIndex = 6;
            this.btnGridClear.Text = "&Clear";
            this.btnGridClear.UseVisualStyleBackColor = false;
            this.btnGridClear.Click += new System.EventHandler(this.btnGridClear_Click);
            // 
            // btnAddToList
            // 
            this.btnAddToList.BackColor = System.Drawing.Color.Blue;
            this.btnAddToList.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddToList.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToList.ForeColor = System.Drawing.Color.White;
            this.btnAddToList.Location = new System.Drawing.Point(578, 184);
            this.btnAddToList.Name = "btnAddToList";
            this.btnAddToList.Size = new System.Drawing.Size(75, 23);
            this.btnAddToList.TabIndex = 5;
            this.btnAddToList.Text = "&Add to List";
            this.btnAddToList.UseVisualStyleBackColor = false;
            this.btnAddToList.Click += new System.EventHandler(this.btnAddToList_Click);
            // 
            // dgvMedicine
            // 
            this.dgvMedicine.AllowUserToAddRows = false;
            this.dgvMedicine.AllowUserToDeleteRows = false;
            this.dgvMedicine.AllowUserToResizeColumns = false;
            this.dgvMedicine.AllowUserToResizeRows = false;
            this.dgvMedicine.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvMedicine.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicine.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmCheckBox,
            this.clmSrNo,
            this.clmNameOfMedicine,
            this.clmDose,
            this.clmDrugSchedule,
            this.clmDuration,
            this.clmRemark,
            this.clmQty});
            this.dgvMedicine.Location = new System.Drawing.Point(9, 213);
            this.dgvMedicine.Name = "dgvMedicine";
            this.dgvMedicine.RowHeadersVisible = false;
            this.dgvMedicine.Size = new System.Drawing.Size(924, 277);
            this.dgvMedicine.TabIndex = 7;
            this.dgvMedicine.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedicine_CellDoubleClick);
            // 
            // clmCheckBox
            // 
            this.clmCheckBox.HeaderText = "";
            this.clmCheckBox.Name = "clmCheckBox";
            this.clmCheckBox.Width = 20;
            // 
            // clmSrNo
            // 
            this.clmSrNo.HeaderText = "Sr.No";
            this.clmSrNo.Name = "clmSrNo";
            this.clmSrNo.ReadOnly = true;
            this.clmSrNo.Width = 50;
            // 
            // clmNameOfMedicine
            // 
            this.clmNameOfMedicine.HeaderText = "Name of Medicine";
            this.clmNameOfMedicine.Name = "clmNameOfMedicine";
            this.clmNameOfMedicine.ReadOnly = true;
            this.clmNameOfMedicine.Width = 290;
            // 
            // clmDose
            // 
            this.clmDose.HeaderText = "Dose";
            this.clmDose.Name = "clmDose";
            this.clmDose.ReadOnly = true;
            // 
            // clmDrugSchedule
            // 
            this.clmDrugSchedule.HeaderText = "Drug Schedule";
            this.clmDrugSchedule.Name = "clmDrugSchedule";
            this.clmDrugSchedule.ReadOnly = true;
            this.clmDrugSchedule.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmDrugSchedule.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // clmDuration
            // 
            this.clmDuration.HeaderText = "Duration";
            this.clmDuration.Name = "clmDuration";
            this.clmDuration.ReadOnly = true;
            // 
            // clmRemark
            // 
            this.clmRemark.HeaderText = "Remark";
            this.clmRemark.Name = "clmRemark";
            this.clmRemark.ReadOnly = true;
            this.clmRemark.Width = 200;
            // 
            // clmQty
            // 
            this.clmQty.HeaderText = "Qty";
            this.clmQty.Name = "clmQty";
            this.clmQty.ReadOnly = true;
            this.clmQty.Width = 30;
            // 
            // txtDose
            // 
            this.txtDose.Enabled = false;
            this.txtDose.Location = new System.Drawing.Point(481, 82);
            this.txtDose.Name = "txtDose";
            this.txtDose.Size = new System.Drawing.Size(236, 23);
            this.txtDose.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(214, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 15);
            this.label4.TabIndex = 11139;
            this.label4.Text = "Duration";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(214, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 15);
            this.label3.TabIndex = 11138;
            this.label3.Text = "Drug Schedule";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(447, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 15);
            this.label2.TabIndex = 11137;
            this.label2.Text = "Dose";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(214, 37);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 15);
            this.label5.TabIndex = 11136;
            this.label5.Text = "Search Medicine";
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.Location = new System.Drawing.Point(322, 34);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.Size = new System.Drawing.Size(395, 23);
            this.txtSearchMedicine.TabIndex = 0;
            this.txtSearchMedicine.TextChanged += new System.EventHandler(this.txtSearchMedicine_TextChanged);
            this.txtSearchMedicine.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchMedicine_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(214, 157);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 15);
            this.label6.TabIndex = 11148;
            this.label6.Text = "Remark";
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
            "SOS",
            "Pain"});
            this.cmbDrugSchedule.Location = new System.Drawing.Point(322, 106);
            this.cmbDrugSchedule.Name = "cmbDrugSchedule";
            this.cmbDrugSchedule.Size = new System.Drawing.Size(262, 23);
            this.cmbDrugSchedule.TabIndex = 1;
            this.cmbDrugSchedule.SelectionChangeCommitted += new System.EventHandler(this.cmbDrugSchedule_SelectionChangeCommitted);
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
            "X 7 Days.",
            "X 10 Days.",
            "X 15 Days.",
            "X 3 weeks.",
            "X 1 month.",
            "X 1 1/2 month.",
            "X 2 months.",
            "X 3 months.",
            "X 6 months."});
            this.cmbDuration.Location = new System.Drawing.Point(322, 130);
            this.cmbDuration.Name = "cmbDuration";
            this.cmbDuration.Size = new System.Drawing.Size(262, 23);
            this.cmbDuration.TabIndex = 2;
            this.cmbDuration.SelectionChangeCommitted += new System.EventHandler(this.cmbDuration_SelectionChangeCommitted);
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
            "As and When Required"});
            this.cmbRemark.Location = new System.Drawing.Point(322, 154);
            this.cmbRemark.Name = "cmbRemark";
            this.cmbRemark.Size = new System.Drawing.Size(262, 23);
            this.cmbRemark.TabIndex = 3;
            // 
            // cbSelectAll
            // 
            this.cbSelectAll.AutoSize = true;
            this.cbSelectAll.Location = new System.Drawing.Point(13, 188);
            this.cbSelectAll.Name = "cbSelectAll";
            this.cbSelectAll.Size = new System.Drawing.Size(76, 19);
            this.cbSelectAll.TabIndex = 11158;
            this.cbSelectAll.Text = "Select All";
            this.cbSelectAll.UseVisualStyleBackColor = true;
            this.cbSelectAll.CheckedChanged += new System.EventHandler(this.cbSelectAll_CheckedChanged);
            // 
            // lbNameOfMedicine
            // 
            this.lbNameOfMedicine.FormattingEnabled = true;
            this.lbNameOfMedicine.ItemHeight = 15;
            this.lbNameOfMedicine.Location = new System.Drawing.Point(323, 58);
            this.lbNameOfMedicine.Name = "lbNameOfMedicine";
            this.lbNameOfMedicine.Size = new System.Drawing.Size(394, 124);
            this.lbNameOfMedicine.TabIndex = 1;
            this.lbNameOfMedicine.Visible = false;
            this.lbNameOfMedicine.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lbNameOfMedicine_KeyDown);
            this.lbNameOfMedicine.Click += new System.EventHandler(this.lbNameOfMedicine_Click);
            // 
            // txtNameOfMedicine
            // 
            this.txtNameOfMedicine.BackColor = System.Drawing.Color.White;
            this.txtNameOfMedicine.Location = new System.Drawing.Point(323, 58);
            this.txtNameOfMedicine.Name = "txtNameOfMedicine";
            this.txtNameOfMedicine.ReadOnly = true;
            this.txtNameOfMedicine.Size = new System.Drawing.Size(394, 23);
            this.txtNameOfMedicine.TabIndex = 11160;
            this.txtNameOfMedicine.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(214, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 15);
            this.label1.TabIndex = 11161;
            this.label1.Text = "Name of Medicine";
            // 
            // txtMedicineType
            // 
            this.txtMedicineType.BackColor = System.Drawing.Color.White;
            this.txtMedicineType.Location = new System.Drawing.Point(323, 82);
            this.txtMedicineType.Name = "txtMedicineType";
            this.txtMedicineType.ReadOnly = true;
            this.txtMedicineType.Size = new System.Drawing.Size(118, 23);
            this.txtMedicineType.TabIndex = 11163;
            this.txtMedicineType.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(214, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 15);
            this.label7.TabIndex = 11162;
            this.label7.Text = "Medicine Type";
            // 
            // btnGridDelete
            // 
            this.btnGridDelete.BackColor = System.Drawing.Color.Blue;
            this.btnGridDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGridDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGridDelete.ForeColor = System.Drawing.Color.White;
            this.btnGridDelete.Location = new System.Drawing.Point(91, 186);
            this.btnGridDelete.Name = "btnGridDelete";
            this.btnGridDelete.Size = new System.Drawing.Size(60, 23);
            this.btnGridDelete.TabIndex = 11164;
            this.btnGridDelete.Text = "&Delete";
            this.btnGridDelete.UseVisualStyleBackColor = false;
            this.btnGridDelete.Click += new System.EventHandler(this.btnGridDelete_Click);
            // 
            // btnAddMedicine
            // 
            this.btnAddMedicine.BackColor = System.Drawing.Color.Blue;
            this.btnAddMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddMedicine.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMedicine.ForeColor = System.Drawing.Color.White;
            this.btnAddMedicine.Location = new System.Drawing.Point(740, 37);
            this.btnAddMedicine.Name = "btnAddMedicine";
            this.btnAddMedicine.Size = new System.Drawing.Size(20, 20);
            this.btnAddMedicine.TabIndex = 11165;
            this.btnAddMedicine.Text = "+";
            this.btnAddMedicine.UseVisualStyleBackColor = false;
            this.btnAddMedicine.Click += new System.EventHandler(this.btnAddMedicine_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(943, 30);
            this.lblHeader.TabIndex = 11188;
            this.lblHeader.Text = "Prescription";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::SPApplication.Properties.Resources.Print1;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Location = new System.Drawing.Point(481, 546);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 30);
            this.btnPrint.TabIndex = 11189;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnExit.BackgroundImage")));
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(572, 546);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 11;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImage = global::SPApplication.Properties.Resources.ClearBlue;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(390, 546);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 9;
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::SPApplication.Properties.Resources.SaveBlue;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(296, 546);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 8;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtProvisionalDiagnosis
            // 
            this.txtProvisionalDiagnosis.Location = new System.Drawing.Point(147, 493);
            this.txtProvisionalDiagnosis.Name = "txtProvisionalDiagnosis";
            this.txtProvisionalDiagnosis.Size = new System.Drawing.Size(786, 23);
            this.txtProvisionalDiagnosis.TabIndex = 11190;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(16, 496);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(129, 15);
            this.label8.TabIndex = 11191;
            this.label8.Text = "Provisional Diagnosis";
            // 
            // txtAdvice
            // 
            this.txtAdvice.Location = new System.Drawing.Point(147, 518);
            this.txtAdvice.Name = "txtAdvice";
            this.txtAdvice.Size = new System.Drawing.Size(786, 23);
            this.txtAdvice.TabIndex = 11192;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(16, 522);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(43, 15);
            this.label9.TabIndex = 11193;
            this.label9.Text = "Advice";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(215, 181);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(26, 15);
            this.label11.TabIndex = 11196;
            this.label11.Text = "Qty";
            // 
            // cbEnglish
            // 
            this.cbEnglish.AutoSize = true;
            this.cbEnglish.Location = new System.Drawing.Point(147, 550);
            this.cbEnglish.Name = "cbEnglish";
            this.cbEnglish.Size = new System.Drawing.Size(79, 19);
            this.cbEnglish.TabIndex = 11197;
            this.cbEnglish.Text = "Is English";
            this.cbEnglish.UseVisualStyleBackColor = true;
            this.cbEnglish.CheckedChanged += new System.EventHandler(this.cbEnglish_CheckedChanged);
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(322, 178);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(119, 23);
            this.txtQty.TabIndex = 11198;
            // 
            // Prescription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(942, 581);
            this.ControlBox = false;
            this.Controls.Add(this.cbEnglish);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtAdvice);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtProvisionalDiagnosis);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.btnAddMedicine);
            this.Controls.Add(this.btnGridDelete);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbNameOfMedicine);
            this.Controls.Add(this.cbSelectAll);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cmbRemark);
            this.Controls.Add(this.cmbDuration);
            this.Controls.Add(this.cmbDrugSchedule);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtSearchMedicine);
            this.Controls.Add(this.btnGridClear);
            this.Controls.Add(this.btnAddToList);
            this.Controls.Add(this.dgvMedicine);
            this.Controls.Add(this.txtDose);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtNameOfMedicine);
            this.Controls.Add(this.txtMedicineType);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtQty);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Prescription";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Prescription_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGridClear;
        private System.Windows.Forms.Button btnAddToList;
        private System.Windows.Forms.DataGridView dgvMedicine;
        private System.Windows.Forms.TextBox txtDose;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSearchMedicine;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbDrugSchedule;
        private System.Windows.Forms.ComboBox cmbDuration;
        private System.Windows.Forms.ComboBox cmbRemark;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox cbSelectAll;
        private System.Windows.Forms.ListBox lbNameOfMedicine;
        private System.Windows.Forms.TextBox txtNameOfMedicine;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMedicineType;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnGridDelete;
        private System.Windows.Forms.Button btnAddMedicine;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox txtProvisionalDiagnosis;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtAdvice;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox cbEnglish;
        private System.Windows.Forms.DataGridViewCheckBoxColumn clmCheckBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmNameOfMedicine;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDose;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDrugSchedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRemark;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmQty;
        private System.Windows.Forms.TextBox txtQty;
    }
}