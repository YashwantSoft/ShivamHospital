using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPApplication.Master;
using System.Configuration;
using System.IO;
using BusinessLayerUtility;
using SPApplication.Authentication;
using SPApplication.Comman;
using SPApplication.Views;
using SPApplication.OPD;

namespace SPApplication
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        
        ToolTip objToolTip = new ToolTip();
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AddToolTip()
        {
            //objToolTip.SetToolTip(btnAddMedicine, "Add New Medicine");
            //objToolTip.SetToolTip(btnAddMedicine, "Add Doctor");
            objToolTip.SetToolTip(btnAppointment, "Appointment");
            objToolTip.SetToolTip(btnReports, "Select Reports");
            objToolTip.SetToolTip(btnSettings, "Settings");
            //objToolTip.SetToolTip(btnBackup, "Backup");
            objToolTip.SetToolTip(btnExit, "Exit");

            objRL.FillColor_Buttons_PlusMinus(btnAppointment);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            AddToolTip();
            StartTimer();
            lblUserName.Text +=BusinessLayer.UserName_Static;
        }

        System.Windows.Forms.Timer tmr = null;
        private void StartTimer()
        {
            tmr = new System.Windows.Forms.Timer();
            tmr.Interval = 1000;
            tmr.Tick += new EventHandler(tmr_Tick);
            tmr.Enabled = true;
        }

        void tmr_Tick(object sender, EventArgs e)
        {
            lblDateTimeRunning.Text = DateTime.Now.ToString("dd/MMM/yyyy hh:MM ss tt");
        }

        private void btnPatientFirstVisit_Click(object sender, EventArgs e)
        {
            OPD_Registration objPV = new OPD_Registration();
            objPV.ShowDialog(this);
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            DBBackup();
        }

        protected void DBBackup()
        {
            string DateF = DateTime.Now.Date.ToString("dd-MMM-yyyy");
            string FileName = "ConstructionDB-" + DateF + ".mdb";

            SaveFileDialog sf = new SaveFileDialog();
            // sf.Filter = "Access Database files (*.mdb)";

            sf.Filter = "Access files (*.mdb)|*.mdb|All files (*.*)|*.*";

            // Feed the dummy name to the save dialog
            sf.FileName = FileName;

            if (sf.ShowDialog() == DialogResult.OK)
            {
                string RPath = objBL.conString;
                string savePath = Path.GetDirectoryName(sf.FileName);
                string FilePath = RPath + "ConstructionDB.mdb";

                FileInfo FIDBFile = new FileInfo(FilePath);
                FileName = "" + savePath + "\\" + FileName;

                if (FIDBFile.Exists == true)
                {
                    FileInfo fiNew = new FileInfo(FileName);
                    fiNew.Delete();
                    FIDBFile.CopyTo(FileName);
                }
                else
                    FIDBFile.CopyTo(FileName);

                MessageBox.Show("Database backup successfully");
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportList objForm = new ReportList();
            objForm.ShowDialog(this);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            MenuSettings objForm = new MenuSettings();
            objForm.ShowDialog(this);
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            OPD.Appointment objForm = new SPApplication.OPD.Appointment();
            objForm.ShowDialog(this);
        }
      
        private void btnMaster_Click(object sender, EventArgs e)
        {
            MasterView objForm = new MasterView();
            objForm.ShowDialog(this);
        }

        private void btnTransaction_Click(object sender, EventArgs e)
        {
            TransactionView objForm = new TransactionView();
            objForm.ShowDialog(this);
        }

        private void btnDoctorDashboard_Click(object sender, EventArgs e)
        {
            DoctorDashboard objForm = new DoctorDashboard();
            objForm.ShowDialog(this);
        }
    }
}
