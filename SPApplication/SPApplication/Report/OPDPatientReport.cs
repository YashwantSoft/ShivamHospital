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

namespace SPApplication.Report
{
    public partial class OPDPatientReport : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();
        int PatientId = 0, TableId = 0;

        Excel.Application myExcelApp;   
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        static int RowIndexStatic;
        bool FlagDelete = false, ReturnFlag = false, MH_Value = false, FlagExist = false, AlignFlag = false, CellFlag = false, BorderFlag = false, boldflag = false, GridClickFlag = false, SaveUpdateFlag = false;
        int TableID = 0, RowCount = 0, RowCount_Grid = 0, CurrentRowIndex = 0, MedicineId = 0, TokenNumber = 0, AppointmentId = 0, OPDId = 0, Result = 0, IsEnglish = 0, AFlag = 0;
        string TokenPatientName = string.Empty, PatientName = string.Empty, DoctorName = string.Empty, MobileNumber = string.Empty, ScheduleM = string.Empty, ScheduleA = string.Empty, ScheduleN = string.Empty, qty = string.Empty, Timmings = string.Empty, ConcatAll = string.Empty, Medicine_Concat = string.Empty, EmailId = string.Empty, Pulse = string.Empty, PDFReport = string.Empty, Cell = string.Empty, EnglishMarathi = string.Empty, MedicineName_R = string.Empty, Compositions_R = string.Empty, MedicineType_R = string.Empty, Dose_R = string.Empty, Qty_R = string.Empty, Meal_R = string.Empty, Schedule_R = string.Empty, Address = string.Empty, MFAge = string.Empty;
        double Balance = 0;

        public OPDPatientReport()
        {
            InitializeComponent();
            objDL.Set_Report_Design(this, lblHeader, btnView, btnReport, btnClear, btnExit, BusinessResources.LBL_HEADER_PATIENTOPDREPORT);
            ViewAll_Patient("All");
        }

        private void cbToday_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToday.Checked)
            {
                dtpFromDate.Value = DateTime.Now.Date;
                dtpToDate.Value = DateTime.Now.Date;
                dtpFromDate.Enabled = false;
                dtpToDate.Enabled = false;
            }
            else
            {
                dtpFromDate.Value = DateTime.Now.Date;
                dtpToDate.Value = DateTime.Now.Date;
                dtpFromDate.Enabled = true;
                dtpToDate.Enabled = true;
            }
        }

        private void ClearPatient()
        {
            txtPatientSearch.Text = "";
            txtSearchID.Text = "";
            lbSearchPatient.DataSource = null;
            rtbPatient.Text = "";
            ViewAll_Patient("All");
        }

        private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            ClearPatient();
         
            if (cbSelectAll.Checked)
                gbPatient.Visible = false;
            else
                gbPatient.Visible = true;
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

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtPatientSearch.Text != "")
                ViewAll_Patient("Text");
            else
                rtbPatient.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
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

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Fill_Patient_Information();
        }

        bool MainGridFlag = false;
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
                }
                else
                {
                    rtbPatient.Text = "";
                    txtSearchID.Focus();
                }
            }
        }

        private void PatientOPDReport_Load(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            objEP.Clear();
            PatientId = 0;
            btnReport.Visible = false;
            cbToday.Checked = true;
            cbSelectAll.Checked = true;
            rtbPatient.Text = "";
            txtPatientSearch.Text = "";
            txtSearchID.Text = "";
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                FillGrid();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private bool Validation()
        {
            bool ReturnValue = false;

            if (!cbSelectAll.Checked)
            {
                if (PatientId == 0)
                {
                    objEP.SetError(lbSearchPatient, "Select Patient");
                    ReturnValue = true;
                }
                else
                    ReturnValue = false;
            }
            else
                ReturnValue = false;

            return ReturnValue;
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            OPD_Report();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            dataGridView1.DataSource = null;
        }

        protected void FillGrid()
        {
            if (cbSelectAll.Checked)
            {
                objQL.SearchFlag = false;
                PatientId = 0;
            }
            else
                objQL.SearchFlag = true;

            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objQL.PatientId = PatientId;
            objQL.FromDate = Convert.ToDateTime(dtpFromDate.Value);
            objQL.ToDate = Convert.ToDateTime(dtpToDate.Value);
            
            ds = objQL.SP_OPD_Report();
            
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
                btnReport.Visible = true;
            }
            else
            {
                btnReport.Visible = false;
            }
        }

        private void OPD_Report()
        {
            using (new CursorWait())
            {
                if (dataGridView1.Rows.Count > 0)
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
                    objRL.Form_ExcelFileName = "PatientOPDReport.xlsx";

                    objRL.Form_ReportFileName = "PatientOPDReport-";
                    objRL.Form_DestinationReportFilePath = "\\PatientOPDReport\\";
                    objRL.Path_Comman();

                    myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                    Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                    objRL.Get_User_Details();
                    string ReportType = string.Empty;

                    if (!string.IsNullOrEmpty(Convert.ToString(objQL.ClinicName)))
                        myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName;
                
                    myExcelWorksheet.get_Range("A3", misValue).Formula = "From Date " + dtpFromDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + "To Date " + dtpToDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    myExcelWorksheet.get_Range("H3", misValue).Formula = "Date-" +DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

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

                    int SRNO = 1;
                    DateTime  dtString;
                    string DateString = string.Empty;
                    RowCount = 5;

                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        DateString = string.Empty;
                        AFlag = 1;
                        Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                        dtString = Convert.ToDateTime(dataGridView1.Rows[i].Cells[1].Value);
                        DateString = dtString.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                        Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, DateString);
                        Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[0].Value.ToString());
                        Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[5].Value.ToString());
                        Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[3].Value.ToString());
                        AFlag = 0;
                        Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[6].Value.ToString());
                        AFlag = 1;
                        Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[8].Value.ToString());
                        Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[12].Value.ToString());
                        AFlag = 0;
                        Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[13].Value.ToString());
                        RowCount++;
                        SRNO++;
                        AFlag = 0;
                    }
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
                        objRL.Subject_RL = "Patient OPD Report- " + objQL.PatientName + "";
                        //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                        string body = "<div><p>Dear " + objQL.PatientName + ",<p/><p>Please find attachment of Patient OPD Report.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";
                        objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                        objRL.FilePath_RL = PDFReport;
                        objRL.SendEMail();
                    }
                    myExcelApp.Quit();
                }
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

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(txtSearchID.Text)))
            {
                PatientId = Convert.ToInt32(txtSearchID.Text);
                Fill_Patient_Information();
            }
            else
                rtbPatient.Text = "";
        }
    }
}
