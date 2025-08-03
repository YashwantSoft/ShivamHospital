using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayerUtility;
using SEApplication;
using SPApplication.OPD;
using SPApplication.Master;
using SPApplication.Comman;
using System.Globalization;

namespace SPApplication.IPD
{
    public partial class IPD_Registration : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int PatientId = 0, RowCount_Grid = 0, CurrentRowIndex = 0, TableId = 0;

        bool IDFlag = false, SearchFlag = false;
        string SearchBy = string.Empty;

        public IPD_Registration()
        {
            //Delivery Register
            //MTP Register
            //Abortion Register

            //btnMedicalHistory.BackgroundImage = BusinessResources.MedicalHistory;
            //btnCurrentMedications.BackgroundImage = BusinessResources.CurrentMedications;
            //btnPersonalHistory.BackgroundImage = BusinessResources.PersonalHistory;
            //btnOBGYHistory.BackgroundImage = BusinessResources.OBGYHistory;
            //btnMedicoLegalCase.BackgroundImage = BusinessResources.MedicoLegal;
            //btnMediclaim.BackgroundImage = BusinessResources.Mediclaim;
            // btnInvistigation.BackgroundImage = BusinessResources.Investigation;
            //  btnGeneralExamination.BackgroundImage = BusinessResources.GeneralExamination;
            // btnWardChange.BackgroundImage = BusinessResources.WardChange;
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_IPDCASEPAPER);
            objDL.SetButtonDesign(btnHistory, BusinessResources.BTN_HISTORY);
            //btnPrescription.BackgroundImage = BusinessResources.Prescription;
            btnInvestigation.BackgroundImage = BusinessResources.Investigation;
            btnBill.BackgroundImage = BusinessResources.Bill;
            btnPayment.BackgroundImage = BusinessResources.Payment;
            btnDischargeCard.BackgroundImage = BusinessResources.Prescription;
            btnDischargeCard.BackgroundImage = BusinessResources.Discharge;
            btnCertificate.BackgroundImage = BusinessResources.Certificate;
            btnFollowUp.BackgroundImage = BusinessResources.Followup;
            btnExitBig.BackgroundImage = BusinessResources.Exit;
            objDL.SetPlusButtonDesign(btnAddClinicalDiagnosis);
            //objRL.Fill_ProcedureMaster(cmbProcedure);

            dtpAdmitTime.Format = DateTimePickerFormat.Custom;
            dtpAdmitTime.CustomFormat = "hh:mm tt";

