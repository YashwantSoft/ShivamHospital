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
using SEApplication;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using SPApplication.Master;

namespace SPApplication.Comman
{
    public partial class OPDAll : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();

        int RowCount_Grid = 0, CurrentRowIndex = 0, TableId_Description = 0;

        int TableId = 0;

        public OPDAll()
        {
            InitializeComponent();
        }

        private void btnAddChiefComplaintMaster_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            Treatment objForm = new Treatment();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;
            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if(txtChiefComplaint.Text !="")
                    txtChiefComplaint.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtChiefComplaint.Text = objRL.SetStringDoubleClick.ToString();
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
                if(txtClinicalDiagnosis.Text !="")
                    txtClinicalDiagnosis.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtClinicalDiagnosis.Text  = objRL.SetStringDoubleClick.ToString();
            }
        }

        private void btnAddInvestigation_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            Investigation objForm = new Investigation();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;
            if (!string.IsNullOrEmpty(Convert.ToString(objRL.SetStringDoubleClick)))
            {
                if(txtInvestigation.Text !="")
                     txtInvestigation.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtInvestigation.Text = objRL.SetStringDoubleClick.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (TableId == 0)
                objBL.Query = "insert into OPDAll(CommanId,EntryDate,ChiefComplaintsOPD,ClinicalDiagnosisOPD,InvestigationOPD,AdviceOPD,UserId) values(" + RedundancyLogics.Comman_ID + ",'" + DateTime.Now.Date.ToShortDateString() + "','" + objRL.InvertedText(txtChiefComplaint.Text) + "','" + objRL.InvertedText(txtClinicalDiagnosis.Text) + "','" + objRL.InvertedText(txtInvestigation.Text) + "','" + objRL.InvertedText(txtAdvice.Text) + "'," + BusinessLayer.UserId_Static + ")";
            else
                objBL.Query = "update OPDAll set ChiefComplaintsOPD='" + objRL.InvertedText(txtChiefComplaint.Text) + "',ClinicalDiagnosisOPD='" + objRL.InvertedText(txtClinicalDiagnosis.Text) + "',InvestigationOPD='" + objRL.InvertedText(txtInvestigation.Text) + "',AdviceOPD='" + objRL.InvertedText(txtAdvice.Text) + "',UserId=" + BusinessLayer.UserId_Static + " where CancelTag=0 and ID="+TableId+"";

            objBL.Function_ExecuteNonQuery();
            objRL.ShowMessage(7, 1);
        }

        private void DiagnosisNew_Load(object sender, EventArgs e)
        {
            ClearAll();
            Fill_Data();
        }

        private void ClearAll()
        {
            TableId = 0;
            txtChiefComplaint.Text = "";
            txtClinicalDiagnosis.Text = "";
            txtInvestigation.Text = "";
            txtAdvice.Text = "";
            txtPreviousInvestigation.Text = "";
            txtChiefComplaint.Focus();
        }

        protected void Fill_Data()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,CommanId,ChiefComplaintsOPD,ClinicalDiagnosisOPD,InvestigationOPD,AdviceOPD,UserId from OPDAll where CommanId=" + RedundancyLogics.Comman_ID + " and CancelTag=0";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                TableId =Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtChiefComplaint.Text = ds.Tables[0].Rows[0]["ChiefComplaintsOPD"].ToString();
                txtClinicalDiagnosis.Text = ds.Tables[0].Rows[0]["ClinicalDiagnosisOPD"].ToString();
                txtInvestigation.Text = ds.Tables[0].Rows[0]["InvestigationOPD"].ToString();
                txtAdvice.Text = ds.Tables[0].Rows[0]["AdviceOPD"].ToString();
            }
            Fill_PreviousInvistigation();
        }

        private void Fill_PreviousInvistigation()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select OA.ID,OA.CommanId,OA.ChiefComplaintsOPD,OA.ClinicalDiagnosisOPD,OA.InvestigationOPD,OA.AdviceOPD,OA.UserId from OPDAll OA inner join OPDPatient OP on OP.ID=OA.CommanId where OP.PatientId=" + objRL.PatientId + " and OP.CancelTag=0 and OA.CancelTag=0 order by OA.ID desc";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["InvestigationOPD"])))
                    txtPreviousInvestigation.Text = Convert.ToString(ds.Tables[0].Rows[0]["InvestigationOPD"].ToString());
                else
                    txtPreviousInvestigation.Text = "";
            }
        }

        int RowCount = 15;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        private void ExcelReport()
        {
            try{
            if (txtChiefComplaint.Text != "" || txtClinicalDiagnosis.Text != "" || txtInvestigation.Text != "" || txtAdvice.Text != "")
            {
                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "OPDAll.xlsx";
                objRL.Form_ReportFileName = "DignosisReport-" + RedundancyLogics.Comman_ID + "-";
                objRL.Form_DestinationReportFilePath = "\\DignosisReport\\" + RedundancyLogics.Comman_ID + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                myExcelWorksheet.get_Range("A7", misValue).Formula = "Chief Complaint, Clinical Diagnosis and Investigation";
                myExcelWorksheet.get_Range("C8", misValue).Formula = RedundancyLogics.PatientFullName;
                myExcelWorksheet.get_Range("C9", misValue).Formula = RedundancyLogics.PatientAddress;
                myExcelWorksheet.get_Range("C11", misValue).Formula = RedundancyLogics.PatientMobileNumber;
                myExcelWorksheet.get_Range("C12", misValue).Formula = RedundancyLogics.PatientAge;
                myExcelWorksheet.get_Range("F12", misValue).Formula = RedundancyLogics.Sex_Static;

                myExcelWorksheet.get_Range("I8", misValue).Formula = DateTime.Now.Date.ToString("dd/MM/yyyy");
                myExcelWorksheet.get_Range("I9", misValue).Formula = RedundancyLogics.OPD_RegistrationNo;
                myExcelWorksheet.get_Range("I10", misValue).Formula = RedundancyLogics.PatientRegistrationNumber;
                myExcelWorksheet.get_Range("I11", misValue).Formula = "Dr.Amit Amar Jamdade";
                myExcelWorksheet.get_Range("I12", misValue).Formula = "17193";

                //objRL.Return_Registration_Number(objRL.DoctorName.ToString());
                //myExcelWorksheet.get_Range("I12", misValue).Formula = objRL.RegNumber.ToString();

                RowCount = 14;

                if (txtChiefComplaint.Text != "")
                {
                    //RowCount = 12;
                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Chief Complaint: ");
                    RowCount++; MH_Value = true;
                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, txtChiefComplaint.Text);
                    RowCount++; RowCount++; MH_Value = false;
                }

                if (txtClinicalDiagnosis.Text != "")
                {

                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Clinical Diagnosis: ");
                    RowCount++;
                    MH_Value = true;
                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, txtClinicalDiagnosis.Text);
                    RowCount++; RowCount++; MH_Value = false;
                }

                if (txtInvestigation.Text != "")
                {
                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Investigation: ");
                    RowCount++; MH_Value = true;
                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, txtInvestigation.Text);
                    RowCount++; RowCount++; MH_Value = false;
                }

                if (txtAdvice.Text != "")
                {
                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Advice: ");
                    RowCount++; MH_Value = true;
                    Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, txtAdvice.Text);
                    RowCount++; RowCount++; MH_Value = false;

                }
                myExcelWorkbook.Save();

                //PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                const int xlQualityStandard = 0;
               // myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                myExcelWorkbook.Close(true, misValue, misValue);
                myExcelApp.Quit();

                objRL.ShowMessage(22, 1);

                DialogResult dr;
                dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                    System.Diagnostics.Process.Start(objRL.RL_DestinationPath);
                //objRL.DeleteExcelFile();
            }
              }
            catch (Exception ex1)
            {
                objRL.ReportException(PDFReport, ex1);
            }
            finally { }
        }

        string PDFReport = string.Empty;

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

        protected void Fill_Merge_Cell(string Cell1, string Cell2, object val1, Excel.Worksheet myExcelWorksheet, string SetValue)
        {
            Cell1 = Cell1 + RowCount;
            Cell2 = Cell2 + RowCount;
            Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            AlingRange1.Merge(val1);
            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);
            AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            DrawBorder(AlingRange2);

            if (MH_Value)
                AlingRange2.RowHeight = 70;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ExcelReport();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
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
                if(txtAdvice.Text != "")
                    txtAdvice.Text += ", " + objRL.SetStringDoubleClick.ToString();
                else
                    txtAdvice.Text = objRL.SetStringDoubleClick.ToString();
            }
        }
    }
}
