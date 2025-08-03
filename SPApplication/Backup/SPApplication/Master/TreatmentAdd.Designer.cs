namespace SPApplication.Master
{
    partial class TreatmentAdd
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
            this.txtTreatmentSearch = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.txtBP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPulse = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTreatmentAll = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRS = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCSV = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAdvice = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.rtbTreatment = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnAddTreatment = new System.Windows.Forms.Button();
            this.lbTreatment = new System.Windows.Forms.ListBox();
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
            this.lblHeader.Size = new System.Drawing.Size(958, 30);
            this.lblHeader.TabIndex = 11207;
            this.lblHeader.Text = "Treatment and Other Investigations";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTreatmentSearch
            // 
            this.txtTreatmentSearch.Location = new System.Drawing.Point(89, 33);
            this.txtTreatmentSearch.Name = "txtTreatmentSearch";
            this.txtTreatmentSearch.Size = new System.Drawing.Size(383, 23);
            this.txtTreatmentSearch.TabIndex = 11243;
            this.txtTreatmentSearch.TextChanged += new System.EventHandler(this.txtTreatmentSearch_TextChanged);
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(10, 37);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(61, 15);
            this.label31.TabIndex = 11242;
            this.label31.Text = "Treatment";
            // 
            // txtBP
            // 
            this.txtBP.Location = new System.Drawing.Point(606, 33);
            this.txtBP.Name = "txtBP";
            this.txtBP.Size = new System.Drawing.Size(82, 23);
            this.txtBP.TabIndex = 11245;
            this.txtBP.TextChanged += new System.EventHandler(this.txtBP_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(550, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(25, 15);
            this.label1.TabIndex = 11244;
            this.label1.Text = "B.P.";
            // 
            // txtPulse
            // 
            this.txtPulse.Location = new System.Drawing.Point(853, 33);
            this.txtPulse.Name = "txtPulse";
            this.txtPulse.Size = new System.Drawing.Size(82, 23);
            this.txtPulse.TabIndex = 11247;
            this.txtPulse.TextChanged += new System.EventHandler(this.txtPulse_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(814, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 15);
            this.label2.TabIndex = 11246;
            this.label2.Text = "Pulse";
            // 
            // txtTreatmentAll
            // 
            this.txtTreatmentAll.Location = new System.Drawing.Point(89, 260);
            this.txtTreatmentAll.Multiline = true;
            this.txtTreatmentAll.Name = "txtTreatmentAll";
            this.txtTreatmentAll.Size = new System.Drawing.Size(846, 129);
            this.txtTreatmentAll.TabIndex = 11248;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 257);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 15);
            this.label3.TabIndex = 11249;
            this.label3.Text = "Treatment All";
            // 
            // txtRS
            // 
            this.txtRS.Location = new System.Drawing.Point(606, 58);
            this.txtRS.Name = "txtRS";
            this.txtRS.Size = new System.Drawing.Size(329, 23);
            this.txtRS.TabIndex = 11251;
            this.txtRS.TextChanged += new System.EventHandler(this.txtRS_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(550, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 15);
            this.label4.TabIndex = 11250;
            this.label4.Text = "R.S.";
            // 
            // txtCSV
            // 
            this.txtCSV.Location = new System.Drawing.Point(606, 82);
            this.txtCSV.Name = "txtCSV";
            this.txtCSV.Size = new System.Drawing.Size(329, 23);
            this.txtCSV.TabIndex = 11253;
            this.txtCSV.TextChanged += new System.EventHandler(this.txtCSV_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(550, 86);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 15);
            this.label5.TabIndex = 11252;
            this.label5.Text = "C.V.S.";
            // 
            // txtAdvice
            // 
            this.txtAdvice.Location = new System.Drawing.Point(606, 107);
            this.txtAdvice.Multiline = true;
            this.txtAdvice.Name = "txtAdvice";
            this.txtAdvice.Size = new System.Drawing.Size(329, 71);
            this.txtAdvice.TabIndex = 11255;
            this.txtAdvice.TextChanged += new System.EventHandler(this.txtAdvice_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(550, 111);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 15);
            this.label6.TabIndex = 11254;
            this.label6.Text = "P/Advice";
            // 
            // txtAllergies
            // 
            this.txtAllergies.Location = new System.Drawing.Point(606, 182);
            this.txtAllergies.Multiline = true;
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.Size = new System.Drawing.Size(329, 70);
            this.txtAllergies.TabIndex = 11257;
            this.txtAllergies.TextChanged += new System.EventHandler(this.txtAllergies_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(549, 185);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 15);
            this.label7.TabIndex = 11256;
            this.label7.Text = "Allergies";
            // 
            // rtbTreatment
            // 
            this.rtbTreatment.Location = new System.Drawing.Point(89, 58);
            this.rtbTreatment.Multiline = true;
            this.rtbTreatment.Name = "rtbTreatment";
            this.rtbTreatment.Size = new System.Drawing.Size(383, 194);
            this.rtbTreatment.TabIndex = 11258;
            this.rtbTreatment.TextChanged += new System.EventHandler(this.rtbTreatment_TextChanged);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImage = global::SPApplication.Properties.Resources.ClearBlue;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(428, 395);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 11277;
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::SPApplication.Properties.Resources.SaveBlue;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Location = new System.Drawing.Point(348, 395);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 30);
            this.btnSave.TabIndex = 11276;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackgroundImage = global::SPApplication.Properties.Resources.ExitBlue;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Location = new System.Drawing.Point(509, 395);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.TabIndex = 11279;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnAddTreatment
            // 
            this.btnAddTreatment.BackColor = System.Drawing.Color.Blue;
            this.btnAddTreatment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTreatment.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTreatment.ForeColor = System.Drawing.Color.White;
            this.btnAddTreatment.Location = new System.Drawing.Point(478, 34);
            this.btnAddTreatment.Name = "btnAddTreatment";
            this.btnAddTreatment.Size = new System.Drawing.Size(20, 20);
            this.btnAddTreatment.TabIndex = 11280;
            this.btnAddTreatment.Text = "+";
            this.btnAddTreatment.UseVisualStyleBackColor = false;
            this.btnAddTreatment.Click += new System.EventHandler(this.btnAddTreatment_Click);
            // 
            // lbTreatment
            // 
            this.lbTreatment.FormattingEnabled = true;
            this.lbTreatment.ItemHeight = 15;
            this.lbTreatment.Location = new System.Drawing.Point(103, 58);
            this.lbTreatment.Name = "lbTreatment";
            this.lbTreatment.Size = new System.Drawing.Size(369, 199);
            this.lbTreatment.TabIndex = 11281;
            this.lbTreatment.Visible = false;
            this.lbTreatment.Click += new System.EventHandler(this.lbTreatment_Click);
            // 
            // TreatmentAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(957, 430);
            this.ControlBox = false;
            this.Controls.Add(this.lbTreatment);
            this.Controls.Add(this.btnAddTreatment);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.rtbTreatment);
            this.Controls.Add(this.txtAllergies);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtAdvice);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtCSV);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtRS);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTreatmentAll);
            this.Controls.Add(this.txtPulse);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBP);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTreatmentSearch);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "TreatmentAdd";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TextBox txtTreatmentSearch;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.TextBox txtBP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPulse;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTreatmentAll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRS;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCSV;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtAdvice;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAllergies;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox rtbTreatment;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnAddTreatment;
        private System.Windows.Forms.ListBox lbTreatment;
    }
}