            dtpDischargeTime.Format = DateTimePickerFormat.Custom;
            dtpDischargeTime.CustomFormat = "hh:mm tt";

            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "hh:mm tt";

        }

        private void Get_IPD_No()
        {
            lblIPDNo.Text = Convert.ToString(objRL.ReturnMaxID("ipd"));
        }

        private void RegistrationIPD_Load(object sender, EventArgs e)
        {
            ClearAll();
            if (objQL.PatientId != 0)
            {
                PatientId = objQL.PatientId;
                Fill_Patient_Details();
            }

            //lblIPDNo.Text = objQL.OPDId.ToString();
        }

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            ClearPatient();

            if (txtPatientSearch.Text != "")
                Fill_Patient_ListBox();
            else
                lbSearchPatient.Visible = false;
        }

        private void ClearPatient()
        {
            PatientId = 0;
            lbSearchPatient.Visible = false;
            rtbPatient.Text = "";
        }

        private void Fill_Patient_ListBox()
        {
            lbSearchPatient.DataSource = null;
            DataSet ds = new DataSet();

            objQL.IDFlag = false;
            objQL.SearchFlag = true;
            objQL.PatientId = 0;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSearchID.Text)))
                objQL.PatientId = Convert.ToInt32(txtSearchID.Text);
            else
                objQL.PatientId = 0;

            objQL.SearchText = txtPatientSearch.Text;
            ds = objQL.SP_Patient_Select_by_PatientId_PatientName();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbSearchPatient.Visible = true;
                lbSearchPatient.DataSource = ds.Tables[0];
                lbSearchPatient.DisplayMember = "PatientName";
                lbSearchPatient.ValueMember = "ID";
                lbSearchPatient.SelectedIndex = -1;
            }
        }

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSearchID.Text != "")
            {
                SearchFlag = true;
                SearchBy = "ID";
                IDFlag = true;
                PatientId = Convert.ToInt32(txtSearchID.Text);
                Fill_Patient_Details();
            }
            else
            {
                PatientId = 0;
                IDFlag = false;
                SearchFlag = false;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void Clear_Indoor()
        {
            txtDiagnosis.Text = "";
            dtpAdmitDate.Value = DateTime.Now.Date;
            dtpAdmitTime.Value = DateTime.Now;
            dtpDischargeDate.Value = DateTime.Now.Date;
            dtpDischargeTime.Value = DateTime.Now;
            gbIndoorRegister.Visible = false;
        }

        private void Clear_Delivery()
        {
            txtGravidaDelivery.Text = "";
            txtHusbandName.Text = "";
            txtMobileDelivery.Text = "";
            txtAddressDelivery.Text = "";
            dtpDeliveryDate.Value = DateTime.Now.Date;
            dtpDeliveryTime.Value = DateTime.Now;
            cmbBabySexDelivery.SelectedIndex = -1;
            txtWeightBabyDelivery.Text = "";
            cmbDeliveryType.SelectedIndex = -1;
            gbDeliveryRegister.Visible = false;
        }

        private void Clear_MTP()
        {
            txtWifeDaugherOf.Text = "";
            txtMobileMTP.Text = "";
            txtGravidaMTP.Text = "";
            cmbCastMTP.SelectedIndex = -1;
            txtAgeMTP.Text = "";
            txtAddressMTP.Text = "";
            dtpLMPMTP.Value = DateTime.Now.Date;
            txtWeeksMTP.Text = "";
            cmbBabySexMTP.SelectedIndex = -1;
            txtNosMTP.Text = "";
            cmbMethodMTP.SelectedIndex = -1;
            cmbIndicationMTP.SelectedIndex = -1;
            cmbMaritalStatusMTP.SelectedIndex = -1;
            gbMTPRegister.Visible = false;
        }

        private void Clear_Abortion()
        {
            txtWifeDaugherOf.Text = "";
            txtMobileMTP.Text = "";
            txtGravidaMTP.Text = "";
            cmbCastMTP.SelectedIndex = -1;
            txtAgeMTP.Text = "";
            txtAddressMTP.Text = "";
            dtpLMPMTP.Value = DateTime.Now.Date;
            txtWeeksMTP.Text = "";
            cmbBabySexMTP.SelectedIndex = -1;
            txtNosMTP.Text = "";
            cmbMethodMTP.SelectedIndex = -1;
            cmbIndicationMTP.SelectedIndex = -1;
            cmbMaritalStatusMTP.SelectedIndex = -1;
            gbMTPRegister.Visible = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            dataGridView1.DataSource = null;
            cmbRegister.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            PatientId = 0;
            rtbPatient.Text = "";
            txtCasePaperNo.Text = "";
            cmbRegister.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteFlag = 1;
            SaveDB();
        }

        private void ClearAll()
        {
            objEP.Clear();
            TableId = 0;
            lblIPDNo.Text = objQL.OPDId.ToString();
            //lblIPDNo.Text = "";
            dtpDate.Value = DateTime.Now.Date;
            dtpTime.Value = DateTime.Now;
            //PatientId = 0;
            //rtbPatient.Text = "";
            gbIPD.Visible = false;
            lblTotalCount.Text = "";

            Clear_Indoor();
            Clear_Delivery();
            Clear_MTP();
            Clear_Abortion();
            VisibleFalseGroupBox();

            Get_IPD_No();
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            Call_Patient_Details();
        }

        private void Call_Patient_Details()
        {
            if (lbSearchPatient.Items.Count > 0)
            {
                PatientId = Convert.ToInt32(lbSearchPatient.SelectedValue);
                Fill_Patient_Details();
            }
        }

        string PatientName = string.Empty;
        string EmailId = string.Empty;
        string PatientDetails = string.Empty;

        private void Fill_Patient_Details()
        {
            if (PatientId != 0)
            {
              //  objQL.Set_Patient_ReachTextBox(rtbPatient);
                rtbPatient.Text = "";
                DataSet ds = new DataSet();
                
                objQL.PatientId = PatientId;

                objQL.Set_Patient_ReachTextBox_ByPatientId(rtbPatient, PatientId);
                lbSearchPatient.Visible = false;
                PatientName = objQL.PatientName.ToString(); // ds.Tables[0].Rows[0]["PatientName"].ToString();
               // rtbPatient.Text = PatientDetails.ToString();
                btnHistory.Enabled = true;

                //objQL.SearchText = "";
                //ds = objQL.SP_Patient_Select_by_PatientId_PatientName();
                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    lbSearchPatient.Visible = false;
                //    PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                //    objRL.PatientId = PatientId;
                //    PatientDetails = "Patient ID-           " + ds.Tables[0].Rows[0]["ID"].ToString() + System.Environment.NewLine;
                //    PatientDetails += "Case Paper No.-  " + ds.Tables[0].Rows[0]["CasePaperNo"].ToString() + System.Environment.NewLine;
                //    PatientDetails += "Patient Name-    " + ds.Tables[0].Rows[0]["PatientName"].ToString() + System.Environment.NewLine;
                //    PatientDetails += "Address-             " + ds.Tables[0].Rows[0]["Address"].ToString() + System.Environment.NewLine;
                //    PatientDetails += "Mobile No.-        " + ds.Tables[0].Rows[0]["MobileNumber"].ToString() + System.Environment.NewLine;
                //    PatientDetails += "Sex-               " + ds.Tables[0].Rows[0]["Sex"].ToString() + System.Environment.NewLine;
                //    PatientDetails += "Age-               " + ds.Tables[0].Rows[0]["Age"].ToString() + System.Environment.NewLine;
                //    PatientDetails += "EmailId-               " + ds.Tables[0].Rows[0]["EmailId"].ToString();
                //    lbSearchPatient.Visible = false;
                //    PatientName = ds.Tables[0].Rows[0]["PatientName"].ToString();
                //    rtbPatient.Text = PatientDetails.ToString();
                //    btnHistory.Enabled = true;
                //}

                if (objQL.OPDIPDFlag == "Opd")
                    gbPatientDetails.Enabled = false;
                else
                    gbPatientDetails.Enabled = true;
            }
        }

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
            {
                if (e.KeyCode == Keys.Enter)
                {

                }
            }
        }

        private void btnIPDAdmission_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Ipd";
            PatientDetails_Reports();
            IPD_Investigation objForm = new IPD_Investigation();
            objForm.ShowDialog(this);
        }

        private void btnCurrentMedications_Click(object sender, EventArgs e)
        {
            IPD_CurrentMedications objForm = new IPD_CurrentMedications();
            objForm.ShowDialog(this);
        }

        private void btnMedicalHistory_Click(object sender, EventArgs e)
        {

        }

        private void btnPersonalHistory_Click(object sender, EventArgs e)
        {

        }

        private void btnWardChange_Click(object sender, EventArgs e)
        {

        }

        private bool Validation()
        {
            objEP.Clear();
            bool ReturnValue = false;

            if (cmbRegister.SelectedIndex == -1)
            {
                cmbRegister.Focus();
                objEP.SetError(cmbRegister, "Select Register");
                ReturnValue = true;
            }
            else
                ReturnValue = false;

            if (cmbStatus.SelectedIndex == -1)
            {
                cmbStatus.Focus();
                objEP.SetError(cmbStatus, "Select  Status");
                ReturnValue = true;
            }
            else
                ReturnValue = false;

            if (!ReturnValue)
            {
                if (Register == BusinessResources.INDOOR_REGISTER)
                {
                    if (!Validation_Indoor())
                        ReturnValue = false;
                    else
                        ReturnValue = true;
                }
                else if (Register == BusinessResources.DELIVERY_REGISTER)
                {
                    if (!Validation_Delivery())
                        ReturnValue = false;
                    else
                        ReturnValue = true;
                }
                else if (Register == BusinessResources.MTP_REGISTER)
                {
                    if (!Validation_MTP())
                        ReturnValue = false;
                    else
                        ReturnValue = true;
                }
                else if (Register == BusinessResources.ABORTION_REGISTER)
                {
                    if (!Validation_Abortion())
                        ReturnValue = false;
                    else
                        ReturnValue = true;
                }
                else
                    ReturnValue = true;
            }
            else
                ReturnValue = true;

            return ReturnValue;
        }

        private bool Validation_Indoor()
        {
            objEP.Clear();
            if (txtDiagnosis.Text == "")
            {
                txtDiagnosis.Focus();
                objEP.SetError(cmbStatus, "Enter Diagnosis");
                return true;
            }
            //else if (dtpDischargeDate.Value <= dtpAdmitDate.Value)
            //{
            //    dtpDischargeDate.Focus();
            //    objEP.SetError(dtpDischargeDate, "Enter Correct Discharge Date");
            //    return true;
            //}
            else
                return false;
        }

        private bool Validation_Delivery()
        {
            objEP.Clear();
            if (txtGravidaDelivery.Text == "")
            {
                txtGravidaDelivery.Focus();
                objEP.SetError(txtGravidaDelivery, "Enter Gravida Delivery");
                return true;
            }
            else if (txtHusbandName.Text == "")
            {
                txtHusbandName.Focus();
                objEP.SetError(txtHusbandName, "Enter Husband Name");
                return true;
            }
            else if (txtMobileDelivery.Text == "")
            {
                txtMobileDelivery.Focus();
                objEP.SetError(txtMobileDelivery, "Enter Mobile Delivery");
                return true;
            }
            else if (txtAddressDelivery.Text == "")
            {
                txtAddressDelivery.Focus();
                objEP.SetError(txtAddressDelivery, "Ente Address Delivery");
                return true;
            }
            else if (cmbBabySexDelivery.SelectedIndex == -1)
            {
                cmbBabySexDelivery.Focus();
                objEP.SetError(cmbBabySexDelivery, "Select Baby Sex");
                return true;
            }
            else if (txtWeightBabyDelivery.Text == "")
            {
                txtWeightBabyDelivery.Focus();
                objEP.SetError(txtWeightBabyDelivery, "Enter Baby Weight ");
                return true;
            }
            else if (cmbDeliveryType.SelectedIndex == -1)
            {
                cmbDeliveryType.Focus();
                objEP.SetError(cmbDeliveryType, "Select Delivery Type");
                return true;
            }
            else
                return false;
        }

        private bool Validation_MTP()
        {
            objEP.Clear();
            if (txtWifeDaugherOf.Text == "")
            {
                txtWifeDaugherOf.Focus();
                objEP.SetError(txtWifeDaugherOf, "Enter Wife Daugher Of");
                return true;
            }
            else if (txtMobileMTP.Text == "")
            {
                txtMobileMTP.Focus();
                objEP.SetError(txtMobileMTP, "Enter Mobile");
                return true;
            }
            else if (txtAddressMTP.Text == "")
            {
                txtAddressMTP.Focus();
                objEP.SetError(txtAddressMTP, "Ente  Address");
                return true;
            }
            else if (txtGravidaMTP.Text == "")
            {
                txtGravidaMTP.Focus();
                objEP.SetError(txtGravidaMTP, "Ente Gravida");
                return true;
            }
            else if (cmbCastMTP.SelectedIndex == -1)
            {
                cmbCastMTP.Focus();
                objEP.SetError(cmbCastMTP, "Select Caste");
                return true;
            }
            else if (txtWeeksMTP.Text == "")
            {
                txtWeeksMTP.Focus();
                objEP.SetError(txtWeeksMTP, "Enter Weeks");
                return true;
            }
            else if (cmbBabySexMTP.SelectedIndex == -1)
            {
                cmbBabySexMTP.Focus();
                objEP.SetError(cmbBabySexMTP, "Select Baby Sex");
                return true;
            }
            else if (txtNosMTP.Text == "")
            {
                txtNosMTP.Focus();
                objEP.SetError(txtNosMTP, "Enter Nos");
                return true;
            }
            else if (cmbMethodMTP.SelectedIndex == -1)
            {
                cmbMethodMTP.Focus();
                objEP.SetError(cmbMethodMTP, "Select Method");
                return true;
            }
            else if (cmbIndicationMTP.SelectedIndex == -1)
            {
                cmbIndicationMTP.Focus();
                objEP.SetError(cmbIndicationMTP, "Select Indication");
                return true;
            }
            else if (cmbMaritalStatusMTP.SelectedIndex == -1)
            {
                cmbMaritalStatusMTP.Focus();
                objEP.SetError(cmbMaritalStatusMTP, "Select Marital Status");
                return true;
            }
            else
                return false;
        }

        private bool Validation_Abortion()
        {
            objEP.Clear();
            if (txtGravidaAbortion.Text == "")
            {
                txtGravidaAbortion.Focus();
                objEP.SetError(txtGravidaAbortion, "Enter  Gravida Abortion");
                return true;
            }
            else if (cmbCasteAbortion.SelectedIndex == -1)
            {
                cmbCasteAbortion.Focus();
                objEP.SetError(cmbCasteAbortion, "Select Caste Abortion");
                return true;
            }
            else if (txtAgeAbortion.Text == "")
            {
                txtAgeAbortion.Focus();
                objEP.SetError(txtAgeAbortion, "Ente Age");
                return true;
            }
            else if (txtDiagnosisAbortion.Text == "")
            {
                txtDiagnosisAbortion.Focus();
                objEP.SetError(txtDiagnosisAbortion, "Ente Diagnosis");
                return true;
            }
            else if (txtWeeksAbortion.Text == "")
            {
                txtWeeksAbortion.Focus();
                objEP.SetError(txtWeeksAbortion, "Enter  Weeks");
                return true;
            }
            else if (cmbPreviousChildAbortion.Text == "")
            {
                cmbPreviousChildAbortion.Focus();
                objEP.SetError(cmbPreviousChildAbortion, "Enter Previous Child");
                return true;
            }
            else
                return false;
        }
 
        private void SaveDB()
        {
            if (!Validation())
            {
                //TableId = 0;
                objQL.TableId = TableId;
                objQL.EntryDate = dtpDate.Value;
                objQL.EntryTime = dtpTime.Value;
                objQL.Status = cmbStatus.Text;
                objQL.Register = cmbRegister.Text;
                objQL.PatientId = PatientId;
                objQL.OPDId =Convert.ToInt32(lblIPDNo.Text);
                objQL.IPDCasePaperNo = txtCasePaperNo.Text;
                objQL.DeleteFlag = DeleteFlag;
                if (objQL.SP_IPD_Insert_Update_Delete() > 0)
                {
                    if (TableId == 0)
                        TableId = Convert.ToInt32(objRL.ReturnMaxID_Fix("IPD"));

                    if (TableId != 0)
                    {
                        if (Register == BusinessResources.INDOOR_REGISTER)
                        {
                            Save_Indoor();
                            Clear_Indoor();
                        }
                        else if (Register == BusinessResources.DELIVERY_REGISTER)
                        {
                            Save_Delivery();
                            Clear_Delivery();
                        }
                        else if (Register == BusinessResources.MTP_REGISTER)
                        {
                            Save_MTP();
                            Clear_MTP();
                        }
                        else if (Register == BusinessResources.ABORTION_REGISTER)
                        {
                            Save_Abortion();
                            Clear_Abortion();
                        }
                        FillGrid();
                        gbIPD.Visible = true;
                        gbIPD.Enabled = true;
                    }
                }
            }
            else
            {
                objRL.ShowMessage(11, 4);
                return;
            }
        }

        int IndoorId = 0, DeliveryId = 0, MTPId = 0, AbortionId = 0, DeleteFlag = 0;

        private void Save_Indoor()
        {
            objQL.TableId = IndoorId;
            objQL.IpdId = TableId;
            objQL.PatientId = PatientId;
            objQL.Diagnosis = txtDiagnosis.Text;
            objQL.AdmitDate = dtpAdmitDate.Value;
            objQL.AdmitTime = dtpAdmitTime.Value;
            objQL.DischargeDate = dtpDischargeDate.Value;
            objQL.DischargeTime = dtpDischargeTime.Value;
            objQL.DeleteFlag = DeleteFlag;
            objQL.SP_IndoorRegister_Insert_Update_Delete();
        }

        private void Save_Delivery()
        {
            objQL.TableId = DeliveryId;
            objQL.IpdId = TableId;
            objQL.PatientId = PatientId;
            objQL.Gravida =Convert.ToInt32(txtGravidaDelivery.Text);
            objQL.HusbandName = txtHusbandName.Text;
            objQL.HusbandMobileNo = txtMobileDelivery.Text;
            objQL.Address = txtAddressDelivery.Text;
            objQL.DeliveryDate = dtpDeliveryDate.Value;
            objQL.DeliveryTime = dtpDeliveryTime.Value;
            objQL.BabySex = cmbBabySexDelivery.Text;
            objQL.Weight = txtWeightBabyDelivery.Text;
            objQL.DeliveryType = cmbDeliveryType.Text;
            objQL.DeleteFlag = DeleteFlag;
            objQL.SP_DeliveryRegister_Insert_Update_Delete();
        }

        private void Save_MTP()
        {
            objQL.TableId = MTPId;
            objQL.IpdId = TableId;
            objQL.PatientId = PatientId;
            objQL.WifeOf = txtWifeDaugherOf.Text;
            objQL.WifeOfMobileNo = txtMobileMTP.Text;
            objQL.Age =Convert.ToInt32(txtAgeMTP.Text);
            objQL.Address = txtAddressMTP.Text;
            objQL.Gravida = Convert.ToInt32(txtGravidaMTP.Text);
            objQL.Caste = cmbCastMTP.Text;
            objQL.LMP = dtpLMPMTP.Value;
            objQL.Weeks =Convert.ToSingle(txtWeeksMTP.Text);
            objQL.BabySex = cmbBabySexMTP.Text;
            objQL.Nos =Convert.ToInt32(txtNosMTP.Text);
            objQL.Method = cmbMethodMTP.Text;
            objQL.Indication = cmbIndicationMTP.Text;
            objQL.MaritalStatus = cmbMaritalStatusMTP.Text;
            objQL.DeleteFlag = DeleteFlag;
            objQL.SP_MTPRegister_Insert_Update_Delete();
        }

        private void Save_Abortion()
        {
            objQL.TableId = AbortionId;
            objQL.IpdId = TableId;
            objQL.PatientId = PatientId;
            objQL.Gravida = Convert.ToInt32(txtGravidaAbortion.Text);
            objQL.Caste = cmbCasteAbortion.Text;
            objQL.Age = Convert.ToInt32(txtAgeAbortion.Text);
            objQL.Diagnosis = txtDiagnosisAbortion.Text;
            objQL.LMP = dtpLMPAbortion.Value;
            objQL.Weeks = Convert.ToDouble(txtWeeksAbortion.Text);
            objQL.AbortionDate = dtpAbortionDate.Value;
            objQL.PreviousChild = cmbPreviousChildAbortion.Text;
            objQL.DeleteFlag = DeleteFlag;
            objQL.SP_AbortionRegister_Insert_Update_Delete();
        }

        protected void FillGrid()
        {
            if (cmbRegister.SelectedIndex > -1 && cmbStatus.SelectedIndex > -1)
            {
                dataGridView1.DataSource = null;
                DataSet ds = new DataSet();
                objQL.SearchText = "";
                objQL.SearchFlag = false;
                objQL.PatientId = PatientId;
                objQL.Register = cmbRegister.Text;
                objQL.Status = Status;
                ds = objQL.SP_IPD_FillGrid();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    dataGridView1.DataSource = ds.Tables[0];

                    // IPD Register

                    //0	I.Id as 'IPD ID',
                    //1	I.EntryDate as 'Date',
                    //2	I.EntryTime as 'Time',
                    //3	I.Status, 
                    //4	I.Register,
                    //5	 I.PatientId, 
                    //6	P.PatientName as "Patient Name",
                    //7	P.Address as "Address",
                    //8	P.MobileNumber as "Mobile No",
                    //9	P.EmailId as "Email Id", 
                    //10	P.Sex, 
                    //11	P.DOB, 
                    //12	 P.Age,
                    
                    dataGridView1.Columns[9].Visible = false;
                    dataGridView1.Columns[11].Visible = false;
                    dataGridView1.Columns[13].Visible = false;
                    dataGridView1.Columns[0].Width = 80;
                    dataGridView1.Columns[1].Width = 80;
                    dataGridView1.Columns[2].Width = 80;
                    dataGridView1.Columns[3].Width = 80;
                    dataGridView1.Columns[4].Width = 100;
                    dataGridView1.Columns[5].Width = 100;
                    dataGridView1.Columns[6].Width = 200;
                    dataGridView1.Columns[7].Width = 150;
                    dataGridView1.Columns[8].Width = 120;
                    dataGridView1.Columns[10].Width = 80;
                    dataGridView1.Columns[12].Width = 80;

                    if (Register == BusinessResources.INDOOR_REGISTER)
                    {
                        //13	IR.Id as 'IndoorId',
                        //14  IR.Diagnosis, 
                        //15  IR.AdmitDate as 'Admit Date', 
                        //16  IR.AdmitTime as 'Admit Time', 
                        //17  IR.DischargeDate as 'Discharge Date',  
                        //18  IR.DischargeTime as 'Discharge Time' 
                        gbIndoorRegister.Visible = true;
                        dataGridView1.Columns[14].Width = 150;
                        dataGridView1.Columns[15].Width = 120;
                        dataGridView1.Columns[16].Width = 120;
                        dataGridView1.Columns[17].Width = 120;
                        dataGridView1.Columns[18].Width = 120;
                    }
                    else if (Register == BusinessResources.DELIVERY_REGISTER)
                    {
                        gbDeliveryRegister.Visible = true;
                        //13	DR.Id as 'DeliveryId', 
                        //14	DR.Gravida, 
                        //15	DR.HusbandName as 'Husband Name', 
                        //16	DR.HusbandMobileNo as 'Husband Mobile No', 
                        //17	DR.Address, 
                        //18	DR.DeliveryDate as 'Delivery Date', 
                        //19	DR.DeliveryTime as 'Delivery Time', 
                        //20	DR.BabySex as 'Baby Sex', 
                        //21	DR.Weight as 'Baby Weight', 
                        //22	DR.DeliveryType as 'Delivery Type'
                        dataGridView1.Columns[14].Width = 80;
                        dataGridView1.Columns[15].Width = 120;
                        dataGridView1.Columns[16].Width = 120;
                        dataGridView1.Columns[17].Width = 150;
                        dataGridView1.Columns[18].Width = 120;
                        dataGridView1.Columns[19].Width = 120;
                        dataGridView1.Columns[20].Width = 120;
                        dataGridView1.Columns[21].Width = 120;
                        dataGridView1.Columns[22].Width = 120;
                    }
                    else if (Register == BusinessResources.MTP_REGISTER)
                    {
                        gbMTPRegister.Visible = true;
                        //13	MR.Id as 'MTP Id',
                        //14	MR.WifeOf as 'Wife of', 
                        //15	MR.WifeOfMobileNo as 'Mobile No', 
                        //16	MR.Age,
                        //17	MR.Address, 
                        //18	MR.Gravida, 
                        //19	MR.Caste, 
                        //20	MR.LMP, 
                        //21	MR.Weeks, 
                        //22	MR.BabySex as 'Baby Sex', 
                        //23	MR.Nos, 
                        //24	MR.Method, 
                        //25	MR.Indication,
                        //26	MR.MaritalStatus as 'Marital Status'
                        dataGridView1.Columns[14].Width = 150;
                        dataGridView1.Columns[15].Width = 120;
                        dataGridView1.Columns[16].Width = 50;
                        dataGridView1.Columns[17].Width = 150;
                        dataGridView1.Columns[18].Width = 100;
                        dataGridView1.Columns[19].Width = 100;
                        dataGridView1.Columns[20].Width = 100;
                        dataGridView1.Columns[21].Width = 100;
                        dataGridView1.Columns[22].Width = 120;
                        dataGridView1.Columns[23].Width = 60;
                        dataGridView1.Columns[24].Width = 120;
                        dataGridView1.Columns[25].Width = 120;
                        dataGridView1.Columns[26].Width = 120;
                    }
                    else if (Register == BusinessResources.ABORTION_REGISTER)
                    {
                        gbAbortionRegister.Visible = true;
                        //13	AR.Id as 'AbortionId',
                        //14	AR.Gravida, 
                        //15	AR.Caste, 
                        //16	AR.Age, 
                        //17	AR.Diagnosis, 
                        //18	AR.LMP, 
                        //19	AR.Weeks, 
                        //20	AR.AbortionDate as 'Abortion Date', 
                        //21	AR.PreviousChild as 'Previous Child'
                        dataGridView1.Columns[14].Width = 100;
                        dataGridView1.Columns[15].Width = 100;
                        dataGridView1.Columns[16].Width = 50;
                        dataGridView1.Columns[17].Width = 200;
                        dataGridView1.Columns[18].Width = 100;
                        dataGridView1.Columns[19].Width = 100;
                        dataGridView1.Columns[20].Width = 120;
                        dataGridView1.Columns[21].Width = 120;
                    }
                    lblTotalCount.Text = "Total-" + dataGridView1.Rows.Count.ToString();
                    dataGridView1.DefaultCellStyle.SelectionBackColor = objDL.GetBackgroundColor();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DeleteFlag = 0;
            SaveDB();
        }

        private void btnOBGYHistory_Click(object sender, EventArgs e)
        {

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            PatientHistory objForm = new PatientHistory();
            objForm.ShowDialog(this);
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Ipd";
            PatientDetails_Reports();
            Bill objForm = new Bill();
            objForm.ShowDialog(this);
        }

        private void PatientDetails_Reports()
        {
            objRL.PatientId = PatientId;
            objQL.IpdId = TableId;
            //objQL.PatientName = txtPatientName.Text;
            //objQL.Sex = txtMFAge.Text;
            //objQL.MobileNo = txtMobileNumber.Text;
            //objQL.Address = txtAddress.Text;
            //objQL.Balance = Balance;
            //objQL.FollowupDate = dtpFollowupDate.Value;
        }

        private void btnFollowUp_Click(object sender, EventArgs e)
        {
            FollowUp objForm = new FollowUp();
            objForm.ShowDialog(this);
        }

        private void btnHistory_Click_1(object sender, EventArgs e)
        {
            PatientDetails_Reports();
            History objForm = new History();
            objForm.ShowDialog(this);
        }

       
        private void btnDownloadReport_Click(object sender, EventArgs e)
        {

        }

        private void btnDischargeCard_Click(object sender, EventArgs e)
        {
            objQL.TypeCD = "Discharge";
            IPD_Discharge objForm = new IPD_Discharge();
            objForm.ShowDialog(this);
        }

        private void btnAddProcedure_Click(object sender, EventArgs e)
        {
            ProcedureMaster objForm = new ProcedureMaster();
            objForm.ShowDialog(this);
            objRL.Fill_ProcedureMaster(cmbRegister);
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            Patient objForm = new Patient();
            objForm.ShowDialog(this);

            PatientId = objRL.PatientId;
            Fill_Patient_Information();
        }

        bool MainGridFlag = false;
        private void Fill_Patient_Information()
        {
            //ClearPatient();

            if (!MainGridFlag)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(lbSearchPatient.SelectedValue)))
                    PatientId = Convert.ToInt32(lbSearchPatient.SelectedValue);
            }

            if (PatientId != 0)
            {
                objQL.Search = "Id";
                objQL.Get_Patient_Records_By_Id(PatientId);
                if (objQL.PatientId != 0)
                {
                    objQL.Set_Patient_ReachTextBox(rtbPatient);
                    lbSearchPatient.Visible = false;
                    // FillGrid();
                }
                else
                {
                    rtbPatient.Text = "";
                    txtSearchID.Focus();
                }
                //cbFollowup.Focus();
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            ViewAll_Patient("All");
        }

        private void ViewAll_Patient(string SearchType)
        {
            lbSearchPatient.Visible = true;
            if (PatientId == 0)
                objQL.PatientId = 0;
            else
                objQL.PatientId = PatientId;
            objQL.Search = SearchType; // "All";
            if (!string.IsNullOrEmpty(Convert.ToString(txtPatientSearch.Text)))
                objQL.SearchText = txtPatientSearch.Text;
            else
                objQL.SearchText = "";

            objQL.Fill_Patient_ListBox(lbSearchPatient);
        }

        private void cmbRegister_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ClearAll();
            Set_Register_Details();
        }

        private void VisibleFalseGroupBox()
        {
            gbIndoorRegister.Visible = false;
            gbDeliveryRegister.Visible = false;
            gbMTPRegister.Visible = false;
            gbAbortionRegister.Visible = false;
        }
        string Register = string.Empty;
        private void Set_Register_Details()
        {
            //Indoor Register
            //Delivery Register
            //MTP Register
            //Abortion Register
            VisibleFalseGroupBox();

            if (cmbRegister.SelectedIndex > -1)
            {
                Register = cmbRegister.Text;

                if (Register == BusinessResources.INDOOR_REGISTER)
                {
                    gbIndoorRegister.Visible = true;
                }
                else if (Register == BusinessResources.DELIVERY_REGISTER)
                {
                    gbDeliveryRegister.Visible = true;
                }
                else if (Register == BusinessResources.MTP_REGISTER)
                {
                    gbMTPRegister.Visible = true;
                }
                else if (Register == BusinessResources.ABORTION_REGISTER)
                {
                    gbAbortionRegister.Visible = true;
                }

                FillGrid();
            }
        }

        private void dtpDischargeDate_ValueChanged(object sender, EventArgs e)
        {
            if (dtpDischargeDate.Value <= dtpAdmitDate.Value)
            {
                //objRL.ShowMessage(36, 4);
                dtpDischargeDate.Value = DateTime.Now.Date;
                return;
            }
        }

        string Status = string.Empty;
        private void cmbStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedIndex > -1)
            {
                //ClearAll();
                Status = cmbStatus.Text;
                FillGrid();
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RowCount_Grid = dataGridView1.Rows.Count;
                CurrentRowIndex = dataGridView1.CurrentRow.Index;

                if (RowCount_Grid >= 0 && CurrentRowIndex >= 0)
                {
                    //ClearAll();
                    btnDelete.Enabled = true;
                    btnHistory.Enabled = true;
                 
                    TableId = 0;

                    // IPD Register

                    //0	I.Id as 'IPD ID',
                    //1 I.EntryDate as 'Date',
                    //2 DATE_FORMAT(I.EntryTime, '%r') as 'Time',
                    //3 I.Status, 
                    //4 I.Register,
                    //5 I.PatientId, 
                    //6 P.PatientName as "Patient Name",
                    //7 P.Address as "Address",
                    //8 P.MobileNumber as "Mobile No",
                    //9 P.EmailId as "Email Id", 
                    //10 P.Sex, 
                    //11 P.DOB, 
                    //12 P.Age,
                    //13 IR.Id as 'IndoorId',
                    //14 IR.Diagnosis, 
                    //15 IR.AdmitDate as 'Admit Date', 
                    //16 DATE_FORMAT(IR.AdmitTime, '%r') as 'Admit Time',
                    //17 IR.DischargeDate as 'Discharge Date',  
                    //18 DATE_FORMAT(IR.DischargeTime, '%r') as 'Discharge Time',
                    //19 I.OPDId,
                    //20 I.IPDCasePaperNo

                    MainGridFlag = true;
                    TableId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    lblIPDNo.Text = TableId.ToString();
                    objQL.IpdId = TableId;
                    txtCasePaperNo.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[20].Value));

                    dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value);
                    dtpTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[2].Value);

                   // DateTime dt = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[2].Value);

                    //dtpTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[2].Value);
                    cmbStatus.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[3].Value));
                    cmbRegister.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[4].Value));

                    PatientId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[5].Value);
                    Fill_Patient_Information();
                    objQL.PatientName = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[6].Value));
                    gbIPD.Visible = true;

                    if (Register == BusinessResources.INDOOR_REGISTER)
                    {
                        gbIndoorRegister.Visible = true;
                        //13	IR.Id as 'IndoorId',
                        //14	IR.Diagnosis, 
                        //15	IR.AdmitDate, 
                        //16	IR.AdmitTime, 
                        //17	IR.DischargeDate, 
                        //18	IR.DischargeTime 

                        IndoorId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[13].Value);
                        txtDiagnosis.Text = dataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
                        dtpAdmitDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[15].Value);
                        dtpAdmitTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[16].Value);
                        dtpDischargeDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[17].Value);
                        dtpDischargeTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[18].Value.ToString());
                        //lblIPDNo.Text =  dataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString();
                    }
                    else if (Register == BusinessResources.DELIVERY_REGISTER)
                    {
                        gbDeliveryRegister.Visible = true;
                        //13	DR.Id as 'DeliveryId', 
                        //14	DR.Gravida, 
                        //15	DR.HusbandName as 'Husband Name', 
                        //16	DR.HusbandMobileNo as 'Husband Mobile No', 
                        //17	DR.Address, 
                        //18	DR.DeliveryDate as 'Delivery Date', 
                        //19	DR.DeliveryTime as 'Delivery Time', 
                        //20	DR.BabySex as 'Baby Sex', 
                        //21	DR.Weight as 'Baby Weight', 
                        //22	DR.DeliveryType as 'Delivery Type'

                        DeliveryId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[13].Value);
                        txtGravidaDelivery.Text = dataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
                        txtHusbandName.Text = dataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
                        txtMobileDelivery.Text = dataGridView1.Rows[e.RowIndex].Cells[16].Value.ToString();
                        txtAddressDelivery.Text = dataGridView1.Rows[e.RowIndex].Cells[17].Value.ToString();
                        dtpDeliveryDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[18].Value);
                        dtpDeliveryTime.Value = objRL.ConvertTime(dataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString());
                        cmbBabySexDelivery.Text = dataGridView1.Rows[e.RowIndex].Cells[20].Value.ToString();
                        txtWeightBabyDelivery.Text = dataGridView1.Rows[e.RowIndex].Cells[21].Value.ToString();
                        cmbDeliveryType.Text = dataGridView1.Rows[e.RowIndex].Cells[22].Value.ToString();
                        lblIPDNo.Text = dataGridView1.Rows[e.RowIndex].Cells[23].Value.ToString();
                    }
                    else if (Register == BusinessResources.MTP_REGISTER)
                    {
                        gbMTPRegister.Visible = true;
                        //13	MR.Id as 'MTP Id',
                        //14	MR.WifeOf as 'Wife of', 
                        //15	MR.WifeOfMobileNo as 'Mobile No', 
                        //16	MR.Age,
                        //17	MR.Address, 
                        //18	MR.Gravida, 
                        //19	MR.Caste, 
                        //20	MR.LMP, 
                        //21	MR.Weeks, 
                        //22	MR.BabySex as 'Baby Sex', 
                        //23	MR.Nos, 
                        //24	MR.Method, 
                        //25	MR.Indication,
                        //26	MR.MaritalStatus as 'Marital Status'
                        MTPId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[13].Value);
                        txtWifeDaugherOf.Text = dataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
                        txtMobileMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
                        txtAgeMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[16].Value.ToString();
                        txtAddressMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[17].Value.ToString();
                        txtGravidaMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[18].Value.ToString();
                        cmbCastMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString();
                        dtpLMPMTP.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[20].Value);
                        txtWeeksMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[21].Value.ToString();
                        cmbBabySexMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[22].Value.ToString();
                        txtNosMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[23].Value.ToString();
                        cmbMethodMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[24].Value.ToString();
                        cmbIndicationMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[25].Value.ToString();
                        cmbMaritalStatusMTP.Text = dataGridView1.Rows[e.RowIndex].Cells[26].Value.ToString();
                        lblIPDNo.Text = dataGridView1.Rows[e.RowIndex].Cells[27].Value.ToString();
                    }
                    else if (Register == BusinessResources.ABORTION_REGISTER)
                    {
                        gbAbortionRegister.Visible = true;
                        //13	AR.Id as 'AbortionId',
                        //14	AR.Gravida, 
                        //15	AR.Caste, 
                        //16	AR.Age, 
                        //17	AR.Diagnosis, 
                        //18	AR.LMP, 
                        //19	AR.Weeks, 
                        //20	AR.AbortionDate as 'Abortion Date', 
                        //21	AR.PreviousChild as 'Previous Child'
                        AbortionId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[13].Value);
                        txtGravidaAbortion.Text = dataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
                        cmbCasteAbortion.Text = dataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
                        txtAgeAbortion.Text = dataGridView1.Rows[e.RowIndex].Cells[16].Value.ToString();
                        txtDiagnosisAbortion.Text = dataGridView1.Rows[e.RowIndex].Cells[17].Value.ToString();
                        dtpLMPAbortion.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[18].Value);
                        txtWeeksAbortion.Text = dataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString();
                        dtpAbortionDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[20].Value);
                        cmbPreviousChildAbortion.Text = dataGridView1.Rows[e.RowIndex].Cells[21].Value.ToString();
                        lblIPDNo.Text = dataGridView1.Rows[e.RowIndex].Cells[22].Value.ToString();
                    }
                }
            }
            catch (Exception ex1)
            {
                objRL.ErrorMessge(ex1.ToString());
                return;
            }
            finally
            {
                GC.Collect();
            }
        }

        private void txtPatientSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
            {
                if (e.KeyCode == Keys.Down)
                {
                    lbSearchPatient.SelectedIndex = 0;
                    lbSearchPatient.Focus();
                }
            }
        }

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            Prescription objForm = new Prescription();
            objForm.ShowDialog(this);
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Ipd";
            PatientDetails_Reports();
            Payment objForm = new Payment();
            objForm.ShowDialog(this);
        }

        private void btnCertificate_Click(object sender, EventArgs e)
        {
            objQL.TypeCD = "Certificate";
            IPD_Discharge objForm = new IPD_Discharge();
            objForm.ShowDialog(this);
        }

        private void txtPatientSearch_Click(object sender, EventArgs e)
        {

        }

        private void btnExitBig_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnFollowUp_Click_1(object sender, EventArgs e)
        {
            PatientDetails_Reports();
            IPD_Followup objForm = new IPD_Followup();
            objForm.ShowDialog(this);
        }

        private void btnAddClinicalDiagnosis_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            ClinicalDiagnosis objForm = new ClinicalDiagnosis();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;

            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if (txtDiagnosis.Text != "")
                    txtDiagnosis.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtDiagnosis.Text = objRL.SetStringDoubleClick.ToString();

                txtDiagnosis.Select(txtDiagnosis.Text.Length, 0);
                txtDiagnosis.ScrollToCaret(); txtDiagnosis.Focus();
            }
        }

        private void txtGravidaDelivery_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtGravidaDelivery);
        }

        private void txtWeightBabyDelivery_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtWeightBabyDelivery);
        }
    }
}
