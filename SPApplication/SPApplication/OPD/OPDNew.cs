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
    public partial class OPDNew : Form
    {
        //Declaration Part
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        static int RowIndexStatic;
        bool FlagDelete = false, ReturnFlag = false, MH_Value = false, FlagExist = false, AlignFlag = false, CellFlag = false, BorderFlag = false, boldflag = false, GridClickFlag = false, SaveUpdateFlag = false;
        int TableID = 0, PatientId = 0, RowCount = 0, RowCount_Grid = 0, CurrentRowIndex = 0, MedicineId = 0, TokenNumber = 0, AppointmentId = 0, OPDId = 0, Result = 0, IsEnglish = 0, AFlag = 0, IsFollowup = 0;
        string TokenPatientName = string.Empty, PatientName = string.Empty, DoctorName = string.Empty, MobileNumber = string.Empty, ScheduleM = string.Empty, ScheduleA = string.Empty, ScheduleN = string.Empty, qty = string.Empty, Timmings = string.Empty, ConcatAll = string.Empty, Medicine_Concat = string.Empty, EmailId = string.Empty, Pulse = string.Empty, PDFReport = string.Empty, Cell = string.Empty, EnglishMarathi = string.Empty, MedicineName_R = string.Empty, Compositions_R = string.Empty, MedicineType_R = string.Empty, Dose_R = string.Empty, Qty_R = string.Empty, Meal_R = string.Empty, Schedule_R = string.Empty, Address = string.Empty, MFAge = string.Empty;
        string LMPFlag = string.Empty, LMPNote = string.Empty;
        double Balance = 0;
        bool MainGridFlag = false;

        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        int ObstetricHistoryId = 0, OpdId = 0, SrNo = 1;
        private static int DataGridIndex;

        int TempFlag = 0;
        string Delivery = string.Empty,AgeY=string.Empty;
        string Baby = string.Empty;
        bool Temp = false;

        string MaritalStatus = string.Empty;
        string YearsBack = string.Empty;
        string Abortion = string.Empty;
        string LD = string.Empty;
        string Tubeckomy = string.Empty;

        public OPDNew()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_OPD);
            //  objDL.SetButtonDesign(btnSetNextApt, BusinessResources.BTN_NEXTAPPOINTMENT);
            objDL.SetButtonDesign(btnReport, BusinessResources.BTN_REPORT);
            objDL.SetButtonDesign(btnPrescription, BusinessResources.BTN_RX);
            objDL.SetButtonDesign(btnHistory, BusinessResources.BTN_HISTORY);
            objDL.SetButtonDesign(btnBill, BusinessResources.BTN_BILL);
            objDL.SetButtonDesign(btnPayment, BusinessResources.BTN_PAYMENT);
            //objDL.SetButtonDesign_SmallSize(btnAddOHGrid, BusinessResources.BTN_ADD);
            //objDL.SetButtonDesign_SmallSize(btnClearOHGrid, BusinessResources.BTN_CLEAR);
            objDL.SetButtonDesign(btnInvestigationReport, BusinessResources.BTN_INVREPORT);
            objDL.SetButtonDesign(btnRegister, BusinessResources.BTN_REGISTER);

            objDL.SetPlusButtonDesign(btnAddChiefComplaintMaster);
            objDL.SetPlusButtonDesign(btnAddClinicalDiagnosis);

            objDL.SetPlusButtonDesign(btnAdvice);
            objDL.SetPlusButtonDesign(btnPreviousHistory);
            objDL.SetPlusButtonDesign(btnAddMenstrualHistory);
            objDL.SetPlusButtonDesign(btnAddRemarks);

            lblOPDNo.BackColor = objDL.GetBackgroundColor();
            lblOPDNo.ForeColor = objDL.GetForeColor();
            btnViewAll.BackColor = objDL.GetBackgroundColor();
            btnViewAll.ForeColor = objDL.GetForeColor();

            btnAddPatient.BackColor = objDL.GetBackgroundColor();
            btnAddPatient.ForeColor = objDL.GetForeColor();
            //objRL.Fill_CompanyLabor_ListBox(lbLaborName, txtSearchLaborName.Text, "All");

            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "hh:mm tt";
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

        private void OPDNew_Load(object sender, EventArgs e)
        {
            Get_OPD_Number();
            cbToday.Checked = true;
            lblInformation.Text = "OPD Completed";

            btnCopyFromLast.Visible = false;
            ViewAll_Patient("All");
            FillGrid();
            Fill_ByDefault_Value_TextBox();
            cbLMP.Checked = false;
            txtSearchCasePaperNo.Text = "";
            cmbType.Text = "OPD";
            MainGridFlag = false;
        }

        private void Get_OPD_Number()
        {
            OPDId = objRL.ReturnMaxID("OPD");
            lblOPDNo.Text = OPDId.ToString();
        }

        //Function AddGrid()
        private void AddGrid()
        {
            if (!ValidationGrid())
            {
                if (dgvBaby.Rows.Count > 0)
                    DataGridIndex = dgvBaby.Rows.Count;
                else
                    DataGridIndex = 0;

                dgvBaby.Rows.Add();
                //dgvBaby.Rows[DataGridIndex].Cells[1].Value = cmbDelivery.Text.ToString();
                //dgvBaby.Rows[DataGridIndex].Cells[2].Value = cmbBaby.Text.ToString();
                //dgvBaby.Rows[DataGridIndex].Cells[3].Value = txtAge.Text.ToString();
                dgvBaby.Rows[DataGridIndex].Cells[4].Value = "Delete";
                dgvBaby.Rows[DataGridIndex].Cells[5].Value = ObstetricHistoryId;
                DataGridIndex++;
                ClearGridItem();
                SetSrNo();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        //Function Name SetSrNo
        private void SetSrNo()
        {
            SrNo = 1;
            if (dgvBaby.Rows.Count > 0)
            {
                for (int i = 0; i < dgvBaby.Rows.Count; i++)
                {
                    dgvBaby.Rows[i].Cells[0].Value = SrNo.ToString();
                    SrNo++;
                }
            }
        }

        private void btnObstetricHistory_Click(object sender, EventArgs e)
        {

        }

        private void btnClearOHGrid_Click(object sender, EventArgs e)
        {
            ClearGridItem();
        }

        private void ClearGridItem()
        {
            //cmbDelivery.SelectedIndex = -1;
            //cmbBaby.SelectedIndex = -1;
            //txtAge.Text = "";
        }

        private void btnAddOHGrid_Click(object sender, EventArgs e)
        {
            AddGrid();
        }

        private bool ValidationGrid()
        {
            objEP.Clear();
            if (cmbMaritalStatus.SelectedIndex == -1)
            {
                cmbMaritalStatus.Focus();
                objEP.SetError(cmbMaritalStatus, "Select Marital Status");
                return true;
            }
            else if (txtYearsBack.Text == "")
            {
                txtYearsBack.Focus();
                objEP.SetError(txtYearsBack, "Enter Years Back");
                return true;
            }
            //else if (cmbDelivery.SelectedIndex == -1)
            //{
            //    cmbDelivery.Focus();
            //    objEP.SetError(cmbDelivery, "Select Delivery");
            //    return true;
            //}
            //else if (cmbBaby.SelectedIndex == -1)
            //{
            //    cmbBaby.Focus();
            //    objEP.SetError(cmbBaby, "Select Baby");
            //    return true;
            //}
            //else if (txtAge.Text == "")
            //{
            //    txtAge.Focus();
            //    objEP.SetError(txtAge, "Enter Age");
            //    return true;
            //}
            else
                return false;
        }

        private void btnCopyFromLast_Click(object sender, EventArgs e)
        {
            if (PatientId != 0)
            {
                txtComplaint.Text = "";
                txtDiagnosis.Text = "";
                txtInvestigation.Text = "";
                txtAdvice.Text = "";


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
                    txtAbortion.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"]));
                    cmbTubectomy.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Tubectomy"]));
                    FillGrid_ObstetricHistory();
                    //Fill_Prescription_Grid_View(); 
                    TableID = 0;
                }
            }
        }


        private void btnHistory_Click(object sender, EventArgs e)
        {
            PatientDetails_Reports();
            History objForm = new History();
            objForm.ShowDialog(this);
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

        private bool Validation()
        {
            objEP.Clear();

            if (lblOPDNo.Text == "")
            {
                ReturnFlag = true;
                lblOPDNo.Focus();
            }
            else if (PatientId == 0)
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

        private bool ValidationObstetricHistory()
        {
            objEP.Clear();
            txtYearsBack.Text = "1";
            //   objEP.Clear();
            if (cmbMaritalStatus.SelectedIndex == -1)
            {
                cmbMaritalStatus.Focus();
                objEP.SetError(cmbMaritalStatus, "Select Marital Status");
                return true;
            }
            else if (txtYearsBack.Text == "")
            {
                txtYearsBack.Focus();
                objEP.SetError(txtYearsBack, "Enter Years Back");
                return true;
            }
            else
                return false;
        }

        bool TempFlagSet = false;

        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    if (!Validation())
        //    {
        //        ObstetricHistoryId = 0;
        //        objQL.TableId = TableID;
        //        objQL.EntryDate = dtpDate.Value;
        //        objQL.EntryTime = dtpDate.Value;
        //        objQL.PatientId = PatientId;

        //        if (cbFollowup.Checked)
        //            IsFollowup = 1;
        //        else
        //            IsFollowup = 0;

        //        objQL.IsFollowup = IsFollowup;

        //        if (!string.IsNullOrEmpty(Convert.ToString(txtComplaint.Text)))
        //            objQL.Complaints = txtComplaint.Text.ToString();
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtMenstrualHistory.Text)))
        //            objQL.MenstrualHistory = txtMenstrualHistory.Text.ToString();
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtGA.Text)))
        //            objQL.GA = txtGA.Text.ToString();
        //        if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
        //            objQL.LMP = dtpLMP.Value;
        //        if (!string.IsNullOrEmpty(Convert.ToString(dtpEDD.Text)))
        //            objQL.EDD = dtpEDD.Value;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPreviousHistory.Text)))
        //            objQL.PreviousHistory = txtPreviousHistory.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtWeight.Text)))
        //            objQL.Weight = txtWeight.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtBP.Text)))
        //            objQL.BP = txtBP.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPulse.Text)))
        //            objQL.Pulse = txtPulse.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtGE.Text)))
        //            objQL.GE = txtGE.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtRS.Text)))
        //            objQL.RS = txtRS.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtTemp.Text)))
        //            objQL.Temperature = txtTemp.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtSPO2.Text)))
        //            objQL.SPO2 = txtSPO2.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtCVS.Text)))
        //            objQL.CVS = txtCVS.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPA.Text)))
        //            objQL.PA = txtPA.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtUterus.Text)))
        //            objQL.Uterus = txtUterus.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
        //            objQL.PS = txtPS.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPV.Text)))
        //            objQL.PV = txtPV.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtDiagnosis.Text)))
        //            objQL.Diagnosis = txtDiagnosis.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtInvestigation.Text)))
        //            objQL.Investigation = txtInvestigation.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
        //            objQL.Advice = txtAdvice.Text.ToString();
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtRemarks.Text)))
        //            objQL.Remarks = txtRemarks.Text.ToString();
        //        if (!string.IsNullOrEmpty(Convert.ToString(dtpFollowupDate.Text)))
        //            objQL.FollowupDate = dtpFollowupDate.Value;

        //        if (cbLMP.Checked)
        //            LMPFlag = "Yes";
        //        else
        //        {
        //            LMPFlag = "No";
        //            if (!string.IsNullOrEmpty(Convert.ToString(txtLMPNote.Text)))
        //                LMPNote = txtLMPNote.Text;
        //        }
        //        objQL.LMPFlag = LMPFlag;
        //        objQL.LMPNote = LMPNote;
        //        objQL.PatientType = cmbType.Text;

        //        Result = objQL.SP_OPD_Save();

        //        if (Result > 0)
        //        {
        //            if (TableID == 0)
        //            {
        //                OPDId = objRL.ReturnMaxID_Fix("OPD");
        //                TableID = OPDId;
        //                objQL.OPDId = OPDId;
        //            }
        //            else
        //            {
        //                OPDId = TableID;
        //                objQL.OPDId = OPDId;

        //               // objQL.SP_OPDMedicine_Delete_By_OPDId();
        //            }

        //            if (!ValidationObstetricHistory())
        //            {
        //                objQL.ObstetricHistoryId = ObstetricHistoryId;
        //                //objQL.OPDId = OpdId;
        //                objQL.MaritalStatus = cmbMaritalStatus.Text;
        //                objQL.YearsBack = Convert.ToInt32(txtYearsBack.Text);
        //                objQL.Abortion = txtAbortion.Text;
        //                objQL.LD = txtLD.Text;
        //                objQL.Tubeckomy = txtTubeckomy.Text;

        //                if (TempFlagSet || objQL.OPDId != 0)
        //                    objQL.TempFlag = 1;
        //                else
        //                    objQL.TempFlag = 0;

        //                Result = objQL.SP_ObstetricHistory_Insert_Update_Delete();

        //                if (Result > 0)
        //                {
        //                    if (ObstetricHistoryId == 0)
        //                    {
        //                        ObstetricHistoryId = objRL.ReturnMaxID_Fix("ObstetricHistory");
        //                        TableID = ObstetricHistoryId;
        //                    }
        //                    else
        //                    {
        //                        //ObstetricHistoryId = TableID;
        //                        objQL.OPDId = OpdId;
        //                        objQL.ObstetricHistoryId = ObstetricHistoryId;
        //                        objQL.SP_ObstetricHistoryBaby_Delete();
        //                    }

        //                    for (int i = 0; i < dgvBaby.Rows.Count; i++)
        //                    {
        //                        Delivery = string.Empty; Baby = string.Empty; Age = 0; //Abortion = string.Empty;LD = string.Empty; Tubeckomy = string.Empty;

        //                        if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmDelivery"].Value)))
        //                            Delivery = Convert.ToString(dgvBaby.Rows[i].Cells["clmDelivery"].Value.ToString());
        //                        if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmBaby"].Value)))
        //                            Baby = Convert.ToString(dgvBaby.Rows[i].Cells["clmBaby"].Value.ToString());
        //                        if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmAge"].Value)))
        //                            Age = Convert.ToInt32(dgvBaby.Rows[i].Cells["clmAge"].Value.ToString());

        //                        if (TempFlagSet || OpdId != 0)
        //                            objQL.TempFlag = 1;
        //                        else
        //                            objQL.TempFlag = 0;

        //                        objQL.OPDId = OpdId;
        //                        objQL.ObstetricHistoryId = ObstetricHistoryId;
        //                        objQL.Delivery = Delivery;
        //                        objQL.Baby = Baby;
        //                        objQL.Age = Age;
        //                        objQL.SP_ObstetricHistoryBaby_Insert_Update_Delete();
        //                    }
        //                }
        //            }

        //            //if (TableID == 0)
        //            //{
        //            //    objQL.SearchFlag = false;
        //            //    DataSet ds = new DataSet();
        //            //    objQL.OPDId = OPDId;
        //            //    ds = objQL.SP_obstetrichistory_Select();

        //            //    if (ds.Tables[0].Rows.Count > 0)
        //            //    {
        //            //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
        //            //        {
        //            //            ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
        //            //            objQL.OPDId = OPDId;
        //            //            objQL.ObstetricHistoryId = ObstetricHistoryId;
        //            //            objQL.SP_ObstetricHistory_ObstetricHistoryBaby_Update();
        //            //        }
        //            //    }
        //            //}

        //            if (Result > 0)
        //            {
        //                //objQL.AppointmentId = AppointmentId;
        //                //int R = objQL.SP_Appointment_UpdateStatus();
        //                btnBill.Enabled = true;
        //                btnPayment.Enabled = true;
        //                btnReport.Enabled = true;
        //                btnPrescription.Enabled = true;
        //                btnHistory.Enabled = true;
        //                btnReport.Enabled = true;
        //                btnInvestigationReport.Enabled = true;
        //                btnRegister.Enabled = true;
        //                FillGrid();
        //                objRL.ShowMessage(7, 1);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        objRL.ShowMessage(17, 4);
        //        return;
        //    }
        //}

        //Changes as per Dr. Ashutosh Bahulekar All in one obs history 04-02-2022 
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
                objQL.Abortion = txtAbortion.Text;
                objQL.Tubectomy = cmbTubectomy.Text;

                Result = objQL.SP_OPD_Save();

                if (Result > 0)
                {
                    if (TableID == 0)
                    {
                        OPDId = objRL.ReturnMaxID_Fix("OPD");
                        TableID = OPDId;
                        objQL.OPDId = OPDId;
                    }
                    else
                    {
                        OPDId = TableID;
                        objQL.OPDId = OPDId;
                        //objQL.SP_OPDMedicine_Delete_By_OPDId();
                        if (dgvBaby.Rows.Count > 0)
                        {
                            objQL.OPDId = OPDId;
                            objQL.SP_ObsHistory_Delete();
                        }
                    }

                    if (dgvBaby.Rows.Count > 0 && !string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[0].Cells["clmDelivery"].Value)))
                    {
                        if (!ValidationObstetricHistory())
                        {
                            objQL.OPDId = OPDId;
                            objQL.MaritalStatus = cmbMaritalStatus.Text;
                            objQL.YearsBack = Convert.ToInt32(txtYearsBack.Text);

                            for (int i = 0; i < dgvBaby.Rows.Count; i++)
                            {
                                Delivery = string.Empty; Baby = string.Empty; AgeY =string.Empty; Abortion = string.Empty; LD = string.Empty; Tubeckomy = string.Empty;


                                if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmDelivery"].Value)))
                                {
                                    Delivery = Convert.ToString(dgvBaby.Rows[i].Cells["clmDelivery"].Value.ToString());
                                    if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmBaby"].Value)))
                                        Baby = Convert.ToString(dgvBaby.Rows[i].Cells["clmBaby"].Value.ToString());
                                    if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmAge"].Value)))
                                        AgeY =  dgvBaby.Rows[i].Cells["clmAge"].Value.ToString();
                                    //if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmHOAbortion"].Value)))
                                    //    Abortion = Convert.ToString(dgvBaby.Rows[i].Cells["clmHOAbortion"].Value.ToString());
                                    //if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmLD"].Value)))
                                    //    LD = Convert.ToString(dgvBaby.Rows[i].Cells["clmLD"].Value.ToString());
                                    //if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmTubectomy"].Value)))
                                    //    Tubeckomy = Convert.ToString(dgvBaby.Rows[i].Cells["clmTubectomy"].Value.ToString());

                                    objQL.Delivery = Delivery;
                                    objQL.Baby = Baby;
                                    objQL.AgeY = AgeY;
                                    //objQL.Abortion = Abortion;
                                    //objQL.LD = LD;
                                    //objQL.Tubectomy = Tubeckomy;
                                    Result = objQL.SP_ObsHistory_Insert_Update_Delete();
                                }
                            }
                        }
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
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            objQL.PresFlag = false;
            objQL.OPDIPDFlag = "OPD";
            objQL.CommanId = TableID;
            objQL.PatientId = PatientId;
            objQL.TypeOPDIPD = "OPD";
            Prescription objForm = new Prescription();
            objForm.ShowDialog(this);
        }

        private void btnInvestigationReport_Click(object sender, EventArgs e)
        {
            if (OPDId != 0)
            {
                //Investigation_Report();
                objQL.BillType = "Opd";
                PatientDetails_Reports();
                IPD_Investigation objForm = new IPD_Investigation();
                objForm.ShowDialog(this);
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

        private void cbToday_CheckedChanged(object sender, EventArgs e)
        {
            FillGrid();
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            FillGrid();
        }

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
            FillGrid();
        }

        //private void OPD_Report()
        //{
        //    using (new CursorWait())
        //    {

        //        objQL.SP_ClinicInformation_Select_Report();

        //        RowCount = 0;
        //        BorderFlag = true;
        //        RedundancyLogics.AdmitDate = DateTime.Now.Date;

        //        object misValue = System.Reflection.Missing.Value;
        //        myExcelApp = new Excel.Application();
        //        myExcelWorkbooks = myExcelApp.Workbooks;

        //        objRL.ClearExcelPath();
        //        objRL.isPDF = true;
        //        objRL.Form_ExcelFileName = "OPD.xlsx";

        //        objRL.Form_ReportFileName = "OPD Report-" + RedundancyLogics.OPD_RegistrationNo + "-";
        //        objRL.Form_DestinationReportFilePath = "\\OPD Report\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
        //        objRL.Path_Comman();

        //        myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
        //        Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

        //        objRL.Get_User_Details();
        //        string ReportType = string.Empty;

        //        if (!cbFollowup.Checked)
        //            ReportType = "First Visit Patient Report";
        //        else
        //            ReportType = "Follow Up Patient Report";

        //        if (!string.IsNullOrEmpty(Convert.ToString(ReportType)))
        //            myExcelWorksheet.get_Range("A2", misValue).Formula = ReportType;
        //        if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
        //            myExcelWorksheet.get_Range("B3", misValue).Formula = objQL.PatientName;
        //        if (!string.IsNullOrEmpty(Convert.ToString(objQL.Address)))
        //            myExcelWorksheet.get_Range("B4", misValue).Formula = objQL.Address;
        //        if (!string.IsNullOrEmpty(Convert.ToString(objQL.MobileNo)))
        //            myExcelWorksheet.get_Range("B5", misValue).Formula = objQL.MobileNo;
        //        if (!string.IsNullOrEmpty(Convert.ToString(objQL.Sex)))
        //            myExcelWorksheet.get_Range("C5", misValue).Formula = "Sex: " + objQL.Sex;
        //        if (!string.IsNullOrEmpty(Convert.ToString(objQL.Age)))
        //            myExcelWorksheet.get_Range("D5", misValue).Formula = "Age: " + objQL.Age;
        //        if (!string.IsNullOrEmpty(Convert.ToString(objQL.DOB)))
        //            myExcelWorksheet.get_Range("E5", misValue).Formula = "DOB: " + objQL.DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

        //        myExcelWorksheet.get_Range("B6", misValue).Formula = objRL.DoctorName_RL.ToString();

        //        myExcelWorksheet.get_Range("H3", misValue).Formula = dtpDate.Value.ToString("dd/MMM/yyyy");
        //        myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.OPDId;
        //        myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
        //        myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;

        //        if (!string.IsNullOrEmpty(Convert.ToString(txtComplaint.Text)))
        //            myExcelWorksheet.get_Range("A7", misValue).Formula = "Complaints:  " + txtComplaint.Text;

        //        if (!string.IsNullOrEmpty(Convert.ToString(txtMenstrualHistory.Text)))
        //            myExcelWorksheet.get_Range("A10", misValue).Formula = "Menstrual History: " + txtMenstrualHistory.Text;

        //        if (!string.IsNullOrEmpty(Convert.ToString(txtGA.Text)))
        //            myExcelWorksheet.get_Range("A12", misValue).Formula = "GA: " + txtGA.Text;

        //        string LMPValue = string.Empty;
        //        if (cbLMP.Checked)
        //        {
        //            LMPValue = "LMP: " + dtpLMP.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + "   EDD: " + dtpEDD.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
        //        }
        //        else
        //        {
        //            if (!string.IsNullOrEmpty(Convert.ToString(txtLMPNote.Text)))
        //                LMPValue = "LMP Note: " + txtLMPNote.Text;
        //        }
        //        myExcelWorksheet.get_Range("E12", misValue).Formula = LMPValue.ToString();

        //        //if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
        //        //    myExcelWorksheet.get_Range("E12", misValue).Formula = "LMP: " + dtpLMP.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

        //        //if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
        //        //    myExcelWorksheet.get_Range("G12", misValue).Formula = "EDD: " + dtpEDD.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

        //        DataSet ds = new DataSet();
        //        objQL.OPDId = OPDId;
        //        objQL.SearchFlag = true;
        //        ds = objQL.SP_obstetrichistory_Select();

        //        if (ds.Tables[0].Rows.Count > 0)
        //        {
        //            string concat = string.Empty;

        //            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
        //                ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
        //            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
        //                MaritalStatus = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
        //            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
        //                YearsBack = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());

        //            concat = MaritalStatus + "  " + YearsBack + " Years back";
        //            myExcelWorksheet.get_Range("B13", misValue).Formula = concat;

        //            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
        //            {
        //                Abortion = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
        //                myExcelWorksheet.get_Range("A18", misValue).Formula = "H/O Abortion: " + Abortion;
        //            }
        //            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
        //            {
        //                LD = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
        //                myExcelWorksheet.get_Range("A19", misValue).Formula = "LD: " + LD;
        //            }

        //            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
        //            {
        //                Tubeckomy = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());
        //                myExcelWorksheet.get_Range("E19", misValue).Formula = "Tubectomy: " + Tubeckomy;
        //            }

        //            DataSet dsBaby = new DataSet();
        //            objQL.ObstetricHistoryId = ObstetricHistoryId;
        //            objQL.SearchFlag = true;
        //            dsBaby = objQL.SP_ObstetricHistoryBaby_Select();

        //            int RCount = 14;//C14
        //            string CNmae = string.Empty;
        //            int CCount = 0;

        //            if (dsBaby.Tables[0].Rows.Count > 0)
        //            {
        //                int srno = 1; RCount = 15;

        //                string[] ArrayColumn = { "B", "C", "D", "E", "F", "G", "H" };
        //                int ColumnCount = 0;

        //                srno = 1;
        //                //for (int c = 0; c < ArrayColumn.Length; c++)
        //                //{
        //                RCount = 14;
        //                CNmae = string.Empty;
        //                int i = 0;
        //                while (ColumnCount < dsBaby.Tables[0].Rows.Count)
        //                {
        //                    RCount = 14;
        //                    CNmae = ArrayColumn[ColumnCount] + RCount;
        //                    myExcelWorksheet.get_Range(CNmae, misValue).Formula = srno.ToString();
        //                    RCount++;

        //                    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
        //                    {
        //                        CNmae = ArrayColumn[ColumnCount] + RCount;
        //                        Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
        //                        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Delivery.ToString();
        //                    }
        //                    RCount++;
        //                    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //                    {
        //                        CNmae = ArrayColumn[ColumnCount] + RCount;
        //                        Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
        //                        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Baby.ToString();
        //                    }
        //                    RCount++;
        //                    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //                    {
        //                        CNmae = ArrayColumn[ColumnCount] + RCount;
        //                        Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());
        //                        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Age.ToString();
        //                    }
        //                    ColumnCount++;
        //                    i++;
        //                    srno++;
        //                }
        //                // }

        //                //for (int i = 0; i < dsBaby.Tables[0].Rows.Count; i++)
        //                //{
        //                //    RCount = 14;  
        //                //    CNmae = string.Empty;
        //                //    CNmae = "B" + RCount;
        //                //    myExcelWorksheet.get_Range(CNmae, misValue).Formula = srno.ToString();
        //                //    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
        //                //    {
        //                //        CNmae = "C" + RCount;
        //                //        Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
        //                //        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Delivery.ToString();
        //                //    }
        //                //    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //                //    {
        //                //        CNmae = "D" + RCount;
        //                //        Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
        //                //        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Baby.ToString();
        //                //    }
        //                //    if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //                //    {
        //                //        CNmae = "E" + RCount;
        //                //        Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());
        //                //        myExcelWorksheet.get_Range(CNmae, misValue).Formula = Age.ToString();
        //                //    }
        //                //    RCount++;
        //                //    srno++;
        //                //}
        //            }
        //        }

        //        //if (ds.Tables[0].Rows.Count > 0)
        //        //{
        //        //    string concat = string.Empty;

        //        //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
        //        //        ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
        //        //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
        //        //        MaritalStatus = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
        //        //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
        //        //        YearsBack = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());

        //        //    concat = MaritalStatus + "  " + YearsBack + " Years back";
        //        //    myExcelWorksheet.get_Range("B13", misValue).Formula = concat;

        //        //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
        //        //    {
        //        //        Abortion = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
        //        //        myExcelWorksheet.get_Range("A18", misValue).Formula = "H/O Abortion: " + Abortion;
        //        //    }
        //        //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
        //        //    {
        //        //        LD = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
        //        //        myExcelWorksheet.get_Range("A19", misValue).Formula = "LD: " + LD;
        //        //    }

        //        //    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
        //        //    {
        //        //        Tubeckomy = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());
        //        //        myExcelWorksheet.get_Range("E19", misValue).Formula = "Tubeckomy: " + Tubeckomy;
        //        //    }

        //        //    DataSet dsBaby = new DataSet();
        //        //    objQL.ObstetricHistoryId = ObstetricHistoryId;
        //        //    objQL.SearchFlag = true;
        //        //    dsBaby = objQL.SP_ObstetricHistoryBaby_Select();

        //        //    int RCount = 14;//C14
        //        //    string CNmae = string.Empty;
        //        //    int CCount = 0;

        //        //    if (dsBaby.Tables[0].Rows.Count > 0)
        //        //    {
        //        //        int srno = 1; RCount = 15;

        //        //        string[] ArrayColumn = { "B", "C", "D", "E", "F", "G", "H" };
        //        //        int ColumnCount = 0;

        //        //        for (int c = 0; c < ArrayColumn.Length; c++)
        //        //        {

        //        //        }

        //        //        for (int i = 0; i < dsBaby.Tables[0].Rows.Count; i++)
        //        //        {
        //        //            RCount = 14; CCount =
        //        //            CNmae = string.Empty;
        //        //            CNmae = "B" + RCount;
        //        //            myExcelWorksheet.get_Range(CNmae, misValue).Formula = srno.ToString();
        //        //            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
        //        //            {
        //        //                CNmae = "C" + RCount;
        //        //                Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
        //        //                myExcelWorksheet.get_Range(CNmae, misValue).Formula = Delivery.ToString();
        //        //            }
        //        //            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //        //            {
        //        //                CNmae = "D" + RCount;
        //        //                Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
        //        //                myExcelWorksheet.get_Range(CNmae, misValue).Formula = Baby.ToString();
        //        //            }
        //        //            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //        //            {
        //        //                CNmae = "E" + RCount;
        //        //                Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());
        //        //                myExcelWorksheet.get_Range(CNmae, misValue).Formula = Age.ToString();
        //        //            }
        //        //            RCount++;
        //        //            srno++;
        //        //        }
        //        //    }
        //        //}

        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPreviousHistory.Text)))
        //            myExcelWorksheet.get_Range("A20", misValue).Formula = "Previous History: " + txtPreviousHistory.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtWeight.Text)))
        //            myExcelWorksheet.get_Range("B22", misValue).Formula = "Weight: " + txtWeight.Text + " (kg.)";
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtBP.Text)))
        //            myExcelWorksheet.get_Range("D22", misValue).Formula = "BP: " + txtBP.Text + " (mm of Hg)";
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPulse.Text)))
        //            myExcelWorksheet.get_Range("F22", misValue).Formula = "Pulse: " + txtPulse.Text + " (beats/min)";
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtGE.Text)))
        //            myExcelWorksheet.get_Range("B23", misValue).Formula = "G.E.: " + txtGE.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtRS.Text)))
        //            myExcelWorksheet.get_Range("B25", misValue).Formula = "RS: " + txtRS.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtTemp.Text)))
        //            myExcelWorksheet.get_Range("B27", misValue).Formula = "Temperature: " + txtTemp.Text + "(⁰F)";
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtSPO2.Text)))
        //            myExcelWorksheet.get_Range("D27", misValue).Formula = "SPO2: " + txtSPO2.Text + "(%)";
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtCVS.Text)))
        //            myExcelWorksheet.get_Range("B28", misValue).Formula = "CVS: " + txtCVS.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPA.Text)))
        //            myExcelWorksheet.get_Range("B29", misValue).Formula = "P/A: " + txtPA.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtUterus.Text)))
        //            myExcelWorksheet.get_Range("B30", misValue).Formula = "Uterus: " + txtUterus.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
        //            myExcelWorksheet.get_Range("B31", misValue).Formula = "PS: " + txtPS.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
        //            myExcelWorksheet.get_Range("B32", misValue).Formula = "PV: " + txtPV.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtDiagnosis.Text)))
        //            myExcelWorksheet.get_Range("A33", misValue).Formula = "Diagnosis: " + txtDiagnosis.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtInvestigation.Text)))
        //            myExcelWorksheet.get_Range("A36", misValue).Formula = "Investigation: " + txtInvestigation.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
        //            myExcelWorksheet.get_Range("A39", misValue).Formula = "Advice: " + txtAdvice.Text;
        //        if (!string.IsNullOrEmpty(Convert.ToString(txtRemarks.Text)))
        //            myExcelWorksheet.get_Range("A42", misValue).Formula = "Remarks: " + txtRemarks.Text;

        //        myExcelWorksheet.get_Range("E46", misValue).Formula = "Follow up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

        //        myExcelWorkbook.Save();

        //        ////PDF Patch
        //        PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
        //        const int xlQualityStandard = 0;
        //        myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
        //        //objRL.ShowMessage(22, 1);
        //        System.Diagnostics.Process.Start(PDFReport);

        //        if (!string.IsNullOrEmpty(EmailId) && cbEmail.Checked)
        //        {
        //            objRL.EmailId_RL = EmailId;
        //            objRL.Subject_RL = "OPD Report Patient Name- " + objQL.PatientName + "";
        //            //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
        //            string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of prescription file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

        //            objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
        //            objRL.FilePath_RL = PDFReport;
        //            objRL.SendEMail();
        //        }

        //        myExcelApp.Quit();
        //    }
        //}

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
                    ReportType = "OPD- Case Paper";
                else
                    ReportType = "OPD- Case Paper Follow Up Patient Report";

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

                RowCount = 7;
                if (!string.IsNullOrEmpty(Convert.ToString(txtComplaint.Text)))
                {
                    MH_Value = true;
                   
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Complaints:  ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtComplaint.Text);
                    RowCount++;
                }
                //    myExcelWorksheet.get_Range("A7", misValue).Formula = "Complaints:  " + txtComplaint.Text;

                if (!string.IsNullOrEmpty(Convert.ToString(txtMenstrualHistory.Text)))
                {
                    MH_Value = false;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Menstrual History:  ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtMenstrualHistory.Text);
                    RowCount++;
                    MH_Value = false;
                }
                //myExcelWorksheet.get_Range("A10", misValue).Formula = "Menstrual History: " + txtMenstrualHistory.Text;
                string GALMPConcat = string.Empty;
                if (!string.IsNullOrEmpty(Convert.ToString(txtGA.Text)))
                {
                    GALMPConcat = "GA: " + txtGA.Text ;
                    //Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "GA: ");
                    //Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet,  txtGA.Text);
                    //RowCount++;
                }
                //myExcelWorksheet.get_Range("A12", misValue).Formula = "GA: " + txtGA.Text;

                string LMPValue = string.Empty;

                if (cbLMP.Checked)
                {
                    LMPValue = "LMP: " + dtpLMP.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + "   EDD: " + dtpEDD.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                }
                else
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(txtLMPNote.Text)))
                        LMPValue = "LMP Note: " + txtLMPNote.Text;
                }

                if (LMPValue != "" || !string.IsNullOrEmpty(Convert.ToString(txtGA.Text)))
                {
                    string GAComa=string.Empty;

                    if (!string.IsNullOrEmpty(Convert.ToString(txtGA.Text)))
                          GAComa = ", ";
                    else
                        GAComa = "";

                    GALMPConcat += GAComa + LMPValue;

                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "GA/LMP: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, GALMPConcat.ToString());
                    RowCount++;
                }
                //myExcelWorksheet.get_Range("E12", misValue).Formula = LMPValue.ToString();

                //if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
                //    myExcelWorksheet.get_Range("E12", misValue).Formula = "LMP: " + dtpLMP.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                //if (!string.IsNullOrEmpty(Convert.ToString(dtpLMP.Text)))
                //    myExcelWorksheet.get_Range("G12", misValue).Formula = "EDD: " + dtpEDD.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                DataSet ds = new DataSet();
                objQL.OPDId = OPDId;
                ds = objQL.SP_ObsHistory_Select();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //RowCount = 13;
                    string concat = string.Empty;
                    MaritalStatus = string.Empty;
                    YearsBack = string.Empty;
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
                        MaritalStatus = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
                        YearsBack = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());

                    concat = "Marital Status: " + MaritalStatus + "  " + YearsBack + " Years back";
                    // myExcelWorksheet.get_Range("B" + RowCount + "", misValue).Formula = concat;

                    BorderFlag = true;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Obstetric History: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, concat);
                    RowCount++;
                    
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No");
                    Fill_Merge_Cell("B", "D", misValue, myExcelWorksheet, "Delivery");
                    Fill_Merge_Cell("E", "F", misValue, myExcelWorksheet, "Baby");
                    Fill_Merge_Cell("G", "H", misValue, myExcelWorksheet, "Age");
                    //Fill_Merge_Cell("E", "F", misValue, myExcelWorksheet, "Abortion");
                    //Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, "LD");
                    //Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, "Tubecktomy");
                    RowCount++;
                    BorderFlag = false;

                    SrNo = 1;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        BorderLR = true;
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Delivery"].ToString())))
                        {
                            Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SrNo.ToString());
                            Delivery = Convert.ToString(ds.Tables[0].Rows[i]["Delivery"].ToString());
                            Fill_Merge_Cell("B", "D", misValue, myExcelWorksheet, Delivery);
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Baby"].ToString())))
                        {
                            Baby = Convert.ToString(ds.Tables[0].Rows[i]["Baby"].ToString());
                            Fill_Merge_Cell("E", "F", misValue, myExcelWorksheet, Baby);
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Baby"].ToString())))
                        {
                            AgeY =  ds.Tables[0].Rows[i]["Age"].ToString();
                            Fill_Merge_Cell("G", "H", misValue, myExcelWorksheet, AgeY.ToString());
                        }
                        //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
                        //{
                        //    Abortion = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
                        //    //Fill_Merge_Cell("E", "F", misValue, myExcelWorksheet, Abortion.ToString());
                        //}
                        //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
                        //{
                        //    LD = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
                        //    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, LD.ToString());
                        //}
                        //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
                        //{
                        //    Tubeckomy = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());
                        //    Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, Tubeckomy.ToString());
                        //}
                        RowCount++;
                        SrNo++;
                    }
                }
                
                if (!string.IsNullOrEmpty(Convert.ToString(txtAbortion.Text)))
                {
                    BorderLR = false; BorderFlag = true;
                    MH_Value = false;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Abortion: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtAbortion.Text);
                    RowCount++;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(cmbTubectomy.Text)))
                {
                    BorderLR = false; BorderFlag = true;
                     
                    MH_Value = false;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Tubectomy: ");
                    BorderFlag = true;
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, cmbTubectomy.Text);
                    RowCount++;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(txtPreviousHistory.Text)))
                {
                    BorderLR = false; BorderFlag = true;
                    MH_Value = true;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Previous History: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtPreviousHistory.Text);
                    RowCount++;
                }

                string ConcatPE = string.Empty;
                MH_Value = false;
                BorderFlag = false; BorderLR = true;
                Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Physical Examination: ");

                if (!string.IsNullOrEmpty(Convert.ToString(txtWeight.Text)))
                {
                    ConcatPE = "Weight: " + txtWeight.Text + " (kg.)";
                    //myExcelWorksheet.get_Range("B22", misValue).Formula = "Weight: " + txtWeight.Text + " (kg.)";
                    //myExcelWorksheet.get_Range("B" + RowCount + "", misValue).Formula = "Physical Examination: Weight: " + txtWeight.Text + " (kg.)";
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtBP.Text)))
                {
                    ConcatPE += ",        BP: " + txtBP.Text + " (mm of Hg)";
                    //myExcelWorksheet.get_Range("D22", misValue).Formula = "BP: " + txtBP.Text + " (mm of Hg)";
                }

                if (!string.IsNullOrEmpty(Convert.ToString(txtPulse.Text)))
                {
                    ConcatPE += ",        Pulse: " + txtPulse.Text + " (beats/min)";
                    //myExcelWorksheet.get_Range("F22", misValue).Formula = "Pulse: " + txtPulse.Text + " (beats/min)";
                }

                if (!string.IsNullOrEmpty(Convert.ToString(ConcatPE)))
                {
                    BorderFlag = false; BorderLR = true;
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, ConcatPE);
                    RowCount++;
                }

                MH_Value = false; BorderFlag = false; BorderLR = true;
                if (!string.IsNullOrEmpty(Convert.ToString(txtGE.Text)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "G.E.: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtGE.Text);
                    RowCount++;
                    //Fill_Merge_Cell("A", "H", misValue, myExcelWorksheet,"G.E.: " + txtGE.Text);
                    //myExcelWorksheet.get_Range("B23", misValue).Formula = "G.E.: " + txtGE.Text;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(txtRS.Text)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "RS:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtRS.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("B25", misValue).Formula = "RS: " + txtRS.Text;
                }

                string ConcatTemp = string.Empty;
                if (!string.IsNullOrEmpty(Convert.ToString(txtTemp.Text)))
                {
                    ConcatTemp = "Temperature: " + txtTemp.Text + "(⁰F)";

                    //Fill_Merge_Cell("A", "H", misValue, myExcelWorksheet, "Temperature: " + txtTemp.Text + "(⁰F)");
                    //RowCount++;
                    //myExcelWorksheet.get_Range("B27", misValue).Formula = "Temperature: " + txtTemp.Text + "(⁰F)";
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtSPO2.Text)))
                {
                    ConcatTemp += ",        SPO2: " + txtSPO2.Text + "(%)";

                    //myExcelWorksheet.get_Range("D27", misValue).Formula = "SPO2: " + txtSPO2.Text + "(%)";
                }

                if (!string.IsNullOrEmpty(Convert.ToString(ConcatTemp)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Temperature & SPO2:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, ConcatTemp.ToString());
                    RowCount++;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(txtCVS.Text)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "CVS:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, "CVS: " + txtCVS.Text);
                    RowCount++;
                    // myExcelWorksheet.get_Range("B28", misValue).Formula = "CVS: " + txtCVS.Text;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(txtPA.Text)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "P/A:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, "P/A: " + txtPA.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("B29", misValue).Formula = "P/A: " + txtPA.Text;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtUterus.Text)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Uterus:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtUterus.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("B30", misValue).Formula = "Uterus: " + txtUterus.Text;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "PS:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtPS.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("B31", misValue).Formula = "PS: " + txtPS.Text;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtPS.Text)))
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "PV:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, "PV: " + txtPV.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("B32", misValue).Formula = "PV: " + txtPV.Text;
                }
                BorderLR = false;
                if (!string.IsNullOrEmpty(Convert.ToString(txtDiagnosis.Text)))
                {
                    
                    BorderFlag = true;
                    MH_Value = false;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Diagnosis:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtDiagnosis.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("A33", misValue).Formula = "Diagnosis: " + txtDiagnosis.Text;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtInvestigation.Text)))
                {
                    BorderFlag = true;
                    MH_Value = true;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Investigation:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtInvestigation.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("A36", misValue).Formula = "Investigation: " + txtInvestigation.Text;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
                {
                    BorderFlag = true;
                    MH_Value = true;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Advice:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtAdvice.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("A39", misValue).Formula = "Advice: " + txtAdvice.Text;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtRemarks.Text)))
                {
                    BorderFlag = true;
                    MH_Value = true;
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Remarks:");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtRemarks.Text);
                    RowCount++;
                    //myExcelWorksheet.get_Range("A42", misValue).Formula = "Remarks: " + txtRemarks.Text;
                }
                BorderFlag = true;
                MH_Value = false;
                Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Follow up Date: ");
                Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet,  dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY));
                RowCount++;

                //myExcelWorksheet.get_Range("E46", misValue).Formula = "Follow up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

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
                    objRL.Subject_RL = "OPD Report Patient Name- " + objQL.PatientName + "";
                    //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                    string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of prescription file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

                    objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                    objRL.FilePath_RL = PDFReport;
                    objRL.SendEMail();
                }

                myExcelApp.Quit();
            }
        }

        //int AFlag = 0; bool BorderFlag = false; bool CellFlag = false; bool AlignFlag = false; bool boldflag = false;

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

            if (BorderFlag)
                DrawBorder(AlingRange2);

            if (BorderLR)
                DrawBorder_LR(AlingRange2);

            if (MH_Value)
            {
                AlingRange2.RowHeight = 70;
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                AlingRange2.WrapText = true;
            }

            if (AlignFlag)
            {
                AlingRange1.VerticalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignTop;
                //AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignTop;
            }
        }

        bool BorderLR = false;
        protected void DrawBorder_LR(Excel.Range Functionrange)
        {
           Excel.Borders borders = Functionrange.Borders;
           //borders.LineStyle = Excel.XlLineStyle.xlContinuous;
           borders[Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Excel.XlBorderWeight.xlHairline;
          //  borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlBorderWeight.xlHairline;
            //borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlBorderWeight.xlHairline;
           borders[Excel.XlBordersIndex.xlEdgeRight].LineStyle = Excel.XlBorderWeight.xlHairline;
            //borders.Weight = 1D;
        }

        protected void DrawBorder(Excel.Range Functionrange)
        {
            Excel.Borders borders = Functionrange.Borders;
            //borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            borders[Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeRight].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders.Weight = 1D;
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

        private void btnBill_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Opd";
            PatientDetails_Reports();
            Bill objForm = new Bill();
            objForm.ShowDialog(this);
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Opd";
            PatientDetails_Reports();
            Payment objForm = new Payment();
            objForm.ShowDialog(this);
        }

        //Function Declaration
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
            txtAbortion.Text = "";
            cmbTubectomy.SelectedIndex = -1;
            dtpFollowupDate.Value = DateTime.Now.Date;
            Clear_Examination();
            dgvBaby.Rows.Clear();
            RowCount_Grid = 0;
            RowCount = 0;
            RowIndexStatic = 0;
            gbSearchPatient.Enabled = true;
        }

        private void Clear_Examination()
        {
            txtComplaint.Text = "";
            txtDiagnosis.Text = "";
            txtInvestigation.Text = "";
            txtAdvice.Text = "";
            ClearMedicine();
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
            btnInvestigationReport.Enabled = false;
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
            //lbMedicine.Visible = false;
        }

        private void btnAddChiefComplaintMaster_Click(object sender, EventArgs e)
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

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (lbSearchPatient.Items.Count > 0)
                    Fill_Patient_Information();
            }
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Fill_Patient_Information();
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            ViewAll_Patient("All");
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            Patient objForm = new Patient();
            objForm.ShowDialog(this);

            PatientId = objRL.PatientId;
            MainGridFlag = true;
            Fill_Patient_Information();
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

        private void btnAdvice_Click(object sender, EventArgs e)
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

        private void btnRegister_Click(object sender, EventArgs e)
        {
            objQL.OPDIPDFlag = "Opd";
            PatientDetails_Reports();
            IPD_Registration objForm = new IPD_Registration();
            objForm.ShowDialog(this);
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

        private void DeleteRecord()
        {
            objQL.TableId = TableID;
            objQL.SP_OPD_Delete();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ClearAll();
            this.Dispose();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
                    cmbType.Text = dataGridView1.Rows[e.RowIndex].Cells[38].Value.ToString();
                    txtAbortion.Text = dataGridView1.Rows[e.RowIndex].Cells[39].Value.ToString();
                    cmbTubectomy.Text = dataGridView1.Rows[e.RowIndex].Cells[40].Value.ToString();
                    FillGrid_ObstetricHistory();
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

        int TableIdBaby = 0;

        //private void FillGrid_ObstetricHistory()
        //{
        //    DataGridIndex = 0;
        //    dgvBaby.Rows.Clear();
        //    TempFlag = 0; TempFlagSet = false;
        //    OpdId = objQL.OPDId;
        //    if (OpdId == 0)
        //        objQL.SearchFlag = false;
        //    else
        //        objQL.SearchFlag = true;

        //    DataSet ds = new DataSet();
        //    objQL.OPDId = OpdId;
        //    ds = objQL.SP_obstetrichistory_Select();

        //    if (ds.Tables[0].Rows.Count > 0)
        //    {
        //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
        //            ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
        //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
        //            cmbMaritalStatus.Text = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
        //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
        //            txtYearsBack.Text = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());
        //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
        //            txtAbortion.Text = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
        //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
        //            txtLD.Text = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
        //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
        //            txtTubeckomy.Text = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());
        //        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["TempFlag"].ToString())))
        //            TempFlag = Convert.ToInt32(ds.Tables[0].Rows[0]["TempFlag"].ToString());

        //        if (TempFlag == 1)
        //            TempFlagSet = true;
        //        else
        //            TempFlagSet = false;

        //        if (ObstetricHistoryId == 0)
        //            objQL.SearchFlag = false;
        //        else
        //            objQL.SearchFlag = true;

        //        DataSet dsBaby = new DataSet();
        //        objQL.ObstetricHistoryId = ObstetricHistoryId;
        //        dsBaby = objQL.SP_ObstetricHistoryBaby_Select();

        //        dgvBaby.Rows.Clear();
        //        if (dsBaby.Tables[0].Rows.Count > 0)
        //        {
        //            for (int i = 0; i < dsBaby.Tables[0].Rows.Count; i++)
        //            {
        //                if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Id"].ToString())))
        //                    TableIdBaby = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Id"].ToString());
        //                if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
        //                    Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
        //                if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //                    Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
        //                if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
        //                    Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());

        //                dgvBaby.Rows.Add();
        //                dgvBaby.Rows[DataGridIndex].Cells[1].Value = TableIdBaby;
        //                dgvBaby.Rows[DataGridIndex].Cells[2].Value = Delivery.ToString();
        //                dgvBaby.Rows[DataGridIndex].Cells[3].Value = Baby.ToString();
        //                dgvBaby.Rows[DataGridIndex].Cells[4].Value = Age.ToString();
        //                dgvBaby.Rows[DataGridIndex].Cells[8].Value = "Delete";
        //                DataGridIndex++;
        //            }
        //            ClearGridItem();
        //            SetSrNo();
        //        }
        //    }
        //}

        private void FillGrid_ObstetricHistory()
        {
            DataGridIndex = 0;
            dgvBaby.Rows.Clear();
            Add_Rows_dgvBaby();

            DataSet ds = new DataSet();
            objQL.OPDId = OPDId;
            ds = objQL.SP_ObsHistory_Select();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
                    cmbMaritalStatus.Text = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
                    txtYearsBack.Text = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Delivery = string.Empty; Baby = string.Empty; AgeY = string.Empty; Abortion = string.Empty; LD = string.Empty; Tubeckomy = string.Empty;

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Id"].ToString())))
                        TableIdBaby = Convert.ToInt32(ds.Tables[0].Rows[i]["Id"].ToString());
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Delivery"].ToString())))
                    {
                        Delivery = Convert.ToString(ds.Tables[0].Rows[i]["Delivery"].ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Baby"].ToString())))
                            Baby = Convert.ToString(ds.Tables[0].Rows[i]["Baby"].ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Baby"].ToString())))
                            AgeY = Convert.ToString(ds.Tables[0].Rows[i]["Age"].ToString());
                        //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
                        //    Abortion = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
                        //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
                        //    LD = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
                        //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
                        //    Tubeckomy = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());

                        dgvBaby.Rows.Add();
                        dgvBaby.Rows[DataGridIndex].Cells["clmDelivery"].Value = Delivery;
                        dgvBaby.Rows[DataGridIndex].Cells["clmBaby"].Value = Baby;
                        dgvBaby.Rows[DataGridIndex].Cells["clmAge"].Value = AgeY.ToString();
                        //dgvBaby.Rows[DataGridIndex].Cells["clmHOAbortion"].Value = Abortion;
                        //dgvBaby.Rows[DataGridIndex].Cells["clmLD"].Value = LD;
                        //dgvBaby.Rows[DataGridIndex].Cells["clmTubectomy"].Value = Tubeckomy;
                        dgvBaby.Rows[DataGridIndex].Cells["clmDelete"].Value = "Delete";
                        DataGridIndex++;
                    }
                }
                ClearGridItem();
            }
            SetSrNo();
        }

        private void dgvBaby_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBaby.CurrentCell.ColumnIndex == 5)
            {
                DialogResult dr;
                dr = objRL.ReturnDialogResult_Delete();
                if (dr == DialogResult.Yes)
                {
                    dgvBaby.Rows.RemoveAt(e.RowIndex);
                    SetSrNo();
                }
            }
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

                  txtAbortion.Text=  objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"]));
                  cmbTubectomy.Text = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[0]["Tubectomy"]));
                    FillGrid_ObstetricHistory();
                    //Fill_Prescription_Grid_View();
                    btnBill.Enabled = true;
                    btnPayment.Enabled = true;
                    btnReport.Enabled = true;
                    btnPrescription.Enabled = true;
                    btnHistory.Enabled = true;
                    btnReport.Enabled = true;
                    btnInvestigationReport.Enabled = true;
                    btnRegister.Enabled = true;
                    //TableID = 0;
                    if (!Validation())
                    {
                        OPD_Report();
                    }
                    else
                    {
                        objRL.ShowMessage(17, 4);
                        return;
                    }
                }
            }
        }

        private void Add_Rows_dgvBaby()
        {
            for (int i = 0; i < 6; i++)
            {
                dgvBaby.Rows.Add();
                dgvBaby.Rows[i].Cells["clmDelete"].Value = "Delete";
            }
        }

        private void cmbMaritalStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbMaritalStatus.SelectedIndex > -1)
            {
                if (!GridClickFlag)
                {
                    dgvBaby.Rows.Clear();
                    Add_Rows_dgvBaby();
                    SetSrNo();
                }
            }
        }

        private void txtYearsBack_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtYearsBack);
        }

        private void dgvBaby_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Column1_KeyPress);
            int ColInd = dgvBaby.CurrentCell.ColumnIndex;
            // if (dataGridView1.CurrentCell.ColumnIndex == 0) //Desired Column
            if (ColInd == 4)
            {
                System.Windows.Forms.TextBox tb = e.Control as System.Windows.Forms.TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column1_KeyPress);
                }
            }
        }

        private void Column1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            if ((e.KeyChar == '.') && ((sender as System.Windows.Forms.TextBox).Text.IndexOf('.') > -1))
            {
                if ((sender as System.Windows.Forms.TextBox).Text != ".")
                {
                    e.Handled = true;
                }
            }
        }

        private void txtSearchCasePaperNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpLMP_ValueChanged(object sender, EventArgs e)
        {
            dtpEDD.Value = dtpLMP.Value.AddDays(270);
        }

        private void cbLMP_CheckedChanged(object sender, EventArgs e)
        {
            LMPView();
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
                dtpLMP.Value = DateTime.Now.Date;
                //dtpEDD.Value = DateTime.Now.Date;
                //LMPView();
                dtpEDD.Value = dtpLMP.Value.AddDays(270);
                dtpLMP.Focus();
            }
            else
            {
                LMPFlag = "No";
                //  txtLMPNote.Text = "";
                txtLMPNote.Enabled = true;
                dtpLMP.Enabled = false;
                dtpEDD.Enabled = false;
                dtpLMP.Value = DateTime.Now.Date;
                dtpEDD.Value = DateTime.Now.Date;
                txtLMPNote.Focus();
            }
        }
    }
}
