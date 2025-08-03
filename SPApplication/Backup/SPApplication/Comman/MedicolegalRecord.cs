using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;
using SEApplication;

namespace SPApplication.OPD.PatientDetails
{
    public partial class MedicolegalRecord : Form
    {
        public MedicolegalRecord()
        {
            InitializeComponent();
        }
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        int Result = 0, TableID = 0;
        string SaveType = "";
        bool SaveUpdateFlag = false;


        private void cbMedicolegalRecord_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMedicolegalRecord.Checked == true)
            {
                gbMedicolegalRecord.Visible = true;
            }
            else
            {
                ClearAll_M();
                gbMedicolegalRecord.Visible = false;
            }
        }

        protected void ClearAll_M()
        {
            cbMedicolegalRecord.Checked = false;
            txtPoliceStation.Text = "";
            txtConstable.Text = "";
            txtBuckleNumber.Text = "";
        }

        protected void ClearAll()
        {
            TableID = 0;
            txtAnyOtherRelevantInformation.Text = "";
            ClearAll_M();
            txtTreatmentGivenInAccidentAndEmergency.Text = "";
            txtConsultantInformed.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        
        string MedicolegalRecord_str = "", Mediclaim = "";

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbMedicolegalRecord.Checked == true)
                MedicolegalRecord_str = "Yes";
            else
                MedicolegalRecord_str = "No";

            if(cbMediclaim.Checked == true)
                Mediclaim = "Yes";
            else
                Mediclaim = "No";

            if (SaveUpdateFlag == false)
                objBL.Query = "insert into MedicolegalRecord(CommanId,SaveType,SaveTypeOption,EntryDate,AnyOtherRelevantInformation,MedicolegalRecord,MLCNo,MLCDate,CertificateNo,CertificateDate,ExaminationDateAndTime,AssaultDate,IdentificationMarks,DetailsOfInjuries,AgeOfInjury,CauseOfInjury,NameOfInstitution,NameOfMO,Designation,MORegNo,ReceivedTheCertificateNo,PoliceStation,Constable,BuckleNumber,TreatmentGivenInAccidentAndEmergency,ConsultantInformed,Mediclaim,NameOfInsurer,PolicyNo,AgeOfInsurer,ExpiryDateOfPolicy,NameOfInsuranceCompany,NameOfTPA,UserId) values(" + RedundancyLogics.Comman_ID + ",'" + RedundancyLogics.SaveType + "','" + RedundancyLogics.SaveTypeOption + "','" + DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat) + "','" + txtAnyOtherRelevantInformation.Text + "','" + MedicolegalRecord_str + "','" + txtMLCNo.Text + "','" + dtpMLCDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "','" + txtCertification.Text + "','" + dtpCertificationDate.Value + "','" + dtpExamininationDateTime.Value + "','" + dtpAssaultDate.Value + "','" + txtIdentificationMarks.Text + "','" + txtDetailsOfInjuries.Text + "'," + cmbAgeOfInjury.Text + ",'" + txtCaseOfInjury.Text + "','" + txtNameOfTheInstitution.Text + "', '" + txtNameOfMO.Text + "','" + txtDesignation.Text + "','" + txtRegNo.Text + "','" + txtReceivedTheCertificateNo.Text + "','" + txtPoliceStation.Text + "','" + txtConstable.Text + "','" + txtBuckleNumber.Text + "','" + txtTreatmentGivenInAccidentAndEmergency.Text + "','" + txtConsultantInformed.Text + "','" + Mediclaim + "','" + txtNameOfInsurer.Text + "','" + txtPolicyNo.Text + "','" + cmbAgeOfInsurer.Text + "','" + dtpExpiryDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "','" + txtNameOfInsuranceCompany.Text + "','" + txtNameOfTPA.Text + "'," + BusinessLayer.UserId_Static + ")";
            else
                objBL.Query = "update MedicolegalRecord set CommanId=" + RedundancyLogics.Comman_ID + ",SaveType='" + SaveType + "',AnyOtherRelevantInformation='" + txtAnyOtherRelevantInformation.Text + "',MedicolegalRecord='" + MedicolegalRecord_str + "',MLCNo='" + txtMLCNo.Text + "',MLCDate='" + dtpMLCDate.Value + "',CertificateNo='" + txtCertification.Text + "',CertificateDate='" + dtpCertificationDate.Value + "',ExaminationDateAndTime='" + dtpExamininationDateTime.Value + "',AssaultDate='" + dtpAssaultDate.Value + "',IdentificationMarks='" + txtIdentificationMarks.Text + "',DetailsOfInjuries='" + txtDetailsOfInjuries.Text + "',AgeOfInjury=" + cmbAgeOfInjury.Text + ",CauseOfInjury='" + txtCaseOfInjury.Text + "',NameOfInstitution='" + txtNameOfTheInstitution.Text + "',NameOfMO='" + txtNameOfMO.Text + "',Designation='" + txtDesignation.Text + "',MORegNo='" + txtRegNo.Text + "',ReceivedTheCertificateNo='" + txtReceivedTheCertificateNo.Text + "',PoliceStation='" + txtPoliceStation.Text + "',Constable='" + txtConstable.Text + "',BuckleNumber='" + txtBuckleNumber.Text + "',TreatmentGivenInAccidentAndEmergency='" + txtTreatmentGivenInAccidentAndEmergency.Text + "',ConsultantInformed='" + txtConsultantInformed.Text + "',Mediclaim='" + Mediclaim + "',NameOfInsurer='" + txtNameOfInsurer.Text + "',PolicyNo='" + txtPolicyNo.Text + "',AgeOfInsurer='" + cmbAgeOfInsurer.Text + "',ExpiryDateOfPolicy='" + dtpExpiryDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "',NameOfInsuranceCompany='" + txtNameOfInsuranceCompany.Text + "',NameOfTPA='" + txtNameOfTPA.Text + "',UserId=" + BusinessLayer.UserId_Static + " where CancelTag=0 and ID=" + TableID + " and SaveTypeOption='" + RedundancyLogics.SaveTypeOption + "' and SaveType='"+RedundancyLogics.SaveType+"'";

            Result = objBL.Function_ExecuteNonQuery();

            if (Result > 0)
            {
                if (TableID != 0)
                    objRL.ShowMessage(8, 1);
                else
                    objRL.ShowMessage(7, 1);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void RelevantInformation_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
            
            Fill_Local_Examination();
            dtpMLCDate.CustomFormat = "dd/MM/yyyy";
            dtpExpiryDate.CustomFormat = "dd/MM/yyyy";
            dtpCertificationDate.CustomFormat = "dd/MM/yyyy";

            dtpExamininationDateTime.CustomFormat = "dd/MM/yyyy hh mm ss tt";
            dtpAssaultDate.CustomFormat = "dd/MM/yyyy hh mm ss tt";  
        }

        protected void Fill_Local_Examination()
        {
            DataSet dsInvestigation = new DataSet();
            objBL.Query = "select ID,CommanId,SaveType,EntryDate,AnyOtherRelevantInformation,MedicolegalRecord,MLCNo,MLCDate,CertificateNo,CertificateDate,ExaminationDateAndTime,AssaultDate,IdentificationMarks,DetailsOfInjuries,AgeOfInjury,CauseOfInjury,NameOfInstitution,NameOfMO,Designation,MORegNo,ReceivedTheCertificateNo,PoliceStation,Constable,BuckleNumber,TreatmentGivenInAccidentAndEmergency,ConsultantInformed,Mediclaim,NameOfInsurer,PolicyNo,AgeOfInsurer,ExpiryDateOfPolicy,NameOfInsuranceCompany,NameOfTPA,UserId from MedicolegalRecord where CommanId=" + RedundancyLogics.Comman_ID + " and SaveType='" + RedundancyLogics.SaveType + "'";
            dsInvestigation = objBL.ReturnDataSet();
            if (dsInvestigation.Tables[0].Rows.Count > 0)
            {
                SaveUpdateFlag = true;
                TableID = Convert.ToInt32(dsInvestigation.Tables[0].Rows[0]["ID"].ToString());
                txtAnyOtherRelevantInformation.Text = dsInvestigation.Tables[0].Rows[0]["AnyOtherRelevantInformation"].ToString();
                if (dsInvestigation.Tables[0].Rows[0]["MedicolegalRecord"].ToString() == "Yes")
                {
                    cbMedicolegalRecord.Checked = true;
                    gbMedicolegalRecord.Visible = true;

                    txtMLCNo.Text = dsInvestigation.Tables[0].Rows[0]["MLCNo"].ToString();
                    dtpMLCDate.Value = Convert.ToDateTime(dsInvestigation.Tables[0].Rows[0]["MLCDate"].ToString());
                    txtCertification.Text = dsInvestigation.Tables[0].Rows[0]["CertificateNo"].ToString();
                    dtpCertificationDate.Value = Convert.ToDateTime(dsInvestigation.Tables[0].Rows[0]["CertificateDate"].ToString());
                    dtpExamininationDateTime.Value = Convert.ToDateTime(dsInvestigation.Tables[0].Rows[0]["ExaminationDateAndTime"].ToString());
                    dtpAssaultDate.Value = Convert.ToDateTime(dsInvestigation.Tables[0].Rows[0]["AssaultDate"].ToString());
                    txtIdentificationMarks.Text = dsInvestigation.Tables[0].Rows[0]["IdentificationMarks"].ToString();
                    txtDetailsOfInjuries.Text = dsInvestigation.Tables[0].Rows[0]["DetailsOfInjuries"].ToString();
                    cmbAgeOfInjury.Text = dsInvestigation.Tables[0].Rows[0]["AgeOfInjury"].ToString();
                    txtCaseOfInjury.Text = dsInvestigation.Tables[0].Rows[0]["CauseOfInjury"].ToString();
                    txtNameOfTheInstitution.Text = dsInvestigation.Tables[0].Rows[0]["NameOfInstitution"].ToString();
                    txtRegNo.Text = dsInvestigation.Tables[0].Rows[0]["NameOfMO"].ToString();
                    txtNameOfMO.Text = dsInvestigation.Tables[0].Rows[0]["MORegNo"].ToString();
                    txtDesignation.Text = dsInvestigation.Tables[0].Rows[0]["Designation"].ToString();
                    txtReceivedTheCertificateNo.Text = dsInvestigation.Tables[0].Rows[0]["ReceivedTheCertificateNo"].ToString();
                    txtPoliceStation.Text = dsInvestigation.Tables[0].Rows[0]["PoliceStation"].ToString();
                    txtConstable.Text = dsInvestigation.Tables[0].Rows[0]["Constable"].ToString();
                    txtBuckleNumber.Text = dsInvestigation.Tables[0].Rows[0]["BuckleNumber"].ToString();
                }
                else
                {
                    ClearAll_M();
                    gbMedicolegalRecord.Visible = false;
                }

                txtTreatmentGivenInAccidentAndEmergency.Text = dsInvestigation.Tables[0].Rows[0]["TreatmentGivenInAccidentAndEmergency"].ToString();
                txtConsultantInformed.Text = dsInvestigation.Tables[0].Rows[0]["ConsultantInformed"].ToString();

                Mediclaim =dsInvestigation.Tables[0].Rows[0]["Mediclaim"].ToString();
                if(Mediclaim == "Yes")
                {
                    cbMediclaim.Checked = true;
                    gbMediclaim.Visible=true;
                    txtNameOfInsurer.Text =dsInvestigation.Tables[0].Rows[0]["NameOfInsurer"].ToString();
                    txtPolicyNo.Text =dsInvestigation.Tables[0].Rows[0]["PolicyNo"].ToString();
                    cmbAgeOfInsurer.Text = dsInvestigation.Tables[0].Rows[0]["AgeOfInsurer"].ToString();
                    dtpExpiryDate.Value =Convert.ToDateTime(dsInvestigation.Tables[0].Rows[0]["ExpiryDateOfPolicy"].ToString());
                    txtNameOfInsuranceCompany.Text =dsInvestigation.Tables[0].Rows[0]["NameOfInsuranceCompany"].ToString();
                    txtNameOfTPA.Text =dsInvestigation.Tables[0].Rows[0]["NameOfTPA"].ToString();
                }
            }
            else
                SaveUpdateFlag = false;
        }

        private void cbMediclaim_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMediclaim.Checked == true)
                gbMediclaim.Visible = true;
            else
                gbMediclaim.Visible = false;
        }
    }
}
