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
using SPApplication.OPD;

namespace SPApplication.IPD
{
    public partial class IPDNew : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int PatientId = 0, RowCount_Grid = 0, CurrentRowIndex = 0, TableId = 0;

        bool IDFlag = false, SearchFlag = false;
        string SearchBy = string.Empty;

        public IPDNew()
        {
            InitializeComponent();
             
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_IPDCASEPAPER);
            objDL.SetButtonDesign(btnReport, BusinessResources.BTN_REPORT);
            btnClear.Text = "NEW";
            objDL.SetButtonDesign(btnBill, "BILL");
            objDL.SetButtonDesign(btnPayment, "PAYMENT");

            //btnBill.BackColor = objDL.GetBackgroundColor();
            //btnBill.BackColor = objDL.GetForeColor();

            //btnPayment.BackColor = objDL.GetBackgroundColor();
            //btnPayment.BackColor = objDL.GetForeColor();
            
            objDL.SetPlusButtonDesign(btnAddProcedures);
            objDL.SetPlusButtonDesign(btnAddClinicalDiagnosis);
            objDL.SetPlusButtonDesign(btnAddTreatment);
            objDL.SetPlusButtonDesign(btnAddAdvice);
            
            dtpAdmitTime.Format = DateTimePickerFormat.Custom;
            dtpAdmitTime.CustomFormat = "hh:mm tt";

            dtpDischargeTime.Format = DateTimePickerFormat.Custom;
            dtpDischargeTime.CustomFormat = "hh:mm tt";

            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "hh:mm tt";

