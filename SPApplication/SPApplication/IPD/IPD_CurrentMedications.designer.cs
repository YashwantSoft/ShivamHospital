namespace SEApplication
{
    partial class IPD_CurrentMedications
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
            this.dgvCurrentMedication = new System.Windows.Forms.DataGridView();
            this.clmSrNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmNameofDrug = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmHowManyTimesPerDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmSince = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSubstance = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDrugCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmHowOftenDidYouUseThis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmHowManyYearsDidYouUseThis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmWhenDidYouLastUseThis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentMedication)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubstance)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCurrentMedication
            // 
            this.dgvCurrentMedication.AllowUserToResizeColumns = false;
            this.dgvCurrentMedication.AllowUserToResizeRows = false;
            this.dgvCurrentMedication.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvCurrentMedication.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCurrentMedication.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmSrNo,
            this.clmNameofDrug,
            this.clmDose,
            this.clmHowManyTimesPerDay,
            this.clmSince});
            this.dgvCurrentMedication.Location = new System.Drawing.Point(8, 33);
            this.dgvCurrentMedication.Name = "dgvCurrentMedication";
            this.dgvCurrentMedication.RowHeadersVisible = false;
            this.dgvCurrentMedication.Size = new System.Drawing.Size(871, 219);
            this.dgvCurrentMedication.TabIndex = 0;
            this.dgvCurrentMedication.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCurrentMedication_CellEndEdit);
            this.dgvCurrentMedication.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCurrentMedication_CellLeave);
            this.dgvCurrentMedication.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvCurrentMedication_EditingControlShowing);
            this.dgvCurrentMedication.RowLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCurrentMedication_RowLeave);
            // 
            // clmSrNo
            // 
            this.clmSrNo.HeaderText = "Sr.No";
            this.clmSrNo.Name = "clmSrNo";
            this.clmSrNo.ReadOnly = true;
            this.clmSrNo.Width = 50;
            // 
            // clmNameofDrug
            // 
            this.clmNameofDrug.HeaderText = "Name of drug";
            this.clmNameofDrug.Name = "clmNameofDrug";
            this.clmNameofDrug.Width = 300;
            // 
            // clmDose
            // 
            this.clmDose.HeaderText = "Dose";
            this.clmDose.Name = "clmDose";
            // 
            // clmHowManyTimesPerDay
            // 
            this.clmHowManyTimesPerDay.HeaderText = "How Many Times Per Day";
            this.clmHowManyTimesPerDay.Name = "clmHowManyTimesPerDay";
            this.clmHowManyTimesPerDay.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmHowManyTimesPerDay.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.clmHowManyTimesPerDay.Width = 200;
            // 
            // clmSince
            // 
            this.clmSince.HeaderText = "Since";
            this.clmSince.Name = "clmSince";
            this.clmSince.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmSince.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.clmSince.Width = 150;
            // 
            // dgvSubstance
            // 
            this.dgvSubstance.AllowUserToResizeColumns = false;
            this.dgvSubstance.AllowUserToResizeRows = false;
            this.dgvSubstance.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvSubstance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubstance.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.clmDrugCategory,
            this.clmHowOftenDidYouUseThis,
            this.clmHowManyYearsDidYouUseThis,
            this.clmWhenDidYouLastUseThis});
            this.dgvSubstance.Location = new System.Drawing.Point(8, 271);
            this.dgvSubstance.Name = "dgvSubstance";
            this.dgvSubstance.RowHeadersVisible = false;
            this.dgvSubstance.Size = new System.Drawing.Size(871, 196);
            this.dgvSubstance.TabIndex = 1;
            this.dgvSubstance.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSubstance_CellClick);
            this.dgvSubstance.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSubstance_CellEndEdit);
            this.dgvSubstance.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSubstance_CellLeave);
            this.dgvSubstance.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvSubstance_EditingControlShowing);
            this.dgvSubstance.RowLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSubstance_RowLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(408, 254);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 15);
            this.label1.TabIndex = 11136;
            this.label1.Text = "Substance Use";
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(-1, -1);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(887, 30);
            this.lblHeader.TabIndex = 11180;
            this.lblHeader.Text = "Current Medications";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(485, 473);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 4;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(406, 473);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 3;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(327, 473);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 2;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Sr.No";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 50;
            // 
            // clmDrugCategory
            // 
            this.clmDrugCategory.HeaderText = "Drug Category";
            this.clmDrugCategory.Name = "clmDrugCategory";
            this.clmDrugCategory.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmDrugCategory.Width = 120;
            // 
            // clmHowOftenDidYouUseThis
            // 
            this.clmHowOftenDidYouUseThis.HeaderText = "How much & How often did you use this?";
            this.clmHowOftenDidYouUseThis.Name = "clmHowOftenDidYouUseThis";
            this.clmHowOftenDidYouUseThis.Width = 270;
            // 
            // clmHowManyYearsDidYouUseThis
            // 
            this.clmHowManyYearsDidYouUseThis.HeaderText = "How many years did you use this?";
            this.clmHowManyYearsDidYouUseThis.Name = "clmHowManyYearsDidYouUseThis";
            this.clmHowManyYearsDidYouUseThis.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmHowManyYearsDidYouUseThis.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.clmHowManyYearsDidYouUseThis.Width = 200;
            // 
            // clmWhenDidYouLastUseThis
            // 
            this.clmWhenDidYouLastUseThis.HeaderText = "When did you last use this ?";
            this.clmWhenDidYouLastUseThis.Name = "clmWhenDidYouLastUseThis";
            this.clmWhenDidYouLastUseThis.Width = 200;
            // 
            // IPD_CurrentMedications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(886, 508);
            this.ControlBox = false;
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvSubstance);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgvCurrentMedication);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IPD_CurrentMedications";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.CurrentMedications_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrentMedication)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubstance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCurrentMedication;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvSubstance;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSrNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmNameofDrug;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDose;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmHowManyTimesPerDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmSince;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDrugCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmHowOftenDidYouUseThis;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmHowManyYearsDidYouUseThis;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmWhenDidYouLastUseThis;
    }
}