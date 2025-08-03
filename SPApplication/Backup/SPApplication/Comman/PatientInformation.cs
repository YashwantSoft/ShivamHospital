using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Comman
{
    public partial class PatientInformation : Form
    {
        public PatientInformation()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        int TableID = 0;
        int  CalculateYear_Age = 0;

        private void PatientInformation_Load(object sender, EventArgs e)
        {
            ClearAll();
            Fill_Record();
            btnSave.Focus();
        }

        public void ClearAll()
        {
            txtInchargeConsultant.Text = "";
            dtpDate.Value = DateTime.Now.Date;
            dtpDOB.Value = DateTime.Now.Date;
            cmbSalutation.SelectedIndex = -1;
            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtMiddleName.Text = "";
            cmbSex.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Now.Date;
            cmbDrugAllergies.SelectedIndex = -1;
            CalculateYear_Age = 0;
            txtIfYesToWhatDrugs.Text = "";
            cmbOccupation.Text = "";
            txtAddress.Text = "";
            txtEmail.Text = "";
            txtMobileNumber.Text = "";
        }

        protected void Fill_Record()
        {
            if (RedundancyLogics.Patient_ID != 0)
            {
                TableID = 0;
                DataSet ds = new DataSet();
                objBL.Query = "select ID,PatientRegistrationNumber,EntryDate,Salutation,LastName,FirstName,MiddleName,Sex,DOB,DrugAllergies,Age,IfYesToWhatDrugs,Occupation,Address,Email,MobileNumber,UserId from Patient where CancelTag=0 and ID=" + RedundancyLogics.Patient_ID + "";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    TableID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    txtPatientRegNo.Text = ds.Tables[0].Rows[0]["PatientRegistrationNumber"].ToString();
                    txtIPDRegNo.Text = RedundancyLogics.OPD_RegistrationNo;
                    dtpDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["EntryDate"].ToString());
                    txtInchargeConsultant.Text = RedundancyLogics.OPD_InchargeCosultant;
                    cmbSalutation.Text = ds.Tables[0].Rows[0]["Salutation"].ToString();
                    txtLastName.Text = ds.Tables[0].Rows[0]["LastName"].ToString();
                    txtFirstName.Text = ds.Tables[0].Rows[0]["FirstName"].ToString();
                    txtMiddleName.Text = ds.Tables[0].Rows[0]["MiddleName"].ToString();
                    cmbSex.Text = ds.Tables[0].Rows[0]["Sex"].ToString();
                    dtpDOB.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["DOB"].ToString());
                    cmbDrugAllergies.Text = ds.Tables[0].Rows[0]["DrugAllergies"].ToString();
                    CalculateYear_Age = Convert.ToInt32(ds.Tables[0].Rows[0]["Age"].ToString());
                    lblAge.Text = "Age-" + CalculateYear_Age + " years.";
                    txtIfYesToWhatDrugs.Text = ds.Tables[0].Rows[0]["IfYesToWhatDrugs"].ToString();
                    cmbOccupation.Text = ds.Tables[0].Rows[0]["Occupation"].ToString();
                    txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                    txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                    txtMobileNumber.Text = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                }
                else
                {
                    ClearAll();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