            ViewAll_Patient("All");
        }

        private void Get_IPD_No()
        {
            txtIpdId.Text = Convert.ToString(objRL.ReturnMaxID("ipd"));
        }
        private void ClearAll()
        {
            objEP.Clear();
            btnDelete.Enabled = false;
            btnReport.Enabled = false;
            btnBill.Enabled = false;
            btnPayment.Enabled = false;
            
            TableId = 0;

            dtpDate.Value = DateTime.Now.Date;
            dtpTime.Value = DateTime.Now;

            txtIpdId.Text = "";
            txtCasePaperNo.Text = "";
            PatientId = 0;
            txtPatientSearch.Text = "";
            txtSearchID.Text = "";
            rtbPatient.Text = "";

            dtpAdmitDate.Value = DateTime.Now.Date;
            dtpAdmitTime.Value = DateTime.Now;

            cmbWard.SelectedIndex = -1;
            txtProcedures.Text = "";
            txtDiagnosis.Text = "";
            txtTreatment.Text = "";
            txtAdvice.Text = "";
            cmbPatientStatus.SelectedIndex = -1;
            cmbReason.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            dtpDischargeDate.Value = DateTime.Now.Date;
            dtpDischargeTime.Value = DateTime.Now;
            txtRemarks.Text = "";
            lblTotalCount.Text = "";
            Get_IPD_No();
            ViewAll_Patient("All");
            txtCasePaperNo.Focus();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveDB();
        }

        private bool Validation()
        {
            objEP.Clear();

            if (txtIpdId.Text == "")
            {
                txtIpdId.Focus();
                objEP.SetError(txtIpdId, "Enter Ipd Id");
                return true;
            }
            else if (PatientId == 0)
            {
                lbSearchPatient.Focus();
                objEP.SetError(lbSearchPatient, "Select Patient");
                return true;
            }
            else if (cmbWard.SelectedIndex == -1)
            {
                cmbWard.Focus();
                objEP.SetError(cmbWard, "Select Ward");
                return true;
            }
            else if (txtDiagnosis.Text == "")
            {
                txtDiagnosis.Focus();
                objEP.SetError(txtDiagnosis, "Enter Diagnosis");
                return true;
            }
            else if (cmbPatientStatus.SelectedIndex == -1)
            {
                cmbPatientStatus.Focus();
                objEP.SetError(cmbPatientStatus, "Select Patient Type");
                return true;
            }
            else if (cmbReason.SelectedIndex == -1)
            {
                cmbReason.Focus();
                objEP.SetError(cmbReason, "Select Type");
                return true;
            }
            else if (cmbStatus.SelectedIndex == -1)
            {
                cmbStatus.Focus();
                objEP.SetError(cmbStatus, "Select  Status");
                return true;
            }
            else
                return false;
        }

        int DeleteFlag = 0;
        private void SaveDB()
        {
            if (!Validation())
            {
                objQL.TableId = TableId;
                objQL.CasePaperNo=txtCasePaperNo.Text;
                objQL.EntryDate = dtpDate.Value;
                objQL.EntryTime = dtpTime.Value;
                objQL.PatientId = PatientId;
                objQL.AdmitDate = dtpAdmitDate.Value;
                objQL.AdmitTime = dtpAdmitTime.Value;
                objQL.Ward = cmbWard.Text;
                objQL.Procedures = txtProcedures.Text;
                objQL.Diagnosis = txtDiagnosis.Text;
                objQL.Treatment = txtTreatment.Text;
                objQL.Advice = txtAdvice.Text;
                objQL.PatientStatus = cmbPatientStatus.Text;
                objQL.Reason = cmbReason.Text;
                objQL.Status = cmbStatus.Text;
                objQL.DischargeDate = dtpDischargeDate.Value;
                objQL.DischargeTime = dtpDischargeTime.Value;
                objQL.Remarks = txtRemarks.Text;
                objQL.DeleteFlag = DeleteFlag;

                if (objQL.SP_IPD_Insert_Update_Delete() > 0)
                {
                    if (TableId == 0)
                        TableId = Convert.ToInt32(objRL.ReturnMaxID_Fix("IPD"));
                    
                    if (TableId != 0)
                    {
                        btnBill.Enabled = true;
                        btnPayment.Enabled = true;
                        FillGrid();
                    }
                }
            }
            else
            {
                objRL.ShowMessage(11, 4);
                return;
            }
        }
        
        bool PatientSearch = false;
        int Admit_Count = 0, Discharge_Count = 0;

        string MainQuery = string.Empty, WhereClause = string.Empty, OrderByClause = string.Empty;
        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objQL.SearchText = "";
            objQL.SearchFlag = false;

            objQL.PatientId = PatientId;

            if (txtSearchPatientGrid.Text != "" && SearchFlag)
                WhereClause = " and P.PatientName like '%" + txtSearchPatientGrid.Text + "%'";

            if (PatientSearch && objQL.PatientId != 0)
                WhereClause += " and I.PatientId=" + objQL.PatientId + "";

            OrderByClause = " Order by I.AdmitDate desc";

            MainQuery = "Select "+
					"I.Id as 'IPD No.',"+
                    "I.IPDCasePaperNo as 'IPD Case Paper No', " +
                    "I.EntryDate as 'Date'," +
                    "DATE_FORMAT(I.EntryTime, '%r') as 'Time'," +
                    "I.PatientId, "+
                    "P.PatientName as 'Patient Name',"+
                    "P.Address as 'Address',"+
					"P.MobileNumber as 'Mobile No',"+
                    "P.EmailId as 'Email Id', "+
                    "P.Sex, "+
                    "P.DOB, "+
                    "P.Age,"+
                    "I.AdmitDate, "+
                    "DATE_FORMAT(I.AdmitTime, '%r') as 'Admit Time'," +
                    "I.Ward,"+
                    "I.Procedures, "+
                    "I.Diagnosis, "+
                    "I.Treatment, "+
                    "I.Advice, "+
					"I.PatientStatus, "+
					"I.Reason, "+
					"I.Status, "+
					"I.DischargeDate, "+
                    "DATE_FORMAT(I.DischargeTime, '%r') as 'Discharge Time'," +
					"I.Remarks "+
                    " from  "+
                    " IPD I inner join   "+
                    " Patient P on P.Id=I.PatientId "+
		            " where "+
                    "I.CancelTag=0 and "+
                    "P.CancelTag = 0 ";

            objBL.Query = MainQuery + WhereClause + OrderByClause;
            ds = objBL.ReturnDataSet();

            //ds = objQL.SP_IPD_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total Patient-" + ds.Tables[0].Rows.Count;
                dataGridView1.DataSource = ds.Tables[0];

                //0 "I.IpdId as 'IPD No.'," +
                //1 "I.IPDCasePaperNo as 'IPD Case Paper No', " +
                //2 "I.EntryDate," +
                //3 "I.EntryTime, " +
                //4 "I.PatientId, " +
                //5 "P.PatientName as 'Patient Name'," +
                //6 "P.Address as 'Address''," +
                //7 "P.MobileNumber as 'Mobile No'," +
                //8 "P.EmailId as 'Email Id', " +
                //9 "P.Sex, " +
                //10 "P.DOB, " +
                //11 "P.Age," +
                //12 "I.AdmitDate, " +
                //13 "I.AdmitTime, " +
                //14 "I.Ward," +
                //15 "I.Procedures, " +
                //16 "I.Diagnosis, " +
                //17 "I.Treatment, " +
                //18 "I.Advice, " +
                //19 "I.PatientStatus, " +
                //20 "I.Reason, " +
                //21 "I.Status, " +
                //22 "I.DischargeDate, " +
                //23 "I.DischargeTime, " +
                //24 "I.Remarks " +

                dataGridView1.Columns[8].Visible = false;
                dataGridView1.Columns[10].Visible = false;
                dataGridView1.Columns[4].Visible = false;
                dataGridView1.Columns[0].Width = 40;
                dataGridView1.Columns[1].Width = 80;
                dataGridView1.Columns[2].Width = 80;
                dataGridView1.Columns[3].Width = 80;
                dataGridView1.Columns[4].Width = 100;
                dataGridView1.Columns[5].Width = 200;
                dataGridView1.Columns[6].Width = 100;
                dataGridView1.Columns[7].Width = 120;
                dataGridView1.Columns[8].Width = 120;
                dataGridView1.Columns[8].Width = 120;
                dataGridView1.Columns[9].Width = 60;
                dataGridView1.Columns[10].Width = 120;
                dataGridView1.Columns[11].Width = 30;
                dataGridView1.Columns[12].Width = 80;
                dataGridView1.Columns[13].Width = 80;
                dataGridView1.Columns[14].Width = 50;
                dataGridView1.Columns[21].Width = 80;
                dataGridView1.Columns[22].Width = 80;
                dataGridView1.Columns[23].Width = 80;
                dataGridView1.Columns[24].Width = 80;
                string Status = string.Empty;
                
                Admit_Count = 0; Discharge_Count = 0;

                foreach (DataGridViewRow Myrow in dataGridView1.Rows)
                {
                    Status = string.Empty;
                    //Here 2 cell is target value and 1 cell is Volume

                    if (!string.IsNullOrEmpty(Convert.ToString(Myrow.Cells[21].Value)))
                        Status = Convert.ToString(Myrow.Cells[21].Value);

                    if (Status == "Admit")
                    {
                        Admit_Count++;
                        Myrow.DefaultCellStyle.BackColor = Color.Yellow; 
                    }
                    else if (Status == "Discharge")
                    {
                        Discharge_Count++;
                        Myrow.DefaultCellStyle.BackColor = Color.Lime;
                    }
                    else
                    {
                        //string hex = BusinessResources.BACKGROUND_COLOUR;
                        //Color _color = System.Drawing.ColorTranslator.FromHtml(hex);
                        //Myrow.DefaultCellStyle.BackColor = _color;
                    }
                }
                lblAdmit.Text = "Admit-"+ Admit_Count.ToString();
                lblDischarge.Text = "Discharge-" + Discharge_Count.ToString();
                dataGridView1.ClearSelection();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            TableId = 0;
            dataGridView1.DataSource = null;
            cmbStatus.SelectedIndex = -1;
            PatientId = 0;
            rtbPatient.Text = "";
            txtCasePaperNo.Text = "";
            PatientSearch=false;
            FillGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteFlag = 1;
            SaveDB();
        }

        private void Report()
        {
            if (!Validation())
            {

            }
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            objQL.DateOfAdmission = dtpAdmitDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " Time-" + dtpAdmitTime.Value.ToShortTimeString();
            objQL.DateOfDischarge = dtpDischargeDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " Time-" + dtpDischargeTime.Value.ToShortTimeString();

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
        private void btnPayment_Click(object sender, EventArgs e)
        {
            objQL.BillType = "Ipd";
            PatientDetails_Reports();
            Payment objForm = new Payment();
            objForm.ShowDialog(this);
        }

        bool MainGridFlag = false;

        private void IPDNew_Load(object sender, EventArgs e)
        {
            ClearAll();
            FillGrid();

            if (objQL.PatientId != 0)
            {
                PatientId = objQL.PatientId;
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
                rtbPatient.Text = "";
                DataSet ds = new DataSet();
                objQL.PatientId = PatientId;
                objQL.Set_Patient_ReachTextBox_ByPatientId(rtbPatient, PatientId);
                lbSearchPatient.Visible = false;
                PatientName = objQL.PatientName.ToString(); // ds.Tables[0].Rows[0]["PatientName"].ToString();
                btnReport.Enabled = true;
                 
                if (objQL.OPDIPDFlag == "Opd")
                    gbPatientDetails.Enabled = false;
                else
                    gbPatientDetails.Enabled = true;

                SearchFlag = false;
                PatientSearch = true;
                FillGrid();
            }
        }

        private void txtSearchPatientGrid_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchPatientGrid.Text != "")
            {
                SearchFlag = true;
                PatientSearch = false;
                FillGrid();
            }
        }

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Call_Patient_Details();
                }
            }
        }

        private void Call_Patient_Details()
        {
            if (lbSearchPatient.Items.Count > 0)
            {
                PatientId = Convert.ToInt32(lbSearchPatient.SelectedValue);
                Fill_Patient_Details();
            }
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            Call_Patient_Details();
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

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            Patient objForm = new Patient();
            objForm.ShowDialog(this);

            PatientId = objRL.PatientId;
            Fill_Patient_Information();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if(!Validation())
            {
                objQL.DateOfAdmission = dtpAdmitDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) +" Time-"+dtpAdmitTime.Value.ToShortTimeString();
                objQL.DateOfDischarge = dtpDischargeDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " Time-" + dtpDischargeTime.Value.ToShortTimeString();
                IPD_Report();
            }
        }

        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        int RowCount = 0;
        bool BorderFlag = false, MH_Value = false;
        string PDFReport = string.Empty;
        bool CellFlag = false, boldflag = false, AlignFlag=false; int AFlag = 0;
        private void IPD_Report()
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
                objRL.Form_ExcelFileName = "IPDInvestigation.xlsx";

                objRL.Form_ReportFileName = "IPD Report-" + objQL.PatientId + "-";
                objRL.Form_DestinationReportFilePath = "\\IPD Report\\" + objQL.PatientId + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objRL.Get_User_Details();
                string ReportType = string.Empty;

                 
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
                    myExcelWorksheet.get_Range("B3", misValue).Formula = objQL.PatientName;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.Address)))
                    myExcelWorksheet.get_Range("B4", misValue).Formula = objQL.Address;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.MobileNo)))
                    myExcelWorksheet.get_Range("B5", misValue).Formula = objQL.MobileNo;

                myExcelWorksheet.get_Range("B6", misValue).Formula = objQL.PatientId;
                myExcelWorksheet.get_Range("E5", misValue).Formula = objQL.IpdId;

                if (!string.IsNullOrEmpty(Convert.ToString(objQL.Sex)))
                    myExcelWorksheet.get_Range("E6", misValue).Formula = objQL.Sex;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.Age)))
                    myExcelWorksheet.get_Range("E7", misValue).Formula = objQL.Age;

                myExcelWorksheet.get_Range("B7", misValue).Formula = txtCasePaperNo.Text;
                myExcelWorksheet.get_Range("B8", misValue).Formula = objRL.DoctorName_RL.ToString();
                myExcelWorksheet.get_Range("H8", misValue).Formula = objRL.RegNo_RL.ToString();

                myExcelWorksheet.get_Range("H3", misValue).Formula = dtpDate.Value.ToString("dd/MMM/yyyy");
                myExcelWorksheet.get_Range("H4", misValue).Formula = dtpAdmitDate.Value.ToString("dd/MMM/yyyy");
                myExcelWorksheet.get_Range("H5", misValue).Formula = dtpAdmitTime.Value.ToString("hh:mm tt");
                myExcelWorksheet.get_Range("H6", misValue).Formula = dtpDischargeDate.Value.ToString("dd/MMM/yyyy");
                myExcelWorksheet.get_Range("H7", misValue).Formula = dtpDischargeTime.Value.ToString("hh:mm tt");

                myExcelWorksheet.get_Range("B9", misValue).Formula = cmbPatientStatus.Text;
                myExcelWorksheet.get_Range("E9", misValue).Formula = cmbReason.Text;
                myExcelWorksheet.get_Range("H9", misValue).Formula = cmbStatus.Text;

                RowCount = 10;
                if (!string.IsNullOrEmpty(Convert.ToString(txtProcedures.Text)))
                {
                    MH_Value = true;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Procedures:  ");
                    Fill_Merge_Cell("B", "H", misValue, myExcelWorksheet, txtProcedures.Text);
                    RowCount++;
                }
                //    myExcelWorksheet.get_Range("A7", misValue).Formula = "Complaints:  " + txtComplaint.Text;
                if (!string.IsNullOrEmpty(Convert.ToString(txtDiagnosis.Text)))
                {
                    MH_Value = true;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Diagnosis:  ");
                    Fill_Merge_Cell("B", "H", misValue, myExcelWorksheet, txtDiagnosis.Text);
                    RowCount++;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtTreatment.Text)))
                {
                    MH_Value = true;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Treatment:  ");
                    Fill_Merge_Cell("B", "H", misValue, myExcelWorksheet, txtTreatment.Text);
                    RowCount++;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(txtAdvice.Text)))
                {
                    MH_Value = true;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Advice:  ");
                    Fill_Merge_Cell("B", "H", misValue, myExcelWorksheet, txtAdvice.Text);
                    RowCount++;
                }
                  
                //myExcelWorksheet.get_Range("E46", misValue).Formula = "Follow up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                myExcelWorkbook.Save();

                ////PDF Patch
                PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                const int xlQualityStandard = 0;
                myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                //objRL.ShowMessage(22, 1);
                System.Diagnostics.Process.Start(PDFReport);

                //if (!string.IsNullOrEmpty(EmailId) && cbEmail.Checked)
                //{
                //    objRL.EmailId_RL = EmailId;
                //    objRL.Subject_RL = "OPD Report Patient Name- " + objQL.PatientName + "";
                //    //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                //    string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of prescription file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

                //    objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                //    objRL.FilePath_RL = PDFReport;
                //    objRL.SendEMail();
                //}

                myExcelApp.Quit();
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

        DateTime dtT;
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
                    btnReport.Enabled = true;
                    btnBill.Enabled = true;
                    btnPayment.Enabled = true;

                    TableId = 0;
                    //0 "I.IpdId as 'IPD No.'," +
                    //1 "I.IPDCasePaperNo as 'IPD Case Paper No', " +
                    //2 "I.EntryDate," +
                    //3 "I.EntryTime, " +
                    //4 "I.PatientId, " +
                    //5 "P.PatientName as 'Patient Name'," +
                    //6 "P.Address as 'Address''," +
                    //7 "P.MobileNumber as 'Mobile No'," +
                    //8 "P.EmailId as 'Email Id', " +
                    //9 "P.Sex, " +
                    //10 "P.DOB, " +
                    //11 "P.Age," +
                    //12 "I.AdmitDate, " +
                    //13 "I.AdmitTime, " +
                    //14 "I.Ward," +
                    //15 "I.Procedures, " +
                    //16 "I.Diagnosis, " +
                    //17 "I.Treatment, " +
                    //18 "I.Advice, " +
                    //19 "I.PatientStatus, " +
                    //20 "I.Reason, " +
                    //21 "I.Status, " +
                    //22 "I.DischargeDate, " +
                    //23 "I.DischargeTime, " +
                    //24 "I.Remarks " +

                    MainGridFlag = true;
                    TableId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    txtIpdId.Text = TableId.ToString();
                    objQL.IpdId = TableId;

                    txtCasePaperNo.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[1].Value));
                    dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[2].Value);

                    //TimeSpan time = TimeSpan.Parse(dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString());
                    //DateTime dateTimeToSet = DateTime.Now.Date.Add(time);

                    ////dtT = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[3].Value);
                    //dtpTime.Value = dateTimeToSet; // dateTimePicker1.Value.Date.Add(time.TimeOfDay);

                    dtpTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[3].Value);

                    PatientId = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[4].Value)));
                    Fill_Patient_Information();

                    dtpAdmitDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[12].Value);

                    //TimeSpan time2 = TimeSpan.Parse(dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString());
                    //DateTime dateTimeToSet2 = DateTime.Now.Date.Add(time2);
                    //dtpAdmitTime.Value = dateTimeToSet2;

                    dtpAdmitTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[13].Value);

                    cmbWard.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[14].Value));
                    txtProcedures.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[15].Value));
                    txtDiagnosis.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[16].Value));
                    txtTreatment.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[17].Value));
                    txtAdvice.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[18].Value));
                    cmbPatientStatus.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[19].Value));
                    cmbReason.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[20].Value));
                    cmbStatus.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[21].Value));
                    dtpDischargeDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[22].Value);

                    //TimeSpan time1 = TimeSpan.Parse(dataGridView1.Rows[e.RowIndex].Cells[23].Value.ToString());
                    //DateTime dateTimeToSet1 = DateTime.Now.Date.Add(time1);
                    //dtpDischargeTime.Value = dateTimeToSet1;

                    //dtT = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[23].Value);
                    //dtpDischargeTime.Value = dateTimePicker1.Value.Date.Add(dtT.TimeOfDay);
                    dtpDischargeTime.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[23].Value);
                    txtRemarks.Text = objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[24].Value));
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

        private void Fill_Patient_Information()
        {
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

        }
    }
}
