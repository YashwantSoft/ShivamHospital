namespace SPApplication
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.lbHelp = new System.Windows.Forms.LinkLabel();
            this.lblCopyRights = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblDateTimeRunning = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.pbClientLogo = new System.Windows.Forms.PictureBox();
            this.btnIPDCasePaper = new System.Windows.Forms.Button();
            this.pbProductLogo = new System.Windows.Forms.PictureBox();
            this.btnMaster = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnTransaction = new System.Windows.Forms.Button();
            this.lblContactDetails = new System.Windows.Forms.Label();
            this.btnOPDCasePaper = new System.Windows.Forms.Button();
            this.btnPrescription = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbClientLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbProductLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // lbHelp
            // 
            this.lbHelp.AutoSize = true;
            this.lbHelp.Location = new System.Drawing.Point(1142, 655);
            this.lbHelp.Name = "lbHelp";
            this.lbHelp.Size = new System.Drawing.Size(32, 15);
            this.lbHelp.TabIndex = 11303;
            this.lbHelp.TabStop = true;
            this.lbHelp.Text = "Help";
            this.lbHelp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LbHelp_LinkClicked);
            // 
            // lblCopyRights
            // 
            this.lblCopyRights.AutoSize = true;
            this.lblCopyRights.ForeColor = System.Drawing.Color.Navy;
            this.lblCopyRights.Location = new System.Drawing.Point(12, 676);
            this.lblCopyRights.Name = "lblCopyRights";
            this.lblCopyRights.Size = new System.Drawing.Size(195, 15);
            this.lblCopyRights.TabIndex = 11302;
            this.lblCopyRights.Text = "Copyright @ 2020. 2dk Apps, Pune";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.ForeColor = System.Drawing.Color.Navy;
            this.lblVersion.Location = new System.Drawing.Point(1118, 676);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(85, 15);
            this.lblVersion.TabIndex = 11301;
            this.lblVersion.Text = "Version 8.0.12";
            // 
            // lblDateTimeRunning
            // 
            this.lblDateTimeRunning.BackColor = System.Drawing.Color.White;
            this.lblDateTimeRunning.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTimeRunning.ForeColor = System.Drawing.Color.Black;
            this.lblDateTimeRunning.Location = new System.Drawing.Point(892, 38);
            this.lblDateTimeRunning.Name = "lblDateTimeRunning";
            this.lblDateTimeRunning.Size = new System.Drawing.Size(348, 24);
            this.lblDateTimeRunning.TabIndex = 11304;
            this.lblDateTimeRunning.Text = "Date Time";
            this.lblDateTimeRunning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            this.lblUser.BackColor = System.Drawing.Color.White;
            this.lblUser.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.ForeColor = System.Drawing.Color.Black;
            this.lblUser.Location = new System.Drawing.Point(892, 6);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(348, 24);
            this.lblUser.TabIndex = 11307;
            this.lblUser.Text = "User:";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pbClientLogo
            // 
            this.pbClientLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbClientLogo.Location = new System.Drawing.Point(321, 111);
            this.pbClientLogo.Name = "pbClientLogo";
            this.pbClientLogo.Size = new System.Drawing.Size(592, 250);
            this.pbClientLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbClientLogo.TabIndex = 11300;
            this.pbClientLogo.TabStop = false;
            // 
            // btnIPDCasePaper
            // 
            this.btnIPDCasePaper.BackColor = System.Drawing.Color.White;
            this.btnIPDCasePaper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnIPDCasePaper.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIPDCasePaper.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnIPDCasePaper.Location = new System.Drawing.Point(254, 433);
            this.btnIPDCasePaper.Name = "btnIPDCasePaper";
            this.btnIPDCasePaper.Size = new System.Drawing.Size(100, 100);
            this.btnIPDCasePaper.TabIndex = 1;
            this.btnIPDCasePaper.UseVisualStyleBackColor = false;
            this.btnIPDCasePaper.Click += new System.EventHandler(this.btnIPDCasePaper_Click);
            // 
            // pbProductLogo
            // 
            this.pbProductLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbProductLogo.InitialImage = null;
            this.pbProductLogo.Location = new System.Drawing.Point(15, 12);
            this.pbProductLogo.Name = "pbProductLogo";
            this.pbProductLogo.Size = new System.Drawing.Size(147, 68);
            this.pbProductLogo.TabIndex = 11294;
            this.pbProductLogo.TabStop = false;
            // 
            // btnMaster
            // 
            this.btnMaster.BackColor = System.Drawing.Color.White;
            this.btnMaster.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaster.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnMaster.Location = new System.Drawing.Point(414, 433);
            this.btnMaster.Name = "btnMaster";
            this.btnMaster.Size = new System.Drawing.Size(100, 100);
            this.btnMaster.TabIndex = 2;
            this.btnMaster.UseVisualStyleBackColor = false;
            this.btnMaster.Click += new System.EventHandler(this.btnMaster_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.White;
            this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnReports.Location = new System.Drawing.Point(734, 433);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(100, 100);
            this.btnReports.TabIndex = 4;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.White;
            this.btnSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSettings.Location = new System.Drawing.Point(894, 433);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(100, 100);
            this.btnSettings.TabIndex = 5;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnExit.Location = new System.Drawing.Point(1054, 433);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 100);
            this.btnExit.TabIndex = 6;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnTransaction
            // 
            this.btnTransaction.BackColor = System.Drawing.Color.White;
            this.btnTransaction.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnTransaction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransaction.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnTransaction.Location = new System.Drawing.Point(574, 433);
            this.btnTransaction.Name = "btnTransaction";
            this.btnTransaction.Size = new System.Drawing.Size(100, 100);
            this.btnTransaction.TabIndex = 11308;
            this.btnTransaction.UseVisualStyleBackColor = false;
            this.btnTransaction.Click += new System.EventHandler(this.btnTransaction_Click);
            // 
            // lblContactDetails
            // 
            this.lblContactDetails.AutoSize = true;
            this.lblContactDetails.ForeColor = System.Drawing.Color.Navy;
            this.lblContactDetails.Location = new System.Drawing.Point(44, 660);
            this.lblContactDetails.Name = "lblContactDetails";
            this.lblContactDetails.Size = new System.Drawing.Size(120, 15);
            this.lblContactDetails.TabIndex = 11309;
            this.lblContactDetails.Text = "Mobile-9822837797";
            // 
            // btnOPDCasePaper
            // 
            this.btnOPDCasePaper.BackColor = System.Drawing.Color.White;
            this.btnOPDCasePaper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnOPDCasePaper.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOPDCasePaper.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnOPDCasePaper.Location = new System.Drawing.Point(94, 433);
            this.btnOPDCasePaper.Name = "btnOPDCasePaper";
            this.btnOPDCasePaper.Size = new System.Drawing.Size(100, 100);
            this.btnOPDCasePaper.TabIndex = 11310;
            this.btnOPDCasePaper.UseVisualStyleBackColor = false;
            this.btnOPDCasePaper.Click += new System.EventHandler(this.btnOPDCasePaper_Click);
            // 
            // btnPrescription
            // 
            this.btnPrescription.BackColor = System.Drawing.Color.White;
            this.btnPrescription.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrescription.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPrescription.Location = new System.Drawing.Point(414, 551);
            this.btnPrescription.Name = "btnPrescription";
            this.btnPrescription.Size = new System.Drawing.Size(100, 100);
            this.btnPrescription.TabIndex = 11311;
            this.btnPrescription.UseVisualStyleBackColor = false;
            this.btnPrescription.Visible = false;
            this.btnPrescription.Click += new System.EventHandler(this.btnPrescription_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1248, 698);
            this.ControlBox = false;
            this.Controls.Add(this.btnPrescription);
            this.Controls.Add(this.btnOPDCasePaper);
            this.Controls.Add(this.lblContactDetails);
            this.Controls.Add(this.btnTransaction);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblDateTimeRunning);
            this.Controls.Add(this.lbHelp);
            this.Controls.Add(this.lblCopyRights);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.pbClientLogo);
            this.Controls.Add(this.btnIPDCasePaper);
            this.Controls.Add(this.pbProductLogo);
            this.Controls.Add(this.btnMaster);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnExit);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Dashboard_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pbClientLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbProductLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnMaster;
        private System.Windows.Forms.PictureBox pbProductLogo;
        private System.Windows.Forms.Button btnIPDCasePaper;
        private System.Windows.Forms.PictureBox pbClientLogo;
        private System.Windows.Forms.LinkLabel lbHelp;
        private System.Windows.Forms.Label lblCopyRights;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblDateTimeRunning;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnTransaction;
        private System.Windows.Forms.Label lblContactDetails;
        private System.Windows.Forms.Button btnOPDCasePaper;
        private System.Windows.Forms.Button btnPrescription;
    }
}