namespace SPApplication.OPD
{
    partial class Payment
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
            this.gbChequeDetails = new System.Windows.Forms.GroupBox();
            this.txtAccountNoParty = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.txtBankParty = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.btnAddBank = new System.Windows.Forms.Button();
            this.dtpTransactionDate = new System.Windows.Forms.DateTimePicker();
            this.cmbBankName = new System.Windows.Forms.ComboBox();
            this.lblChequeDate = new System.Windows.Forms.Label();
            this.txtChequeNo = new System.Windows.Forms.TextBox();
            this.lblChequeNo = new System.Windows.Forms.Label();
            this.txtAccountNo = new System.Windows.Forms.TextBox();
            this.lblAccountNo = new System.Windows.Forms.Label();
            this.lblBankName = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblCTotalPaidAmount = new System.Windows.Forms.Label();
            this.gbAmountDetails = new System.Windows.Forms.GroupBox();
            this.txtNaration = new System.Windows.Forms.TextBox();
            this.txtDueAmount = new System.Windows.Forms.TextBox();
            this.lblCPaidAmount = new System.Windows.Forms.Label();
            this.lblPaymentMode = new System.Windows.Forms.Label();
            this.lblCDueAmount = new System.Windows.Forms.Label();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtPaidAmount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblBalanceAmount = new System.Windows.Forms.Label();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.gbDetails = new System.Windows.Forms.GroupBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblOPDNo = new System.Windows.Forms.Label();
            this.rtbPatientInfo = new System.Windows.Forms.RichTextBox();
            this.gbChequeDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbAmountDetails.SuspendLayout();
            this.gbDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbChequeDetails
            // 
            this.gbChequeDetails.Controls.Add(this.txtAccountNoParty);
            this.gbChequeDetails.Controls.Add(this.label30);
            this.gbChequeDetails.Controls.Add(this.txtBankParty);
            this.gbChequeDetails.Controls.Add(this.label27);
            this.gbChequeDetails.Controls.Add(this.btnAddBank);
            this.gbChequeDetails.Controls.Add(this.dtpTransactionDate);
            this.gbChequeDetails.Controls.Add(this.cmbBankName);
            this.gbChequeDetails.Controls.Add(this.lblChequeDate);
            this.gbChequeDetails.Controls.Add(this.txtChequeNo);
            this.gbChequeDetails.Controls.Add(this.lblChequeNo);
            this.gbChequeDetails.Controls.Add(this.txtAccountNo);
            this.gbChequeDetails.Controls.Add(this.lblAccountNo);
            this.gbChequeDetails.Controls.Add(this.lblBankName);
            this.gbChequeDetails.Location = new System.Drawing.Point(572, 255);
            this.gbChequeDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gbChequeDetails.Name = "gbChequeDetails";
            this.gbChequeDetails.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gbChequeDetails.Size = new System.Drawing.Size(433, 170);
            this.gbChequeDetails.TabIndex = 11377;
            this.gbChequeDetails.TabStop = false;
            this.gbChequeDetails.Text = "Cheque Details";
            this.gbChequeDetails.Visible = false;
            // 
            // txtAccountNoParty
            // 
            this.txtAccountNoParty.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtAccountNoParty.Location = new System.Drawing.Point(102, 137);
            this.txtAccountNoParty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAccountNoParty.Name = "txtAccountNoParty";
            this.txtAccountNoParty.Size = new System.Drawing.Size(294, 23);
            this.txtAccountNoParty.TabIndex = 76;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(12, 140);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(71, 15);
            this.label30.TabIndex = 77;
            this.label30.Text = "Account no.";
            // 
            // txtBankParty
            // 
            this.txtBankParty.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtBankParty.Location = new System.Drawing.Point(102, 113);
            this.txtBankParty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBankParty.Name = "txtBankParty";
            this.txtBankParty.Size = new System.Drawing.Size(294, 23);
            this.txtBankParty.TabIndex = 74;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(12, 116);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(75, 15);
            this.label27.TabIndex = 75;
            this.label27.Text = "Party\'s Bank";
            // 
            // btnAddBank
            // 
            this.btnAddBank.BackColor = System.Drawing.Color.Blue;
            this.btnAddBank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBank.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBank.ForeColor = System.Drawing.Color.White;
            this.btnAddBank.Location = new System.Drawing.Point(402, 20);
            this.btnAddBank.Name = "btnAddBank";
            this.btnAddBank.Size = new System.Drawing.Size(20, 20);
            this.btnAddBank.TabIndex = 73;
            this.btnAddBank.Text = "+";
            this.btnAddBank.UseVisualStyleBackColor = false;
            this.btnAddBank.Click += new System.EventHandler(this.btnAddBank_Click);
            // 
            // dtpTransactionDate
            // 
            this.dtpTransactionDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTransactionDate.Location = new System.Drawing.Point(102, 65);
            this.dtpTransactionDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpTransactionDate.Name = "dtpTransactionDate";
            this.dtpTransactionDate.Size = new System.Drawing.Size(294, 23);
            this.dtpTransactionDate.TabIndex = 8;
            // 
            // cmbBankName
            // 
            this.cmbBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBankName.FormattingEnabled = true;
            this.cmbBankName.Location = new System.Drawing.Point(102, 17);
            this.cmbBankName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbBankName.Name = "cmbBankName";
            this.cmbBankName.Size = new System.Drawing.Size(294, 23);
            this.cmbBankName.TabIndex = 7;
            // 
            // lblChequeDate
            // 
            this.lblChequeDate.AutoSize = true;
            this.lblChequeDate.Location = new System.Drawing.Point(12, 69);
            this.lblChequeDate.Name = "lblChequeDate";
            this.lblChequeDate.Size = new System.Drawing.Size(47, 15);
            this.lblChequeDate.TabIndex = 30;
            this.lblChequeDate.Text = "Tr. Date";
            // 
            // txtChequeNo
            // 
            this.txtChequeNo.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtChequeNo.Location = new System.Drawing.Point(102, 89);
            this.txtChequeNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtChequeNo.Name = "txtChequeNo";
            this.txtChequeNo.Size = new System.Drawing.Size(294, 23);
            this.txtChequeNo.TabIndex = 9;
            // 
            // lblChequeNo
            // 
            this.lblChequeNo.AutoSize = true;
            this.lblChequeNo.Location = new System.Drawing.Point(12, 92);
            this.lblChequeNo.Name = "lblChequeNo";
            this.lblChequeNo.Size = new System.Drawing.Size(68, 15);
            this.lblChequeNo.TabIndex = 28;
            this.lblChequeNo.Text = "Cheque No.";
            // 
            // txtAccountNo
            // 
            this.txtAccountNo.BackColor = System.Drawing.Color.White;
            this.txtAccountNo.Location = new System.Drawing.Point(102, 41);
            this.txtAccountNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAccountNo.Name = "txtAccountNo";
            this.txtAccountNo.ReadOnly = true;
            this.txtAccountNo.Size = new System.Drawing.Size(294, 23);
            this.txtAccountNo.TabIndex = 27;
            this.txtAccountNo.TabStop = false;
            // 
            // lblAccountNo
            // 
            this.lblAccountNo.AutoSize = true;
            this.lblAccountNo.Location = new System.Drawing.Point(12, 46);
            this.lblAccountNo.Name = "lblAccountNo";
            this.lblAccountNo.Size = new System.Drawing.Size(72, 15);
            this.lblAccountNo.TabIndex = 26;
            this.lblAccountNo.Text = "Account No.";
            // 
            // lblBankName
            // 
            this.lblBankName.AutoSize = true;
            this.lblBankName.Location = new System.Drawing.Point(12, 23);
            this.lblBankName.Name = "lblBankName";
            this.lblBankName.Size = new System.Drawing.Size(68, 15);
            this.lblBankName.TabIndex = 24;
            this.lblBankName.Text = "Bank Name";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.SystemColors.Info;
            this.dataGridView1.Location = new System.Drawing.Point(12, 466);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(993, 144);
            this.dataGridView1.TabIndex = 11376;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // lblCTotalPaidAmount
            // 
            this.lblCTotalPaidAmount.AutoSize = true;
            this.lblCTotalPaidAmount.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCTotalPaidAmount.Location = new System.Drawing.Point(983, 624);
            this.lblCTotalPaidAmount.Name = "lblCTotalPaidAmount";
            this.lblCTotalPaidAmount.Size = new System.Drawing.Size(17, 19);
            this.lblCTotalPaidAmount.TabIndex = 11375;
            this.lblCTotalPaidAmount.Text = "C";
            // 
            // gbAmountDetails
            // 
            this.gbAmountDetails.Controls.Add(this.txtNaration);
            this.gbAmountDetails.Controls.Add(this.txtDueAmount);
            this.gbAmountDetails.Controls.Add(this.lblCPaidAmount);
            this.gbAmountDetails.Controls.Add(this.lblPaymentMode);
            this.gbAmountDetails.Controls.Add(this.lblCDueAmount);
            this.gbAmountDetails.Controls.Add(this.cmbPaymentMode);
            this.gbAmountDetails.Controls.Add(this.lblAmount);
            this.gbAmountDetails.Controls.Add(this.txtPaidAmount);
            this.gbAmountDetails.Controls.Add(this.label2);
            this.gbAmountDetails.Controls.Add(this.lblBalanceAmount);
            this.gbAmountDetails.Location = new System.Drawing.Point(12, 255);
            this.gbAmountDetails.Name = "gbAmountDetails";
            this.gbAmountDetails.Size = new System.Drawing.Size(554, 170);
            this.gbAmountDetails.TabIndex = 11366;
            this.gbAmountDetails.TabStop = false;
            this.gbAmountDetails.Text = "Amount Details";
            this.gbAmountDetails.Visible = false;
            // 
            // txtNaration
            // 
            this.txtNaration.Location = new System.Drawing.Point(115, 91);
            this.txtNaration.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNaration.Multiline = true;
            this.txtNaration.Name = "txtNaration";
            this.txtNaration.Size = new System.Drawing.Size(407, 72);
            this.txtNaration.TabIndex = 6;
            // 
            // txtDueAmount
            // 
            this.txtDueAmount.BackColor = System.Drawing.Color.Chartreuse;
            this.txtDueAmount.Location = new System.Drawing.Point(115, 19);
            this.txtDueAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDueAmount.Name = "txtDueAmount";
            this.txtDueAmount.ReadOnly = true;
            this.txtDueAmount.Size = new System.Drawing.Size(153, 23);
            this.txtDueAmount.TabIndex = 14;
            this.txtDueAmount.TabStop = false;
            this.txtDueAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCPaidAmount
            // 
            this.lblCPaidAmount.AutoSize = true;
            this.lblCPaidAmount.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPaidAmount.Location = new System.Drawing.Point(270, 44);
            this.lblCPaidAmount.Name = "lblCPaidAmount";
            this.lblCPaidAmount.Size = new System.Drawing.Size(17, 19);
            this.lblCPaidAmount.TabIndex = 11358;
            this.lblCPaidAmount.Text = "C";
            // 
            // lblPaymentMode
            // 
            this.lblPaymentMode.AutoSize = true;
            this.lblPaymentMode.Location = new System.Drawing.Point(11, 71);
            this.lblPaymentMode.Name = "lblPaymentMode";
            this.lblPaymentMode.Size = new System.Drawing.Size(88, 15);
            this.lblPaymentMode.TabIndex = 3;
            this.lblPaymentMode.Text = "Payment Mode";
            // 
            // lblCDueAmount
            // 
            this.lblCDueAmount.AutoSize = true;
            this.lblCDueAmount.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCDueAmount.Location = new System.Drawing.Point(270, 21);
            this.lblCDueAmount.Name = "lblCDueAmount";
            this.lblCDueAmount.Size = new System.Drawing.Size(17, 19);
            this.lblCDueAmount.TabIndex = 11357;
            this.lblCDueAmount.Text = "C";
            // 
            // cmbPaymentMode
            // 
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMode.FormattingEnabled = true;
            this.cmbPaymentMode.Location = new System.Drawing.Point(115, 67);
            this.cmbPaymentMode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.Size = new System.Drawing.Size(153, 23);
            this.cmbPaymentMode.TabIndex = 5;
            this.cmbPaymentMode.SelectionChangeCommitted += new System.EventHandler(this.cmbPaymentMode_SelectionChangeCommitted);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(11, 47);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(77, 15);
            this.lblAmount.TabIndex = 9;
            this.lblAmount.Text = "Paid Amount";
            // 
            // txtPaidAmount
            // 
            this.txtPaidAmount.Location = new System.Drawing.Point(115, 43);
            this.txtPaidAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPaidAmount.Name = "txtPaidAmount";
            this.txtPaidAmount.Size = new System.Drawing.Size(153, 23);
            this.txtPaidAmount.TabIndex = 4;
            this.txtPaidAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 15);
            this.label2.TabIndex = 70;
            this.label2.Text = "Naration";
            // 
            // lblBalanceAmount
            // 
            this.lblBalanceAmount.AutoSize = true;
            this.lblBalanceAmount.Location = new System.Drawing.Point(11, 23);
            this.lblBalanceAmount.Name = "lblBalanceAmount";
            this.lblBalanceAmount.Size = new System.Drawing.Size(73, 15);
            this.lblBalanceAmount.TabIndex = 13;
            this.lblBalanceAmount.Text = "Due Amount";
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Location = new System.Drawing.Point(16, 624);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(69, 15);
            this.lblTotalCount.TabIndex = 11374;
            this.lblTotalCount.Text = "Total Count";
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(858, 621);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(123, 23);
            this.txtTotal.TabIndex = 11373;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Location = new System.Drawing.Point(511, 431);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 11369;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(23, 36);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(32, 15);
            this.lblDate.TabIndex = 11371;
            this.lblDate.Text = "Date";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Transparent;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(432, 431);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11368;
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(353, 431);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 11367;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(735, 625);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 15);
            this.label3.TabIndex = 11372;
            this.label3.Text = "Total Paid Amount";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(590, 431);
            this.btnExit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 11370;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.DarkViolet;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHeader.Size = new System.Drawing.Size(1017, 30);
            this.lblHeader.TabIndex = 11363;
            this.lblHeader.Text = "Payment";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbDetails
            // 
            this.gbDetails.Controls.Add(this.rtbPatientInfo);
            this.gbDetails.Location = new System.Drawing.Point(13, 66);
            this.gbDetails.Name = "gbDetails";
            this.gbDetails.Size = new System.Drawing.Size(553, 189);
            this.gbDetails.TabIndex = 11365;
            this.gbDetails.TabStop = false;
            this.gbDetails.Text = "Patient Information";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(127, 34);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(150, 23);
            this.dtpDate.TabIndex = 11364;
            // 
            // lblOPDNo
            // 
            this.lblOPDNo.AutoSize = true;
            this.lblOPDNo.Location = new System.Drawing.Point(884, 36);
            this.lblOPDNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOPDNo.Name = "lblOPDNo";
            this.lblOPDNo.Size = new System.Drawing.Size(55, 15);
            this.lblOPDNo.TabIndex = 11548;
            this.lblOPDNo.Text = "OPD No.-";
            // 
            // rtbPatientInfo
            // 
            this.rtbPatientInfo.BackColor = System.Drawing.Color.White;
            this.rtbPatientInfo.Location = new System.Drawing.Point(6, 18);
            this.rtbPatientInfo.Name = "rtbPatientInfo";
            this.rtbPatientInfo.ReadOnly = true;
            this.rtbPatientInfo.Size = new System.Drawing.Size(541, 165);
            this.rtbPatientInfo.TabIndex = 5555;
            this.rtbPatientInfo.TabStop = false;
            this.rtbPatientInfo.Text = "";
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1018, 618);
            this.ControlBox = false;
            this.Controls.Add(this.lblOPDNo);
            this.Controls.Add(this.gbChequeDetails);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblCTotalPaidAmount);
            this.Controls.Add(this.gbAmountDetails);
            this.Controls.Add(this.lblTotalCount);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.gbDetails);
            this.Controls.Add(this.dtpDate);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Payment";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.TreatmentPayment_Load);
            this.gbChequeDetails.ResumeLayout(false);
            this.gbChequeDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbAmountDetails.ResumeLayout(false);
            this.gbAmountDetails.PerformLayout();
            this.gbDetails.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbChequeDetails;
        private System.Windows.Forms.TextBox txtAccountNoParty;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtBankParty;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Button btnAddBank;
        private System.Windows.Forms.DateTimePicker dtpTransactionDate;
        private System.Windows.Forms.ComboBox cmbBankName;
        private System.Windows.Forms.Label lblChequeDate;
        private System.Windows.Forms.TextBox txtChequeNo;
        private System.Windows.Forms.Label lblChequeNo;
        private System.Windows.Forms.TextBox txtAccountNo;
        private System.Windows.Forms.Label lblAccountNo;
        private System.Windows.Forms.Label lblBankName;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblCTotalPaidAmount;
        private System.Windows.Forms.GroupBox gbAmountDetails;
        private System.Windows.Forms.TextBox txtNaration;
        private System.Windows.Forms.TextBox txtDueAmount;
        private System.Windows.Forms.Label lblCPaidAmount;
        private System.Windows.Forms.Label lblPaymentMode;
        private System.Windows.Forms.Label lblCDueAmount;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtPaidAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblBalanceAmount;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.GroupBox gbDetails;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblOPDNo;
        private System.Windows.Forms.RichTextBox rtbPatientInfo;
    }
}