namespace SPApplication.Expenses
{
    partial class Expenses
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
            this.cmbExpensesHead = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtExpensesDescription = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnAddExpensesHead = new System.Windows.Forms.Button();
            this.cmbPaymentType = new System.Windows.Forms.ComboBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.gbChequeDetails = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtChequeNo = new System.Windows.Forms.TextBox();
            this.dtpChequeDate = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtBankNameCheque = new System.Windows.Forms.TextBox();
            this.gbNEFTDetails = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAccountNoNEFT = new System.Windows.Forms.TextBox();
            this.dtpNEFTDate = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtBankNameNEFT = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.gbChequeDetails.SuspendLayout();
            this.gbNEFTDetails.SuspendLayout();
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
            this.lblHeader.Size = new System.Drawing.Size(931, 30);
            this.lblHeader.TabIndex = 178;
            this.lblHeader.Text = "Expenses";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbExpensesHead
            // 
            this.cmbExpensesHead.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpensesHead.FormattingEnabled = true;
            this.cmbExpensesHead.Items.AddRange(new object[] {
            "Tablet",
            "Injection",
            "GEL",
            "Satchets",
            "Lotion",
            "Nebulization",
            "SYP",
            "CAP",
            "Liq",
            "Oint"});
            this.cmbExpensesHead.Location = new System.Drawing.Point(150, 57);
            this.cmbExpensesHead.Name = "cmbExpensesHead";
            this.cmbExpensesHead.Size = new System.Drawing.Size(417, 23);
            this.cmbExpensesHead.TabIndex = 1;
            this.cmbExpensesHead.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbExpensesHead_KeyDown);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(25, 60);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(88, 15);
            this.label16.TabIndex = 180;
            this.label16.Text = "Expenses Head";
            // 
            // txtExpensesDescription
            // 
            this.txtExpensesDescription.Location = new System.Drawing.Point(150, 81);
            this.txtExpensesDescription.Multiline = true;
            this.txtExpensesDescription.Name = "txtExpensesDescription";
            this.txtExpensesDescription.Size = new System.Drawing.Size(417, 64);
            this.txtExpensesDescription.TabIndex = 3;
            this.txtExpensesDescription.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtExpensesDescription_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 84);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(123, 15);
            this.label6.TabIndex = 182;
            this.label6.Text = "Expenses Description";
            // 
            // btnAddExpensesHead
            // 
            this.btnAddExpensesHead.BackColor = System.Drawing.Color.Blue;
            this.btnAddExpensesHead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddExpensesHead.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddExpensesHead.ForeColor = System.Drawing.Color.White;
            this.btnAddExpensesHead.Location = new System.Drawing.Point(575, 59);
            this.btnAddExpensesHead.Name = "btnAddExpensesHead";
            this.btnAddExpensesHead.Size = new System.Drawing.Size(24, 24);
            this.btnAddExpensesHead.TabIndex = 2;
            this.btnAddExpensesHead.Text = "+";
            this.btnAddExpensesHead.UseVisualStyleBackColor = false;
            this.btnAddExpensesHead.Click += new System.EventHandler(this.btnAddExpensesHead_Click);
            // 
            // cmbPaymentType
            // 
            this.cmbPaymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentType.FormattingEnabled = true;
            this.cmbPaymentType.Items.AddRange(new object[] {
            "CASH",
            "CREDIT",
            "NEFT",
            "CHEQUE"});
            this.cmbPaymentType.Location = new System.Drawing.Point(150, 170);
            this.cmbPaymentType.Name = "cmbPaymentType";
            this.cmbPaymentType.Size = new System.Drawing.Size(186, 23);
            this.cmbPaymentType.TabIndex = 5;
            this.cmbPaymentType.SelectionChangeCommitted += new System.EventHandler(this.cmbPaymentType_SelectionChangeCommitted);
            this.cmbPaymentType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbPaymentType_KeyDown);
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(150, 146);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(186, 23);
            this.txtAmount.TabIndex = 4;
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAmount_KeyDown);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(25, 149);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(49, 15);
            this.label17.TabIndex = 11289;
            this.label17.Text = "Amount";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(25, 174);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 15);
            this.label9.TabIndex = 11288;
            this.label9.Text = "Payment Type";
            // 
            // gbChequeDetails
            // 
            this.gbChequeDetails.Controls.Add(this.label12);
            this.gbChequeDetails.Controls.Add(this.txtChequeNo);
            this.gbChequeDetails.Controls.Add(this.dtpChequeDate);
            this.gbChequeDetails.Controls.Add(this.label10);
            this.gbChequeDetails.Controls.Add(this.label11);
            this.gbChequeDetails.Controls.Add(this.txtBankNameCheque);
            this.gbChequeDetails.Location = new System.Drawing.Point(615, 31);
            this.gbChequeDetails.Name = "gbChequeDetails";
            this.gbChequeDetails.Size = new System.Drawing.Size(296, 99);
            this.gbChequeDetails.TabIndex = 6;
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
            // txtChequeNo
            // 
            this.txtChequeNo.Location = new System.Drawing.Point(82, 67);
            this.txtChequeNo.Name = "txtChequeNo";
            this.txtChequeNo.Size = new System.Drawing.Size(186, 23);
            this.txtChequeNo.TabIndex = 9;
            this.txtChequeNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChequeNo_KeyDown);
            // 
            // dtpChequeDate
            // 
            this.dtpChequeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpChequeDate.Location = new System.Drawing.Point(82, 17);
            this.dtpChequeDate.Name = "dtpChequeDate";
            this.dtpChequeDate.Size = new System.Drawing.Size(186, 23);
            this.dtpChequeDate.TabIndex = 7;
            this.dtpChequeDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpChequeDate_KeyDown);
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
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(5, 70);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(68, 15);
            this.label11.TabIndex = 11277;
            this.label11.Text = "Cheque No.";
            // 
            // txtBankNameCheque
            // 
            this.txtBankNameCheque.Location = new System.Drawing.Point(82, 42);
            this.txtBankNameCheque.Name = "txtBankNameCheque";
            this.txtBankNameCheque.Size = new System.Drawing.Size(186, 23);
            this.txtBankNameCheque.TabIndex = 8;
            this.txtBankNameCheque.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBankNameCheque_KeyDown);
            // 
            // gbNEFTDetails
            // 
            this.gbNEFTDetails.Controls.Add(this.label13);
            this.gbNEFTDetails.Controls.Add(this.txtAccountNoNEFT);
            this.gbNEFTDetails.Controls.Add(this.dtpNEFTDate);
            this.gbNEFTDetails.Controls.Add(this.label14);
            this.gbNEFTDetails.Controls.Add(this.label15);
            this.gbNEFTDetails.Controls.Add(this.txtBankNameNEFT);
            this.gbNEFTDetails.Location = new System.Drawing.Point(615, 130);
            this.gbNEFTDetails.Name = "gbNEFTDetails";
            this.gbNEFTDetails.Size = new System.Drawing.Size(296, 99);
            this.gbNEFTDetails.TabIndex = 6;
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
            this.txtAccountNoNEFT.TabIndex = 8;
            this.txtAccountNoNEFT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAccountNoNEFT_KeyDown);
            // 
            // dtpNEFTDate
            // 
            this.dtpNEFTDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNEFTDate.Location = new System.Drawing.Point(82, 17);
            this.dtpNEFTDate.Name = "dtpNEFTDate";
            this.dtpNEFTDate.Size = new System.Drawing.Size(186, 23);
            this.dtpNEFTDate.TabIndex = 6;
            this.dtpNEFTDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpNEFTDate_KeyDown);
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
            this.txtBankNameNEFT.TabIndex = 7;
            this.txtBankNameNEFT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBankNameNEFT_KeyDown);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 261);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(895, 341);
            this.dataGridView1.TabIndex = 14;
            this.dataGridView1.TabStop = false;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 15);
            this.label1.TabIndex = 11283;
            this.label1.Text = "Date";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(150, 33);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(186, 23);
            this.dtpDate.TabIndex = 0;
            this.dtpDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpDate_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(254, 237);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 15);
            this.label2.TabIndex = 11299;
            this.label2.Text = "Search From Date";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(359, 234);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(140, 23);
            this.dtpFromDate.TabIndex = 12;
            this.dtpFromDate.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(502, 238);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 15);
            this.label3.TabIndex = 11301;
            this.label3.Text = "To Date";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(551, 234);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(140, 23);
            this.dtpToDate.TabIndex = 13;
            this.dtpToDate.TabStop = false;
            this.dtpToDate.ValueChanged += new System.EventHandler(this.dtpToDate_ValueChanged);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(251, 198);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 6;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Location = new System.Drawing.Point(411, 198);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(331, 198);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 7;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(491, 198);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 9;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.ForeColor = System.Drawing.Color.Red;
            this.lblTotalCount.Location = new System.Drawing.Point(22, 238);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(34, 15);
            this.lblTotalCount.TabIndex = 11536;
            this.lblTotalCount.Text = "Total";
            // 
            // Expenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(926, 653);
            this.ControlBox = false;
            this.Controls.Add(this.lblTotalCount);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.gbChequeDetails);
            this.Controls.Add(this.gbNEFTDetails);
            this.Controls.Add(this.cmbPaymentType);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnAddExpensesHead);
            this.Controls.Add(this.txtExpensesDescription);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbExpensesHead);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Expenses";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Expenses_Load);
            this.gbChequeDetails.ResumeLayout(false);
            this.gbChequeDetails.PerformLayout();
            this.gbNEFTDetails.ResumeLayout(false);
            this.gbNEFTDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ComboBox cmbExpensesHead;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtExpensesDescription;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnAddExpensesHead;
        private System.Windows.Forms.ComboBox cmbPaymentType;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox gbChequeDetails;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtChequeNo;
        private System.Windows.Forms.DateTimePicker dtpChequeDate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtBankNameCheque;
        private System.Windows.Forms.GroupBox gbNEFTDetails;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtAccountNoNEFT;
        private System.Windows.Forms.DateTimePicker dtpNEFTDate;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtBankNameNEFT;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblTotalCount;
    }
}