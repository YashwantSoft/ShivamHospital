namespace SPApplication.OPD
{
    partial class MenstrualHistory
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
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtGA = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAddMenstrualHistoryMaster = new System.Windows.Forms.Button();
            this.label36 = new System.Windows.Forms.Label();
            this.txtMenstrualHistory = new System.Windows.Forms.TextBox();
            this.dtpLMP = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.dtpEDD = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.Blue;
            this.lblHeader.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(-3, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(791, 30);
            this.lblHeader.TabIndex = 11184;
            this.lblHeader.Text = "Change Password";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 15);
            this.label4.TabIndex = 11190;
            this.label4.Text = "Estimated Due Date";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 15);
            this.label3.TabIndex = 11189;
            this.label3.Text = "LMP";
            // 
            // txtGA
            // 
            this.txtGA.Location = new System.Drawing.Point(129, 109);
            this.txtGA.Name = "txtGA";
            this.txtGA.PasswordChar = '*';
            this.txtGA.Size = new System.Drawing.Size(605, 23);
            this.txtGA.TabIndex = 11185;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 15);
            this.label2.TabIndex = 11188;
            this.label2.Text = "G. A.";
            // 
            // btnAddMenstrualHistoryMaster
            // 
            this.btnAddMenstrualHistoryMaster.BackColor = System.Drawing.Color.Blue;
            this.btnAddMenstrualHistoryMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMenstrualHistoryMaster.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddMenstrualHistoryMaster.ForeColor = System.Drawing.Color.White;
            this.btnAddMenstrualHistoryMaster.Location = new System.Drawing.Point(740, 35);
            this.btnAddMenstrualHistoryMaster.Name = "btnAddMenstrualHistoryMaster";
            this.btnAddMenstrualHistoryMaster.Size = new System.Drawing.Size(25, 26);
            this.btnAddMenstrualHistoryMaster.TabIndex = 11464;
            this.btnAddMenstrualHistoryMaster.Text = "T";
            this.btnAddMenstrualHistoryMaster.UseVisualStyleBackColor = false;
            this.btnAddMenstrualHistoryMaster.Click += new System.EventHandler(this.btnAddMenstrualHistoryMaster_Click);
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(14, 39);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(107, 15);
            this.label36.TabIndex = 11465;
            this.label36.Text = "Menstrual History";
            // 
            // txtMenstrualHistory
            // 
            this.txtMenstrualHistory.Font = new System.Drawing.Font("Calibri", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMenstrualHistory.Location = new System.Drawing.Point(129, 35);
            this.txtMenstrualHistory.Multiline = true;
            this.txtMenstrualHistory.Name = "txtMenstrualHistory";
            this.txtMenstrualHistory.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtMenstrualHistory.Size = new System.Drawing.Size(605, 73);
            this.txtMenstrualHistory.TabIndex = 11463;
            // 
            // dtpLMP
            // 
            this.dtpLMP.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLMP.Location = new System.Drawing.Point(129, 133);
            this.dtpLMP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpLMP.Name = "dtpLMP";
            this.dtpLMP.Size = new System.Drawing.Size(110, 23);
            this.dtpLMP.TabIndex = 11466;
            this.dtpLMP.TabStop = false;
            this.dtpLMP.ValueChanged += new System.EventHandler(this.dtpLMP_ValueChanged);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(240, 189);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 11467;
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(319, 189);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11468;
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDelete.Location = new System.Drawing.Point(398, 189);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 11469;
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(477, 189);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 11470;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // dtpEDD
            // 
            this.dtpEDD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEDD.Location = new System.Drawing.Point(129, 157);
            this.dtpEDD.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpEDD.Name = "dtpEDD";
            this.dtpEDD.Size = new System.Drawing.Size(110, 23);
            this.dtpEDD.TabIndex = 11473;
            this.dtpEDD.TabStop = false;
            // 
            // MenstrualHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 227);
            this.ControlBox = false;
            this.Controls.Add(this.dtpEDD);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.dtpLMP);
            this.Controls.Add(this.btnAddMenstrualHistoryMaster);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.txtMenstrualHistory);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtGA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MenstrualHistory";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MenstrualHistory_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtGA;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAddMenstrualHistoryMaster;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox txtMenstrualHistory;
        private System.Windows.Forms.DateTimePicker dtpLMP;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DateTimePicker dtpEDD;
    }
}