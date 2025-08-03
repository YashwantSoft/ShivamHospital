namespace SPApplication.Comman
{
    partial class Bill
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bill));
            this.lblHeader = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.txtBillNo = new System.Windows.Forms.TextBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvBillDetails = new System.Windows.Forms.DataGridView();
            this.clmSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.clmSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmBillType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddParticulars = new System.Windows.Forms.Button();
            this.txtSearchBillType = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRateGrid = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQtyGrid = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTotalAmountGrid = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnAddToGrid = new System.Windows.Forms.Button();
            this.btnAddClear = new System.Windows.Forms.Button();
            this.lbSearchParticulars = new System.Windows.Forms.ListBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.cmbPaymentType = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtBankNameCheque = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtChequeNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.gbChequeDetails = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpChequeDate = new System.Windows.Forms.DateTimePicker();
            this.gbNEFTDetails = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAccountNoNEFT = new System.Windows.Forms.TextBox();
            this.dtpNEFTDate = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtBankNameNEFT = new System.Windows.Forms.TextBox();
            this.txtTaxAmount = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtBillType = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtPatientRegNo = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtOPDRegNo = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.btnGridDelete = new System.Windows.Forms.Button();
            this.cbSelectAll = new System.Windows.Forms.CheckBox();
            this.gbSearchBillType = new System.Windows.Forms.GroupBox();
            this.gbBillDetails = new System.Windows.Forms.GroupBox();
            this.txtBillStatus = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillDetails)).BeginInit();
            this.gbChequeDetails.SuspendLayout();
            this.gbNEFTDetails.SuspendLayout();
            this.gbSearchBillType.SuspendLayout();
            this.gbBillDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(-1, 0);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(1075, 30);
            this.lblHeader.TabIndex = 11206;
            this.lblHeader.Text = "Bill";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(19, 62);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(47, 15);
            this.label31.TabIndex = 11241;
            this.label31.Text = "Bill No.";
            // 
            // txtBillNo
            // 
            this.txtBillNo.Location = new System.Drawing.Point(112, 59);
            this.txtBillNo.Name = "txtBillNo";
            this.txtBillNo.Size = new System.Drawing.Size(186, 23);
            this.txtBillNo.TabIndex = 11244;
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(112, 35);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(186, 23);
            this.dtpDate.TabIndex = 0;
            this.dtpDate.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 15);
            this.label2.TabIndex = 11248;
            this.label2.Text = "Date";
            // 
            // dgvBillDetails
            // 
            this.dgvBillDetails.AllowUserToAddRows = false;
            this.dgvBillDetails.AllowUserToDeleteRows = false;
            this.dgvBillDetails.AllowUserToResizeRows = false;
            this.dgvBillDetails.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBillDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvBillDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBillDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmSelect,
            this.clmSrNo,
            this.clmId,
            this.clmBillType,
            this.clmRate,
            this.clmDays,
            this.clmAmount});
            this.dgvBillDetails.Location = new System.Drawing.Point(11, 17);
            this.dgvBillDetails.Name = "dgvBillDetails";
            this.dgvBillDetails.RowHeadersVisible = false;
            this.dgvBillDetails.Size = new System.Drawing.Size(1031, 202);
            this.dgvBillDetails.TabIndex = 3;
            // 
            // clmSelect
            // 
            this.clmSelect.HeaderText = "";
            this.clmSelect.Name = "clmSelect";
            this.clmSelect.Width = 20;
            // 
            // clmSrNo
            // 
            this.clmSrNo.HeaderText = "Sr.No.";
            this.clmSrNo.Name = "clmSrNo";
            this.clmSrNo.ReadOnly = true;
            this.clmSrNo.Width = 40;
            // 
            // clmId
            // 
            this.clmId.HeaderText = "ID";
            this.clmId.Name = "clmId";
            this.clmId.ReadOnly = true;
            this.clmId.Visible = false;
            this.clmId.Width = 20;
            // 
            // clmBillType
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            this.clmBillType.DefaultCellStyle = dataGridViewCellStyle7;
            this.clmBillType.HeaderText = "Bill Type";
            this.clmBillType.Name = "clmBillType";
            this.clmBillType.ReadOnly = true;
            this.clmBillType.Width = 700;
            // 
            // clmRate
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmRate.DefaultCellStyle = dataGridViewCellStyle8;
            this.clmRate.HeaderText = "Rate";
            this.clmRate.Name = "clmRate";
            this.clmRate.ReadOnly = true;
            this.clmRate.Width = 80;
            // 
            // clmDays
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmDays.DefaultCellStyle = dataGridViewCellStyle9;
            this.clmDays.HeaderText = "Qty/Days";
            this.clmDays.Name = "clmDays";
            this.clmDays.ReadOnly = true;
            this.clmDays.Width = 60;
            // 
            // clmAmount
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmAmount.DefaultCellStyle = dataGridViewCellStyle10;
            this.clmAmount.HeaderText = "Amount";
            this.clmAmount.Name = "clmAmount";
            this.clmAmount.ReadOnly = true;
            // 
            // btnAddParticulars
            // 
            this.btnAddParticulars.BackColor = System.Drawing.Color.Blue;
            this.btnAddParticulars.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddParticulars.ForeColor = System.Drawing.Color.White;
            this.btnAddParticulars.Location = new System.Drawing.Point(517, 12);
            this.btnAddParticulars.Name = "btnAddParticulars";
            this.btnAddParticulars.Size = new System.Drawing.Size(20, 20);
            this.btnAddParticulars.TabIndex = 11252;
            this.btnAddParticulars.Text = "+";
            this.btnAddParticulars.UseVisualStyleBackColor = false;
            this.btnAddParticulars.Click += new System.EventHandler(this.btnAddParticulars_Click);
            // 
            // txtSearchBillType
            // 
            this.txtSearchBillType.Location = new System.Drawing.Point(98, 13);
            this.txtSearchBillType.Name = "txtSearchBillType";
            this.txtSearchBillType.Size = new System.Drawing.Size(413, 23);
            this.txtSearchBillType.TabIndex = 1;
            this.txtSearchBillType.TextChanged += new System.EventHandler(this.txtSearchBillType_TextChanged);
            this.txtSearchBillType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchParticulars_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 15);
            this.label1.TabIndex = 11250;
            this.label1.Text = "Search Bill Type";
            // 
            // txtRateGrid
            // 
            this.txtRateGrid.Location = new System.Drawing.Point(98, 61);
            this.txtRateGrid.Name = "txtRateGrid";
            this.txtRateGrid.Size = new System.Drawing.Size(140, 23);
            this.txtRateGrid.TabIndex = 1;
            this.txtRateGrid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRateGrid.TextChanged += new System.EventHandler(this.txtRateGrid_TextChanged);
            this.txtRateGrid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRateGrid_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 15);
            this.label3.TabIndex = 11253;
            this.label3.Text = "Rate";
            // 
            // txtQtyGrid
            // 
            this.txtQtyGrid.Location = new System.Drawing.Point(98, 85);
            this.txtQtyGrid.Name = "txtQtyGrid";
            this.txtQtyGrid.Size = new System.Drawing.Size(140, 23);
            this.txtQtyGrid.TabIndex = 2;
            this.txtQtyGrid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQtyGrid.TextChanged += new System.EventHandler(this.txtQtyGrid_TextChanged);
            this.txtQtyGrid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQtyGrid_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 15);
            this.label4.TabIndex = 11255;
            this.label4.Text = "Qty/Days";
            // 
            // txtTotalAmountGrid
            // 
            this.txtTotalAmountGrid.Location = new System.Drawing.Point(98, 109);
            this.txtTotalAmountGrid.Name = "txtTotalAmountGrid";
            this.txtTotalAmountGrid.ReadOnly = true;
            this.txtTotalAmountGrid.Size = new System.Drawing.Size(140, 23);
            this.txtTotalAmountGrid.TabIndex = 11258;
            this.txtTotalAmountGrid.TabStop = false;
            this.txtTotalAmountGrid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 112);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 15);
            this.label5.TabIndex = 11257;
            this.label5.Text = "Total Amount";
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(876, 293);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(140, 23);
            this.txtDiscount.TabIndex = 5;
            this.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);
            this.txtDiscount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDiscount_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(793, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 15);
            this.label6.TabIndex = 11263;
            this.label6.Text = "Discount";
            // 
            // txtTax
            // 
            this.txtTax.Location = new System.Drawing.Point(876, 245);
            this.txtTax.Name = "txtTax";
            this.txtTax.Size = new System.Drawing.Size(140, 23);
            this.txtTax.TabIndex = 4;
            this.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTax.TextChanged += new System.EventHandler(this.txtTax_TextChanged);
            this.txtTax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTax_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(793, 247);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(25, 15);
            this.label7.TabIndex = 11261;
            this.label7.Text = "Tax";
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(876, 221);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(140, 23);
            this.txtAmount.TabIndex = 90;
            this.txtAmount.TabStop = false;
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(793, 223);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 15);
            this.label8.TabIndex = 11259;
            this.label8.Text = "Amount";
            // 
            // btnAddToGrid
            // 
            this.btnAddToGrid.BackColor = System.Drawing.Color.Blue;
            this.btnAddToGrid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToGrid.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToGrid.ForeColor = System.Drawing.Color.White;
            this.btnAddToGrid.Location = new System.Drawing.Point(115, 133);
            this.btnAddToGrid.Name = "btnAddToGrid";
            this.btnAddToGrid.Size = new System.Drawing.Size(60, 23);
            this.btnAddToGrid.TabIndex = 3;
            this.btnAddToGrid.Text = "Add";
            this.btnAddToGrid.UseVisualStyleBackColor = false;
            this.btnAddToGrid.Click += new System.EventHandler(this.btnAddToGrid_Click);
            // 
            // btnAddClear
            // 
            this.btnAddClear.BackColor = System.Drawing.Color.Blue;
            this.btnAddClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClear.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClear.ForeColor = System.Drawing.Color.White;
            this.btnAddClear.Location = new System.Drawing.Point(178, 133);
            this.btnAddClear.Name = "btnAddClear";
            this.btnAddClear.Size = new System.Drawing.Size(60, 23);
            this.btnAddClear.TabIndex = 4;
            this.btnAddClear.Text = "Clear";
            this.btnAddClear.UseVisualStyleBackColor = false;
            this.btnAddClear.Click += new System.EventHandler(this.btnAddClear_Click);
            // 
            // lbSearchParticulars
            // 
            this.lbSearchParticulars.FormattingEnabled = true;
            this.lbSearchParticulars.ItemHeight = 15;
            this.lbSearchParticulars.Location = new System.Drawing.Point(98, 37);
            this.lbSearchParticulars.Name = "lbSearchParticulars";
            this.lbSearchParticulars.Size = new System.Drawing.Size(413, 94);
            this.lbSearchParticulars.TabIndex = 11268;
            this.lbSearchParticulars.Visible = false;
            this.lbSearchParticulars.Click += new System.EventHandler(this.lbSearchParticulars_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::SPApplication.Properties.Resources.Print1;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Location = new System.Drawing.Point(542, 573);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 30);
            this.btnPrint.TabIndex = 12;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnExit.BackgroundImage")));
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(633, 573);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 13;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImage = global::SPApplication.Properties.Resources.ClearBlue;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(451, 573);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11;
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::SPApplication.Properties.Resources.SaveBlue;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(357, 573);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 10;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cmbPaymentType
            // 
            this.cmbPaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentType.FormattingEnabled = true;
            this.cmbPaymentType.Items.AddRange(new object[] {
            "CASH",
            "CREDIT",
            "NEFT",
            "CHEQUE",
            "CHARITY"});
            this.cmbPaymentType.Location = new System.Drawing.Point(876, 341);
            this.cmbPaymentType.Name = "cmbPaymentType";
            this.cmbPaymentType.Size = new System.Drawing.Size(140, 23);
            this.cmbPaymentType.TabIndex = 6;
            this.cmbPaymentType.SelectionChangeCommitted += new System.EventHandler(this.cmbPaymentType_SelectionChangeCommitted);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(793, 345);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 15);
            this.label9.TabIndex = 11274;
            this.label9.Text = "Payment Type";
            // 
            // txtBankNameCheque
            // 
            this.txtBankNameCheque.Location = new System.Drawing.Point(82, 42);
            this.txtBankNameCheque.Name = "txtBankNameCheque";
            this.txtBankNameCheque.Size = new System.Drawing.Size(186, 23);
            this.txtBankNameCheque.TabIndex = 8;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(5, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(68, 15);
            this.label10.TabIndex = 11275;
            this.label10.Text = "Bank Name";
            // 
            // txtChequeNo
            // 
            this.txtChequeNo.Location = new System.Drawing.Point(82, 67);
            this.txtChequeNo.Name = "txtChequeNo";
            this.txtChequeNo.Size = new System.Drawing.Size(186, 23);
            this.txtChequeNo.TabIndex = 9;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(5, 70);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(68, 15);
            this.label11.TabIndex = 11277;
            this.label11.Text = "Cheque No.";
            // 
            // gbChequeDetails
            // 
            this.gbChequeDetails.Controls.Add(this.label12);
            this.gbChequeDetails.Controls.Add(this.txtChequeNo);
            this.gbChequeDetails.Controls.Add(this.dtpChequeDate);
            this.gbChequeDetails.Controls.Add(this.label10);
            this.gbChequeDetails.Controls.Add(this.label11);
            this.gbChequeDetails.Controls.Add(this.txtBankNameCheque);
            this.gbChequeDetails.Location = new System.Drawing.Point(11, 248);
            this.gbChequeDetails.Name = "gbChequeDetails";
            this.gbChequeDetails.Size = new System.Drawing.Size(296, 99);
            this.gbChequeDetails.TabIndex = 7;
            this.gbChequeDetails.TabStop = false;
            this.gbChequeDetails.Text = "Cheque Details";
            this.gbChequeDetails.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(5, 20);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(32, 15);
            this.label12.TabIndex = 11281;
            this.label12.Text = "Date";
            // 
            // dtpChequeDate
            // 
            this.dtpChequeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpChequeDate.Location = new System.Drawing.Point(82, 17);
            this.dtpChequeDate.Name = "dtpChequeDate";
            this.dtpChequeDate.Size = new System.Drawing.Size(186, 23);
            this.dtpChequeDate.TabIndex = 7;
            // 
            // gbNEFTDetails
            // 
            this.gbNEFTDetails.Controls.Add(this.label13);
            this.gbNEFTDetails.Controls.Add(this.txtAccountNoNEFT);
            this.gbNEFTDetails.Controls.Add(this.dtpNEFTDate);
            this.gbNEFTDetails.Controls.Add(this.label14);
            this.gbNEFTDetails.Controls.Add(this.label15);
            this.gbNEFTDetails.Controls.Add(this.txtBankNameNEFT);
            this.gbNEFTDetails.Location = new System.Drawing.Point(313, 249);
            this.gbNEFTDetails.Name = "gbNEFTDetails";
            this.gbNEFTDetails.Size = new System.Drawing.Size(299, 99);
            this.gbNEFTDetails.TabIndex = 7;
            this.gbNEFTDetails.TabStop = false;
            this.gbNEFTDetails.Text = "NEFT Details";
            this.gbNEFTDetails.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(5, 20);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(32, 15);
            this.label13.TabIndex = 11281;
            this.label13.Text = "Date";
            // 
            // txtAccountNoNEFT
            // 
            this.txtAccountNoNEFT.Location = new System.Drawing.Point(82, 67);
            this.txtAccountNoNEFT.Name = "txtAccountNoNEFT";
            this.txtAccountNoNEFT.Size = new System.Drawing.Size(186, 23);
            this.txtAccountNoNEFT.TabIndex = 9;
            // 
            // dtpNEFTDate
            // 
            this.dtpNEFTDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNEFTDate.Location = new System.Drawing.Point(82, 17);
            this.dtpNEFTDate.Name = "dtpNEFTDate";
            this.dtpNEFTDate.Size = new System.Drawing.Size(186, 23);
            this.dtpNEFTDate.TabIndex = 7;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(5, 45);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(68, 15);
            this.label14.TabIndex = 11275;
            this.label14.Text = "Bank Name";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(5, 70);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(72, 15);
            this.label15.TabIndex = 11277;
            this.label15.Text = "Account No.";
            // 
            // txtBankNameNEFT
            // 
            this.txtBankNameNEFT.Location = new System.Drawing.Point(82, 42);
            this.txtBankNameNEFT.Name = "txtBankNameNEFT";
            this.txtBankNameNEFT.Size = new System.Drawing.Size(186, 23);
            this.txtBankNameNEFT.TabIndex = 8;
            // 
            // txtTaxAmount
            // 
            this.txtTaxAmount.BackColor = System.Drawing.Color.White;
            this.txtTaxAmount.Location = new System.Drawing.Point(876, 269);
            this.txtTaxAmount.Name = "txtTaxAmount";
            this.txtTaxAmount.ReadOnly = true;
            this.txtTaxAmount.Size = new System.Drawing.Size(140, 23);
            this.txtTaxAmount.TabIndex = 11284;
            this.txtTaxAmount.TabStop = false;
            this.txtTaxAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(793, 272);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(70, 15);
            this.label16.TabIndex = 11283;
            this.label16.Text = "Tax Amount";
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BackColor = System.Drawing.Color.White;
            this.txtTotalAmount.Location = new System.Drawing.Point(876, 317);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(140, 23);
            this.txtTotalAmount.TabIndex = 11286;
            this.txtTotalAmount.TabStop = false;
            this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(793, 320);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(79, 15);
            this.label17.TabIndex = 11285;
            this.label17.Text = "Total Amount";
            // 
            // txtBillType
            // 
            this.txtBillType.Location = new System.Drawing.Point(98, 37);
            this.txtBillType.Name = "txtBillType";
            this.txtBillType.ReadOnly = true;
            this.txtBillType.Size = new System.Drawing.Size(413, 23);
            this.txtBillType.TabIndex = 11288;
            this.txtBillType.TabStop = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(3, 40);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(53, 15);
            this.label18.TabIndex = 11287;
            this.label18.Text = "Bill Type";
            // 
            // txtPatientRegNo
            // 
            this.txtPatientRegNo.BackColor = System.Drawing.Color.White;
            this.txtPatientRegNo.Location = new System.Drawing.Point(112, 107);
            this.txtPatientRegNo.Name = "txtPatientRegNo";
            this.txtPatientRegNo.ReadOnly = true;
            this.txtPatientRegNo.Size = new System.Drawing.Size(326, 23);
            this.txtPatientRegNo.TabIndex = 11292;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(19, 110);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(91, 15);
            this.label19.TabIndex = 11291;
            this.label19.Text = "Patient Reg. No.";
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.White;
            this.txtFullName.Location = new System.Drawing.Point(112, 83);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.ReadOnly = true;
            this.txtFullName.Size = new System.Drawing.Size(326, 23);
            this.txtFullName.TabIndex = 11289;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(19, 86);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(62, 15);
            this.label20.TabIndex = 11290;
            this.label20.Text = "Full Name";
            // 
            // txtOPDRegNo
            // 
            this.txtOPDRegNo.BackColor = System.Drawing.Color.White;
            this.txtOPDRegNo.Location = new System.Drawing.Point(112, 131);
            this.txtOPDRegNo.Name = "txtOPDRegNo";
            this.txtOPDRegNo.ReadOnly = true;
            this.txtOPDRegNo.Size = new System.Drawing.Size(326, 23);
            this.txtOPDRegNo.TabIndex = 11294;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(19, 134);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(77, 15);
            this.label21.TabIndex = 11293;
            this.label21.Text = "OPD Reg. No.";
            // 
            // btnGridDelete
            // 
            this.btnGridDelete.BackColor = System.Drawing.Color.Blue;
            this.btnGridDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGridDelete.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGridDelete.ForeColor = System.Drawing.Color.White;
            this.btnGridDelete.Location = new System.Drawing.Point(88, 225);
            this.btnGridDelete.Name = "btnGridDelete";
            this.btnGridDelete.Size = new System.Drawing.Size(60, 20);
            this.btnGridDelete.TabIndex = 11296;
            this.btnGridDelete.Text = "&Delete";
            this.btnGridDelete.UseVisualStyleBackColor = false;
            this.btnGridDelete.Click += new System.EventHandler(this.btnGridDelete_Click);
            // 
            // cbSelectAll
            // 
            this.cbSelectAll.AutoSize = true;
            this.cbSelectAll.Location = new System.Drawing.Point(10, 226);
            this.cbSelectAll.Name = "cbSelectAll";
            this.cbSelectAll.Size = new System.Drawing.Size(76, 19);
            this.cbSelectAll.TabIndex = 11295;
            this.cbSelectAll.Text = "Select All";
            this.cbSelectAll.UseVisualStyleBackColor = true;
            this.cbSelectAll.CheckedChanged += new System.EventHandler(this.cbSelectAll_CheckedChanged);
            // 
            // gbSearchBillType
            // 
            this.gbSearchBillType.Controls.Add(this.lbSearchParticulars);
            this.gbSearchBillType.Controls.Add(this.btnAddClear);
            this.gbSearchBillType.Controls.Add(this.label1);
            this.gbSearchBillType.Controls.Add(this.txtSearchBillType);
            this.gbSearchBillType.Controls.Add(this.btnAddParticulars);
            this.gbSearchBillType.Controls.Add(this.label3);
            this.gbSearchBillType.Controls.Add(this.txtRateGrid);
            this.gbSearchBillType.Controls.Add(this.label4);
            this.gbSearchBillType.Controls.Add(this.txtQtyGrid);
            this.gbSearchBillType.Controls.Add(this.label5);
            this.gbSearchBillType.Controls.Add(this.txtTotalAmountGrid);
            this.gbSearchBillType.Controls.Add(this.txtBillType);
            this.gbSearchBillType.Controls.Add(this.btnAddToGrid);
            this.gbSearchBillType.Controls.Add(this.label18);
            this.gbSearchBillType.Location = new System.Drawing.Point(518, 31);
            this.gbSearchBillType.Name = "gbSearchBillType";
            this.gbSearchBillType.Size = new System.Drawing.Size(545, 161);
            this.gbSearchBillType.TabIndex = 0;
            this.gbSearchBillType.TabStop = false;
            this.gbSearchBillType.Text = "Bill Type Search";
            // 
            // gbBillDetails
            // 
            this.gbBillDetails.Controls.Add(this.dgvBillDetails);
            this.gbBillDetails.Controls.Add(this.btnGridDelete);
            this.gbBillDetails.Controls.Add(this.cbSelectAll);
            this.gbBillDetails.Controls.Add(this.gbChequeDetails);
            this.gbBillDetails.Controls.Add(this.gbNEFTDetails);
            this.gbBillDetails.Controls.Add(this.cmbPaymentType);
            this.gbBillDetails.Controls.Add(this.label8);
            this.gbBillDetails.Controls.Add(this.txtAmount);
            this.gbBillDetails.Controls.Add(this.txtTotalAmount);
            this.gbBillDetails.Controls.Add(this.label7);
            this.gbBillDetails.Controls.Add(this.label17);
            this.gbBillDetails.Controls.Add(this.txtTax);
            this.gbBillDetails.Controls.Add(this.txtTaxAmount);
            this.gbBillDetails.Controls.Add(this.label6);
            this.gbBillDetails.Controls.Add(this.label16);
            this.gbBillDetails.Controls.Add(this.txtDiscount);
            this.gbBillDetails.Controls.Add(this.label9);
            this.gbBillDetails.Location = new System.Drawing.Point(13, 192);
            this.gbBillDetails.Name = "gbBillDetails";
            this.gbBillDetails.Size = new System.Drawing.Size(1050, 375);
            this.gbBillDetails.TabIndex = 3;
            this.gbBillDetails.TabStop = false;
            this.gbBillDetails.Text = "Bill Details";
            // 
            // txtBillStatus
            // 
            this.txtBillStatus.BackColor = System.Drawing.Color.White;
            this.txtBillStatus.Location = new System.Drawing.Point(112, 155);
            this.txtBillStatus.Name = "txtBillStatus";
            this.txtBillStatus.ReadOnly = true;
            this.txtBillStatus.Size = new System.Drawing.Size(326, 23);
            this.txtBillStatus.TabIndex = 11300;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(19, 158);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(63, 15);
            this.label22.TabIndex = 11299;
            this.label22.Text = "Bill Status";
            // 
            // Bill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1074, 607);
            this.ControlBox = false;
            this.Controls.Add(this.txtBillStatus);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.gbBillDetails);
            this.Controls.Add(this.gbSearchBillType);
            this.Controls.Add(this.txtOPDRegNo);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtPatientRegNo);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.txtBillNo);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Bill";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Bill_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillDetails)).EndInit();
            this.gbChequeDetails.ResumeLayout(false);
            this.gbChequeDetails.PerformLayout();
            this.gbNEFTDetails.ResumeLayout(false);
            this.gbNEFTDetails.PerformLayout();
            this.gbSearchBillType.ResumeLayout(false);
            this.gbSearchBillType.PerformLayout();
            this.gbBillDetails.ResumeLayout(false);
            this.gbBillDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.TextBox txtBillNo;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvBillDetails;
        private System.Windows.Forms.Button btnAddParticulars;
        private System.Windows.Forms.TextBox txtSearchBillType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRateGrid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQtyGrid;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTotalAmountGrid;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnAddToGrid;
        private System.Windows.Forms.Button btnAddClear;
        private System.Windows.Forms.ListBox lbSearchParticulars;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbPaymentType;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtBankNameCheque;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtChequeNo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox gbChequeDetails;
        private System.Windows.Forms.GroupBox gbNEFTDetails;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtAccountNoNEFT;
        private System.Windows.Forms.DateTimePicker dtpNEFTDate;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtBankNameNEFT;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpChequeDate;
        private System.Windows.Forms.TextBox txtTaxAmount;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtBillType;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtPatientRegNo;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtOPDRegNo;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button btnGridDelete;
        private System.Windows.Forms.CheckBox cbSelectAll;
        private System.Windows.Forms.DataGridViewCheckBoxColumn clmSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBillType;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAmount;
        private System.Windows.Forms.GroupBox gbSearchBillType;
        private System.Windows.Forms.GroupBox gbBillDetails;
        private System.Windows.Forms.TextBox txtBillStatus;
        private System.Windows.Forms.Label label22;
    }
}