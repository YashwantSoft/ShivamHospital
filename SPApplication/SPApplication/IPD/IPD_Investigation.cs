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

namespace SPApplication.IPD
{
    public partial class IPD_Investigation : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int SrNo = 1;
        string SearchBy = string.Empty;
        bool SearchFlag = false;
        static int RowIndexStatic;
        int IpdId = 0, PatientId = 0;

        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public IPD_Investigation()
        {
            InitializeComponent();
            string HeadingInv = string.Empty;
            if (objQL.BillType == "Opd")
            {
                HeadingInv = "OPD Investigation of " + objQL.PatientName;
                IpdId = objQL.OPDId;
            }
            else
            {
                HeadingInv = "IPD Investigation of " + objQL.PatientName;
                IpdId = objQL.IpdId;
            }
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, HeadingInv);
            btnInvestigation.BackColor = objDL.GetBackgroundColor();
            btnInvestigation.ForeColor = objDL.GetForeColor();
            btnInvestigationDone.BackColor = objDL.GetBackgroundColor();
            btnInvestigationDone.ForeColor = objDL.GetForeColor();
            PatientId = objQL.PatientId;
        }

        private void FillGrid()
        {
            dataGridView1.Rows.Clear();
            RowIndexStatic = 0; InvestigationId = 0;
            SrNo = 1;
            DataSet ds = new DataSet();
            objQL.SearchFlag = SearchFlag;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSearchInvestigation.Text)))
                objQL.SearchText = txtSearchInvestigation.Text;

            ds = objQL.SP_InvestigationMaster_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total-" + ds.Tables[0].Rows.Count.ToString();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    FindFlag = false;
                    dataGridView1.Rows.Add();
                    dataGridView1.Rows[RowIndexStatic].Cells["clmId"].Value = ds.Tables[0].Rows[i]["Id"].ToString();
                    dataGridView1.Rows[RowIndexStatic].Cells["clmSrNo"].Value = SrNo.ToString();
                    dataGridView1.Rows[RowIndexStatic].Cells["clmInvestigation"].Value = ds.Tables[0].Rows[i]["Investigation"].ToString();
                    InvestigationId = Convert.ToInt32(ds.Tables[0].Rows[i]["Id"].ToString());
                    Fill_Ivestigation();
                    if (FindFlag)
                    {
                        dataGridView1.Rows[RowIndexStatic].Cells["clmCheckBox"].Value = true;
                        dataGridView1.Rows[RowIndexStatic].Cells["clmResult"].Value = Report_Value;
                    }
                    else
                    {
                        dataGridView1.Rows[RowIndexStatic].Cells["clmCheckBox"].Value = false;
                        dataGridView1.Rows[RowIndexStatic].Cells["clmResult"].Value = "";
                    }
                    RowIndexStatic++;
                    SrNo++;
                }
            }
        }

        string Report_Value = string.Empty;
        int InvestigationId = 0; bool FindFlag = false;

        private void Fill_Ivestigation()
        {
            DataSet ds = new DataSet();
            objQL.IpdId = IpdId;
            objQL.InvestigationId = InvestigationId;
            ds = objQL.SP_IPDInvestigationReport_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["InvestigationId"].ToString())))
                {
                    FindFlag = true;
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Result"].ToString())))
                        Report_Value = Convert.ToString(ds.Tables[0].Rows[0]["Result"].ToString());
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
        }

        private void IPD_Investigation_Load(object sender, EventArgs e)
        {
            FillGrid();
            btnInvestigation.Enabled = true;
            btnInvestigationDone.Enabled = true;
        }

        private void txtSearchInvestigation_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSearchInvestigation.Text != "")
                SearchFlag = true;
            else
                SearchFlag = false;

            FillGrid();
        }

        private void btnAddInvestigation_Click(object sender, EventArgs e)
        {
            Investigation objForm = new Investigation();
            objForm.ShowDialog(this);
            FillGrid();
        }

       
        private void btnSave_Click(object sender, EventArgs e)
        {
            int Result = 0;
            if (dataGridView1.Rows.Count > 0)
            {
                objQL.IpdId = IpdId;
                Result =  objQL.SP_IPDInvestigationReport_Delete();

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(dataGridView1.Rows[i].Cells["clmCheckBox"].Value))
                    {
                        objQL.InvestigationId = Convert.ToInt32(dataGridView1.Rows[i].Cells["clmId"].Value.ToString());

                        if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells["clmResult"].Value.ToString())))
                            objQL.Report = Convert.ToString(dataGridView1.Rows[i].Cells["clmResult"].Value.ToString());
                        else
                            objQL.Report = "";

                        Result += objQL.SP_IPDInvestigationReport_Insert_Update_Delete();
                    }
                }
                if (Result > 0)
                {
                    objRL.ShowMessage(7, 1);
                }
            }
        }

        private void btnInvestigationDone_Click(object sender, EventArgs e)
        {
            InvestigationDone_Report();
        }

        private void btnInvestigation_Click(object sender, EventArgs e)
        {
            Investigation_Report();
        }

        int RowCount = 0;
        bool BorderFlag = true;

        private void Investigation_Report()
        {
            using (new CursorWait())
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    objRL.Get_User_Details();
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
                    objRL.Form_ReportFileName = "IPDInvestigation-" + objQL.IpdId.ToString() + "-";
                    objRL.Form_DestinationReportFilePath = "\\IPDInvestigation\\" + objQL.IpdId.ToString() + "\\";
                    objRL.Path_Comman();

                    myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                    Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                    if (objQL.BillType == "Opd")
                    {
                        myExcelWorksheet.get_Range("A2", misValue).Formula = "OPD Patient Investigation";
                        myExcelWorksheet.get_Range("G4", misValue).Formula = "OPD ID";
                        myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.OPDId;
                    }
                    else
                    {
                        myExcelWorksheet.get_Range("A2", misValue).Formula = "IPD Patient Investigation";
                        myExcelWorksheet.get_Range("G4", misValue).Formula = "IPD ID";
                        myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.IpdId;
                    }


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
                    myExcelWorksheet.get_Range("H3", misValue).Formula = DateTime.Now.Date.ToString("dd/MMM/yyyy");

                    myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
                    myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;
                    //myExcelWorksheet.get_Range("A7", misValue).Formula = "Investigation: \n" + txtInvestigation.Text;
                    //myExcelWorksheet.get_Range("E19", misValue).Formula = "Follow Up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    if (dataGridView1.Rows.Count > 0)
                    {
                        SrNo = 1; RowCount = 8;
                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            BorderFlag = true;
                            if (Convert.ToBoolean(dataGridView1.Rows[i].Cells["clmCheckBox"].Value))
                            {
                                AFlag = 1;
                                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SrNo.ToString());
                                if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells["clmInvestigation"].Value.ToString())))
                                {
                                    AFlag = 0;
                                    Fill_Merge_Cell("B", "H", misValue, myExcelWorksheet, Convert.ToString(dataGridView1.Rows[i].Cells["clmInvestigation"].Value.ToString()));
                                    RowCount++;
                                    SrNo++;
                                }
                            }
                        }
                    }

                    myExcelWorkbook.Save();
                    PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    System.Diagnostics.Process.Start(PDFReport);
                    myExcelApp.Quit();
                }
            }
        }

        private void InvestigationDone_Report()
        {
            using (new CursorWait())
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    objRL.Get_User_Details();
                    objQL.SP_ClinicInformation_Select_Report();
                     
                    RowCount = 0;
                    BorderFlag = true;
                    RedundancyLogics.AdmitDate = DateTime.Now.Date;

                    object misValue = System.Reflection.Missing.Value;
                    myExcelApp = new Excel.Application();
                    myExcelWorkbooks = myExcelApp.Workbooks;
                    objRL.ClearExcelPath();
                    objRL.isPDF = true;
                    objRL.Form_ExcelFileName = "IPDInvestigationDone.xlsx";
                    objRL.Form_ReportFileName = "IPDInvestigationDone-" + objQL.IpdId.ToString() + "-";
                    objRL.Form_DestinationReportFilePath = "\\IPDInvestigationDone\\" + objQL.IpdId.ToString() + "\\";
                    objRL.Path_Comman();

                    myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                    Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                    if (objQL.BillType == "Opd")
                    {
                        myExcelWorksheet.get_Range("A2", misValue).Formula = "OPD Patient Investigation";
                        myExcelWorksheet.get_Range("G4", misValue).Formula = "OPD ID";
                        myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.OPDId;
                    }
                    else
                    {
                        myExcelWorksheet.get_Range("A2", misValue).Formula = "IPD Patient Investigation";
                        myExcelWorksheet.get_Range("G4", misValue).Formula = "IPD ID";
                        myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.IpdId;
                    }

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
                    myExcelWorksheet.get_Range("H3", misValue).Formula = DateTime.Now.Date.ToString("dd/MMM/yyyy");
                    // myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.IpdId;
                    myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
                    myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;
                    //myExcelWorksheet.get_Range("A7", misValue).Formula = "Investigation: \n" + txtInvestigation.Text;
                    //myExcelWorksheet.get_Range("E19", misValue).Formula = "Follow Up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    if (dataGridView1.Rows.Count > 0)
                    {
                        SrNo = 1; RowCount = 8;
                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            BorderFlag = true;
                            if (Convert.ToBoolean(dataGridView1.Rows[i].Cells["clmCheckBox"].Value))
                            {
                                AFlag = 1;
                                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SrNo.ToString());
                                if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells["clmInvestigation"].Value.ToString())))
                                {
                                    AFlag = 0;
                                    Fill_Merge_Cell("B", "E", misValue, myExcelWorksheet, Convert.ToString(dataGridView1.Rows[i].Cells["clmInvestigation"].Value.ToString()));

                                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells["clmResult"].Value.ToString())))
                                    {
                                        Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, Convert.ToString(dataGridView1.Rows[i].Cells["clmResult"].Value.ToString()));
                                    }
                                    RowCount++;
                                    SrNo++;
                                }
                            }
                        }
                    }

                    myExcelWorkbook.Save();
                    PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    System.Diagnostics.Process.Start(PDFReport);
                    myExcelApp.Quit();
                }
            }
        }

        bool CellFlag = false, boldflag = false, MH_Value = false, AlignFlag = false;
        int AFlag = 0;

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
    }
}
