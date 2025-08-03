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
    public partial class IPD_Discharge : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int PatientId = 0, RowCount_Grid = 0, CurrentRowIndex = 0, TableId = 0, IpdId = 0;

        bool IDFlag = false, SearchFlag = false;
        string SearchBy = string.Empty;
        
        public IPD_Discharge()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_IPDCERTIFICATEDISCHARGE + " - " + objQL.PatientName.ToString());
            objDL.SetButtonDesign(btnReport, BusinessResources.BTN_REPORT);
            ClearAll();
            IpdId = objQL.IpdId;
            PatientId = objQL.PatientId;
            TypeCD = objQL.TypeCD;
            cmbType.Text = TypeCD.ToString();
            FillGrid();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearAll()
        {
            objEP.Clear();
            TableId = 0;
            cmbType.SelectedIndex = -1;
            dtpAdmitDate.Value = DateTime.Now.Date;
            dtpAdmitTime.Value = DateTime.Now;
            dtpDischargeDate.Value = DateTime.Now.Date;
            dtpDischargeTime.Value = DateTime.Now;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private bool Validation()
        {
            objEP.Clear();

            if (cmbType.SelectedIndex == -1)
            {
                objEP.SetError(cmbType, "Select Type");
                cmbType.Focus();
                return true;
            }
            else if (dtpDischargeDate.Value < dtpAdmitDate.Value)
            {
                objEP.SetError(dtpDischargeDate, "Enter Discharge Valid Date");
                dtpDischargeDate.Focus();
                return true;
            }
            else
                return false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = objRL.Discharge_Record_Show_Message();
            if (dr == System.Windows.Forms.DialogResult.Yes)
            {
                if (!Validation())
                {
                    objQL.TableId = TableId;
                    objQL.IpdId = IpdId;
                    objQL.PatientId = PatientId;
                    objQL.TypeCD = TypeCD;
                    objQL.AdmitDate = dtpAdmitDate.Value;
                    objQL.AdmitTime = dtpAdmitTime.Value;
                    objQL.DischargeDate = dtpDischargeDate.Value;
                    objQL.DischargeTime = dtpDischargeTime.Value;
                    objQL.Remarks = rtbRemarks.Text;
                    if (objQL.SP_IPDCertificateDischarge_Insert_Update_Delete() > 0)
                    {
                        objQL.IpdId = IpdId;
                        objQL.SP_IPD_Update_Status_Discharge();
                        objRL.ShowMessage(37, 1);
                    }
                }
                else
                {
                    objRL.ShowMessage(11, 4);
                    return;
                }
            }
        }

        private void IPD_Discharge_Load(object sender, EventArgs e)
        {
           // ClearAll();
        }

        string TypeCD = string.Empty;
        private void cmbType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbType.SelectedIndex > -1)
            {
                TypeCD = cmbType.Text;
                FillGrid();
            }
        }

        private void FillGrid()
        {
             DataSet ds = new DataSet();
             objQL.IpdId = IpdId;
             objQL.PatientId = PatientId;
             objQL.TypeCD = TypeCD;
             ds = objQL.SP_IPDCertificateDischarge_FillGrid();
            if (ds.Tables[0].Rows.Count > 0)
            {
                TableId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                dtpAdmitDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["AdmitDate"].ToString());
                dtpAdmitTime.Value = objRL.ConvertTime(ds.Tables[0].Rows[0]["AdmitTime"].ToString());
                dtpDischargeDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["DischargeDate"].ToString());
                dtpDischargeTime.Value = objRL.ConvertTime(ds.Tables[0].Rows[0]["DischargeTime"].ToString());
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Remarks"].ToString()))
                    rtbRemarks.Text = ds.Tables[0].Rows[0]["Remarks"].ToString();
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (cmbType.SelectedIndex > -1 && rtbRemarks.Text != "")
            {
                DischargeReport();
            }
        }

        bool CellFlag = false, boldflag = false, MH_Value = false, AlignFlag = false;
        int AFlag = 0,RowCount = 0;
        bool BorderFlag = true;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        private void DischargeReport()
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
                    objRL.Form_ExcelFileName = "CertificateDischarge.xlsx";
                    objRL.Form_ReportFileName = "CertificateDischarge-" + objQL.IpdId.ToString() + "-";
                    objRL.Form_DestinationReportFilePath = "\\CertificateDischarge\\" + objQL.IpdId.ToString() + "\\";
                    objRL.Path_Comman();

                    myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                    Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                    if(TypeCD == "Certificate")
                        myExcelWorksheet.get_Range("A2", misValue).Formula = "Certificate";
                    else
                        myExcelWorksheet.get_Range("A2", misValue).Formula = "Discharge Card";
                    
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
                    myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.IpdId;
                    myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
                    myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;

                    myExcelWorksheet.get_Range("B8", misValue).Formula = "Admit Date";
                    myExcelWorksheet.get_Range("B9", misValue).Formula = "Admit Time";
                    myExcelWorksheet.get_Range("D8", misValue).Formula = dtpAdmitDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    myExcelWorksheet.get_Range("D9", misValue).Formula = dtpAdmitTime.Value.ToShortTimeString();

                    if (TypeCD == "Discharge")
                    {
                        myExcelWorksheet.get_Range("B10", misValue).Formula = "Discharge Date";
                        myExcelWorksheet.get_Range("B11", misValue).Formula = "Discharge Time";
                        myExcelWorksheet.get_Range("D10", misValue).Formula = dtpDischargeDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                        myExcelWorksheet.get_Range("D11", misValue).Formula = dtpDischargeTime.Value.ToShortTimeString();
                    }

                    myExcelWorksheet.get_Range("A13", misValue).Formula =rtbRemarks.Text;
                    myExcelWorksheet.get_Range("F44", misValue).Formula = "Follow up Date: " + dtpFollowupDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                    myExcelWorkbook.Save();
                    PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    System.Diagnostics.Process.Start(PDFReport);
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
