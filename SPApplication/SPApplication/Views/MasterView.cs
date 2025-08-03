using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;
using SPApplication.Comman;
using SPApplication.Master;

namespace SPApplication.Views
{
    public partial class MasterView : Form
    {

        ToolTip objToolTip = new ToolTip();
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        public MasterView()
        {
            InitializeComponent();
            btnPatient.BackgroundImage = BusinessResources.Patients;
            btnAddUser.BackgroundImage = BusinessResources.Users;
            btnClinicalDiagnosis.BackgroundImage = BusinessResources.Diagnosis;
            btnAddMedicine.BackgroundImage = BusinessResources.Medicines;
            btnAddExpensesHead.BackgroundImage = BusinessResources.ExpensesHeads;
            btnChiefComplaint.BackgroundImage = BusinessResources.ChiefComplaints;
            btnInvestigations.BackgroundImage = BusinessResources.Investigation;
            btnAdvice.BackgroundImage = BusinessResources.Advice;
            btnParticulars.BackgroundImage = BusinessResources.BillParticulars;
            btnClinicInformation.BackgroundImage = BusinessResources.ClinicInfo;

            btnPreviousHistory.BackgroundImage = BusinessResources.PreviousHistory;
            btnMenstrualHistory.BackgroundImage = BusinessResources.MenstrualHistory;
            btnRemarks.BackgroundImage = BusinessResources.Remarks;
            btnProcedureMaster.BackgroundImage = BusinessResources.Procedure;
            btnExit.BackgroundImage = BusinessResources.Exit;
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

        private void btnPatient_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;  
            Patient objForm = new Patient();
            objForm.ShowDialog(this);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            User objForm = new User();
            objForm.ShowDialog(this);
        }

        

        private void btnAddExpensesHead_Click(object sender, EventArgs e)
        {
            ExpensesHead objForm = new ExpensesHead();
            objForm.ShowDialog(this);
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            Medicine objForm = new Medicine();
            objForm.ShowDialog(this);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void MasterView_Load(object sender, EventArgs e)
        {

        }

        private void btnClinicalDiagnosis_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            ClinicalDiagnosis objForm = new ClinicalDiagnosis();
            objForm.ShowDialog(this);
        }

        private void btnParticulars_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            BillParticulars objForm = new BillParticulars();
            objForm.ShowDialog(this);
        }

        private void btnChiefComplaint_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            ChiefComplaint objForm = new ChiefComplaint();
            objForm.ShowDialog(this);
        }

        private void btnInvestigations_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            Investigation objForm = new Investigation();
            objForm.ShowDialog(this);
        }

        private void btnAdvice_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            AdviceMaster objForm = new AdviceMaster();
            objForm.ShowDialog(this);
        }

        private void btnClinicInformation_Click(object sender, EventArgs e)
        {
            ClinicInfo objForm = new ClinicInfo();
            objForm.ShowDialog(this);
        }

        private void btnPreviousHistory_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            PreviousHistory objForm = new PreviousHistory();
            objForm.ShowDialog(this);
        }

        private void btnProcedureMaster_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            ProcedureMaster objForm = new ProcedureMaster();
            objForm.ShowDialog(this);
        }

        private void btnMenstrualHistory_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            MenstrualHistoryMaster objForm = new MenstrualHistoryMaster();
            objForm.ShowDialog(this);
        }

        private void btnRemarks_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = false;
            RemarksMaster objForm = new RemarksMaster();
            objForm.ShowDialog(this);
        }
    }
}
