using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;
using System.IO;
using System.Reflection;
using Microsoft.Office.Interop.Excel;
using Excel = Microsoft.Office.Interop.Excel;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using SPApplication.Master;
using SPApplication.Comman;
using System.Data.OleDb;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using SPApplication.Authentication;
using SPApplication.IPD;

namespace SPApplication.OPD
{
    public partial class OPD_Registration : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        static int RowIndexStatic;
        bool FlagDelete = false, ReturnFlag = false, MH_Value = false, FlagExist = false, AlignFlag = false, CellFlag = false, BorderFlag = false, boldflag = false, GridClickFlag = false, SaveUpdateFlag = false;
        int TableID = 0, PatientId = 0, RowCount = 0, RowCount_Grid = 0, CurrentRowIndex = 0, MedicineId = 0, TokenNumber = 0, AppointmentId = 0, OPDId = 0, Result = 0, IsEnglish = 0, AFlag = 0;
        string TokenPatientName = string.Empty, PatientName = string.Empty, DoctorName = string.Empty, MobileNumber = string.Empty, ScheduleM = string.Empty, ScheduleA = string.Empty, ScheduleN = string.Empty, qty = string.Empty, Timmings = string.Empty, ConcatAll = string.Empty, Medicine_Concat = string.Empty, EmailId = string.Empty, Pulse = string.Empty, PDFReport = string.Empty, Cell = string.Empty, EnglishMarathi = string.Empty, MedicineName_R = string.Empty, Compositions_R = string.Empty, MedicineType_R = string.Empty, Dose_R = string.Empty, Qty_R = string.Empty, Meal_R = string.Empty, Schedule_R = string.Empty, Address = string.Empty, MFAge = string.Empty;
        double Balance = 0;

        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public OPD_Registration()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_OPD);
            //  objDL.SetButtonDesign(btnSetNextApt, BusinessResources.BTN_NEXTAPPOINTMENT);
            objDL.SetButtonDesign(btnReport, BusinessResources.BTN_REPORT);
            objDL.SetButtonDesign(btnPrescription, BusinessResources.BTN_RX);
            objDL.SetButtonDesign(btnHistory, BusinessResources.BTN_HISTORY);
            objDL.SetButtonDesign(btnBill, BusinessResources.BTN_BILL);
            objDL.SetButtonDesign(btnPayment, BusinessResources.BTN_PAYMENT);
            objDL.SetButtonDesign_SmallSize(btnAddGrid, BusinessResources.BTN_ADD);
            objDL.SetButtonDesign_SmallSize(btnClearGrid, BusinessResources.BTN_CLEAR);
            objDL.SetButtonDesign(btnInvestigationReport, BusinessResources.BTN_INVREPORT);
            objDL.SetButtonDesign(btnRegister, BusinessResources.BTN_REGISTER);
            
            objDL.SetPlusButtonDesign(btnAddMedicine);
            objDL.SetPlusButtonDesign(btnAddChiefComplaintMaster);
            objDL.SetPlusButtonDesign(btnAddClinicalDiagnosis);
             
            objDL.SetPlusButtonDesign(btnAdvice);
            objDL.SetPlusButtonDesign(btnPreviousHistory);
            objDL.SetPlusButtonDesign(btnAddMenstrualHistory);
            objDL.SetPlusButtonDesign(btnAddRemarks);
            
            lblOPDNo.BackColor = objDL.GetBackgroundColor();
            lblOPDNo.ForeColor = objDL.GetForeColor();
            btnObstetricHistory.BackColor = objDL.GetBackgroundColor();
            btnObstetricHistory.ForeColor = objDL.GetForeColor();

            btnViewAll.BackColor = objDL.GetBackgroundColor();
            btnViewAll.ForeColor = objDL.GetForeColor();

            btnAddPatient.BackColor = objDL.GetBackgroundColor();
            btnAddPatient.ForeColor = objDL.GetForeColor();
            //objRL.Fill_CompanyLabor_ListBox(lbLaborName, txtSearchLaborName.Text, "All");
        }

        private void DoctorDashboard_Load(object sender, EventArgs e)
        {
            Get_OPD_Number();
            cbToday.Checked = true;
            lblInformation.Text = "OPD Completed";
            cbPrescription.Checked = false;
            btnCopyFromLast.Visible = false;
            ViewAll_Patient("All");
            FillGrid();
            Fill_ByDefault_Value_TextBox();
            cbLMP.Checked = false;
            txtSearchCasePaperNo.Text = "";
        }

        private void Fill_ByDefault_Value_TextBox()
        {
            txtWeight.Text = "0";
            txtBP.Text = "100/70";
            txtPulse.Text = "92";
            txtGE.Text = "Good";
            txtRS.Text = "Air entry equal on both sides, No F.S.";
            txtTemp.Text = "92";
            txtSPO2.Text = "95";
            txtCVS.Text = "H.S. Normal, No Murmur";
            txtPA.Text = "Liver Spleen-N.P.";
            txtUterus.Text = "16-Wks, F.H.S-  /min";
            txtPS.Text = "CX, Vergina Healthy";
            txtPV.Text = "Uterus- Normal Size Av/Af";
        }
        
        private void ClearAll()
        {
            MainGridFlag = false;
            TableID = 0;
            //PatientId = 0;
            MedicineId = 0;
            TokenNumber = 0;
            dtpDate.Value = DateTime.Now.Date;
            lblOPDNo.Text = "";

            //Patient Search Clear
            btnDelete.Enabled = false;
            GridClickFlag = false;
            btnHistory.Enabled = false;
            btnPrescription.Enabled = false;
            btnReport.Enabled = false;
            btnBill.Enabled = false;
            btnPayment.Enabled = false;
            RowIndexStatic = 0;
            cbPrescription.Checked = false;
            lblMedicineCount.Visible = false;
            btnInvestigationReport.Enabled = false;
            lblMedicineCount.Text = "";
        }

        private void ClearPatient()
        {
            Clear_QL_ClassEntry();
            PatientId = 0;
            lbSearchPatient.Visible = false;
        }

        private void Clear_QL_ClassEntry()
        {
            objQL.TableId = 0;
            objQL.EntryDate = DateTime.Now.Date;
            objQL.EntryDate = DateTime.Now.Date;
            objQL.TokenNumber = 0;
            objQL.PatientId = 0;
            objQL.IsEnglish = 0;
            objQL.ChiefComplaint = string.Empty;
            objQL.ClinicalDiagnosis = string.Empty;
            objQL.Investigation = string.Empty;
            objQL.Advice = string.Empty;
            objQL.Medicine = string.Empty;
            objQL.DoctorId = 0;
        }

        private void ClearMedicine()
        {
            //rtbTreatment.Text = "";
            lbMedicine.Visible = false;
        }

        private void Clear_Save()
        {
            ClearAll();
            txtComplaint.Text = "";
            txtMenstrualHistory.Text = "";
            txtGA.Text = "";
            dtpLMP.Value = DateTime.Now.Date;
            dtpEDD.Value = DateTime.Now.Date;
            txtPreviousHistory.Text = "";
            txtWeight.Text = "";
            txtBP.Text = "";
            txtPulse.Text = "";
            txtGE.Text = "";
            txtRS.Text = "";
            txtTemp.Text = "";
            txtSPO2.Text = "";
            txtCVS.Text = "";
            txtPA.Text = "";
            txtUterus.Text = "";
            txtPS.Text = "";
            txtDiagnosis.Text = "";
            txtAdvice.Text = "";
            txtRemarks.Text = "";
            dtpFollowupDate.Value = DateTime.Now.Date;
            Clear_Examination();
            dgvMedicine.Rows.Clear();
            RowCount_Grid = 0;
            RowCount = 0;
            RowIndexStatic = 0;
            gbSearchPatient.Enabled = true;
        }



        //private void GetPatientNo()
        //{
        //    int CommanId = objRL.ReturnMaxID("Patient");
        //    //txtCasePaperNo.Text = "EDC-" + DateTime.Now.Year + "-" + DateTime.Now.Month + "-ID-" + CommanId.ToString();
        //    txtCasePaperNo.Text = "";
        //}

        private void Get_OPD_Number()
        {
            OPDId = objRL.ReturnMaxID("OPD");
            lblOPDNo.Text = OPDId.ToString();
        }

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            ClearPatient();
            if (txtPatientSearch.Text != "")
            {
                ViewAll_Patient("Text");
                if (objQL.PatientId != 0)
                    FillGrid();
            }
            else
            {
                lbSearchPatient.Visible = false;
                rtbPatient.Text = "";
            }


            //ClearPatient();
            //txtSearchID.Text = "";
            //dataGridView1.DataSource = null;
            //if (txtPatientSearch.Text != "")
            //    Fill_Patient_ListBox();
            //else
            //{
            //    lbSearchPatient.Visible = false;
            //    rtbPatient.Text = "";
            //}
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

        private void Fill_Medicine_ListBox()
        {
            //lbMedicine.Items.Clear();
            lbMedicine.DataSource = null;
            DataSet ds = new DataSet();

            if (!string.IsNullOrEmpty(Convert.ToString(txtMedicineSearch.Text)))
                objQL.MedicineName = txtMedicineSearch.Text;

            objQL.SearchMedicine = true;

            ds = objQL.SP_MedicineMaster_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbMedicine.Visible = true;
                lbMedicine.DataSource = ds.Tables[0];
                lbMedicine.DisplayMember = "Medicine Name";
                lbMedicine.ValueMember = "ID";
                lbMedicine.SelectedIndex = -1;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ClearAll();
            this.Dispose();
        }

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (lbSearchPatient.Items.Count > 0)
                    Fill_Patient_Information();
            }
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
                    if (!MainGridFlag)
                        FillGrid();
                }
                else
                {
                    rtbPatient.Text = "";
                    txtSearchID.Focus();
                }
                //cbFollowup.Focus();
            }
        }

        //private void Fill_Patient_Details()
        //{
        //    if (PatientId != 0)
        //    {
        //        DataSet ds = new DataSet();
        //        objQL.PatientId = PatientId;
        //        objQL.SearchText = "";
        //        ds = objQL.SP_Patient_Select_by_PatientId_PatientName();

        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            lbSearchPatient.Visible = false;
        //            PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
        //            objRL.PatientId = PatientId;

        //            //txtID.Text = ds.Tables[0].Rows[0]["ID"].ToString();
        //            //txtCasePaperNo.Text = ds.Tables[0].Rows[0]["CasePaperNo"].ToString();
        //            //txtPatientName.Text = ds.Tables[0].Rows[0]["PatientName"].ToString();
        //            //txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
        //            //txtMobileNumber.Text = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
        //            //txtMFAge.Text = ds.Tables[0].Rows[0]["SexAge"].ToString();

        //            //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["EmailId"])))
        //            //{
        //            //    EmailId = ds.Tables[0].Rows[0]["EmailId"].ToString();
        //            //    txtEmailId.Text = EmailId.ToString();
        //            //    lblEmailId.Text = EmailId.ToString();
        //            //    cbEmail.Visible = true;
        //            //}
        //            //else
        //            //{
        //            //    cbEmail.Checked = false;
        //            //    cbEmail.Visible = false;
        //            //    EmailId = "";
        //            //    lblEmailId.Text = "";
        //            //}

        //            lbSearchPatient.Visible = false;
        //            btnSave.Visible = true;

        //            if (!GridClickFlag)
        //                FillGrid();

        //            // lblInformation.Text = "Visit: " + txtPatientName.Text.ToString();
        //            btnHistory.Enabled = true; btnCopyFromLast.Visible = true;

        //            txtComplaint.Focus();
        //        }
        //    }
        //}

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            Patient objForm = new Patient();
            objForm.ShowDialog(this);

            PatientId = objRL.PatientId;
            MainGridFlag = true;
            Fill_Patient_Information();
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Fill_Patient_Information();
        }

        private void btnTreatment_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            ChiefComplaint objForm = new ChiefComplaint();
            objForm.ShowDialog(this);

            if (!string.IsNullOrEmpty(objRL.SetStringDoubleClick))
            {
                if (txtComplaint.Text == "")
                    txtComplaint.Text = objRL.SetStringDoubleClick.ToString();
                else
                    txtComplaint.Text += "," + objRL.SetStringDoubleClick.ToString();
            }
        }

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            Medicine objForm = new Medicine();
            objForm.ShowDialog(this);

            if (!string.IsNullOrEmpty(objRL.SetStringDoubleClick))
            {
                MedicineId = objQL.MedicineId;
                txtMedicine.Text = objRL.SetStringDoubleClick;
                Fill_Medicine_Details();
                objRL.DCFlagClick = false;
            }
        }

        private void Call_Medicine_Details()
        {
            txtMedicine.Text = "";
            if (lbMedicine.Items.Count > 0)
            {
                MedicineId = Convert.ToInt32(lbMedicine.SelectedValue);
                txtMedicine.Text = lbMedicine.Text;
                Fill_Medicine_Details();
            }
        }

        private bool ValidationMedicine()
        {
            objEP.Clear();

            if (txtMedicineSearch.Text == "")
            {
                ReturnFlag = true;
                txtMedicineSearch.Focus();
            }
            else
                ReturnFlag = false;

            return ReturnFlag;
        }

        private void Fill_Medicine_Details()
        {
            if (MedicineId != 0)
            {
                DataSet ds = new DataSet();
                objQL.MedicineId = Convert.ToInt32(lbMedicine.SelectedValue);
                ds = objQL.SP_MedicineMaster_By_Id();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtMedicineType.Text = ds.Tables[0].Rows[0]["MedicineType"].ToString();
                    txtMedicine.Text = ds.Tables[0].Rows[0]["MedicineName"].ToString();
                    txtCompositions.Text = ds.Tables[0].Rows[0]["Compositions"].ToString();
                    txtDose.Text = ds.Tables[0].Rows[0]["Dose"].ToString();
                    lbMedicine.Visible = false;
                    cmbDrugSchedule.Focus();
                }
            }
        }

        private void txtMedicineSearch_TextChanged(object sender, EventArgs e)
        {
            ClearMedicine();
            txtMedicine.Text = "";
            if (txtMedicineSearch.Text != "")
            {
                txtMedicine.Text = txtMedicineSearch.Text;
                Fill_Medicine_ListBox();
            }
            else
                lbMedicine.Visible = false;
        }

        private void lbMedicine_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_Medicine_Details();
                txtMedicineSearch.Focus();
            }

            if (e.KeyCode == Keys.Escape)
            {
                lbMedicine.Visible = false;
                txtMedicineSearch.Text = "";
                txtMedicineSearch.Focus();
            }
        }

        private void lbMedicine_Click(object sender, EventArgs e)
        {
            Call_Medicine_Details();
            txtMedicineSearch.Focus();
        }

        private bool Validation()
        {
            objEP.Clear();

            if (lblOPDNo.Text == "")
            {
                ReturnFlag = true;
                lblOPDNo.Focus();
            }
            else  if (PatientId == 0)
            {
                ReturnFlag = true;
                txtPatientSearch.Focus();
            }
            else if (cmbType.SelectedIndex == -1)
            {
                ReturnFlag = true;
                objEP.SetError(cmbType, "Select Type");
                cmbType.Focus();
            }
            else
                ReturnFlag = false;

            return ReturnFlag;
        }

        protected void Fill_Prescription_Grid_View()
        {
            dgvMedicine.Rows.Clear(); 
            RowIndexStatic = 0;

            DataSet ds = new DataSet();
            objQL.OPDId = TableID;
            ds = objQL.SP_OPDMedicine_Select_By_OPDId();

            if (ds.Tables[0].Rows.Count > 0)
            {
                SaveUpdateFlag = true;
                RowIndexStatic = 0;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvMedicine.Rows.Add();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmMedicineId"].Value = ds.Tables[0].Rows[i]["MedicineId"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmMedicineType"].Value = ds.Tables[0].Rows[i]["MedicineType"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmNameOfMedicine"].Value = ds.Tables[0].Rows[i]["MedicineName"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmCompositions"].Value = ds.Tables[0].Rows[i]["Compositions"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmDose"].Value = ds.Tables[0].Rows[i]["Dose"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmDrugSchedule"].Value = ds.Tables[0].Rows[i]["DrugSchedule"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmRemark"].Value = ds.Tables[0].Rows[i]["Remark"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmDuration"].Value = ds.Tables[0].Rows[i]["Duration"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmQty"].Value = ds.Tables[0].Rows[i]["Qty"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmDelete"].Value = "Delete";
                    RowIndexStatic++;
                }
                SrNo_Medicine();
                Get_Medicine_Count_Grid();
            }
            else
                SaveUpdateFlag = false;
        }

        int ObstetricHistoryId = 0;
        string LMPFlag = string.Empty;
        string LMPNote = string.Empty;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                ObstetricHistoryId = 0;
                objQL.TableId = TableID;
                objQL.EntryDate = dtpDate.Value;
                objQL.EntryTime = dtpDate.Value;
                objQL.PatientId = PatientId;

                if (cbFollowup.Checked)
                    IsFollowup = 1;
                else
                    IsFollowup = 0;

                objQL.IsFollowup = IsFollowup;

                if (!string.IsNullOrEmpty(Convert.ToString(txtComplaint.Text)))
                    objQL.Complaints = txtComplaint.Text.ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(txtMenstrualHistory.Text)))
                    objQL.MenstrualHistory = txtMenstrualHistory.Text.ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(txtGA.Text)))
                    objQL.GA = txtGA.Text.ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
                    objQL.LMP = dtpLMP.Value;
                if (!string.IsNullOrEmpty(Convert.ToString(dtpEDD.Text)))
                    objQL.EDD = dtpEDD.Value;
                if (!string.IsNullOrEmpty(Convert.ToString(txtPreviousHistory.Text)))
                    objQL.PreviousHistory = txtPreviousHistory.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtWeight.Text)))
                    objQL.Weight = txtWeight.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtBP.Text)))
                    objQL.BP = txtBP.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtPulse.Text)))
                    objQL.Pulse = txtPulse.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtGE.Text)))
                    objQL.GE = txtGE.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtRS.Text)))
                    objQL.RS = txtRS.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtTemp.Text)))
                    objQL.Temperature = txtTemp.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtSPO2.Text)))
                    objQL.SPO2 = txtSPO2.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtCVS.Text)))
                    objQL.CVS = txtCVS.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtPA.Text)))
                    objQL.PA = txtPA.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtUterus.Text)))
                    objQL.Uterus = txtUterus.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
                    objQL.PS = txtPS.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtPV.Text)))
                    objQL.PV = txtPV.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtDiagnosis.Text)))
                    objQL.Diagnosis = txtDiagnosis.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtInvestigation.Text)))
                    objQL.Investigation = txtInvestigation.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
                    objQL.Advice = txtAdvice.Text.ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(txtRemarks.Text)))
                    objQL.Remarks = txtRemarks.Text.ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(dtpFollowupDate.Text)))
                    objQL.FollowupDate = dtpFollowupDate.Value;
                
                if (cbLMP.Checked)
                    LMPFlag = "Yes";
                else
                {
                    LMPFlag = "No";
                    if (!string.IsNullOrEmpty(Convert.ToString(txtLMPNote.Text)))
                        LMPNote = txtLMPNote.Text;
                }
                objQL.LMPFlag = LMPFlag;
                objQL.LMPNote = LMPNote;
                objQL.PatientType = cmbType.Text;
             
                Result = objQL.SP_OPD_Save();
                
                if (Result > 0)
                {
                    if (TableID == 0)
                    {
                        OPDId = objRL.ReturnMaxID_Fix("OPD");
                        TableID = OPDId;
                    }
                    else
                    {
                        OPDId = TableID;
                        objQL.OPDId = OPDId;
                        objQL.SP_OPDMedicine_Delete_By_OPDId();
                    }

                    if (TableID == 0)
                    {
                        objQL.SearchFlag = false;
                        DataSet ds = new DataSet();
                        objQL.OPDId = OPDId;
                        ds = objQL.SP_obstetrichistory_Select();

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
                            {
                                ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                                objQL.OPDId = OPDId;
                                objQL.ObstetricHistoryId = ObstetricHistoryId;
                                objQL.SP_ObstetricHistory_ObstetricHistoryBaby_Update();
                            }
                        }
                    }

                    for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                    {
                        if (dgvMedicine.Rows[i].Cells["clmMedicineId"].Value != null && dgvMedicine.Rows[i].Cells["clmDrugSchedule"].Value != null && dgvMedicine.Rows[i].Cells["clmRemark"].Value != null && dgvMedicine.Rows[i].Cells["clmDuration"].Value != null && dgvMedicine.Rows[i].Cells["clmQty"].Value != null)
                        {
                            objQL.OPDId = OPDId;
                            objQL.MedicineId = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmMedicineId"].Value)));
                            objQL.DrugSchedule = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDrugSchedule"].Value));
                            objQL.Remark = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmRemark"].Value));
                            objQL.Duration = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDuration"].Value));
                            objQL.Qty = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmQty"].Value));
                            Result = objQL.SP_OPDMedicine_Save();
                        }
                    }

                    if (Result > 0)
                    {
                        //objQL.AppointmentId = AppointmentId;
                        //int R = objQL.SP_Appointment_UpdateStatus();
                        btnBill.Enabled = true;
                        btnPayment.Enabled = true;
                        btnReport.Enabled = true;
                        btnPrescription.Enabled = true;
                        btnHistory.Enabled = true;
                        btnReport.Enabled = true;
                        btnInvestigationReport.Enabled = true;
                        btnRegister.Enabled = true;
                        FillGrid();
                        objRL.ShowMessage(7, 1);
                    }
                }
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void Prescription_Report()
        {
            using (new CursorWait())
            {
                if (dgvMedicine.Rows.Count > 0)
                {
                    objQL.SP_ClinicInformation_Select_Report();

                    RowCount = 0;
                    BorderFlag = true;
                    RedundancyLogics.AdmitDate = DateTime.Now.Date;

                    object misValue = System.Reflection.Missing.Value;
                    myExcelApp = new Excel.Application();
                    myExcelWorkbooks = myExcelApp.Workbooks;

                    objRL.ClearExcelPath();
                    objRL.isPDF = true;

                    if (objQL.PrePrintedFormat == 0)
                        objRL.Form_ExcelFileName = "Prescription.xlsx";
                    else
                        objRL.Form_ExcelFileName = "PrescriptionPreprinted.xlsx";

                    objRL.Form_ReportFileName = "Prescription-" + RedundancyLogics.OPD_RegistrationNo + "-";
                    objRL.Form_DestinationReportFilePath = "\\Prescription\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                    objRL.Path_Comman();

                    myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                    Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                    objRL.Get_User_Details();

                    //if (objQL.PrePrintedFormat == 0)
                    //{
                    //    myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString();
                    //    myExcelWorksheet.get_Range("A2", misValue).Formula = objQL.ClinicAddress.ToString() + "- " + objQL.ClinicContactNumber.ToString();
                    //}

                    objQL.Get_Patient_Records_By_Id(PatientId);

                    myExcelWorksheet.get_Range("A2", misValue).Formula = "Prescription";

                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
                        myExcelWorksheet.get_Range("B3", misValue).Formula = objQL.PatientName;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Address)))
                        myExcelWorksheet.get_Range("B4", misValue).Formula = objQL.Address;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.MobileNo)))
                        myExcelWorksheet.get_Range("B5", misValue).Formula = objQL.MobileNo;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Sex)))
                        myExcelWorksheet.get_Range("C5", misValue).Formula = "Sex: " + objQL.Sex;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Age)))
                        myExcelWorksheet.get_Range("D5", misValue).Formula = "Age: " + objQL.Age;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.DOB)))
                        myExcelWorksheet.get_Range("E5", misValue).Formula = "DOB: " + objQL.DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    myExcelWorksheet.get_Range("B6", misValue).Formula = objRL.DoctorName_RL.ToString();

                    myExcelWorksheet.get_Range("H3", misValue).Formula = dtpDate.Value.ToString("dd/MMM/yyyy");
                    myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.OPDId;
                    myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
                    myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;

                    RowCount = 8;
                    AFlag = 0;

                    string SrNo_Text = string.Empty;
                    string Medicine_Text = string.Empty;
                    string Schedule_Text = string.Empty;
                    string Remarks_Text = string.Empty;
                    string Duration_Text = string.Empty;
                    string Qty_Text = string.Empty;

                    if (cbPrescription.Checked)
                        IsEnglish = 1;
                    else
                        IsEnglish = 0;

                    if (IsEnglish == 1)
                    {
                        Medicine_Text = "Medicine";
                        Schedule_Text = "Schedule";
                        Remarks_Text = "Remarks";
                        Duration_Text = "Duration";
                        Qty_Text = "Qty";
                    }
                    else
                    {
                        Medicine_Text = "औषधे";
                        Schedule_Text = "मात्रा";
                        Remarks_Text = "शेरा";
                        Duration_Text = "कालावधी";
                        Qty_Text = "संख्या";
                    }

                    AFlag = 0;
                    Fill_Merge_Cell("A", "C", misValue, myExcelWorksheet, Medicine_Text.ToString());
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, Schedule_Text.ToString());
                    Fill_Merge_Cell("E", "F", misValue, myExcelWorksheet, Remarks_Text.ToString());
                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, Duration_Text.ToString());
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, Qty_Text.ToString());

                    RowCount++;

                    for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                    {
                        if (dgvMedicine.Rows[i].Cells["clmMedicineId"].Value != null && dgvMedicine.Rows[i].Cells["clmMedicineType"].Value != null && dgvMedicine.Rows[i].Cells["clmNameOfMedicine"].Value != null && dgvMedicine.Rows[i].Cells["clmDrugSchedule"].Value != null && dgvMedicine.Rows[i].Cells["clmRemark"].Value != null && dgvMedicine.Rows[i].Cells["clmQty"].Value != null)
                        {
                            BorderFlag = false;
                            objQL.MedicineId = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmMedicineId"].Value)));
                            objQL.MedicineType = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmMedicineType"].Value));
                            objQL.Medicine = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmNameOfMedicine"].Value));
                            objQL.Dose = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDose"].Value));
                            objQL.DrugSchedule = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDrugSchedule"].Value));
                            objQL.Remark = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmRemark"].Value));
                            objQL.Duration = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDuration"].Value));
                            objQL.Qty = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmQty"].Value));

                            string ConcatMedicine = string.Empty;

                            if (!string.IsNullOrEmpty(objQL.MedicineType))
                                ConcatMedicine = objQL.MedicineType + "-" + objQL.Medicine;
                            else
                                ConcatMedicine = objQL.Medicine;

                            AFlag = 0;
                            Fill_Merge_Cell("A", "C", misValue, myExcelWorksheet, ConcatMedicine.ToString());

                            if (!cbPrescription.Checked)
                            {
                                if (objQL.DrugSchedule == "SOS")
                                    objQL.DrugSchedule = "गरजेनुसार";
                                if (objQL.DrugSchedule == "Pain")
                                    objQL.DrugSchedule = "दुखल्यावर";
                                if (objQL.DrugSchedule == "Daily")
                                    objQL.DrugSchedule = "रोज";
                            }

                            Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, objQL.DrugSchedule.ToString());

                            if (cbPrescription.Checked)
                            {
                                Fill_Merge_Cell("E", "F", misValue, myExcelWorksheet, objQL.Remark.ToString());
                                Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, objQL.Duration.ToString());
                            }
                            else
                            {
                                Fill_Merge_Cell("E", "F", misValue, myExcelWorksheet, RemarkReturn(objQL.Remark.ToString()));
                                Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, DurationScheduleReturn(objQL.Duration.ToString()));
                            }

                            Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, objQL.Qty.ToString());

                            RowCount++;

                            if (!string.IsNullOrEmpty(Convert.ToString(dgvMedicine.Rows[i].Cells["clmCompositions"].Value)) && dgvMedicine.Rows[i].Cells["clmCompositions"].Value.ToString() != "-")
                            {
                                AFlag = 0;
                                objQL.Compositions = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmCompositions"].Value));
                                Fill_Merge_Cell("A", "H", misValue, myExcelWorksheet, "Compositions-" + objQL.Compositions.ToString());
                                RowCount++;
                            }
                        }
                    }

                    RowCount++;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
                    {
                        Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Advice");
                        RowCount++;
                        Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, txtAdvice.Text.ToString());
                    }
                    RowCount++;
                    Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Follow Up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY));

                    RowCount++;
                    RowCount++;
                    RowCount++;

                    Fill_Merge_Cell("F", "G", misValue, myExcelWorksheet, objRL.DoctorName_RL.ToString());
                    RowCount++;
                    Fill_Merge_Cell("F", "G", misValue, myExcelWorksheet, objRL.Qualification_RL.ToString());
                    RowCount++;
                    Fill_Merge_Cell("F", "G", misValue, myExcelWorksheet, objRL.RegNo_RL.ToString());

                    myExcelWorkbook.Save();

                    ////PDF Patch
                    PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    //objRL.ShowMessage(22, 1);
                    System.Diagnostics.Process.Start(PDFReport);

                    if (!string.IsNullOrEmpty(EmailId) && cbEmail.Checked)
                    {
                        objRL.EmailId_RL = EmailId;
                        objRL.Subject_RL = "Prescription Patient Name- " + objQL.PatientName + "";
                        //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                        string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of prescription file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

                        objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                        objRL.FilePath_RL = PDFReport;
                        objRL.SendEMail();
                    }

                    myExcelApp.Quit();
                }
            }
        }

        int Age = 0, TempFlag = 0;
        string Delivery = string.Empty;
        string Baby = string.Empty;
        bool Temp = false;

        string MaritalStatus = string.Empty;
        string YearsBack = string.Empty;
        string Abortion = string.Empty;
        string LD = string.Empty;
        string Tubeckomy = string.Empty;

        private void OPD_Report()
        {
            using (new CursorWait())
            {
               
                    objQL.SP_ClinicInformation_Select_Report();

                    RowCount = 0;
                    BorderFlag = true;
                    RedundancyLogics.AdmitDate = DateTime.Now.Date;

                    object misValue = System.Reflection.Missing.Value;
                    myExcelApp = new Excel.Application();
                    myExcelWorkbooks = myExcelApp.Workbooks;

                    objRL.ClearExcelPath();
                    objRL.isPDF = true;
                    objRL.Form_ExcelFileName = "OPD.xlsx";

                    objRL.Form_ReportFileName = "OPD Report-" + RedundancyLogics.OPD_RegistrationNo + "-";
                    objRL.Form_DestinationReportFilePath = "\\OPD Report\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                    objRL.Path_Comman();

                    myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                    Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                    objRL.Get_User_Details();
                    string ReportType = string.Empty;

                    if (!cbFollowup.Checked)
                        ReportType = "First Visit Patient Report";
                    else
                        ReportType = "Follow Up Patient Report";

                    if (!string.IsNullOrEmpty(Convert.ToString(ReportType)))
                        myExcelWorksheet.get_Range("A2", misValue).Formula = ReportType;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
                        myExcelWorksheet.get_Range("B3", misValue).Formula = objQL.PatientName;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Address)))
                        myExcelWorksheet.get_Range("B4", misValue).Formula = objQL.Address;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.MobileNo)))
                        myExcelWorksheet.get_Range("B5", misValue).Formula = objQL.MobileNo;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Sex)))
                        myExcelWorksheet.get_Range("C5", misValue).Formula = "Sex: " + objQL.Sex;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Age)))
                        myExcelWorksheet.get_Range("D5", misValue).Formula = "Age: " + objQL.Age;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.DOB)))
                        myExcelWorksheet.get_Range("E5", misValue).Formula = "DOB: " + objQL.DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    myExcelWorksheet.get_Range("B6", misValue).Formula = objRL.DoctorName_RL.ToString();

                    myExcelWorksheet.get_Range("H3", misValue).Formula = dtpDate.Value.ToString("dd/MMM/yyyy");
                    myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.OPDId;
                    myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
                    myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;

                    if (!string.IsNullOrEmpty(Convert.ToString(txtComplaint.Text)))
                        myExcelWorksheet.get_Range("A7", misValue).Formula = "Complaints:  " + txtComplaint.Text;

                    if (!string.IsNullOrEmpty(Convert.ToString(txtMenstrualHistory.Text)))
                        myExcelWorksheet.get_Range("A10", misValue).Formula = "Menstrual History: " + txtMenstrualHistory.Text;

                    if (!string.IsNullOrEmpty(Convert.ToString(txtGA.Text)))
                        myExcelWorksheet.get_Range("A12", misValue).Formula = "GA: " + txtGA.Text;

                    string LMPValue = string.Empty;
                    if (cbLMP.Checked)
                    {
                        LMPValue = "LMP: " + dtpLMP.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + "   EDD: " + dtpEDD.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    }
                    else
                    {
                        if(!string.IsNullOrEmpty(Convert.ToString(txtLMPNote.Text)))
                            LMPValue = "LMP Note: " + txtLMPNote.Text;
                    }
                    myExcelWorksheet.get_Range("E12", misValue).Formula = LMPValue.ToString() ;

                    //if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
                    //    myExcelWorksheet.get_Range("E12", misValue).Formula = "LMP: " + dtpLMP.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    //if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
                    //    myExcelWorksheet.get_Range("G12", misValue).Formula = "EDD: " + dtpEDD.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    DataSet ds = new DataSet();
                    objQL.OPDId = OPDId;
                    objQL.SearchFlag = true;
                    ds = objQL.SP_obstetrichistory_Select();

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string concat = string.Empty;

                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
                            ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
                            MaritalStatus = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
                            YearsBack = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());

                        concat = MaritalStatus + "  " + YearsBack + " Years back";
                        myExcelWorksheet.get_Range("B13", misValue).Formula = concat;

                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
                        {
                            Abortion = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
                            myExcelWorksheet.get_Range("A18", misValue).Formula = "H/O Abortion: " + Abortion;
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
                        {
                            LD = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
                            myExcelWorksheet.get_Range("A19", misValue).Formula = "LD: " + LD;
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
                        {
                            Tubeckomy = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());
                            myExcelWorksheet.get_Range("E19", misValue).Formula = "Tubeckomy: " + Tubeckomy;
                        }

                        DataSet dsBaby = new DataSet();
                        objQL.ObstetricHistoryId = ObstetricHistoryId;
                        objQL.SearchFlag = true;
                        dsBaby = objQL.SP_ObstetricHistoryBaby_Select();

                        int RCount = 14;//C14
                        string CNmae = string.Empty;
                        int CCount = 0;

                        if (dsBaby.Tables[0].Rows.Count > 0)
                        {
                            int srno = 1; RCount = 15;

                            string[] ArrayColumn = { "B", "C", "D", "E", "F", "G", "H" };
                            int ColumnCount = 0;

                            srno = 1;
                            //for (int c = 0; c < ArrayColumn.Length; c++)
                            //{
                                RCount = 14;
                                CNmae = string.Empty;
                                int i = 0;
                                while (ColumnCount < dsBaby.Tables[0].Rows.Count)
                                {
                                    RCount = 14;
                                    CNmae = ArrayColumn[ColumnCount] + RCount;
                                    myExcelWorksheet.get_Range(CNmae, misValue).Formula = srno.ToString();
                                    RCount++;

                                    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
                                    {
                                        CNmae = ArrayColumn[ColumnCount] + RCount;
                                        Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
                                        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Delivery.ToString();
                                    }
                                    RCount++;
                                    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                                    {
                                        CNmae = ArrayColumn[ColumnCount] + RCount;
                                        Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
                                        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Baby.ToString();
                                    }
                                    RCount++;
                                    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                                    {
                                        CNmae = ArrayColumn[ColumnCount] + RCount;
                                        Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());
                                        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Age.ToString();
                                    }
                                    ColumnCount++;
                                    i++;
                                    srno++;
                                }
                           // }

                            //for (int i = 0; i < dsBaby.Tables[0].Rows.Count; i++)
                            //{
                            //    RCount = 14;  
                            //    CNmae = string.Empty;
                            //    CNmae = "B" + RCount;
                            //    myExcelWorksheet.get_Range(CNmae, misValue).Formula = srno.ToString();
                            //    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
                            //    {
                            //        CNmae = "C" + RCount;
                            //        Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
                            //        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Delivery.ToString();
                            //    }
                            //    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                            //    {
                            //        CNmae = "D" + RCount;
                            //        Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
                            //        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Baby.ToString();
                            //    }
                            //    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                            //    {
                            //        CNmae = "E" + RCount;
                            //        Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());
                            //        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Age.ToString();
                            //    }
                            //    RCount++;
                            //    srno++;
                            //}
                        }
                    }

                    //if (ds.Tables[0].Rows.Count > 0)
                    //{
                    //    string concat = string.Empty;

                    //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
                    //        ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                    //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
                    //        MaritalStatus = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
                    //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
                    //        YearsBack = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());

                    //    concat = MaritalStatus + "  " + YearsBack + " Years back";
                    //    myExcelWorksheet.get_Range("B13", misValue).Formula = concat;

                    //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
                    //    {
                    //        Abortion = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
                    //        myExcelWorksheet.get_Range("A18", misValue).Formula = "H/O Abortion: " + Abortion;
                    //    }
                    //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
                    //    {
                    //        LD = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
                    //        myExcelWorksheet.get_Range("A19", misValue).Formula = "LD: " + LD;
                    //    }

                    //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
                    //    {
                    //        Tubeckomy = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());
                    //        myExcelWorksheet.get_Range("E19", misValue).Formula = "Tubeckomy: " + Tubeckomy;
                    //    }

                    //    DataSet dsBaby = new DataSet();
                    //    objQL.ObstetricHistoryId = ObstetricHistoryId;
                    //    objQL.SearchFlag = true;
                    //    dsBaby = objQL.SP_ObstetricHistoryBaby_Select();

                    //    int RCount = 14;//C14
                    //    string CNmae = string.Empty;
                    //    int CCount = 0;

                    //    if (dsBaby.Tables[0].Rows.Count > 0)
                    //    {
                    //        int srno = 1; RCount = 15;

                    //        string[] ArrayColumn = { "B", "C", "D", "E", "F", "G", "H" };
                    //        int ColumnCount = 0;

                    //        for (int c = 0; c < ArrayColumn.Length; c++)
                    //        {

                    //        }

                    //        for (int i = 0; i < dsBaby.Tables[0].Rows.Count; i++)
                    //        {
                    //            RCount = 14; CCount =
                    //            CNmae = string.Empty;
                    //            CNmae = "B" + RCount;
                    //            myExcelWorksheet.get_Range(CNmae, misValue).Formula = srno.ToString();
                    //            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
                    //            {
                    //                CNmae = "C" + RCount;
                    //                Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
                    //                myExcelWorksheet.get_Range(CNmae, misValue).Formula = Delivery.ToString();
                    //            }
                    //            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                    //            {
                    //                CNmae = "D" + RCount;
                    //                Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
                    //                myExcelWorksheet.get_Range(CNmae, misValue).Formula = Baby.ToString();
                    //            }
                    //            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                    //            {
                    //                CNmae = "E" + RCount;
                    //                Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());
                    //                myExcelWorksheet.get_Range(CNmae, misValue).Formula = Age.ToString();
                    //            }
                    //            RCount++;
                    //            srno++;
                    //        }
                    //    }
                    //}

                    if (!string.IsNullOrEmpty(Convert.ToString(txtPreviousHistory.Text)))
                        myExcelWorksheet.get_Range("A20", misValue).Formula = "Previous History: " + txtPreviousHistory.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtWeight.Text)))
                        myExcelWorksheet.get_Range("B22", misValue).Formula = "Weight: " + txtWeight.Text + " (kg.)";
                    if (!string.IsNullOrEmpty(Convert.ToString(txtBP.Text)))
                        myExcelWorksheet.get_Range("D22", misValue).Formula = "BP: " + txtBP.Text + " (mm of Hg)";
                    if (!string.IsNullOrEmpty(Convert.ToString(txtPulse.Text)))
                        myExcelWorksheet.get_Range("F22", misValue).Formula = "Pulse: " + txtPulse.Text + " (beats/min)";
                    if (!string.IsNullOrEmpty(Convert.ToString(txtGE.Text)))
                        myExcelWorksheet.get_Range("B23", misValue).Formula = "G.E.: " + txtGE.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtRS.Text)))
                        myExcelWorksheet.get_Range("B25", misValue).Formula = "RS: " + txtRS.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtTemp.Text)))
                        myExcelWorksheet.get_Range("B27", misValue).Formula = "Temperature: " + txtTemp.Text + "(⁰F)";
                    if (!string.IsNullOrEmpty(Convert.ToString(txtSPO2.Text)))
                        myExcelWorksheet.get_Range("D27", misValue).Formula = "SPO2: " + txtSPO2.Text + "(%)";
                    if (!string.IsNullOrEmpty(Convert.ToString(txtCVS.Text)))
                        myExcelWorksheet.get_Range("B28", misValue).Formula = "CVS: " + txtCVS.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtPA.Text)))
                        myExcelWorksheet.get_Range("B29", misValue).Formula = "P/A: " + txtPA.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtUterus.Text)))
                        myExcelWorksheet.get_Range("B30", misValue).Formula = "Uterus: " + txtUterus.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
                        myExcelWorksheet.get_Range("B31", misValue).Formula = "PS: " + txtPS.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
                        myExcelWorksheet.get_Range("B32", misValue).Formula = "PV: " + txtPV.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtDiagnosis.Text)))
                        myExcelWorksheet.get_Range("A33", misValue).Formula = "Diagnosis: " + txtDiagnosis.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtInvestigation.Text)))
                        myExcelWorksheet.get_Range("A36", misValue).Formula = "Investigation: " + txtInvestigation.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
                        myExcelWorksheet.get_Range("A39", misValue).Formula = "Advice: " + txtAdvice.Text;
                    if (!string.IsNullOrEmpty(Convert.ToString(txtRemarks.Text)))
                        myExcelWorksheet.get_Range("A42", misValue).Formula = "Remarks: " + txtRemarks.Text;

                    myExcelWorksheet.get_Range("E46", misValue).Formula = "Follow up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    myExcelWorkbook.Save();

                    ////PDF Patch
                    PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    //objRL.ShowMessage(22, 1);
                    System.Diagnostics.Process.Start(PDFReport);

                    if (!string.IsNullOrEmpty(EmailId) && cbEmail.Checked)
                    {
                        objRL.EmailId_RL = EmailId;
                        objRL.Subject_RL = "Prescription Patient Name- " + objQL.PatientName + "";
                        //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                        string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of prescription file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

                        objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                        objRL.FilePath_RL = PDFReport;
                        objRL.SendEMail();
                    }

                    myExcelApp.Quit();
            }
        }

        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objQL.SearchText = "";
            objQL.SearchFlag = false;
            objQL.PatientId = PatientId;
            objQL.FromDate = Convert.ToDateTime(dtpFromDate.Value);
            objQL.ToDate = Convert.ToDateTime(dtpToDate.Value);

            ds = objQL.SP_OPD_FillGrid_DataGridView();

            if (ds.Tables[0].Rows.Count > 0)
            {
                //	0	O.ID as "OPD ID",
                //	1	O.EntryDate as "Date",
                //	2	O.EntryTime as "Time",
                //	3	IF(O.IsFollowup =0, "First Visit", "Follow Up") AS "OPD Type",
                //	4	O.IsFollowup,
                //	5	O.PatientId,
                //	6	P.PatientName as "Patient Name",
                //	7	P.Address as "Address",
                //	8	P.MobileNumber as "Mobile No",
                //	9	P.EmailId as "Email Id",
                //10 P.Sex,
                //11 P.DOB,
                //12 P.Age,
                //	13	O.Complaints,
                //	14	O.MenstrualHistory as "Menstrual History",
                //	15	O.GA,
                //	16	O.LMP,
                //	17	O.EDD,
                //	18	O.PreviousHistory as "Previous History",
                //	19	O.Weight,
                //	20	O.BP,
                //	21	O.Pulse,
                //	22	O.GE,
                //	23	O.RS",
                //	24	O.Temperature,
                //	25	O.SPO2,
                //	26	O.CVS,
                //	27	O.PA,
                //	28	O.Uterus,
                //	29	O.PS,
                //30   O.PV,
                //	31	O.Diagnosis,
                //	32	O.Investigation,
                //	33	O.Advice,
                //	34	O.Remarks,
                //	35	O.FollowupDate as "Followup Date" 

                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[2].Visible = false;
                dataGridView1.Columns[4].Visible = false;
                dataGridView1.Columns[5].Visible = false;
                dataGridView1.Columns[7].Visible = false;
                dataGridView1.Columns[9].Visible = false;
                dataGridView1.Columns[11].Visible = false;

                dataGridView1.Columns[0].Width = 80;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns[3].Width = 100;
                dataGridView1.Columns[6].Width = 200;
                dataGridView1.Columns[8].Width = 150;
                dataGridView1.Columns[10].Width = 80;
                dataGridView1.Columns[12].Width = 60;
                dataGridView1.Columns[13].Width = 150;
                dataGridView1.Columns[14].Width = 150;
                dataGridView1.Columns[15].Width = 100;
                dataGridView1.Columns[16].Width = 100;
                dataGridView1.Columns[17].Width = 100;
                dataGridView1.Columns[18].Width = 150;
                dataGridView1.Columns[19].Width = 100;
                dataGridView1.Columns[20].Width = 100;
                dataGridView1.Columns[21].Width = 100;
                dataGridView1.Columns[22].Width = 100;
                dataGridView1.Columns[23].Width = 100;
                dataGridView1.Columns[24].Width = 100;
                dataGridView1.Columns[25].Width = 100;
                dataGridView1.Columns[26].Width = 100;
                dataGridView1.Columns[27].Width = 100;
                dataGridView1.Columns[28].Width = 100;
                dataGridView1.Columns[29].Width = 100;
                dataGridView1.Columns[30].Width = 100;
                dataGridView1.Columns[31].Width = 100;
                dataGridView1.Columns[32].Width = 120;
                dataGridView1.Columns[33].Width = 100;
                dataGridView1.Columns[34].Width = 100;
                dataGridView1.Columns[35].Width = 130;

                lblTotalCount.Text = "Total-" + dataGridView1.Rows.Count.ToString();
                dataGridView1.DefaultCellStyle.SelectionBackColor = objDL.GetBackgroundColor();
                btnCopyFromLast.Visible = true;
            }
            else
            {
                btnReport.Enabled = false;
                btnCopyFromLast.Visible = false;
            }
        }

        //private void Fun_View_Patient_Details()
        //{
        //    if (lbTokenList.SelectedItems.Count == 1)
        //    {
        //        AppointmentId = Convert.ToInt32(lbTokenList.SelectedValue);
        //        Get_Appointment_Details();
        //        gbSearchPatient.Enabled = false;
        //        txtChiefComplaint.Focus();
        //    }
        //}

        private void Get_Appointment_Details()
        {
            PatientId = 0;

            PatientName = string.Empty;
            DoctorName = string.Empty;
            MobileNumber = string.Empty;
            DataSet ds = new DataSet();
            objQL.AppointmentId = AppointmentId;
            ds = objQL.SP_Appointment_Details_By_Id();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["PatientName"])))
                {
                    PatientName = ds.Tables[0].Rows[0]["PatientName"].ToString();
                    //  txtPatientName.Text = PatientName.ToString();
                    lblInformation.Text = "Visit History of " + PatientName.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Address"])))
                {
                    Address = ds.Tables[0].Rows[0]["Address"].ToString();
                    //txtAddress.Text = Address.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["SexAge"])))
                {
                    MFAge = ds.Tables[0].Rows[0]["SexAge"].ToString();
                    //txtMFAge.Text = MFAge.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MobileNumber"])))
                {
                    MobileNumber = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                    //txtMobileNumber.Text = MobileNumber.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["TokenNumber"])))
                {
                    TokenNumber = Convert.ToInt32(ds.Tables[0].Rows[0]["TokenNumber"].ToString());
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["PatientId"])))
                {
                    PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["PatientId"].ToString());
                    //Fill_Patient_Details();
                }

            }
        }

        protected void DrawBorder(Excel.Range Functionrange)
        {
            Excel.Borders borders = Functionrange.Borders;
            //borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            //borders[Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlBorderWeight.xlHairline;
            //borders[Excel.XlBordersIndex.xlEdgeRight].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders.Weight = 1D;
        }

        public void OPDReport()
        {
            using (new CursorWait())
            {
                BorderFlag = false;
                RedundancyLogics.AdmitDate = DateTime.Now.Date;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "OPDTemp.xlsx";
                //objRL.Form_ExcelFileName = "OPDReport.xlsx";
                objRL.Form_ReportFileName = "OPDReport-" + lblOPDNo.Text + "-";
                objRL.Form_DestinationReportFilePath = "\\OPDReport\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                string RegNo = string.Empty;
                string DoctorName = string.Empty;
                string Qualification = string.Empty;

                DataSet dsLogin = new DataSet();
                objQL.TableId = BusinessLayer.UserId_Static;
                dsLogin = objQL.SP_Login_By_Id();

                if (dsLogin.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["FullName"].ToString()))
                        DoctorName = dsLogin.Tables[0].Rows[0]["FullName"].ToString();

                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["RegNo"].ToString()))
                        RegNo = dsLogin.Tables[0].Rows[0]["RegNo"].ToString();

                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["Qualification"].ToString()))
                        Qualification = dsLogin.Tables[0].Rows[0]["Qualification"].ToString();
                }

                //myExcelWorksheet.get_Range("C4", misValue).Formula = ": " + objQL.PatientName;
                //myExcelWorksheet.get_Range("C5", misValue).Formula = ": " + objQL.Sex;
                //myExcelWorksheet.get_Range("C6", misValue).Formula = ": " + objQL.MobileNo;

                //myExcelWorksheet.get_Range("I4", misValue).Formula = ": " + dtpDate.Value.ToString("dd/MMM/yyyy");
                //myExcelWorksheet.get_Range("I5", misValue).Formula = ": " + DoctorName.ToString();
                //myExcelWorksheet.get_Range("I6", misValue).Formula = ": " + lblOPDNo.Text;

                //Small Size
                myExcelWorksheet.get_Range("B4", misValue).Formula = ": " + objQL.PatientName;
                myExcelWorksheet.get_Range("B5", misValue).Formula = ": " + objQL.Sex;
                myExcelWorksheet.get_Range("B6", misValue).Formula = ": " + objQL.MobileNo;

                myExcelWorksheet.get_Range("E4", misValue).Formula = ": " + dtpDate.Value.ToString("dd/MMM/yyyy");
                myExcelWorksheet.get_Range("E5", misValue).Formula = ": " + lblOPDNo.Text;
                myExcelWorksheet.get_Range("E6", misValue).Formula = ": " + DoctorName.ToString();

                RowCount = 8;
                CellFlag = true;

                ConcatAll = string.Empty;
                //Examination

                //ConcatAll = "Examination\n";
                boldflag = true;
                Fill_Merge_Cell("A" + RowCount, "F" + RowCount, misValue, myExcelWorksheet, "Examination");
                RowCount++;
                boldflag = false;

                //myExcelWorksheet.Cells[10, 1].EntireRow.Font.Bold = true;
                //myExcelWorksheet.EntireRow.Font.Bold = true;
                //myExcelWorksheet.Cells[10, 1].EntireRow.Font.Bold = true;    

                if (objRL.CheckNullString(txtAdvice.Text))
                {
                    //ConcatAll += "PAdvice-" + txtAdvice.Text + "\n";
                    Fill_Merge_Cell("A" + RowCount, "F" + RowCount, misValue, myExcelWorksheet, "PAdvice-" + txtAdvice.Text);
                    RowCount++;
                }

                AFlag = 0; AlignFlag = true;
                //Fill_Merge_Cell("A8", "J26", misValue, myExcelWorksheet, ConcatAll);
                //Fill_Merge_Cell("A8", "F" + RowCount, misValue, myExcelWorksheet, ConcatAll);
                AlignFlag = false;
                RowCount++; RowCount++; RowCount++;
                AFlag = 1;
                //Fill_Merge_Cell("G39", "K39", misValue, myExcelWorksheet, "Signature");

                //Fill_Merge_Cell("G40", "K40", misValue, myExcelWorksheet, DoctorName.ToString());
                //Fill_Merge_Cell("G41", "K41", misValue, myExcelWorksheet, Qualification.ToString());
                //Fill_Merge_Cell("G42", "K42", misValue, myExcelWorksheet, "Reg.No-" + RegNo.ToString());

                Fill_Merge_Cell("D" + RowCount, "F" + RowCount, misValue, myExcelWorksheet, DoctorName.ToString()); RowCount++;
                Fill_Merge_Cell("D" + RowCount, "F" + RowCount, misValue, myExcelWorksheet, Qualification.ToString()); RowCount++;
                Fill_Merge_Cell("D" + RowCount, "F" + RowCount, misValue, myExcelWorksheet, "Reg.No-" + RegNo.ToString()); RowCount++;

                AFlag = 0;

                myExcelWorkbook.Save();
                PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");

                try
                {
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    //myExcelWorkbook.Close(true, misValue, misValue);
                    myExcelWorkbook.Close(true, "Test.xlsx", false);
                    myExcelApp.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(myExcelApp);

                    //foreach (Process clsProcess in Process.GetProcesses())
                    //    if (clsProcess.ProcessName.Equals("EXCEL"))  //Process Excel?
                    //        clsProcess.Kill();
                }
                catch (Exception ex1)
                {
                    objRL.ShowMessage(27, 4);
                    return;
                }
                //objRL.ShowMessage(22, 1);

                //DialogResult dr;
                //dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                //if (dr == DialogResult.Yes)
                //    System.Diagnostics.Process.Start(objRL.RL_DestinationPath);

                System.Diagnostics.Process.Start(PDFReport);
                //objRL.DeleteExcelFile();
            }
        }

        protected void Fill_Merge_Cell(string Cell1, string Cell2, object val1, Excel.Worksheet myExcelWorksheet, string SetValue)
        {
            //CellFlag = false;
            if (!CellFlag)
            {
                Cell1 = Cell1 + RowCount;
                Cell2 = Cell2 + RowCount;
            }

            Microsoft.Office.Interop.Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            AlingRange1.Merge(val1);

            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            if (boldflag)
                AlingRange1.EntireRow.Font.Bold = true;


            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            Microsoft.Office.Interop.Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);

            if (AFlag == 0)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            if (AFlag == 1)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            if (AFlag == 2)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            //if (BorderFlag)
            //    DrawBorder(AlingRange2);

            if (MH_Value)
            {
                AlingRange2.RowHeight = 60;
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                AlingRange2.WrapText = true;
            }

            if (AlignFlag)
            {
                AlingRange1.VerticalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignTop;
                //AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignTop;
            }
        }

        protected void SaveDB()
        {
            //FlagExist = false;
            //objQL.TableId = PatientId;
            //objQL.EntryDate = dtpDate.Value;
            //objQL.CasePaperNo = txtCasePaperNo.Text;
            //objQL.PatientName = txtPatientName.Text;
            //objQL.Address = txtAddress.Text;
            //objQL.MobileNumber = txtMobileNumber.Text;
            //objQL.Sex = txtMFAge.Text;
            //objQL.EmailId = txtEmailId.Text;
            //objQL.DocumentsPath = "";
            //objQL.UserId = BusinessLayer.UserId_Static;
            //objQL.ModifiedUserId = BusinessLayer.UserId_Static;
            //Result = objQL.SP_Patient_Insert_Update_Delete();
            //if (Result > 0)
            //{
            //    if (PatientId == 0)
            //        PatientId = objRL.ReturnMaxID_Fix("Patient");

            //    objRL.ShowMessage(7, 1);
            //    txtComplaint.Select();
            //}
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

        private void DeleteRecord()
        {
            objQL.TableId = TableID;
            objQL.SP_OPD_Delete();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                DialogResult dr;
                dr = objRL.Delete_Record_Show_Message(); //MessageBox.Show("Do yo want to delete this opd record", "Delete Record", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    DeleteRecord();
                    ClearAll();
                    FillGrid();
                    objRL.ShowMessage(9, 1);
                }
                else
                    ClearAll();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void Clear_Examination()
        {
            txtComplaint.Text = "";
            txtDiagnosis.Text = "";
            txtInvestigation.Text = "";
            txtAdvice.Text = "";
            ClearMedicine();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            TableID = 0;
            OPDId = 0;
            PatientId = 0;
            lblInformation.Text = "OPD Completed";
            ClearAll();
            txtPatientSearch.Text = "";
            txtSearchID.Text = "";
            //lbTokenList.Items.Clear();
            FillGrid();
            ViewAll_Patient("All");
            Clear_Examination();
            dgvMedicine.Rows.Clear();
            RowCount_Grid = 0;
            RowCount = 0;
            RowIndexStatic = 0;
            cbToday.Checked = true;
            btnCopyFromLast.Visible = false;
            gbSearchPatient.Enabled = true;
            // btnSetNextApt.Enabled = false;
            Clear_Save();
            cbEmail.Checked = false;
            cbEmail.Text = "";
            cbEmail.Visible = false;
            Get_OPD_Number();
            Fill_ByDefault_Value_TextBox();
            txtPatientSearch.Focus();
        }

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            ClearPatient();
            lbSearchPatient.DataSource = null;
            dataGridView1.DataSource = null;
            txtPatientSearch.Text = "";
            if (txtSearchID.Text != "")
            {
                PatientId = Convert.ToInt32(txtSearchID.Text);
                Fill_Patient_Information();
                FillGrid();
                //Fill_Patient_Details();
            }
            else
                rtbPatient.Text = "";
        }

        private void txtSearchID_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtSearchID);
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            if (!GridClickFlag)
                FillGrid();
        }

        private void BtnAddClinicalDiagnosis_Click(object sender, EventArgs e)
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

        private void BtnAddInvestigation_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            Investigation objForm = new Investigation();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;
            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if (txtInvestigation.Text != "")
                    txtInvestigation.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtInvestigation.Text = objRL.SetStringDoubleClick.ToString();

                txtInvestigation.Select(txtInvestigation.Text.Length, 0);
                txtInvestigation.ScrollToCaret(); txtInvestigation.Focus();
            }
        }

        private void BtnAdvice_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            AdviceMaster objForm = new AdviceMaster();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;
            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if (txtAdvice.Text != "")
                    txtAdvice.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtAdvice.Text = objRL.SetStringDoubleClick.ToString();

                txtAdvice.Select(txtAdvice.Text.Length, 0);
                txtAdvice.ScrollToCaret(); txtAdvice.Focus();
            }
        }

        private void TxtMedicineSearch_TextChanged(object sender, EventArgs e)
        {
            ClearMedicine();
            txtMedicine.Text = "";
            if (txtMedicineSearch.Text != "")
            {
                txtMedicine.Text = txtMedicineSearch.Text;
                Fill_Medicine_ListBox();
            }
            else
                lbMedicine.Visible = false;
        }


        private void Fill_Medicine_Details_By_Search()
        {
            DataSet ds = new DataSet();
            ds = objQL.SP_MedicineMaster_By_Id();

            if (ds.Tables[0].Rows.Count > 0)
            {
                MedicineId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtMedicineType.Text = ds.Tables[0].Rows[0]["MedicineType"].ToString();
                txtMedicine.Text = ds.Tables[0].Rows[0]["MedicineName"].ToString();
                txtCompositions.Text = ds.Tables[0].Rows[0]["Compositions"].ToString();
                txtDose.Text = ds.Tables[0].Rows[0]["Dose"].ToString();
                lbMedicine.Visible = false;
                cmbDrugSchedule.Focus();
            }
        }

        private void BtnAddMedicine_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            Medicine objForm = new Medicine();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;
            if (objQL.MedicineId != 0)
                Fill_Medicine_Details_By_Search();
        }

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
            if (!GridClickFlag)
                FillGrid();
        }

        private void PatientDetails_Reports()
        {
            objRL.PatientId = PatientId;
            objQL.OPDId = OPDId;
            //objQL.PatientName = txtPatientName.Text;
            //objQL.Sex = txtMFAge.Text;
            //objQL.MobileNo = txtMobileNumber.Text;
            //objQL.Address = txtAddress.Text;
         //   objQL.Balance = Balance;
            objQL.FollowupDate = dtpFollowupDate.Value;
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            PatientDetails_Reports();
            History objForm = new History();
            objForm.ShowDialog(this);
        }

        private void TxtMedicineSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtMedicineSearch.Text != "")
                    Fill_Medicine_Details();
            }

            if (e.KeyCode == Keys.Tab)
            {
                if (txtMedicineSearch.Text == "")
                    btnSave.Focus();
            }

            if (lbMedicine.Items.Count > 0)
            {
                if (e.KeyCode == Keys.Down)
                {
                    lbMedicine.SelectedIndex = 0;
                    lbMedicine.Focus();
                }
            }
        }

        private void LbMedicine_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_Medicine_Details();
                cmbDrugSchedule.Focus();
            }

            if (e.KeyCode == Keys.Escape)
            {
                lbMedicine.Visible = false;
                txtMedicineSearch.Text = "";
                txtMedicineSearch.Focus();
            }
        }

        private void LbMedicine_Click(object sender, EventArgs e)
        {
            Call_Medicine_Details();
            cmbDrugSchedule.Focus();
        }

        protected bool Validation_Medicine()
        {
            objEP.Clear();
            if (MedicineId == 0)
            {
                objEP.SetError(txtMedicine, "Enter Medicine");
                txtMedicine.Focus();
                return true;
            }
            else if (cmbDrugSchedule.SelectedIndex == -1)
            {
                objEP.SetError(cmbDrugSchedule, "Select Drug Schedule");
                cmbDrugSchedule.Focus();
                return true;
            }
            else if (cmbDuration.SelectedIndex == -1)
            {
                objEP.SetError(cmbDuration, "Select Duration");
                cmbDuration.Focus();
                return true;
            }
            else if (cmbRemark.SelectedIndex == -1)
            {
                objEP.SetError(cmbRemark, "Select Remark");
                cmbRemark.Focus();
                return true;
            }
            else
                return false;
        }

        private void Get_Medicine_Count_Grid()
        {
            lblMedicineCount.Visible = false;
            lblMedicineCount.Text = "";
            if (dgvMedicine.Rows.Count > 0)
            {
                lblMedicineCount.Visible = true;
                lblMedicineCount.Text = "Count-" + Convert.ToString(dgvMedicine.Rows.Count);
            }
        }

        private void btnAddGrid_Click(object sender, EventArgs e)
        {
            if (!Validation_Medicine())
            {
                if (dgvMedicine.Rows.Count > 0)
                    RowIndexStatic = dgvMedicine.Rows.Count;
                else
                    RowIndexStatic = 0;

                dgvMedicine.Rows.Add();
                this.dgvMedicine.DefaultCellStyle.Font = new System.Drawing.Font("Calibri", 10);
                dgvMedicine.Rows[RowIndexStatic].Cells["clmMedicineId"].Value = MedicineId.ToString();
                dgvMedicine.Rows[RowIndexStatic].Cells["clmMedicineType"].Value = txtMedicineType.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmNameOfMedicine"].Value = txtMedicine.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmCompositions"].Value = txtCompositions.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmDose"].Value = txtDose.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmDrugSchedule"].Value = cmbDrugSchedule.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmRemark"].Value = cmbRemark.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmDuration"].Value = cmbDuration.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmQty"].Value = txtQty.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmDelete"].Value = "Delete";
                RowIndexStatic++;
                Get_Medicine_Count_Grid();
                SrNo_Medicine();
                ClearMedicineSave();
            }
        }

        public string RemarkReturn(string SendDose)
        {
            //After Breakfast
            //After Food
            //After Dinner
            //After Lunch
            //Before Breakfast
            //Before Food
            //Before Dinner
            //Before Lunch
            //On Empty Stomach
            //One Hour Before Food
            //One Hour Before Sleep
            //15 min Before Food
            //As and When Required
            //Daily Use

            string ReturnDose = "";

            if (SendDose == "After Breakfast")
                ReturnDose = "नाश्त्यानंतर";
            else if (SendDose == "After Food")
                ReturnDose = "जेवल्यानंतर";
            else if (SendDose == "After Dinner")
                ReturnDose = "रात्री जेवल्यानंतर";
            else if (SendDose == "After Lunch")
                ReturnDose = "दुपारी जेवल्यानंतर";
            else if (SendDose == "Before Breakfast")
                ReturnDose = "नाश्त्याच्या आधी";
            else if (SendDose == "Before Food")
                ReturnDose = "जेव. आधी";
            else if (SendDose == "Before Dinner")
                ReturnDose = "रात्री जेव. आधी";
            else if (SendDose == "Before Lunch")
                ReturnDose = "दुपारी जेव. आधी";
            else if (SendDose == "On Empty Stomach")
                ReturnDose = "अनोश्या पोटी";
            else if (SendDose == "One Hour Before Food")
                ReturnDose = "१ तास जेव.आधी";
            else if (SendDose == "One Hour Before Sleep")
                ReturnDose = "१ तास झोपा.आधी";
            else if (SendDose == "15 min Before Food")
                ReturnDose = "जेवा.आधी १५ मिनिटे";
            else if (SendDose == "As and When Required")
                ReturnDose = "गरजेनुसार ";
            else if (SendDose == "Daily")
                ReturnDose = "रोज";

            return ReturnDose;
        }

        public string DrugScheduleReturn(string SendDose)
        {
            //1-0-0
            //1-0-1
            //1-1-1
            //1-1-0
            ////0-0-1
            //0-1-0
            //1-1-1-1
            //1-1-1-1-1
            //1/2-1/2-1/2
            //1/2-0-1/2
            //0-1/2-0
            //0-0-1/2
            //1/2-0-0
            //SOS
            //Pain
            //Daily

            string ReturnDose = "";

            //if (SendDose == "1-0-0")
            //    ReturnDose = "सकाळी १";
            //else if (SendDose == "1-0-1")
            //    ReturnDose = "सकाळी १, रात्री १";
            //else if (SendDose == "1-1-1")
            //    ReturnDose = "सकाळी १, दुपारी १, रात्री १";
            //else if (SendDose == "1-1-0")
            //    ReturnDose = "सकाळी १, दुपारी १";
            //else if (SendDose == "0-0-1")
            //    ReturnDose = "रात्री १";
            //else if (SendDose == "0-1-0")
            //    ReturnDose = "दुपारी १";
            //else if (SendDose == "0-1-0")
            //    ReturnDose = "सकाळी १, दुपारी १, संध्याकाळी १, रात्री १";
            //else if (SendDose == "1-1-1-1-1")
            //    ReturnDose = "दार दोन तासाने १";
            //else if (SendDose == "SOS")
            //    ReturnDose = "गरज वाटेल तेव्हा";

            if (SendDose == "1-0-0")
                ReturnDose = "स1";
            else if (SendDose == "1-0-1")
                ReturnDose = "स1, रा1";
            else if (SendDose == "1-1-1")
                ReturnDose = "स1, दु1, रा1";
            else if (SendDose == "1-1-0")
                ReturnDose = "स1, दु1";
            else if (SendDose == "0-0-1")
                ReturnDose = "रा1";
            else if (SendDose == "0-1-0")
                ReturnDose = "दु1";
            else if (SendDose == "0-1-0")
                ReturnDose = "स1, दु1, संध्या1, रा1";
            else if (SendDose == "1-1-1-1-1")
                ReturnDose = "दार दोन तासाने 1";
            else if (SendDose == "1/2-1/2-1/2")
                ReturnDose = " ";
            //1/2-0-1/2
            //0-1/2-0
            //0-0-1/2
            //1/2-0-0
            else if (SendDose == "SOS")
                ReturnDose = "गरज वाटेल तेव्हा";

            return ReturnDose;
        }

        public string DurationScheduleReturn(string SendDose)
        {
            //X 1 Day.
            //X 2 Days.
            //X 3 Days.
            //X 5 Days.
            //X 7 Days.
            //X 10 Days.
            //X 15 Days.
            //X 3 weeks.
            //X 1 month.
            //X 1 1/2 month.
            //X 2 months.
            //X 3 months.
            //X 6 months.

            string ReturnDose = "";

            if (SendDose == "X 1 Day.")
                ReturnDose = "१दिवस";
            else if (SendDose == "X 2 Days.")
                ReturnDose = "२दिवस";
            else if (SendDose == "X 3 Days.")
                ReturnDose = "३दिवस";
            else if (SendDose == "X 5 Days.")
                ReturnDose = "५दिवस";
            else if (SendDose == "X 7 Days.")
                ReturnDose = "७दिवस";
            else if (SendDose == "X 10 Days.")
                ReturnDose = "१०दिवस";
            else if (SendDose == "X 15 Days.")
                ReturnDose = "१५दिवस";
            else if (SendDose == "X 3 weeks.")
                ReturnDose = "३आठवडे";
            else if (SendDose == "X 7 Days.")
                ReturnDose = "७दिवस";
            else if (SendDose == "X 1 1/2 month.")
                ReturnDose = "१/२महिना";
            else if (SendDose == "X 2 months.")
                ReturnDose = "२महिने";
            else if (SendDose == "X 3 months.")
                ReturnDose = "३महिने";
            else if (SendDose == "X 6 months.")
                ReturnDose = "६महिने";
            else if (SendDose == "X 6 months.")
                ReturnDose = "६महिने";

            return ReturnDose;
        }

        private void CalculateQty()
        {
            //Schedule
            //1-0-0
            //1-0-1
            //1-1-1
            //1-1-0
            //0-0-1
            //0-1-0
            //1-1-1-1
            //1-1-1-1-1
            //1/2-1/2-1/2
            //1/2-0-1/2
            //0-1/2-0
            //0-0-1/2
            //1/2-0-0
            //SOS
            //Pain
            //Daily Use

            //Remarks
            //After Breakfast
            //After Food
            //After Dinner
            //After Lunch
            //Before Breakfast
            //Before Food
            //Before Dinner
            //Before Lunch
            //On Empty Stomach
            //One Hour Before Food
            //One Hour Before Sleep
            //15 min Before Food
            //As and When Required
            //Every Moning and Night

            //MedicineType
            //Tab
            //Inj
            //GEL
            //Satc
            //Lot
            //Neb
            //SYP
            //CAP
            //Liq
            //Oint
            //Mouth Wash
            //Powder
            //Tooth Paste
            //Tooth Brush

            if (!string.IsNullOrEmpty(Convert.ToString(txtMedicineType.Text)))
            {
                string MedicineType = Convert.ToString(txtMedicineType.Text);

                if (MedicineType == "TAB" || MedicineType == "CAP")
                {
                    if (cmbDrugSchedule.SelectedIndex > -1 && cmbDuration.SelectedIndex > -1)
                    {
                        int Duration = 0, Schedule = 0, QtyFinal = 0;

                        if (cmbDrugSchedule.Text == "1-0-0" || cmbDrugSchedule.Text == "0-0-1" || cmbDrugSchedule.Text == "0-1-0")
                            Schedule = 1;
                        else if (cmbDrugSchedule.Text == "1-0-1" || cmbDrugSchedule.Text == "1-1-0")
                            Schedule = 2;
                        else if (cmbDrugSchedule.Text == "1-1-1")
                            Schedule = 3;
                        else if (cmbDrugSchedule.Text == "1-1-1-1")
                            Schedule = 4;
                        else if (cmbDrugSchedule.Text == "1-1-1-1-1")
                            Schedule = 5;
                        else
                            Schedule = 0;

                        if (cmbDuration.Text == "X 1 Day.")
                            Duration = 1;
                        else if (cmbDuration.Text == "X 2 Days.")
                            Duration = 2;
                        else if (cmbDuration.Text == "X 3 Days.")
                            Duration = 3;
                        else if (cmbDuration.Text == "X 4 Days.")
                            Duration = 4;
                        else if (cmbDuration.Text == "X 5 Days.")
                            Duration = 5;
                        else if (cmbDuration.Text == "X 7 Days.")
                            Duration = 7;
                        else if (cmbDuration.Text == "X 10 Days.")
                            Duration = 10;
                        else if (cmbDuration.Text == "X 15 Days.")
                            Duration = 15;
                        else if (cmbDuration.Text == "X 3 weeks.")
                            Duration = 14;
                        else if (cmbDuration.Text == "X 1 month.")
                            Duration = 30;
                        else if (cmbDuration.Text == "X 1 1/2 month.")
                            Duration = 45;
                        else if (cmbDuration.Text == "X 2 months.")
                            Duration = 60;
                        else if (cmbDuration.Text == "X 3 months.")
                            Duration = 90;
                        else if (cmbDuration.Text == "X 6 months.")
                            Duration = 183;
                        else if (cmbDuration.Text == "X 1 year.")
                            Duration = 365;

                        QtyFinal = Duration * Schedule;
                        txtQty.Text = QtyFinal.ToString();
                    }
                }
                else
                    txtQty.Text = "1";
            }
        }

        protected void ClearMedicineSave()
        {
            Clear_Medicine();
            txtMedicineSearch.Text = "";
            txtMedicineSearch.Focus();
        }

        protected void Clear_Medicine()
        {
            txtMedicineSearch.Text = "";
            txtMedicine.Text = "";
            txtMedicineType.Text = "";
            txtCompositions.Text = "";
            txtDose.Text = "";
            cmbDrugSchedule.SelectedIndex = -1;
            cmbDuration.SelectedIndex = -1;
            cmbRemark.SelectedIndex = -1;
            txtQty.Text = "";
            txtMedicineSearch.Focus();
        }

        protected void SrNo_Medicine()
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                int SrNo = 1;

                for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                {
                    if (dgvMedicine.Rows[i].Cells[2].Value != null && dgvMedicine.Rows[i].Cells[3].Value != null && dgvMedicine.Rows[i].Cells[4].Value != null && dgvMedicine.Rows[i].Cells[5].Value != null && dgvMedicine.Rows[i].Cells[6].Value != null)
                    {
                        dgvMedicine.Rows[i].Cells[1].Value = SrNo.ToString();
                        SrNo++;
                    }
                }
            }
        }

        private void btnDeleteGrid_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> selectedRows = (from row in dgvMedicine.Rows.Cast<DataGridViewRow>()
                                                  where Convert.ToBoolean(row.Cells["clmCheckBox"].Value) == true
                                                  select row).ToList();
            if (MessageBox.Show(string.Format("Do you want to delete {0} rows?", selectedRows.Count), "Warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
                for (int i = dgvMedicine.Rows.Count - 1; i >= 0; i--)
                {
                    if ((bool)dgvMedicine.Rows[i].Cells[0].FormattedValue)
                    {
                        dgvMedicine.Rows.RemoveAt(i);
                        RowIndexStatic--;

                        if (RowIndexStatic < 0)
                            RowIndexStatic = 0;
                    }
                }
            Get_Medicine_Count_Grid();
            txtMedicineSearch.Focus();
        }

        private void btnClearGrid_Click(object sender, EventArgs e)
        {
            Clear_Medicine();
        }

        private void CmbDrugSchedule_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                cmbRemark.Focus();
        }

        private void CmbDuration_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtQty.Focus();
        }

        private void CmbRemark_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                cmbDuration.Focus();
        }

        private void TxtQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnAddGrid.Focus();
        }

        private void TxtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtQty);
        }

        private void txtComplaint_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtMenstrualHistory.Focus();
        }

        private void BtnCopyFromLast_Click(object sender, EventArgs e)
        {
            if (PatientId != 0)
            {
                txtComplaint.Text = "";
                txtDiagnosis.Text = "";
                txtInvestigation.Text = "";
                txtAdvice.Text = "";
                dgvMedicine.Rows.Clear();

                DataSet ds = new DataSet();
                objQL.PatientId = PatientId;
                ds = objQL.SP_OPD_CopyFromLast();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //	0	O.ID as "OPD ID",
                    //	1	O.EntryDate as "Date",
                    //	2	O.EntryTime as "Time",
                    //	3	IF(O.IsFollowup =0, "First Visit", "Follow Up") AS "OPD Type",
                    //	4	O.IsFollowup,
                    //	5	O.PatientId,
                    //	6	P.PatientName as "Patient Name",
                    //	7	P.Address as "Address",
                    //	8	P.MobileNumber as "Mobile No",
                    //	9	P.SexAge as "Sex/Age",
                    //	10	P.DOB,
                    //	11	O.Complaints,
                    //	12	O.MenstrualHistory as "Menstrual History",
                    //	13	O.GA,
                    //	14	O.LMP,
                    //	15	O.EDD,
                    //	16	O.PreviousHistory as "Previous History",
                    //	17	O.Weight,
                    //	18	O.BP,
                    //	19	O.Pulse,
                    //	20	O.GE,
                    //	21	O.RespRate as "Resp Rate",
                    //	22	O.Temperature,
                    //	23	O.SPO2,
                    //	24	O.CVS,
                    //	25	O.PA,
                    //	26	O.Uterus,
                    //	27	O.PSPV,
                    //	28	O.Diagnosis,
                    //	29	O.Investigation,
                    //	30	O.Advice,
                    //	31	O.Remarks,
                    //	32	O.FollowupDate as "Followup Date" 
                    TableID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"]);
                    dtpDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Date"]);
                    dtpTime.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Time"]);
                    IsFollowup = Convert.ToInt32(ds.Tables[0].Rows[0]["IsFollowup"]);
                    if (IsFollowup == 0)
                        cbFollowup.Checked = false;
                    else
                        cbFollowup.Checked = true;

                    txtComplaint.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Complaints"]));
                    txtMenstrualHistory.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Menstrual History"]));
                    txtGA.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["GA"]));
                    
                    txtPreviousHistory.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Previous History"]));
                    txtWeight.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Weight"]));
                    txtBP.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["BP"]));
                    txtPulse.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Pulse"]));
                    txtGE.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["GE"]));
                    txtRS.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["RS"]));
                    txtTemp.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Temperature"]));
                    txtSPO2.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["SPO2"]));
                    txtCVS.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["CVS"]));
                    txtPA.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["PA"]));
                    txtUterus.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Uterus"]));
                    txtPS.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["PS"]));
                    txtDiagnosis.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Diagnosis"]));
                    txtInvestigation.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Investigation"]));
                    txtAdvice.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Advice"]));
                    txtRemarks.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Remarks"]));
                    dtpFollowupDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Followup Date"]);
                    LMPFlag = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["LMPFlag"]));
                    
                    if (LMPFlag == "Yes")
                    {
                        cbLMP.Checked = true;
                        dtpLMP.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["LMP"]);
                        dtpEDD.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["EDD"]);
                    }
                    else
                    {
                        cbLMP.Checked = false;
                        LMPNote = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["LMPNote"]));
                        txtLMPNote.Text = LMPNote.ToString();
                    }
                    cmbType.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["PatientType"]));
                    Fill_Prescription_Grid_View(); TableID = 0;
                }
            }
        }

        private void BtnBill_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Opd";
            PatientDetails_Reports();
            Bill objForm = new Bill();
            objForm.ShowDialog(this);
        }

        int IsFollowup = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RowCount_Grid = dataGridView1.Rows.Count;
                CurrentRowIndex = dataGridView1.CurrentRow.Index;

                if (RowCount_Grid >= 0 && CurrentRowIndex >= 0)
                {
                    GridClickFlag = true;
                    ClearAll();
                    GridClickFlag = true;
                    btnDelete.Enabled = true;
                    btnHistory.Enabled = true;
                    btnPrescription.Enabled = true;
                    //btnSetNextApt.Enabled = true;
                    btnBill.Enabled = true;
                    btnPayment.Enabled = true;
                    btnInvestigationReport.Enabled = true;
                    btnRegister.Enabled = true;
                    TableID = 0;

                    //	0	O.ID as "OPD ID",
                    //	1	O.EntryDate as "Date",
                    //	2	O.EntryTime as "Time",
                    //	3	IF(O.IsFollowup =0, "First Visit", "Follow Up") AS "OPD Type",
                    //	4	O.IsFollowup,
                    //	5	O.PatientId,
                    //	6	P.PatientName as "Patient Name",
                    //	7	P.Address as "Address",
                    //	8	P.MobileNumber as "Mobile No",
                    //	9	P.EmailId as "Email Id",
                    //10 P.Sex,
                    //11 P.DOB,
                    //12 P.Age,
                    //	13	O.Complaints,
                    //	14	O.MenstrualHistory as "Menstrual History",
                    //	15	O.GA,
                    //	16	O.LMP,
                    //	17	O.EDD,
                    //	18	O.PreviousHistory as "Previous History",
                    //	19	O.Weight,
                    //	20	O.BP,
                    //	21	O.Pulse,
                    //	22	O.GE,
                    //	23	O.RS",
                    //	24	O.Temperature,
                    //	25	O.SPO2,
                    //	26	O.CVS,
                    //	27	O.PA,
                    //	28	O.Uterus,
                    //	29	O.PS,
                    //30   O.PV,
                    //	31	O.Diagnosis,
                    //	32	O.Investigation,
                    //	33	O.Advice,
                    //	34	O.Remarks,
                    //	35	O.FollowupDate as "Followup Date" 
                    //36  O.LMPFlag,
                    //37 O.LMPNote 


                    MainGridFlag = true;
                    TableID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    lblOPDNo.Text = TableID.ToString();
                    OPDId = TableID;
                    dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value);
                    dtpTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[2].Value);
                    IsFollowup = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[4].Value);
                    if (IsFollowup == 0)
                        cbFollowup.Checked = false;
                    else
                        cbFollowup.Checked = true;
                    PatientId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[5].Value);
                    Fill_Patient_Information();
                    PatientDetails_Reports();
                    txtComplaint.Text = dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();
                    txtMenstrualHistory.Text = dataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
                    txtGA.Text = dataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
                  
                    txtPreviousHistory.Text = dataGridView1.Rows[e.RowIndex].Cells[18].Value.ToString();
                    txtWeight.Text = dataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString();
                    txtBP.Text = dataGridView1.Rows[e.RowIndex].Cells[20].Value.ToString();
                    txtPulse.Text = dataGridView1.Rows[e.RowIndex].Cells[21].Value.ToString();
                    txtGE.Text = dataGridView1.Rows[e.RowIndex].Cells[22].Value.ToString();
                    txtRS.Text = dataGridView1.Rows[e.RowIndex].Cells[23].Value.ToString();
                    txtTemp.Text = dataGridView1.Rows[e.RowIndex].Cells[24].Value.ToString();
                    txtSPO2.Text = dataGridView1.Rows[e.RowIndex].Cells[25].Value.ToString();
                    txtCVS.Text = dataGridView1.Rows[e.RowIndex].Cells[26].Value.ToString();
                    txtPA.Text = dataGridView1.Rows[e.RowIndex].Cells[27].Value.ToString();
                    txtUterus.Text = dataGridView1.Rows[e.RowIndex].Cells[28].Value.ToString();
                    txtPS.Text = dataGridView1.Rows[e.RowIndex].Cells[29].Value.ToString();
                    txtPV.Text = dataGridView1.Rows[e.RowIndex].Cells[30].Value.ToString();
                    txtDiagnosis.Text = dataGridView1.Rows[e.RowIndex].Cells[31].Value.ToString();
                    txtInvestigation.Text = dataGridView1.Rows[e.RowIndex].Cells[32].Value.ToString();
                    txtAdvice.Text = dataGridView1.Rows[e.RowIndex].Cells[33].Value.ToString();
                    txtRemarks.Text = dataGridView1.Rows[e.RowIndex].Cells[34].Value.ToString();
                    dtpFollowupDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[35].Value);
                    LMPFlag = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[36].Value));

                    if (LMPFlag == "Yes")
                    {
                        cbLMP.Checked = true;
                        dtpLMP.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[16].Value);
                        dtpEDD.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[17].Value);
                    }
                    else
                    {
                        cbLMP.Checked = false;
                        LMPNote = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[37].Value));
                        txtLMPNote.Text = LMPNote.ToString();
                    }
                    cmbType.Text =   dataGridView1.Rows[e.RowIndex].Cells[37].Value.ToString();
                    Fill_Prescription_Grid_View();
                    btnCopyFromLast.Visible = false;
                    btnReport.Enabled = true;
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

        private void BtnAddChiefComplaintMaster_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            ChiefComplaint objForm = new ChiefComplaint();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;
            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if (txtComplaint.Text != "")
                    txtComplaint.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtComplaint.Text = objRL.SetStringDoubleClick.ToString();

                txtComplaint.Select(txtComplaint.Text.Length, 0);
                txtComplaint.ScrollToCaret(); txtComplaint.Focus();
            }
        }

        public void Bill()
        {
            using (new CursorWait())
            {
                BorderFlag = false;
                RedundancyLogics.AdmitDate = DateTime.Now.Date;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "Bill.xlsx";
                objRL.Form_ReportFileName = "Bill-" + RedundancyLogics.OPD_RegistrationNo + "-";
                objRL.Form_DestinationReportFilePath = "\\Bill\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                string RegNo = string.Empty;
                string DoctorName = string.Empty;
                string Qualification = string.Empty;

                DataSet dsLogin = new DataSet();
                objQL.TableId = BusinessLayer.UserId_Static;
                dsLogin = objQL.SP_Login_By_Id();

                if (dsLogin.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["FullName"].ToString()))
                        DoctorName = dsLogin.Tables[0].Rows[0]["FullName"].ToString();

                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["RegNo"].ToString()))
                        RegNo = dsLogin.Tables[0].Rows[0]["RegNo"].ToString();

                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["Qualification"].ToString()))
                        Qualification = dsLogin.Tables[0].Rows[0]["Qualification"].ToString();
                }

                myExcelWorksheet.get_Range("C4", misValue).Formula = ": " + objQL.PatientName;
                myExcelWorksheet.get_Range("C5", misValue).Formula = ": " + objQL.Sex;
                myExcelWorksheet.get_Range("C6", misValue).Formula = ": " + objQL.Address + MobileNumber;
                myExcelWorksheet.get_Range("C8", misValue).Formula = ": " + objQL.MobileNo;

                myExcelWorksheet.get_Range("I4", misValue).Formula = ": " + dtpDate.Value.ToString("dd/MMM/yyyy");
                myExcelWorksheet.get_Range("I5", misValue).Formula = ": " + lblOPDNo.Text;
                myExcelWorksheet.get_Range("I6", misValue).Formula = ": " + lblOPDNo.Text;
                myExcelWorksheet.get_Range("I7", misValue).Formula = ": " + DoctorName.ToString();

                RowCount = 11;
                CellFlag = false;
                BorderFlag = false;
                AFlag = 1;
                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "1");
                AFlag = 0;
                Fill_Merge_Cell("B", "H", misValue, myExcelWorksheet, "Consultation Charges");
                AFlag = 2;
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "1");

                RowCount++;

                AFlag = 0;
                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Total Amount");

                AFlag = 2;

                AFlag = 1; CellFlag = true; BorderFlag = false;
                Fill_Merge_Cell("F17", "K17", misValue, myExcelWorksheet, "Authorised Signatory");
                Fill_Merge_Cell("F18", "K18", misValue, myExcelWorksheet, "for Laxmi Clinic, ");
                Fill_Merge_Cell("F19", "K19", misValue, myExcelWorksheet, "Dr.Dattakumar Gurav");
                Fill_Merge_Cell("F20", "K20", misValue, myExcelWorksheet, Qualification.ToString());

                myExcelWorkbook.Save();
                PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");

                try
                {
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    myExcelWorkbook.Close(true, misValue, misValue);
                    myExcelApp.Quit();
                    //objRL.ShowMessage(22, 1);
                    //DialogResult dr;
                    //dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                    //if (dr == DialogResult.Yes)
                    //    System.Diagnostics.Process.Start(objRL.RL_DestinationPath);

                    System.Diagnostics.Process.Start(PDFReport);
                    //objRL.DeleteExcelFile();
                }
                catch (Exception ex1)
                {
                    objRL.ShowMessage(27, 4);
                    return;
                }
            }
        }

        public class CursorWait : IDisposable
        {
            public CursorWait(bool appStarting = false, bool applicationCursor = false)
            {
                // Wait
                Cursor.Current = appStarting ? Cursors.AppStarting : Cursors.WaitCursor;
                if (applicationCursor) System.Windows.Forms.Application.UseWaitCursor = true;
            }

            public void Dispose()
            {
                // Reset
                Cursor.Current = Cursors.Default;
                System.Windows.Forms.Application.UseWaitCursor = false;
            }
        }

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                PatientDetails_Reports();
                Prescription_Report();
            }
        }
        
        private void cmbDrugSchedule_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CalculateQty();
        }

        private void cmbRemark_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CalculateQty();
        }

        private void cmbDuration_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CalculateQty();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                OPD_Report();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
            //PatientDetails_Reports();
            //XRay objForm = new XRay();
            //objForm.ShowDialog(this);
        }

        private void txtSearchID_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            //if (e.KeyData == Keys.Tab)
            //{
            //    e.IsInputKey = true;
            //    //if (txtPatientName.Text != "")
            //    //    txtComplaint.Focus();
            //    //else
            //    //    txtPatientName.Focus();
            //}

            //if (e.KeyData == (Keys.Tab | Keys.Shift))
            //{
            //    e.IsInputKey = true;
            //    txtPatientSearch.Focus();
            //}
        }

        private void txtMedicineSearch_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.Tab)
            {
                e.IsInputKey = true;
                if (txtMedicineSearch.Text != "")
                    cmbDrugSchedule.Focus();
                else
                    btnSave.Focus();
            }
            if (e.KeyData == (Keys.Tab | Keys.Shift))
            {
                e.IsInputKey = true;
                txtAdvice.Focus();
            }
        }

        private void btnSetNextApt_Click(object sender, EventArgs e)
        {
            PatientDetails_Reports();
            BusinessLayer.AppointmentFlag = true;
            Appointment objForm = new Appointment();
            objForm.ShowDialog(this);
        }


        private void cbPrescription_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPrescription.Checked)
                IsEnglish = 1;
            else
                IsEnglish = 0;
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Opd";
            PatientDetails_Reports();
            Payment objForm = new Payment();
            objForm.ShowDialog(this);
        }

        private void cbEmail_CheckedChanged(object sender, EventArgs e)
        {
            if (cbEmail.Checked)
            {
                bool EmailFlag = false;
                DataSet ds = new DataSet();
                ds = objQL.SP_EmailCredentials_Select();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EmailId"].ToString()) && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Password"].ToString()))
                    {
                        cbEmail.Visible = true;
                        cbEmail.Text = EmailId.ToString();
                        EmailFlag = false;
                    }
                    else
                        EmailFlag = true;
                }
                else
                    EmailFlag = true;

                if (EmailFlag)
                {
                    EmailCredentials objForm = new EmailCredentials();
                    objForm.ShowDialog(this);
                }
            }
            else
            {
                cbEmail.Visible = false;
                cbEmail.Text = "";
            }
        }

        private void btnMenstrualHistory_Click(object sender, EventArgs e)
        {
            MenstrualHistory objForm = new MenstrualHistory();
            objForm.ShowDialog(this);
        }

        private void btnObstetricHistory_Click(object sender, EventArgs e)
        {
            objQL.OPDId = TableID;
            ObstetricHistory objForm = new ObstetricHistory();
            objForm.ShowDialog(this);
        }

        private void btnPhysicalExamination_Click(object sender, EventArgs e)
        {
            IPD_Followup objForm = new IPD_Followup();
            objForm.ShowDialog(this);
        }

        private void dtpLMP_ValueChanged(object sender, EventArgs e)
        {
            dtpEDD.Value = dtpLMP.Value.AddDays(270);
        }
        
        private void txtWeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtWeight);
        }

        private void txtPulse_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtPulse);
        }

        private void txtRespR_KeyPress(object sender, KeyPressEventArgs e)
        {
            //objRL.NumericValue(sender, e, txtRS);
        }

        private void txtTemp_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtTemp);
        }

        private void txtSPO2_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtSPO2);
        }

        private void dgvMedicine_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMedicine.CurrentCell.ColumnIndex == 11)
            {
                DialogResult dr;
                dr = objRL.ReturnDialogResult_Delete();
                if (dr == DialogResult.Yes)
                {
                    dgvMedicine.Rows.RemoveAt(e.RowIndex);
                    SrNo_Medicine();
                }
            }
        }

        private void btnAddMenstrualHistory_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            MenstrualHistoryMaster objForm = new MenstrualHistoryMaster();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;

            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if (txtMenstrualHistory.Text != "")
                    txtMenstrualHistory.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtMenstrualHistory.Text = objRL.SetStringDoubleClick.ToString();

                txtMenstrualHistory.Select(txtMenstrualHistory.Text.Length, 0);
                txtMenstrualHistory.ScrollToCaret(); txtMenstrualHistory.Focus();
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

        private void cbFollowup_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnCopyFromLast.Focus();
        }

        private void txtGA_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                dtpLMP.Focus();
        }

        private void dtpLMP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                dtpEDD.Focus();
        }

        private void dtpEDD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnObstetricHistory.Focus();
        }

        private void btnObstetricHistory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPreviousHistory.Focus();
        }

        private void txtPreviousHistory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtWeight.Focus();
        }

        private void txtWeight_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtBP.Focus();
        }

        private void txtBP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtPulse.Focus();
        }

        private void txtPulse_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtGE.Focus();
        }

        private void txtGE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtRS.Focus();
        }

        private void txtRespR_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtTemp.Focus();
        }

        private void txtTemp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtSPO2.Focus();
        }

        private void txtSPO2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtCVS.Focus();
        }

        private void txtCVS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtPA.Focus();
        }

        private void txtPA_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtUterus.Focus();
        }

        private void txtUterus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtPS.Focus();
        }

        private void txtPSPV_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtDiagnosis.Focus();
        }

        private void txtDiagnosis_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtInvestigation.Focus();
        }

        private void txtInvestigation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtAdvice.Focus();
        }

        private void txtAdvice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                txtRemarks.Focus();
        }

        private void txtRemarks_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
                lbMedicine.Focus();
        }

        private void btnPreviousHistory_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            PreviousHistory objForm = new PreviousHistory();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;

            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if (txtPreviousHistory.Text != "")
                    txtPreviousHistory.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtPreviousHistory.Text = objRL.SetStringDoubleClick.ToString();

                txtPreviousHistory.Select(txtPreviousHistory.Text.Length, 0);
                txtPreviousHistory.ScrollToCaret(); txtPreviousHistory.Focus();
            }
        }

        private void btnAddRemarks_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            RemarksMaster objForm = new RemarksMaster();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;

            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if (txtRemarks.Text != "")
                    txtRemarks.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtRemarks.Text = objRL.SetStringDoubleClick.ToString();

                txtRemarks.Select(txtRemarks.Text.Length, 0);
                txtRemarks.ScrollToCaret(); txtRemarks.Focus();
            }
        }

        private void btnInvestigationReport_Click(object sender, EventArgs e)
        {
            if (OPDId !=0)
            {
                //Investigation_Report();
                objQL.BillType = "Opd";
                PatientDetails_Reports();
                IPD_Investigation objForm = new IPD_Investigation();
                objForm.ShowDialog(this);
            }
        }

        private void Investigation_Report()
        {
            using (new CursorWait())
            {
                if (dgvMedicine.Rows.Count > 0)
                {
                    objQL.SP_ClinicInformation_Select_Report();

                    RowCount = 0;
                    BorderFlag = true;
                    RedundancyLogics.AdmitDate = DateTime.Now.Date;

                    object misValue = System.Reflection.Missing.Value;
                    myExcelApp = new Excel.Application();
                    myExcelWorkbooks = myExcelApp.Workbooks;
                    objRL.ClearExcelPath();
                    objRL.isPDF = true;
                   objRL.Form_ExcelFileName = "Investigation.xlsx";
                    objRL.Form_ReportFileName = "Investigation-" + RedundancyLogics.OPD_RegistrationNo + "-";
                    objRL.Form_DestinationReportFilePath = "\\Investigation\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                    objRL.Path_Comman();

                    myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                    Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                    myExcelWorksheet.get_Range("A2", misValue).Formula = "Investigation Report";
                    objQL.Get_Patient_Records_By_Id(PatientId);
               
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
                        myExcelWorksheet.get_Range("B3", misValue).Formula = objQL.PatientName;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Address)))
                        myExcelWorksheet.get_Range("B4", misValue).Formula = objQL.Address;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.MobileNo)))
                        myExcelWorksheet.get_Range("B5", misValue).Formula = objQL.MobileNo;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Sex)))
                        myExcelWorksheet.get_Range("C5", misValue).Formula = "Sex: " + objQL.Sex;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Age)))
                        myExcelWorksheet.get_Range("D5", misValue).Formula = "Age: " + objQL.Age;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.DOB)))
                        myExcelWorksheet.get_Range("E5", misValue).Formula = "DOB: " + objQL.DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    myExcelWorksheet.get_Range("B6", misValue).Formula = objRL.DoctorName_RL.ToString();
                    myExcelWorksheet.get_Range("H3", misValue).Formula = dtpDate.Value.ToString("dd/MMM/yyyy");
                    myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.OPDId;
                    myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
                    myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;
                    myExcelWorksheet.get_Range("A7", misValue).Formula = "Investigation: \n" + txtInvestigation.Text;
                    myExcelWorksheet.get_Range("E19", misValue).Formula =  "Follow Up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    myExcelWorkbook.Save();
                    PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    System.Diagnostics.Process.Start(PDFReport);
                    myExcelApp.Quit();
                }
            }
        }

        private void btnIPD_Click(object sender, EventArgs e)
        {
            objQL.OPDIPDFlag = "Opd";
            PatientDetails_Reports();
            IPD_Registration objForm = new IPD_Registration();
            objForm.ShowDialog(this);
        }

        private void LMPView()
        {
            if (cbLMP.Checked)
            {
                LMPFlag = "Yes";
                txtLMPNote.Text = "";
                txtLMPNote.Enabled = false;
                dtpLMP.Enabled = true;
                dtpEDD.Enabled = true;
                dtpLMP.Focus();
            }
            else
            {
                LMPFlag = "No";
              //  txtLMPNote.Text = "";
                txtLMPNote.Enabled = true;
                dtpLMP.Enabled = false;
                dtpEDD.Enabled = false;
                txtLMPNote.Focus();
            }
        }

        private void cbLMP_CheckedChanged(object sender, EventArgs e)
        {
            LMPView();
        }

        private void txtSearchCasePaperNo_Leave(object sender, EventArgs e)
        {
            
        }

        private void txtSearchCasePaperNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SearchRecord();
        }

        private void SearchRecord()
        {
            if (txtSearchCasePaperNo.Text != "")
            {
                ClearAll();

                DataSet ds = new DataSet();
                objQL.OPDId = Convert.ToInt32(txtSearchCasePaperNo.Text);
                ds = objQL.SP_OPD_Search_By_CasePaperNo();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //	0	O.ID as "OPD ID",
                    //	1	O.EntryDate as "Date",
                    //	2	O.EntryTime as "Time",
                    //	3	IF(O.IsFollowup =0, "First Visit", "Follow Up") AS "OPD Type",
                    //	4	O.IsFollowup,
                    //	5	O.PatientId,
                    //	6	P.PatientName as "Patient Name",
                    //	7	P.Address as "Address",
                    //	8	P.MobileNumber as "Mobile No",
                    //	9	P.SexAge as "Sex/Age",
                    //	10	P.DOB,
                    //	11	O.Complaints,
                    //	12	O.MenstrualHistory as "Menstrual History",
                    //	13	O.GA,
                    //	14	O.LMP,
                    //	15	O.EDD,
                    //	16	O.PreviousHistory as "Previous History",
                    //	17	O.Weight,
                    //	18	O.BP,
                    //	19	O.Pulse,
                    //	20	O.GE,
                    //	21	O.RespRate as "Resp Rate",
                    //	22	O.Temperature,
                    //	23	O.SPO2,
                    //	24	O.CVS,
                    //	25	O.PA,
                    //	26	O.Uterus,
                    //	27	O.PSPV,
                    //	28	O.Diagnosis,
                    //	29	O.Investigation,
                    //	30	O.Advice,
                    //	31	O.Remarks,
                    //	32	O.FollowupDate as "Followup Date" 
                    TableID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"]);
                    lblOPDNo.Text = TableID.ToString();
                    OPDId = TableID;
                    dtpDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Date"]);
                    dtpTime.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Time"]);
                    IsFollowup = Convert.ToInt32(ds.Tables[0].Rows[0]["IsFollowup"]);
                    if (IsFollowup == 0)
                        cbFollowup.Checked = false;
                    else
                        cbFollowup.Checked = true;

                    txtComplaint.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Complaints"]));
                    txtMenstrualHistory.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Menstrual History"]));
                    txtGA.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["GA"]));
                    PatientId = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["PatientId"])));
                    Fill_Patient_Information();
                    PatientDetails_Reports();
                    txtPreviousHistory.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Previous History"]));
                    txtWeight.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Weight"]));
                    txtBP.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["BP"]));
                    txtPulse.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Pulse"]));
                    txtGE.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["GE"]));
                    txtRS.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["RS"]));
                    txtTemp.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Temperature"]));
                    txtSPO2.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["SPO2"]));
                    txtCVS.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["CVS"]));
                    txtPA.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["PA"]));
                    txtUterus.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Uterus"]));
                    txtPS.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["PS"]));
                    txtDiagnosis.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Diagnosis"]));
                    txtInvestigation.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Investigation"]));
                    txtAdvice.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Advice"]));
                    txtRemarks.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Remarks"]));
                    dtpFollowupDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Followup Date"]);
                    LMPFlag = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["LMPFlag"]));
                    cmbType.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["PatientType"]));

                    if (LMPFlag == "Yes")
                    {
                        cbLMP.Checked = true;
                        dtpLMP.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["LMP"]);
                        dtpEDD.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["EDD"]);
                    }
                    else
                    {
                        cbLMP.Checked = false;
                        LMPNote = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["LMPNote"]));
                        txtLMPNote.Text = LMPNote.ToString();
                    }
                    Fill_Prescription_Grid_View();
                    btnBill.Enabled = true;
                    btnPayment.Enabled = true;
                    btnReport.Enabled = true;
                    btnPrescription.Enabled = true;
                    btnHistory.Enabled = true;
                    btnReport.Enabled = true;
                    btnInvestigationReport.Enabled = true;
                    btnRegister.Enabled = true;
                    //TableID = 0;
                }
            }
        }

        private void txtSearchCasePaperNo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}