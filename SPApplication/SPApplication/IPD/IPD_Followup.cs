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
    public partial class IPD_Followup : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();
        int TableId = 0, Result = 0, FollowUpId = 0, IpdId = 0, PatientId = 0;

        int RowCount_Grid = 0, CurrentRowIndex = 0, MedicineId = 0, IsEnglish = 0;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public IPD_Followup()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_IPDFOLLOWUP + " : " + objQL.PatientName);
            IpdId = objQL.IpdId;
            objDL.SetButtonDesign_SmallSize(btnAddGrid, BusinessResources.BTN_ADD);
            objDL.SetButtonDesign_SmallSize(btnClearGrid, BusinessResources.BTN_CLEAR);
            objDL.SetPlusButtonDesign(btnAddClinicalDiagnosis);
            objDL.SetPlusButtonDesign(btnAdvice);
            objDL.SetPlusButtonDesign(btnAddRemarks);
            objDL.SetPlusButtonDesign(btnAddMedicine);
            objDL.SetButtonDesign(btnPrescription, BusinessResources.BTN_RX);
            objDL.SetButtonDesign(btnReport, BusinessResources.BTN_REPORT);
        }

        private void PhysicalExamination_Load(object sender, EventArgs e)
        {
            Fill_ByDefault_Value_TextBox();
            FillGrid();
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

        private void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objQL.SearchText = "";
            objQL.SearchFlag = false;
            //  IpdId = objQL.IpdId;
            objQL.IpdId = IpdId;

            ds = objQL.SP_IPD_FollowUp_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                //	0	Id,
                //1 EntryDate as 'Date',
                //2 EntryTime as 'Time',
                //3 IpdId,
                //4 PatientId,
                //	5	O.Weight,
                //	6	O.BP,
                //	7	O.Pulse,
                //	8	O.GE,
                //	9	O.RS",
                //	10	O.Temperature,
                //	11	O.SPO2,
                //	12	O.CVS,
                //	13	O.PA,
                //	14	O.Uterus,
                //	15	O.PS,
                //16  O.PV,
                //	17	O.Diagnosis,
                //	18	O.Advice,
                //	19	O.Remarks,
                //	20	O.FollowupDate as "Followup Date" 

                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[3].Visible = false;
                dataGridView1.Columns[4].Visible = false;

                dataGridView1.Columns[1].Width = 100;
                dataGridView1.Columns[2].Width = 100;
                dataGridView1.Columns[5].Width = 80;
                dataGridView1.Columns[6].Width = 100;
                dataGridView1.Columns[7].Width = 100;
                dataGridView1.Columns[8].Width = 150;
                dataGridView1.Columns[9].Width = 150;
                dataGridView1.Columns[10].Width = 100;
                dataGridView1.Columns[11].Width = 100;
                dataGridView1.Columns[12].Width = 150;
                dataGridView1.Columns[13].Width = 150;
                dataGridView1.Columns[14].Width = 150;
                dataGridView1.Columns[15].Width = 150;
                dataGridView1.Columns[16].Width = 150;
                dataGridView1.Columns[17].Width = 100;
                dataGridView1.Columns[18].Width = 100;
                dataGridView1.Columns[19].Width = 100;
                dataGridView1.Columns[20].Width = 150;

                lblTotalCount.Text = "Total-" + dataGridView1.Rows.Count.ToString();
                dataGridView1.DefaultCellStyle.SelectionBackColor = objDL.GetBackgroundColor();
                btnReport.Enabled = true;
            }
        }

        private void ClearAll()
        {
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
            txtPV.Text = "";
            txtDiagnosis.Text = "";
            txtAdvice.Text = "";
            txtRemarks.Text = "";
            dtpFollowupDate.Value = DateTime.Now.Date;
            Fill_ByDefault_Value_TextBox();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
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

        private void ClearMedicine()
        {
            //rtbTreatment.Text = "";
            lbMedicine.Visible = false;
        }


        private bool Validation()
        {
            bool ReturnValue = false;

            if (txtWeight.Text != "")
                ReturnValue = true;
            else if (txtBP.Text != "")
                ReturnValue = true;
            else if (txtPulse.Text != "")
                ReturnValue = true;
            else if (txtGE.Text != "")
                ReturnValue = true;
            else if (txtRS.Text != "")
                ReturnValue = true;
            else if (txtTemp.Text != "")
                ReturnValue = true;
            else if (txtSPO2.Text != "")
                ReturnValue = true;
            else if (txtCVS.Text != "")
                ReturnValue = true;
            else if (txtPA.Text != "")
                ReturnValue = true;
            else if (txtUterus.Text != "")
                ReturnValue = true;
            else if (txtPS.Text != "")
                ReturnValue = true;
            else if (txtPV.Text != "")
                ReturnValue = true;
            else if (txtDiagnosis.Text != "")
                ReturnValue = true;
            else if (txtAdvice.Text != "")
                ReturnValue = true;
            else if (txtRemarks.Text != "")
                ReturnValue = true;
            else if (dgvMedicine.Rows.Count > 0)
                ReturnValue = true;
            else
                ReturnValue = false;

            return ReturnValue;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Validation())
            {
                objQL.TableId = TableId;
                objQL.IpdId = IpdId;
                //objQL.PatientId = PatientId;
                objQL.EntryDate = dtpDate.Value;
                objQL.EntryTime = Convert.ToDateTime(dtpTime.Value.ToShortTimeString());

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
                if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
                    objQL.Advice = txtAdvice.Text.ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(txtRemarks.Text)))
                    objQL.Remarks = txtRemarks.Text.ToString();
                if (!string.IsNullOrEmpty(Convert.ToString(dtpFollowupDate.Text)))
                    objQL.FollowupDate = dtpFollowupDate.Value;

                Result = objQL.SP_IPD_FollowUp_Save();

                if (Result > 0)
                {
                    if (TableId == 0)
                    {
                        FollowUpId = objRL.ReturnMaxID_Fix("ipd_followup");
                        // TableID = OPDId;
                    }
                    else
                    {
                        FollowUpId = TableId;
                        objQL.FollowUpId = FollowUpId;
                        objQL.SP_FollowUpMedicine_Delete_By_FollowUpId();
                    }

                    if (TableId == 0)
                    {
                        for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                        {
                            if (dgvMedicine.Rows[i].Cells["clmMedicineId"].Value != null && dgvMedicine.Rows[i].Cells["clmDrugSchedule"].Value != null && dgvMedicine.Rows[i].Cells["clmRemark"].Value != null && dgvMedicine.Rows[i].Cells["clmDuration"].Value != null && dgvMedicine.Rows[i].Cells["clmQty"].Value != null)
                            {
                                objQL.FollowUpId = FollowUpId;
                                objQL.MedicineId = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmMedicineId"].Value)));
                                objQL.DrugSchedule = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDrugSchedule"].Value));
                                objQL.Remark = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmRemark"].Value));
                                objQL.Duration = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDuration"].Value));
                                objQL.Qty = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmQty"].Value));
                                Result = objQL.SP_FollowUpMedicine_Save();
                            }
                        }
                    }
                    ClearAll();
                    FillGrid();

                    if(dgvMedicine.Rows.Count >0)
                        btnPrescription.Enabled = true;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = objRL.Delete_Record_Show_Message();

            if (dr == DialogResult.Yes)
            {
                objQL.TableId = TableID;
                objQL.SP_IPD_FollowUp_Delete();
                FillGrid();
                objRL.ShowMessage(9, 1);
            }
            else
                ClearAll();
        }

        private void Clear_Medicine()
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

        static int RowIndexStatic;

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

        protected void ClearMedicineSave()
        {
            Clear_Medicine();
            txtMedicineSearch.Text = "";
            txtMedicineSearch.Focus();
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

        private void lbMedicine_Click(object sender, EventArgs e)
        {
            Call_Medicine_Details();
            cmbDrugSchedule.Focus();
        }

        private void lbMedicine_KeyDown(object sender, KeyEventArgs e)
        {
            Call_Medicine_Details();
            cmbDrugSchedule.Focus();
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

        private void btnClearGrid_Click(object sender, EventArgs e)
        {
            Clear_Medicine();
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

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                PatientDetails_Reports();
                Prescription_Report();
            }
        }

        private void PatientDetails_Reports()
        {
            objRL.PatientId = PatientId;
            objQL.IpdId = IpdId;
            //objQL.PatientName = txtPatientName.Text;
            //objQL.Sex = txtMFAge.Text;
            //objQL.MobileNo = txtMobileNumber.Text;
            //objQL.Address = txtAddress.Text;

        }

        int TableID = 0, RowCount = 0, TokenNumber = 0, AppointmentId = 0, OPDId = 0, AFlag = 0;
        bool BorderFlag = false;
        string PDFReport = string.Empty;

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

                    objRL.Form_ReportFileName = "Prescription-" + objQL.IpdId + "-";
                    objRL.Form_DestinationReportFilePath = "\\Prescription\\" + objQL.IpdId + "\\";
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
                    myExcelWorksheet.get_Range("G4", misValue).Formula = "IPD No";
                    myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.IpdId;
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

                    //  //if (!string.IsNullOrEmpty(EmailId) && cbEmail.Checked)
                    //  //{
                    //      objRL.EmailId_RL = EmailId;
                    //      objRL.Subject_RL = "Prescription Patient Name- " + objQL.PatientName + "";
                    //      //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                    //      string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of prescription file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

                    //      objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                    //      objRL.FilePath_RL = PDFReport;
                    //      objRL.SendEMail();
                    ////  }

                    myExcelApp.Quit();
                }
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


        bool CellFlag = false, boldflag = false, AlignFlag = false, MH_Value = false;
        string EmailId = string.Empty;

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

            //AlingRange = Microsoft.Office.Interop.Excel.XlHAlign.;

            if (BorderFlag)
                DrawBorder(AlingRange2);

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

        private void cbPrescription_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPrescription.Checked)
                IsEnglish = 1;
            else
                IsEnglish = 0;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RowCount_Grid = dataGridView1.Rows.Count;
                CurrentRowIndex = dataGridView1.CurrentRow.Index;

                if (RowCount_Grid >= 0 && CurrentRowIndex >= 0)
                {
                    ClearAll();
                    btnDelete.Enabled = true;
                    btnPrescription.Enabled = true;
                    TableID = 0;

                    //	0	Id,
                    //1 EntryDate as 'Date',
                    //2 EntryTime as 'Time',
                    //3 IpdId,
                    //4 PatientId,
                    //	5	O.Weight,
                    //	6	O.BP,
                    //	7	O.Pulse,
                    //	8	O.GE,
                    //	9	O.RS",
                    //	10	O.Temperature,
                    //	11	O.SPO2,
                    //	12	O.CVS,
                    //	13	O.PA,
                    //	14	O.Uterus,
                    //	15	O.PS,
                    //16  O.PV,
                    //	17	O.Diagnosis,
                    //	18	O.Advice,
                    //	19	O.Remarks,
                    //	20	O.FollowupDate as "Followup Date" 


                    TableID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    FollowUpId = TableID;
                    dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value);
                    dtpTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[2].Value);
                    IpdId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[3].Value);
                    PatientId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[4].Value);
                    txtWeight.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                    txtBP.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                    txtPulse.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
                    txtGE.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                    txtRS.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
                    txtTemp.Text = dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
                    txtSPO2.Text = dataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
                    txtCVS.Text = dataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
                    txtPA.Text = dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();
                    txtUterus.Text = dataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
                    txtPS.Text = dataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
                    txtPV.Text = dataGridView1.Rows[e.RowIndex].Cells[16].Value.ToString();
                    txtDiagnosis.Text = dataGridView1.Rows[e.RowIndex].Cells[17].Value.ToString();
                    txtAdvice.Text = dataGridView1.Rows[e.RowIndex].Cells[18].Value.ToString();
                    txtRemarks.Text = dataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString();
                    dtpFollowupDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[20].Value);
                    Fill_Prescription_Grid_View();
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

        bool SaveUpdateFlag = true;
        protected void Fill_Prescription_Grid_View()
        {
            dgvMedicine.Rows.Clear(); RowIndexStatic = 0;
            DataSet ds = new DataSet();
            objQL.FollowUpId = FollowUpId;
            ds = objQL.SP_FollowUpMedicine_Select_By_FollowUpId();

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

        string PhysicalExamination_View = string.Empty;
        string Dignosis_R = string.Empty;
        string Advice_R = string.Empty;
        string Remarks_R = string.Empty;

        private void FollowUpReport()
        {
            using (new CursorWait())
            {
                DataSet ds = new DataSet();
                objQL.SearchText = "";
                objQL.SearchFlag = false;
                //  IpdId = objQL.IpdId;
                objQL.IpdId = IpdId;

                ds = objQL.SP_IPD_FollowUp_FillGrid();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    objQL.SP_ClinicInformation_Select_Report();

                    RowCount = 8;
                    BorderFlag = true;
                    RedundancyLogics.AdmitDate = DateTime.Now.Date;

                    object misValue = System.Reflection.Missing.Value;
                    myExcelApp = new Excel.Application();
                    myExcelWorkbooks = myExcelApp.Workbooks;

                    objRL.ClearExcelPath();
                    objRL.isPDF = true;

                    objRL.Form_ExcelFileName = "FollowupReport.xlsx";
                    objRL.Form_ReportFileName = "Followup Report-" + objQL.IpdId + "-";
                    objRL.Form_DestinationReportFilePath = "\\Followup Report\\" + objQL.IpdId + "\\";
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

                    myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName;
                    myExcelWorksheet.get_Range("A2", misValue).Formula = "IPD Follow up Report";

                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
                        myExcelWorksheet.get_Range("B3", misValue).Formula = objQL.PatientName;
                    
                    string ConcatAge = string.Empty;
                    ConcatAge = "Sex: " + objQL.Sex;
                    myExcelWorksheet.get_Range("A4", misValue).Formula = ConcatAge.ToString();

                    ConcatAge = "Age: " + objQL.Age +"  DOB: " + objQL.DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    myExcelWorksheet.get_Range("B4", misValue).Formula = ConcatAge.ToString();

                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.Address)))
                        myExcelWorksheet.get_Range("B5", misValue).Formula = objQL.Address;
                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.MobileNo)))
                        myExcelWorksheet.get_Range("B6", misValue).Formula = objQL.MobileNo;

                    myExcelWorksheet.get_Range("B7", misValue).Formula = objRL.DoctorName_RL.ToString();
                    
                    
                    //if (!string.IsNullOrEmpty(Convert.ToString(objQL.Sex))) 
                    //    myExcelWorksheet.get_Range("C5", misValue).Formula = "Sex: " + objQL.Sex;
                    //if (!string.IsNullOrEmpty(Convert.ToString(objQL.Age)))
                    //    myExcelWorksheet.get_Range("D5", misValue).Formula = "Age: " + objQL.Age;
                    //if (!string.IsNullOrEmpty(Convert.ToString(objQL.DOB)))
                    //    myExcelWorksheet.get_Range("D3", misValue).Formula = "DOB: " + objQL.DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    myExcelWorksheet.get_Range("E3", misValue).Formula = "Date- " + dtpDate.Value.ToString("dd/MMM/yyyy");
                    myExcelWorksheet.get_Range("E4", misValue).Formula = "IPD No.- " + objQL.IpdId; ;
                    myExcelWorksheet.get_Range("E5", misValue).Formula = "Patient No.:-" + objQL.PatientId;
                    myExcelWorksheet.get_Range("E6", misValue).Formula = "Doctor Reg. No-" + objRL.RegNo_RL;

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        BorderFlag = true;
                        PhysicalExamination_View = string.Empty;
                        Dignosis_R = string.Empty;
                        Advice_R = string.Empty;
                        Remarks_R = string.Empty;

                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Date"])) != "")
                        {
                            AFlag = 1;
                            DateTime dt= Convert.ToDateTime(ds.Tables[0].Rows[i]["Date"]);
                            DateTime dtTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["Time"]);

                            string Concat = dt.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) +  "    "+dtTime.ToShortTimeString().ToString();

                            Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, Concat.ToString());
                        }
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["BP"])) != "")
                            PhysicalExamination_View = "BP: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["BP"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Pulse"])) != "")
                            PhysicalExamination_View += "\n Pulse: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Pulse"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["GE"])) != "")
                            PhysicalExamination_View += "\n G.C.: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["GE"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["RS"])) != "")
                            PhysicalExamination_View += "\n RS: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["RS"]));
                        //if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Temperature"])) != "")
                        //    PhysicalExamination_View += "\n Temperature: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Temperature"]));
                        //if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["SPO2"])) != "")
                        //    PhysicalExamination_View += "\n SPO2: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["SPO2"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["CVS"])) != "")
                            PhysicalExamination_View += "\n CVS: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["CVS"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PA"])) != "")
                            PhysicalExamination_View += "\n PA: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PA"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Uterus"])) != "")
                            PhysicalExamination_View += "\n Uterus: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Uterus"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PS"])) != "")
                            PhysicalExamination_View += "\n PS: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PS"]));
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PV"])) != "")
                            PhysicalExamination_View += "\n PV: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PV"]));

                        if (objRL.CheckNullReturnString(Convert.ToString(PhysicalExamination_View)) != "")
                        {
                            AFlag = 0;
                            Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, PhysicalExamination_View.ToString());
                        }
                        //if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Diagnosis"])) != "")
                        //{
                        //    Dignosis_R = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Diagnosis"]));
                        //    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, Dignosis_R.ToString());
                        //}
                        if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Advice"])) != "")
                        {
                            AFlag = 0;
                            Advice_R =  objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Advice"]));
                            Fill_Merge_Cell("C", "E", misValue, myExcelWorksheet, Advice_R.ToString());
                        }
                        //if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Remarks"])) != "")
                        //{
                        //    Remarks_R =  objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Remarks"]));
                        //    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, Remarks_R.ToString());
                        //}
                        RowCount++;
                    }

                    myExcelWorkbook.Save();

                    ////PDF Patch
                    PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    //objRL.ShowMessage(22, 1);
                    System.Diagnostics.Process.Start(PDFReport);

                    //  //if (!string.IsNullOrEmpty(EmailId) && cbEmail.Checked)
                    //  //{
                    //      objRL.EmailId_RL = EmailId;
                    //      objRL.Subject_RL = "Prescription Patient Name- " + objQL.PatientName + "";
                    //      //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                    //      string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of prescription file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

                    //      objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                    //      objRL.FilePath_RL = PDFReport;
                    //      objRL.SendEMail();
                    ////  }

                    myExcelApp.Quit();
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            FollowUpReport();
        }
    }
}
