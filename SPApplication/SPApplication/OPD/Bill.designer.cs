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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeader = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvBillDetails = new System.Windows.Forms.DataGridView();
            this.clmSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.clmSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmParticularsId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmParticulars = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddParticulars = new System.Windows.Forms.Button();
            this.txtSearchBillParticulars = new System.Windows.Forms.TextBox();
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
            this.btnAddGrid = new System.Windows.Forms.Button();
            this.btnClearGrid = new System.Windows.Forms.Button();
            this.lbSearchParticulars = new System.Windows.Forms.ListBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTaxAmount = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtParticulars = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.btnDeleteGrid = new System.Windows.Forms.Button();
            this.cbSelectAll = new System.Windows.Forms.CheckBox();
            this.gbSearchBillType = new System.Windows.Forms.GroupBox();
            this.gbBillDetails = new System.Windows.Forms.GroupBox();
            this.label22 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label19 = new System.Windows.Forms.Label();
            this.rtbPatientInfo = new System.Windows.Forms.RichTextBox();
            this.lblBillStatus = new System.Windows.Forms.Label();
            this.lblBillNo = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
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
            this.lblOPDNo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillDetails)).BeginInit();
            this.gbSearchBillType.SuspendLayout();
            this.gbBillDetails.SuspendLayout();
            this.gbChequeDetails.SuspendLayout();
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
            this.lblHeader.Size = new System.Drawing.Size(1210, 30);
            this.lblHeader.TabIndex = 11206;
            this.lblHeader.Text = "Bill";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(371, 41);
            this.label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(53, 18);
            this.label31.TabIndex = 11241;
            this.label31.Text = "Bill No.";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(126, 40);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(209, 25);
            this.dtpDate.TabIndex = 0;
            this.dtpDate.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 45);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 18);
            this.label2.TabIndex = 11248;
            this.label2.Text = "Date";
            // 
            // dgvBillDetails
            // 
            this.dgvBillDetails.AllowUserToAddRows = false;
            this.dgvBillDetails.AllowUserToDeleteRows = false;
            this.dgvBillDetails.AllowUserToResizeRows = false;
            this.dgvBillDetails.BackgroundColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBillDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBillDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBillDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmSelect,
            this.clmSrNo,
            this.clmId,
            this.clmParticularsId,
            this.clmParticulars,
            this.clmRate,
            this.clmDays,
            this.clmAmount});
            this.dgvBillDetails.Location = new System.Drawing.Point(13, 43);
            this.dgvBillDetails.Margin = new System.Windows.Forms.Padding(4);
            this.dgvBillDetails.Name = "dgvBillDetails";
            this.dgvBillDetails.RowHeadersVisible = false;
            this.dgvBillDetails.RowHeadersWidth = 51;
            this.dgvBillDetails.Size = new System.Drawing.Size(1160, 194);
            this.dgvBillDetails.TabIndex = 3;
            this.dgvBillDetails.TabStop = false;
            // 
            // clmSelect
            // 
            this.clmSelect.HeaderText = "";
            this.clmSelect.MinimumWidth = 6;
            this.clmSelect.Name = "clmSelect";
            this.clmSelect.Width = 20;
            // 
            // clmSrNo
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmSrNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.clmSrNo.HeaderText = "Sr.No.";
            this.clmSrNo.MinimumWidth = 6;
            this.clmSrNo.Name = "clmSrNo";
            this.clmSrNo.ReadOnly = true;
            this.clmSrNo.Width = 60;
            // 
            // clmId
            // 
            this.clmId.HeaderText = "ID";
            this.clmId.MinimumWidth = 6;
            this.clmId.Name = "clmId";
            this.clmId.ReadOnly = true;
            this.clmId.Visible = false;
            this.clmId.Width = 20;
            // 
            // clmParticularsId
            // 
            this.clmParticularsId.HeaderText = " Particulars Id";
            this.clmParticularsId.Name = "clmParticularsId";
            this.clmParticularsId.ReadOnly = true;
            this.clmParticularsId.Visible = false;
            // 
            // clmParticulars
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            this.clmParticulars.DefaultCellStyle = dataGridViewCellStyle3;
            this.clmParticulars.HeaderText = "Particulars";
            this.clmParticulars.MinimumWidth = 6;
            this.clmParticulars.Name = "clmParticulars";
            this.clmParticulars.ReadOnly = true;
            this.clmParticulars.Width = 600;
            // 
            // clmRate
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmRate.DefaultCellStyle = dataGridViewCellStyle4;
            this.clmRate.HeaderText = "Rate";
            this.clmRate.MinimumWidth = 6;
            this.clmRate.Name = "clmRate";
            this.clmRate.ReadOnly = true;
            this.clmRate.Width = 150;
            // 
            // clmDays
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmDays.DefaultCellStyle = dataGridViewCellStyle5;
            this.clmDays.HeaderText = "Qty/Days";
            this.clmDays.MinimumWidth = 6;
            this.clmDays.Name = "clmDays";
            this.clmDays.ReadOnly = true;
            this.clmDays.Width = 150;
            // 
            // clmAmount
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.clmAmount.DefaultCellStyle = dataGridViewCellStyle6;
            this.clmAmount.HeaderText = "Amount";
            this.clmAmount.MinimumWidth = 6;
            this.clmAmount.Name = "clmAmount";
            this.clmAmount.ReadOnly = true;
            this.clmAmount.Width = 150;
            // 
            // btnAddParticulars
            // 
            this.btnAddParticulars.BackColor = System.Drawing.Color.Blue;
            this.btnAddParticulars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddParticulars.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddParticulars.ForeColor = System.Drawing.Color.White;
            this.btnAddParticulars.Location = new System.Drawing.Point(580, 16);
            this.btnAddParticulars.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddParticulars.Name = "btnAddParticulars";
            this.btnAddParticulars.Size = new System.Drawing.Size(20, 20);
            this.btnAddParticulars.TabIndex = 1;
            this.btnAddParticulars.Text = "+";
            this.btnAddParticulars.UseVisualStyleBackColor = false;
            this.btnAddParticulars.Click += new System.EventHandler(this.btnAddParticulars_Click);
            // 
            // txtSearchBillParticulars
            // 
            this.txtSearchBillParticulars.Location = new System.Drawing.Point(144, 15);
            this.txtSearchBillParticulars.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearchBillParticulars.Name = "txtSearchBillParticulars";
            this.txtSearchBillParticulars.Size = new System.Drawing.Size(431, 25);
            this.txtSearchBillParticulars.TabIndex = 0;
            this.txtSearchBillParticulars.TextChanged += new System.EventHandler(this.txtSearchBillParticulars_TextChanged);
            this.txtSearchBillParticulars.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchParticulars_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 17);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 18);
            this.label1.TabIndex = 11250;
            this.label1.Text = "Search Particulars";
            // 
            // txtRateGrid
            // 
            this.txtRateGrid.Location = new System.Drawing.Point(144, 67);
            this.txtRateGrid.Margin = new System.Windows.Forms.Padding(4);
            this.txtRateGrid.Name = "txtRateGrid";
            this.txtRateGrid.Size = new System.Drawing.Size(123, 25);
            this.txtRateGrid.TabIndex = 1;
            this.txtRateGrid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRateGrid.TextChanged += new System.EventHandler(this.txtRateGrid_TextChanged);
            this.txtRateGrid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRateGrid_KeyDown);
            this.txtRateGrid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRateGrid_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 71);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 18);
            this.label3.TabIndex = 11253;
            this.label3.Text = "Rate";
            // 
            // txtQtyGrid
            // 
            this.txtQtyGrid.Location = new System.Drawing.Point(144, 93);
            this.txtQtyGrid.Margin = new System.Windows.Forms.Padding(4);
            this.txtQtyGrid.Name = "txtQtyGrid";
            this.txtQtyGrid.Size = new System.Drawing.Size(123, 25);
            this.txtQtyGrid.TabIndex = 2;
            this.txtQtyGrid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQtyGrid.TextChanged += new System.EventHandler(this.txtQtyGrid_TextChanged);
            this.txtQtyGrid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQtyGrid_KeyDown);
            this.txtQtyGrid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQtyGrid_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 97);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 18);
            this.label4.TabIndex = 11255;
            this.label4.Text = "Qty/Days";
            // 
            // txtTotalAmountGrid
            // 
            this.txtTotalAmountGrid.BackColor = System.Drawing.Color.White;
            this.txtTotalAmountGrid.Location = new System.Drawing.Point(144, 119);
            this.txtTotalAmountGrid.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalAmountGrid.Name = "txtTotalAmountGrid";
            this.txtTotalAmountGrid.ReadOnly = true;
            this.txtTotalAmountGrid.Size = new System.Drawing.Size(123, 25);
            this.txtTotalAmountGrid.TabIndex = 11258;
            this.txtTotalAmountGrid.TabStop = false;
            this.txtTotalAmountGrid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 124);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 18);
            this.label5.TabIndex = 11257;
            this.label5.Text = "Total Amount";
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(1001, 551);
            this.txtDiscount.Margin = new System.Windows.Forms.Padding(4);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(157, 25);
            this.txtDiscount.TabIndex = 6;
            this.txtDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);
            this.txtDiscount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDiscount_KeyDown);
            this.txtDiscount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDiscount_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(897, 554);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 18);
            this.label6.TabIndex = 11263;
            this.label6.Text = "Discount";
            // 
            // txtTax
            // 
            this.txtTax.Location = new System.Drawing.Point(1001, 499);
            this.txtTax.Margin = new System.Windows.Forms.Padding(4);
            this.txtTax.Name = "txtTax";
            this.txtTax.Size = new System.Drawing.Size(157, 25);
            this.txtTax.TabIndex = 5;
            this.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTax.TextChanged += new System.EventHandler(this.txtTax_TextChanged);
            this.txtTax.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTax_KeyDown);
            this.txtTax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTax_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(897, 504);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 18);
            this.label7.TabIndex = 11261;
            this.label7.Text = "Tax";
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(1001, 473);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(157, 25);
            this.txtAmount.TabIndex = 90;
            this.txtAmount.TabStop = false;
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(897, 477);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 18);
            this.label8.TabIndex = 11259;
            this.label8.Text = "Amount";
            // 
            // btnAddGrid
            // 
            this.btnAddGrid.BackColor = System.Drawing.Color.Blue;
            this.btnAddGrid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddGrid.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddGrid.ForeColor = System.Drawing.Color.White;
            this.btnAddGrid.Location = new System.Drawing.Point(154, 148);
            this.btnAddGrid.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddGrid.Name = "btnAddGrid";
            this.btnAddGrid.Size = new System.Drawing.Size(55, 25);
            this.btnAddGrid.TabIndex = 3;
            this.btnAddGrid.Text = "Add";
            this.btnAddGrid.UseVisualStyleBackColor = false;
            this.btnAddGrid.Click += new System.EventHandler(this.btnAddGrid_Click);
            // 
            // btnClearGrid
            // 
            this.btnClearGrid.BackColor = System.Drawing.Color.Blue;
            this.btnClearGrid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearGrid.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearGrid.ForeColor = System.Drawing.Color.White;
            this.btnClearGrid.Location = new System.Drawing.Point(212, 148);
            this.btnClearGrid.Margin = new System.Windows.Forms.Padding(4);
            this.btnClearGrid.Name = "btnClearGrid";
            this.btnClearGrid.Size = new System.Drawing.Size(55, 25);
            this.btnClearGrid.TabIndex = 4;
            this.btnClearGrid.Text = "Clear";
            this.btnClearGrid.UseVisualStyleBackColor = false;
            this.btnClearGrid.Click += new System.EventHandler(this.btnClearGrid_Click);
            // 
            // lbSearchParticulars
            // 
            this.lbSearchParticulars.FormattingEnabled = true;
            this.lbSearchParticulars.ItemHeight = 17;
            this.lbSearchParticulars.Location = new System.Drawing.Point(144, 41);
            this.lbSearchParticulars.Margin = new System.Windows.Forms.Padding(4);
            this.lbSearchParticulars.Name = "lbSearchParticulars";
            this.lbSearchParticulars.Size = new System.Drawing.Size(431, 106);
            this.lbSearchParticulars.TabIndex = 1;
            this.lbSearchParticulars.Visible = false;
            this.lbSearchParticulars.Click += new System.EventHandler(this.lbSearchParticulars_Click);
            this.lbSearchParticulars.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lbSearchParticulars_KeyDown);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(789, 612);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 12;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(549, 612);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 9;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(469, 612);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 8;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cmbPaymentMode
            // 
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMode.FormattingEnabled = true;
            this.cmbPaymentMode.Items.AddRange(new object[] {
            "CASH",
            "ONLINE",
            "CREDIT",
            "NEFT",
            "CHEQUE",
            "CHARITY"});
            this.cmbPaymentMode.Location = new System.Drawing.Point(1001, 603);
            this.cmbPaymentMode.Margin = new System.Windows.Forms.Padding(4);
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.Size = new System.Drawing.Size(157, 25);
            this.cmbPaymentMode.TabIndex = 7;
            this.cmbPaymentMode.SelectionChangeCommitted += new System.EventHandler(this.cmbPaymentType_SelectionChangeCommitted);
            this.cmbPaymentMode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbPaymentMode_KeyDown);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(897, 605);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(102, 18);
            this.label9.TabIndex = 11274;
            this.label9.Text = "Payment Mode";
            // 
            // txtTaxAmount
            // 
            this.txtTaxAmount.BackColor = System.Drawing.Color.White;
            this.txtTaxAmount.Location = new System.Drawing.Point(1001, 525);
            this.txtTaxAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txtTaxAmount.Name = "txtTaxAmount";
            this.txtTaxAmount.ReadOnly = true;
            this.txtTaxAmount.Size = new System.Drawing.Size(157, 25);
            this.txtTaxAmount.TabIndex = 11284;
            this.txtTaxAmount.TabStop = false;
            this.txtTaxAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(897, 529);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(81, 18);
            this.label16.TabIndex = 11283;
            this.label16.Text = "Tax Amount";
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BackColor = System.Drawing.Color.White;
            this.txtTotalAmount.Location = new System.Drawing.Point(1001, 577);
            this.txtTotalAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(157, 25);
            this.txtTotalAmount.TabIndex = 11286;
            this.txtTotalAmount.TabStop = false;
            this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(897, 579);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(91, 18);
            this.label17.TabIndex = 11285;
            this.label17.Text = "Total Amount";
            // 
            // txtParticulars
            // 
            this.txtParticulars.BackColor = System.Drawing.Color.White;
            this.txtParticulars.Location = new System.Drawing.Point(144, 41);
            this.txtParticulars.Margin = new System.Windows.Forms.Padding(4);
            this.txtParticulars.Name = "txtParticulars";
            this.txtParticulars.ReadOnly = true;
            this.txtParticulars.Size = new System.Drawing.Size(431, 25);
            this.txtParticulars.TabIndex = 11288;
            this.txtParticulars.TabStop = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(4, 44);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(72, 18);
            this.label18.TabIndex = 11287;
            this.label18.Text = "Particulars";
            // 
            // btnDeleteGrid
            // 
            this.btnDeleteGrid.BackColor = System.Drawing.Color.Blue;
            this.btnDeleteGrid.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDeleteGrid.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteGrid.ForeColor = System.Drawing.Color.White;
            this.btnDeleteGrid.Location = new System.Drawing.Point(109, 14);
            this.btnDeleteGrid.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteGrid.Name = "btnDeleteGrid";
            this.btnDeleteGrid.Size = new System.Drawing.Size(55, 25);
            this.btnDeleteGrid.TabIndex = 11296;
            this.btnDeleteGrid.Text = "&Delete";
            this.btnDeleteGrid.UseVisualStyleBackColor = false;
            this.btnDeleteGrid.Click += new System.EventHandler(this.btnDeleteGrid_Click);
            // 
            // cbSelectAll
            // 
            this.cbSelectAll.AutoSize = true;
            this.cbSelectAll.Location = new System.Drawing.Point(18, 19);
            this.cbSelectAll.Margin = new System.Windows.Forms.Padding(4);
            this.cbSelectAll.Name = "cbSelectAll";
            this.cbSelectAll.Size = new System.Drawing.Size(85, 22);
            this.cbSelectAll.TabIndex = 11295;
            this.cbSelectAll.Text = "Select All";
            this.cbSelectAll.UseVisualStyleBackColor = true;
            this.cbSelectAll.CheckedChanged += new System.EventHandler(this.cbSelectAll_CheckedChanged);
            // 
            // gbSearchBillType
            // 
            this.gbSearchBillType.Controls.Add(this.lbSearchParticulars);
            this.gbSearchBillType.Controls.Add(this.btnClearGrid);
            this.gbSearchBillType.Controls.Add(this.label1);
            this.gbSearchBillType.Controls.Add(this.txtSearchBillParticulars);
            this.gbSearchBillType.Controls.Add(this.btnAddParticulars);
            this.gbSearchBillType.Controls.Add(this.label3);
            this.gbSearchBillType.Controls.Add(this.txtRateGrid);
            this.gbSearchBillType.Controls.Add(this.label4);
            this.gbSearchBillType.Controls.Add(this.txtQtyGrid);
            this.gbSearchBillType.Controls.Add(this.label5);
            this.gbSearchBillType.Controls.Add(this.txtTotalAmountGrid);
            this.gbSearchBillType.Controls.Add(this.txtParticulars);
            this.gbSearchBillType.Controls.Add(this.btnAddGrid);
            this.gbSearchBillType.Controls.Add(this.label18);
            this.gbSearchBillType.Location = new System.Drawing.Point(583, 36);
            this.gbSearchBillType.Margin = new System.Windows.Forms.Padding(4);
            this.gbSearchBillType.Name = "gbSearchBillType";
            this.gbSearchBillType.Padding = new System.Windows.Forms.Padding(4);
            this.gbSearchBillType.Size = new System.Drawing.Size(613, 185);
            this.gbSearchBillType.TabIndex = 0;
            this.gbSearchBillType.TabStop = false;
            this.gbSearchBillType.Text = "Bill Type Search";
            // 
            // gbBillDetails
            // 
            this.gbBillDetails.Controls.Add(this.dgvBillDetails);
            this.gbBillDetails.Controls.Add(this.cbSelectAll);
            this.gbBillDetails.Controls.Add(this.btnDeleteGrid);
            this.gbBillDetails.Location = new System.Drawing.Point(14, 221);
            this.gbBillDetails.Margin = new System.Windows.Forms.Padding(4);
            this.gbBillDetails.Name = "gbBillDetails";
            this.gbBillDetails.Padding = new System.Windows.Forms.Padding(4);
            this.gbBillDetails.Size = new System.Drawing.Size(1181, 244);
            this.gbBillDetails.TabIndex = 5;
            this.gbBillDetails.TabStop = false;
            this.gbBillDetails.Text = "Bill Details";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(19, 200);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(69, 18);
            this.label22.TabIndex = 11299;
            this.label22.Text = "Bill Status";
            // 
            // btnReport
            // 
            this.btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReport.Enabled = false;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReport.Location = new System.Drawing.Point(629, 612);
            this.btnReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(75, 30);
            this.btnReport.TabIndex = 10;
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Location = new System.Drawing.Point(709, 612);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(14, 69);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(80, 18);
            this.label19.TabIndex = 11540;
            this.label19.Text = "Patient Info";
            // 
            // rtbPatientInfo
            // 
            this.rtbPatientInfo.BackColor = System.Drawing.Color.White;
            this.rtbPatientInfo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbPatientInfo.Location = new System.Drawing.Point(126, 66);
            this.rtbPatientInfo.Margin = new System.Windows.Forms.Padding(4);
            this.rtbPatientInfo.Name = "rtbPatientInfo";
            this.rtbPatientInfo.ReadOnly = true;
            this.rtbPatientInfo.Size = new System.Drawing.Size(449, 132);
            this.rtbPatientInfo.TabIndex = 11541;
            this.rtbPatientInfo.Text = "";
            // 
            // lblBillStatus
            // 
            this.lblBillStatus.AutoSize = true;
            this.lblBillStatus.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblBillStatus.Location = new System.Drawing.Point(124, 200);
            this.lblBillStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillStatus.Name = "lblBillStatus";
            this.lblBillStatus.Size = new System.Drawing.Size(69, 18);
            this.lblBillStatus.TabIndex = 11542;
            this.lblBillStatus.Text = "Bill Status";
            // 
            // lblBillNo
            // 
            this.lblBillNo.AutoSize = true;
            this.lblBillNo.Location = new System.Drawing.Point(432, 41);
            this.lblBillNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillNo.Name = "lblBillNo";
            this.lblBillNo.Size = new System.Drawing.Size(53, 18);
            this.lblBillNo.TabIndex = 11543;
            this.lblBillNo.Text = "Bill No.";
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.ForeColor = System.Drawing.Color.Tomato;
            this.lblBalance.Location = new System.Drawing.Point(515, 201);
            this.lblBalance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(56, 18);
            this.lblBalance.TabIndex = 11544;
            this.lblBalance.Text = "Balance";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.ForeColor = System.Drawing.Color.SteelBlue;
            this.label20.Location = new System.Drawing.Point(429, 201);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(63, 18);
            this.label20.TabIndex = 11545;
            this.label20.Text = "Balance :";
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
            this.gbChequeDetails.Location = new System.Drawing.Point(14, 465);
            this.gbChequeDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gbChequeDetails.Name = "gbChequeDetails";
            this.gbChequeDetails.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gbChequeDetails.Size = new System.Drawing.Size(433, 180);
            this.gbChequeDetails.TabIndex = 11546;
            this.gbChequeDetails.TabStop = false;
            this.gbChequeDetails.Text = "Cheque Details";
            this.gbChequeDetails.Visible = false;
            // 
            // txtAccountNoParty
            // 
            this.txtAccountNoParty.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtAccountNoParty.Location = new System.Drawing.Point(113, 147);
            this.txtAccountNoParty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAccountNoParty.Name = "txtAccountNoParty";
            this.txtAccountNoParty.Size = new System.Drawing.Size(283, 25);
            this.txtAccountNoParty.TabIndex = 76;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(9, 151);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(81, 18);
            this.label30.TabIndex = 77;
            this.label30.Text = "Account no.";
            // 
            // txtBankParty
            // 
            this.txtBankParty.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtBankParty.Location = new System.Drawing.Point(113, 121);
            this.txtBankParty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBankParty.Name = "txtBankParty";
            this.txtBankParty.Size = new System.Drawing.Size(283, 25);
            this.txtBankParty.TabIndex = 74;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(9, 125);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(82, 18);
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
            // 
            // dtpTransactionDate
            // 
            this.dtpTransactionDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTransactionDate.Location = new System.Drawing.Point(113, 69);
            this.dtpTransactionDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpTransactionDate.Name = "dtpTransactionDate";
            this.dtpTransactionDate.Size = new System.Drawing.Size(283, 25);
            this.dtpTransactionDate.TabIndex = 8;
            // 
            // cmbBankName
            // 
            this.cmbBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBankName.FormattingEnabled = true;
            this.cmbBankName.Location = new System.Drawing.Point(113, 17);
            this.cmbBankName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbBankName.Name = "cmbBankName";
            this.cmbBankName.Size = new System.Drawing.Size(283, 25);
            this.cmbBankName.TabIndex = 7;
            this.cmbBankName.SelectionChangeCommitted += new System.EventHandler(this.cmbBankName_SelectionChangeCommitted);
            // 
            // lblChequeDate
            // 
            this.lblChequeDate.AutoSize = true;
            this.lblChequeDate.Location = new System.Drawing.Point(9, 72);
            this.lblChequeDate.Name = "lblChequeDate";
            this.lblChequeDate.Size = new System.Drawing.Size(53, 18);
            this.lblChequeDate.TabIndex = 30;
            this.lblChequeDate.Text = "Tr. Date";
            // 
            // txtChequeNo
            // 
            this.txtChequeNo.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtChequeNo.Location = new System.Drawing.Point(113, 95);
            this.txtChequeNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtChequeNo.Name = "txtChequeNo";
            this.txtChequeNo.Size = new System.Drawing.Size(283, 25);
            this.txtChequeNo.TabIndex = 9;
            // 
            // lblChequeNo
            // 
            this.lblChequeNo.AutoSize = true;
            this.lblChequeNo.Location = new System.Drawing.Point(9, 99);
            this.lblChequeNo.Name = "lblChequeNo";
            this.lblChequeNo.Size = new System.Drawing.Size(102, 18);
            this.lblChequeNo.TabIndex = 28;
            this.lblChequeNo.Text = "Transaction No.";
            // 
            // txtAccountNo
            // 
            this.txtAccountNo.BackColor = System.Drawing.Color.White;
            this.txtAccountNo.Location = new System.Drawing.Point(113, 43);
            this.txtAccountNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAccountNo.Name = "txtAccountNo";
            this.txtAccountNo.ReadOnly = true;
            this.txtAccountNo.Size = new System.Drawing.Size(283, 25);
            this.txtAccountNo.TabIndex = 27;
            this.txtAccountNo.TabStop = false;
            // 
            // lblAccountNo
            // 
            this.lblAccountNo.AutoSize = true;
            this.lblAccountNo.Location = new System.Drawing.Point(9, 46);
            this.lblAccountNo.Name = "lblAccountNo";
            this.lblAccountNo.Size = new System.Drawing.Size(83, 18);
            this.lblAccountNo.TabIndex = 26;
            this.lblAccountNo.Text = "Account No.";
            // 
            // lblBankName
            // 
            this.lblBankName.AutoSize = true;
            this.lblBankName.Location = new System.Drawing.Point(9, 21);
            this.lblBankName.Name = "lblBankName";
            this.lblBankName.Size = new System.Drawing.Size(78, 18);
            this.lblBankName.TabIndex = 24;
            this.lblBankName.Text = "Bank Name";
            // 
            // lblOPDNo
            // 
            this.lblOPDNo.AutoSize = true;
            this.lblOPDNo.Location = new System.Drawing.Point(19, 110);
            this.lblOPDNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOPDNo.Name = "lblOPDNo";
            this.lblOPDNo.Size = new System.Drawing.Size(64, 18);
            this.lblOPDNo.TabIndex = 11547;
            this.lblOPDNo.Text = "OPD No.-";
            // 
            // Bill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1210, 650);
            this.ControlBox = false;
            this.Controls.Add(this.lblOPDNo);
            this.Controls.Add(this.gbChequeDetails);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.lblBillNo);
            this.Controls.Add(this.lblBillStatus);
            this.Controls.Add(this.rtbPatientInfo);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.cmbPaymentMode);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.txtTotalAmount);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gbBillDetails);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.gbSearchBillType);
            this.Controls.Add(this.txtTax);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.txtTaxAmount);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Bill";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Bill_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillDetails)).EndInit();
            this.gbSearchBillType.ResumeLayout(false);
            this.gbSearchBillType.PerformLayout();
            this.gbBillDetails.ResumeLayout(false);
            this.gbBillDetails.PerformLayout();
            this.gbChequeDetails.ResumeLayout(false);
            this.gbChequeDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvBillDetails;
        private System.Windows.Forms.Button btnAddParticulars;
        private System.Windows.Forms.TextBox txtSearchBillParticulars;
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
        private System.Windows.Forms.Button btnAddGrid;
        private System.Windows.Forms.Button btnClearGrid;
        private System.Windows.Forms.ListBox lbSearchParticulars;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtTaxAmount;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtParticulars;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Button btnDeleteGrid;
        private System.Windows.Forms.CheckBox cbSelectAll;
        private System.Windows.Forms.GroupBox gbSearchBillType;
        private System.Windows.Forms.GroupBox gbBillDetails;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.RichTextBox rtbPatientInfo;
        private System.Windows.Forms.Label lblBillStatus;
        private System.Windows.Forms.Label lblBillNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn clmSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmParticularsId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmParticulars;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAmount;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label label20;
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
        private System.Windows.Forms.Label lblOPDNo;
    }
}