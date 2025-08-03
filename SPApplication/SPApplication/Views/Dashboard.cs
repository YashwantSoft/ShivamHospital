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
using System.Diagnostics;
using SPApplication.IPD;

namespace SPApplication
{
    public partial class Dashboard : Form
    {
        ToolTip objToolTip = new ToolTip();
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();        
        public Dashboard()
        {
            InitializeComponent();
            btnOPDCasePaper.BackgroundImage = BusinessResources.OPDCasePaper;
            btnPrescription.BackgroundImage = BusinessResources.Prescription;
            btnIPDCasePaper.BackgroundImage = BusinessResources.IPDCasePaper;
         
            btnMaster.BackgroundImage = BusinessResources.Masters;
            btnTransaction.BackgroundImage = BusinessResources.Transaction;
            btnReports.BackgroundImage = BusinessResources.Reports;
            btnSettings.BackgroundImage = BusinessResources.Settings;
            btnExit.BackgroundImage = BusinessResources.Exit;
            pbClientLogo.Image = BusinessResources.ClientLogo;
            pbProductLogo.Image = BusinessResources.ClinicProLogo;
            lblCopyRights.ForeColor = objDL.GetBackgroundColor();
            lblVersion.ForeColor = objDL.GetBackgroundColor();
            lblUser.ForeColor = objDL.GetBackgroundColor();
            lblDateTimeRunning.ForeColor = objDL.GetBackgroundColor();
           
            objDL.SetLabelDesign_ForeColor(lblContactDetails, BusinessResources.LBL_CONTACTDETAILS);
            objDL.SetLabelDesign_ForeColor(lblCopyRights, BusinessResources.LBL_COPYRIGHTS);
            objDL.SetLabelDesign_ForeColor(lblVersion, BusinessResources.LBL_VERSION);
            objDL.SetLabelDesign_ForeColor(lbHelp, BusinessResources.LBL_HELP);

            lblUser.Text = "Welcome " + BusinessLayer.UserName_Full_Static + " | " + BusinessLayer.UserType;
        }

        //private const int CS_DropShadow = 0x00020000;
        //protected override CreateParams CreateParams
        //{
        //    get
        //    {
        //        CreateParams cp = base.CreateParams;
        //        cp.ClassStyle |= CS_DropShadow;
        //        return cp;
        //    }
        //}
        
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AddToolTip()
        {
            //objToolTip.SetToolTip(btnAddMedicine, "Add New Medicine");
            //objToolTip.SetToolTip(btnAddMedicine, "Add Doctor");
            objToolTip.SetToolTip(btnReports, "Select Reports");
            objToolTip.SetToolTip(btnSettings, "Settings");
            //objToolTip.SetToolTip(btnBackup, "Backup");
            objToolTip.SetToolTip(btnExit, "Exit");

            //objDL.SetPlusButtonDesign(btnAppointment);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            AddToolTip();
            StartTimer();
            this.Icon = BusinessResources.SNHICO;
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
            lblDateTimeRunning.Text = DateTime.Now.ToString("dddd , dd/MMM/yyyy, hh:mm:ss tt");
        }

       

        private void btnBackup_Click(object sender, EventArgs e)
        {
            DBBackup();
        }

        protected void DBBackup()
        {
            string DateF = DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY);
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
            if (objRL.User_Accessibility("Reports"))
            {
                ReportList objForm = new ReportList();
                objForm.ShowDialog(this);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            MenuSettings objForm = new MenuSettings();
            objForm.ShowDialog(this);
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            if (objRL.User_Accessibility("Appointment"))
            {
                OPD.Appointment objForm = new SPApplication.OPD.Appointment();
                objForm.ShowDialog(this);
            }
        }
      
        private void btnMaster_Click(object sender, EventArgs e)
        {
            if (objRL.User_Accessibility("Master"))
            {
                MasterView objForm = new MasterView();
                objForm.ShowDialog(this);
            }
        }

        private void btnIPDCasePaper_Click(object sender, EventArgs e)
        {
            //if (objRL.User_Accessibility("OPD"))
            //{
            //    OPD_Registration objForm = new OPD_Registration();
            //    objForm.ShowDialog(this);
            //}

            IPDNew objForm = new IPDNew();
            objForm.ShowDialog(this);

            //IPD_Registration objForm = new IPD_Registration();
            //objForm.ShowDialog(this);
        }

        private void btnRegistrationIPD_Click(object sender, EventArgs e)
        {
            if (objRL.User_Accessibility("OPD"))
            {
                objQL.OPDIPDFlag = "Ipd";
                IPD_Registration objForm = new IPD_Registration();
                objForm.ShowDialog(this);
            }
        }

        private void Dashboard_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                OPD.Appointment objForm = new SPApplication.OPD.Appointment();
                objForm.ShowDialog(this);
            }

            if (e.KeyCode == Keys.F3)
            {
                OPD.OPD_Registration objForm = new OPD.OPD_Registration();
                objForm.ShowDialog(this);
            }

            if (e.KeyCode == Keys.F4)
            {
                Views.MasterView objForm = new Views.MasterView();
                objForm.ShowDialog(this);
            }

            if (e.KeyCode == Keys.F6)
            {
                Views.TransactionView objForm = new Views.TransactionView();
                objForm.ShowDialog(this);
            }

            if (e.KeyCode == Keys.F7)
            {
                ReportList objForm = new ReportList();
                objForm.ShowDialog(this);
            }

            if (e.KeyCode == Keys.F9)
            {
                MenuSettings objForm = new MenuSettings();
                objForm.ShowDialog(this);
            }
        }

        private void LbHelp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ProcessStartInfo sInfo = new ProcessStartInfo(BusinessResources.LBL_HELPLINK);
            Process.Start(sInfo);
        }

        private void btnTransaction_Click(object sender, EventArgs e)
        {
            TransactionView objForm = new TransactionView();
            objForm.ShowDialog(this);
        }

        private void btnOPDCasePaper_Click(object sender, EventArgs e)
        {
            OPDNew objForm = new OPDNew();
            objForm.ShowDialog(this);
        }

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            objQL.PresFlag = true;
            objQL.OPDIPDFlag = "New";
            //objQL.PatientId = PatientId;
            objQL.TypeOPDIPD = "OPD";
            Prescription objForm = new Prescription();
            objForm.ShowDialog(this);
        }
    }
}
