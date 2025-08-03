namespace SPApplication.OPD
{
    partial class ObstetricHistory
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
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label36 = new System.Windows.Forms.Label();
            this.txtLD = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.txtYearsBack = new System.Windows.Forms.TextBox();
            this.cmbMaritalStatus = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbDelivery = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbBaby = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.gbBaby = new System.Windows.Forms.GroupBox();
            this.dgvBaby = new System.Windows.Forms.DataGridView();
            this.btnAddGrid = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.btnClearGrid = new System.Windows.Forms.Button();
            this.btnAddAbortion = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAbortion = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTubeckomy = new System.Windows.Forms.TextBox();
            this.clmId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDelete = new System.Windows.Forms.DataGridViewLinkColumn();
            this.clmAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmBaby = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbBaby.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaby)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(615, 248);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 10;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(695, 248);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Location = new System.Drawing.Point(775, 248);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(855, 248);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 13;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(540, 113);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(20, 15);
            this.label36.TabIndex = 11479;
            this.label36.Text = "LD";
            // 
            // txtLD
            // 
            this.txtLD.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLD.Location = new System.Drawing.Point(619, 109);
            this.txtLD.Name = "txtLD";
            this.txtLD.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLD.Size = new System.Drawing.Size(340, 23);
            this.txtLD.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 15);
            this.label2.TabIndex = 11474;
            this.label2.Text = "Marital Status";
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(-1, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(1013, 30);
            this.lblHeader.TabIndex = 11471;
            this.lblHeader.Text = "Change Password";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtYearsBack
            // 
            this.txtYearsBack.Location = new System.Drawing.Point(304, 34);
            this.txtYearsBack.Name = "txtYearsBack";
            this.txtYearsBack.Size = new System.Drawing.Size(67, 23);
            this.txtYearsBack.TabIndex = 1;
            // 
            // cmbMaritalStatus
            // 
            this.cmbMaritalStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaritalStatus.FormattingEnabled = true;
            this.cmbMaritalStatus.Items.AddRange(new object[] {
            "Single",
            "Married",
            "Widowed",
            "Divorced"});
            this.cmbMaritalStatus.Location = new System.Drawing.Point(129, 34);
            this.cmbMaritalStatus.Name = "cmbMaritalStatus";
            this.cmbMaritalStatus.Size = new System.Drawing.Size(121, 23);
            this.cmbMaritalStatus.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(373, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 15);
            this.label1.TabIndex = 11486;
            this.label1.Text = "Years Back";
            // 
            // cmbDelivery
            // 
            this.cmbDelivery.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDelivery.FormattingEnabled = true;
            this.cmbDelivery.Items.AddRange(new object[] {
            "FTND",
            "LSCS"});
            this.cmbDelivery.Location = new System.Drawing.Point(64, 13);
            this.cmbDelivery.Name = "cmbDelivery";
            this.cmbDelivery.Size = new System.Drawing.Size(83, 23);
            this.cmbDelivery.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 15);
            this.label5.TabIndex = 11487;
            this.label5.Text = "Delivery";
            // 
            // cmbBaby
            // 
            this.cmbBaby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaby.FormattingEnabled = true;
            this.cmbBaby.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Transgender"});
            this.cmbBaby.Location = new System.Drawing.Point(189, 13);
            this.cmbBaby.Name = "cmbBaby";
            this.cmbBaby.Size = new System.Drawing.Size(99, 23);
            this.cmbBaby.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(153, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(34, 15);
            this.label6.TabIndex = 11489;
            this.label6.Text = "Baby";
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(319, 13);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(44, 23);
            this.txtAge.TabIndex = 4;
            // 
            // gbBaby
            // 
            this.gbBaby.Controls.Add(this.dgvBaby);
            this.gbBaby.Controls.Add(this.btnAddGrid);
            this.gbBaby.Controls.Add(this.label7);
            this.gbBaby.Controls.Add(this.btnClearGrid);
            this.gbBaby.Controls.Add(this.label5);
            this.gbBaby.Controls.Add(this.txtAge);
            this.gbBaby.Controls.Add(this.cmbDelivery);
            this.gbBaby.Controls.Add(this.cmbBaby);
            this.gbBaby.Controls.Add(this.label6);
            this.gbBaby.Location = new System.Drawing.Point(22, 58);
            this.gbBaby.Name = "gbBaby";
            this.gbBaby.Size = new System.Drawing.Size(475, 226);
            this.gbBaby.TabIndex = 2;
            this.gbBaby.TabStop = false;
            this.gbBaby.Text = "Baby";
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
            this.clmDelete,
            this.clmId});
            this.dgvBaby.Location = new System.Drawing.Point(9, 68);
            this.dgvBaby.Name = "dgvBaby";
            this.dgvBaby.RowHeadersVisible = false;
            this.dgvBaby.Size = new System.Drawing.Size(448, 140);
            this.dgvBaby.TabIndex = 11495;
            this.dgvBaby.TabStop = false;
            this.dgvBaby.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBaby_CellClick);
            // 
            // btnAddGrid
            // 
            this.btnAddGrid.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddGrid.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddGrid.Location = new System.Drawing.Point(248, 40);
            this.btnAddGrid.Name = "btnAddGrid";
            this.btnAddGrid.Size = new System.Drawing.Size(55, 25);
            this.btnAddGrid.TabIndex = 5;
            this.btnAddGrid.Text = "Add";
            this.btnAddGrid.UseVisualStyleBackColor = true;
            this.btnAddGrid.Click += new System.EventHandler(this.btnAddGrid_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(291, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 15);
            this.label7.TabIndex = 11493;
            this.label7.Text = "Age";
            // 
            // btnClearGrid
            // 
            this.btnClearGrid.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClearGrid.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClearGrid.Location = new System.Drawing.Point(308, 40);
            this.btnClearGrid.Name = "btnClearGrid";
            this.btnClearGrid.Size = new System.Drawing.Size(55, 25);
            this.btnClearGrid.TabIndex = 6;
            this.btnClearGrid.Text = "Clear";
            this.btnClearGrid.UseVisualStyleBackColor = true;
            this.btnClearGrid.Click += new System.EventHandler(this.btnClearGrid_Click);
            // 
            // btnAddAbortion
            // 
            this.btnAddAbortion.BackColor = System.Drawing.Color.Blue;
            this.btnAddAbortion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAbortion.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddAbortion.ForeColor = System.Drawing.Color.White;
            this.btnAddAbortion.Location = new System.Drawing.Point(966, 39);
            this.btnAddAbortion.Name = "btnAddAbortion";
            this.btnAddAbortion.Size = new System.Drawing.Size(25, 26);
            this.btnAddAbortion.TabIndex = 11494;
            this.btnAddAbortion.TabStop = false;
            this.btnAddAbortion.Text = "T";
            this.btnAddAbortion.UseVisualStyleBackColor = false;
            this.btnAddAbortion.Click += new System.EventHandler(this.btnAddAbortion_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(540, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 15);
            this.label3.TabIndex = 11495;
            this.label3.Text = "H/o Abortion";
            // 
            // txtAbortion
            // 
            this.txtAbortion.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAbortion.Location = new System.Drawing.Point(619, 38);
            this.txtAbortion.Multiline = true;
            this.txtAbortion.Name = "txtAbortion";
            this.txtAbortion.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtAbortion.Size = new System.Drawing.Size(340, 70);
            this.txtAbortion.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(540, 137);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 15);
            this.label4.TabIndex = 11497;
            this.label4.Text = "Tubeckomy";
            // 
            // txtTubeckomy
            // 
            this.txtTubeckomy.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTubeckomy.Location = new System.Drawing.Point(619, 133);
            this.txtTubeckomy.Name = "txtTubeckomy";
            this.txtTubeckomy.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTubeckomy.Size = new System.Drawing.Size(340, 23);
            this.txtTubeckomy.TabIndex = 9;
            // 
            // clmId
            // 
            this.clmId.HeaderText = "Id";
            this.clmId.Name = "clmId";
            this.clmId.ReadOnly = true;
            this.clmId.Visible = false;
            // 
            // clmDelete
            // 
            this.clmDelete.HeaderText = "Delete";
            this.clmDelete.Name = "clmDelete";
            this.clmDelete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmDelete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.clmDelete.Width = 70;
            // 
            // clmAge
            // 
            this.clmAge.HeaderText = "Age";
            this.clmAge.Name = "clmAge";
            this.clmAge.ReadOnly = true;
            // 
            // clmBaby
            // 
            this.clmBaby.HeaderText = "Baby";
            this.clmBaby.Name = "clmBaby";
            this.clmBaby.ReadOnly = true;
            // 
            // clmDelivery
            // 
            this.clmDelivery.HeaderText = "Delivery";
            this.clmDelivery.Name = "clmDelivery";
            this.clmDelivery.ReadOnly = true;
            // 
            // clmSrNo
            // 
            this.clmSrNo.HeaderText = "Sr.No";
            this.clmSrNo.Name = "clmSrNo";
            this.clmSrNo.ReadOnly = true;
            this.clmSrNo.Width = 40;
            // 
            // ObstetricHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1012, 287);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTubeckomy);
            this.Controls.Add(this.btnAddAbortion);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAbortion);
            this.Controls.Add(this.gbBaby);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbMaritalStatus);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.txtLD);
            this.Controls.Add(this.txtYearsBack);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MinimizeBox = false;
            this.Name = "ObstetricHistory";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ObstetricHistory_Load);
            this.gbBaby.ResumeLayout(false);
            this.gbBaby.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaby)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox txtLD;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TextBox txtYearsBack;
        private System.Windows.Forms.ComboBox cmbMaritalStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbDelivery;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbBaby;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.GroupBox gbBaby;
        private System.Windows.Forms.DataGridView dgvBaby;
        private System.Windows.Forms.Button btnAddGrid;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnClearGrid;
        private System.Windows.Forms.Button btnAddAbortion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAbortion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTubeckomy;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBaby;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAge;
        private System.Windows.Forms.DataGridViewLinkColumn clmDelete;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmId;
    }
}