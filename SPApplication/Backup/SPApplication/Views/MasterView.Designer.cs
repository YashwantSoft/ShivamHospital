namespace SPApplication.Views
{
    partial class MasterView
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
            this.btnPatient = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnAddExpensesHead = new System.Windows.Forms.Button();
            this.btnTreatment = new System.Windows.Forms.Button();
            this.btnAddMedicine = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPatient
            // 
            this.btnPatient.BackColor = System.Drawing.Color.SeaShell;
            this.btnPatient.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatient.ForeColor = System.Drawing.Color.Brown;
            this.btnPatient.Location = new System.Drawing.Point(17, 13);
            this.btnPatient.Name = "btnPatient";
            this.btnPatient.Size = new System.Drawing.Size(100, 100);
            this.btnPatient.TabIndex = 11309;
            this.btnPatient.Text = "Patient";
            this.btnPatient.UseVisualStyleBackColor = false;
            this.btnPatient.Click += new System.EventHandler(this.btnPatient_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.SeaShell;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.ForeColor = System.Drawing.Color.Brown;
            this.btnExit.Location = new System.Drawing.Point(567, 13);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 100);
            this.btnExit.TabIndex = 11307;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnAddExpensesHead
            // 
            this.btnAddExpensesHead.BackColor = System.Drawing.Color.SeaShell;
            this.btnAddExpensesHead.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAddExpensesHead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddExpensesHead.ForeColor = System.Drawing.Color.Brown;
            this.btnAddExpensesHead.Location = new System.Drawing.Point(457, 13);
            this.btnAddExpensesHead.Name = "btnAddExpensesHead";
            this.btnAddExpensesHead.Size = new System.Drawing.Size(100, 100);
            this.btnAddExpensesHead.TabIndex = 11305;
            this.btnAddExpensesHead.Text = "Expenses Head";
            this.btnAddExpensesHead.UseVisualStyleBackColor = false;
            this.btnAddExpensesHead.Click += new System.EventHandler(this.btnAddExpensesHead_Click);
            // 
            // btnTreatment
            // 
            this.btnTreatment.BackColor = System.Drawing.Color.SeaShell;
            this.btnTreatment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnTreatment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTreatment.ForeColor = System.Drawing.Color.Brown;
            this.btnTreatment.Location = new System.Drawing.Point(237, 13);
            this.btnTreatment.Name = "btnTreatment";
            this.btnTreatment.Size = new System.Drawing.Size(100, 100);
            this.btnTreatment.TabIndex = 11297;
            this.btnTreatment.Text = "Treatment";
            this.btnTreatment.UseVisualStyleBackColor = false;
            this.btnTreatment.Click += new System.EventHandler(this.btnTreatment_Click);
            // 
            // btnAddMedicine
            // 
            this.btnAddMedicine.BackColor = System.Drawing.Color.SeaShell;
            this.btnAddMedicine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddMedicine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMedicine.ForeColor = System.Drawing.Color.Brown;
            this.btnAddMedicine.Location = new System.Drawing.Point(347, 13);
            this.btnAddMedicine.Name = "btnAddMedicine";
            this.btnAddMedicine.Size = new System.Drawing.Size(100, 100);
            this.btnAddMedicine.TabIndex = 11295;
            this.btnAddMedicine.Text = "Add Medicine";
            this.btnAddMedicine.UseVisualStyleBackColor = false;
            this.btnAddMedicine.Click += new System.EventHandler(this.btnAddMedicine_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.SeaShell;
            this.btnAddUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.ForeColor = System.Drawing.Color.Brown;
            this.btnAddUser.Location = new System.Drawing.Point(127, 14);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(100, 100);
            this.btnAddUser.TabIndex = 11293;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // MasterView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(689, 126);
            this.ControlBox = false;
            this.Controls.Add(this.btnPatient);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnAddExpensesHead);
            this.Controls.Add(this.btnTreatment);
            this.Controls.Add(this.btnAddMedicine);
            this.Controls.Add(this.btnAddUser);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MasterView";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MasterView_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPatient;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnAddExpensesHead;
        private System.Windows.Forms.Button btnTreatment;
        private System.Windows.Forms.Button btnAddMedicine;
        private System.Windows.Forms.Button btnAddUser;
    }
}