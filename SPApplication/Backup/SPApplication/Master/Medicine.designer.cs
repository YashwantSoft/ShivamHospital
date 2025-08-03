namespace SPApplication.Master
{
    partial class Medicine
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
            this.txtMedicineName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDose = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbMedicineType = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtSearchMedicine = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.rbAfterMeal = new System.Windows.Forms.RadioButton();
            this.rbBeforeMeal = new System.Windows.Forms.RadioButton();
            this.cbNight = new System.Windows.Forms.CheckBox();
            this.cbAfternoon = new System.Windows.Forms.CheckBox();
            this.cbMorning = new System.Windows.Forms.CheckBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtMedicineName
            // 
            this.txtMedicineName.Location = new System.Drawing.Point(213, 59);
            this.txtMedicineName.Name = "txtMedicineName";
            this.txtMedicineName.Size = new System.Drawing.Size(366, 23);
            this.txtMedicineName.TabIndex = 1;
            this.txtMedicineName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMedicineName_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(64, 62);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 15);
            this.label6.TabIndex = 33;
            this.label6.Text = "MEDICINE NAME";
            // 
            // txtDose
            // 
            this.txtDose.Location = new System.Drawing.Point(213, 83);
            this.txtDose.Name = "txtDose";
            this.txtDose.Size = new System.Drawing.Size(366, 23);
            this.txtDose.TabIndex = 2;
            this.txtDose.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDescription_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(64, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 15);
            this.label3.TabIndex = 32;
            this.label3.Text = "DOSE";
            // 
            // cmbMedicineType
            // 
            this.cmbMedicineType.FormattingEnabled = true;
            this.cmbMedicineType.Items.AddRange(new object[] {
            "Tab",
            "Inj",
            "GEL",
            "Satc",
            "Lot",
            "Neb",
            "SYP",
            "CAP",
            "Liq",
            "Oint",
            "MW",
            "GP",
            "Powder",
            "TP",
            "Tooth Brush"});
            this.cmbMedicineType.Location = new System.Drawing.Point(213, 35);
            this.cmbMedicineType.Name = "cmbMedicineType";
            this.cmbMedicineType.Size = new System.Drawing.Size(126, 23);
            this.cmbMedicineType.TabIndex = 0;
            this.cmbMedicineType.Leave += new System.EventHandler(this.cmbMedicineType_Leave);
            this.cmbMedicineType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbMedicineType_KeyDown);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(64, 39);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(89, 15);
            this.label16.TabIndex = 116;
            this.label16.Text = "MEDICINE TYPE";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(8, 238);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(682, 355);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.BackColor = System.Drawing.Color.White;
            this.txtSearchMedicine.Location = new System.Drawing.Point(213, 211);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.Size = new System.Drawing.Size(366, 23);
            this.txtSearchMedicine.TabIndex = 7;
            this.txtSearchMedicine.TextChanged += new System.EventHandler(this.txtSearchMedicine_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(113, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 15);
            this.label1.TabIndex = 119;
            this.label1.Text = "Search Medicine";
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(699, 30);
            this.lblHeader.TabIndex = 120;
            this.lblHeader.Text = "Medicine";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = global::SPApplication.Properties.Resources.ExitBlue;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(454, 175);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 6;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImage = global::SPApplication.Properties.Resources.ClearBlue;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(359, 175);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 5;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::SPApplication.Properties.Resources.DeleteBlue;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.Enabled = false;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Location = new System.Drawing.Point(264, 175);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::SPApplication.Properties.Resources.SaveBlue;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(169, 175);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 3;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // rbAfterMeal
            // 
            this.rbAfterMeal.AutoSize = true;
            this.rbAfterMeal.Location = new System.Drawing.Point(337, 152);
            this.rbAfterMeal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbAfterMeal.Name = "rbAfterMeal";
            this.rbAfterMeal.Size = new System.Drawing.Size(89, 19);
            this.rbAfterMeal.TabIndex = 11296;
            this.rbAfterMeal.TabStop = true;
            this.rbAfterMeal.Text = "AFTER MEAL";
            this.rbAfterMeal.UseVisualStyleBackColor = true;
            this.rbAfterMeal.CheckedChanged += new System.EventHandler(this.rbAfterMeal_CheckedChanged);
            // 
            // rbBeforeMeal
            // 
            this.rbBeforeMeal.AutoSize = true;
            this.rbBeforeMeal.Location = new System.Drawing.Point(212, 152);
            this.rbBeforeMeal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbBeforeMeal.Name = "rbBeforeMeal";
            this.rbBeforeMeal.Size = new System.Drawing.Size(98, 19);
            this.rbBeforeMeal.TabIndex = 11295;
            this.rbBeforeMeal.TabStop = true;
            this.rbBeforeMeal.Text = "BEFORE MEAL";
            this.rbBeforeMeal.UseVisualStyleBackColor = true;
            this.rbBeforeMeal.CheckedChanged += new System.EventHandler(this.rbBeforeMeal_CheckedChanged);
            // 
            // cbNight
            // 
            this.cbNight.AutoSize = true;
            this.cbNight.Location = new System.Drawing.Point(426, 132);
            this.cbNight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbNight.Name = "cbNight";
            this.cbNight.Size = new System.Drawing.Size(60, 19);
            this.cbNight.TabIndex = 11294;
            this.cbNight.Text = "NIGHT";
            this.cbNight.UseVisualStyleBackColor = true;
            this.cbNight.CheckedChanged += new System.EventHandler(this.cbNight_CheckedChanged);
            // 
            // cbAfternoon
            // 
            this.cbAfternoon.AutoSize = true;
            this.cbAfternoon.Location = new System.Drawing.Point(311, 132);
            this.cbAfternoon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbAfternoon.Name = "cbAfternoon";
            this.cbAfternoon.Size = new System.Drawing.Size(92, 19);
            this.cbAfternoon.TabIndex = 11293;
            this.cbAfternoon.Text = "AFTERNOON";
            this.cbAfternoon.UseVisualStyleBackColor = true;
            this.cbAfternoon.CheckedChanged += new System.EventHandler(this.cbAfternoon_CheckedChanged);
            // 
            // cbMorning
            // 
            this.cbMorning.AutoSize = true;
            this.cbMorning.Location = new System.Drawing.Point(214, 132);
            this.cbMorning.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbMorning.Name = "cbMorning";
            this.cbMorning.Size = new System.Drawing.Size(81, 19);
            this.cbMorning.TabIndex = 11292;
            this.cbMorning.Text = "MORNING";
            this.cbMorning.UseVisualStyleBackColor = true;
            this.cbMorning.CheckedChanged += new System.EventHandler(this.cbMorning_CheckedChanged);
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(213, 107);
            this.txtQty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(126, 23);
            this.txtQty.TabIndex = 11291;
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQty_KeyPress);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(64, 108);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(29, 15);
            this.label8.TabIndex = 11290;
            this.label8.Text = "QTY.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(64, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 15);
            this.label2.TabIndex = 11297;
            this.label2.Text = "DAILY DOSE INSTRUCTION";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(64, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 15);
            this.label4.TabIndex = 11298;
            this.label4.Text = "INSTRUCTION";
            // 
            // Medicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(698, 598);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rbAfterMeal);
            this.Controls.Add(this.rbBeforeMeal);
            this.Controls.Add(this.cbNight);
            this.Controls.Add(this.cbAfternoon);
            this.Controls.Add(this.cbMorning);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.txtSearchMedicine);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cmbMedicineType);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtMedicineName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtDose);
            this.Controls.Add(this.label3);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Medicine";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Medicine_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMedicineName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDose;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbMedicineType;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtSearchMedicine;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.RadioButton rbAfterMeal;
        private System.Windows.Forms.RadioButton rbBeforeMeal;
        private System.Windows.Forms.CheckBox cbNight;
        private System.Windows.Forms.CheckBox cbAfternoon;
        private System.Windows.Forms.CheckBox cbMorning;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
    }
}