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

namespace SPApplication.Report
{
    public partial class ProfitLossReport : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();

        bool FlagToday = false;

        int RowCount = 0;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        double TotalExpenses = 0;

        public ProfitLossReport()
        {
            InitializeComponent();
            objDL.Set_Report_Design(this, lblHeader, btnView, btnReport, btnClear, btnExit, BusinessResources.LBL_HEADER_PROFITANDREPORT);
            //objDL.SetDesignMaster(this, lblHeader, btnReport, btnClear, btnView, btnExit, BusinessResources.LBL_HEADER_PROFITANDREPORT);
            btnReport.Text = BusinessResources.BTN_VIEW;
            btnReport.Text = BusinessResources.BTN_REPORT;
        }

        //private const int CS_DropShadow = 0x00020000;
        //protected override CreateParams CreateParams
        //{
        //    get
        //    {
        //        CreateParams cp = base.CreateParams;
        //        cp.ClassStyle |= CS_DropShadow;
        //        return cp;
        //    }
        //}

        private void ClearAll()
        {
            objEP.Clear();
            cbToday.Checked = true;
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
            dgvIncome.DataSource = null;
            lblCount.Text = "";
            dgvExpenses.Rows.Clear();
            dgvIncome.Rows.Clear();
            ExpesesTotal = 0; IncomeTotal = 0; NetProfit = 0;
            SrNo = 1;
            dtpFromDate.Focus();
        }

        private void cbToday_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToday.Checked == true)
            {
                FlagToday = true;
                dtpFromDate.Value = DateTime.Now.Date;
                dtpToDate.Value = DateTime.Now.Date;
                dtpFromDate.Enabled = false;
                dtpToDate.Enabled = false;
            }
            else
            {
                FlagToday = false;
                dtpFromDate.Value = DateTime.Now.Date;
                dtpToDate.Value = DateTime.Now.Date;
                dtpFromDate.Enabled = true;
                dtpToDate.Enabled = true;
            }
        }

        private void ProfitLossReport_Load(object sender, EventArgs e)
        {
            ClearAll();
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            cbToday.Checked = true;
        }
        
        private void btnReport_Click(object sender, EventArgs e)
        {
            using (new CursorWait())
            {
                ExcelReport();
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        int SrNo = 1;
        private void ExpensesView()
        {
            dgvExpenses.Rows.Clear();
            DataSet ds = new DataSet();
            objQL.SearchFlag = false;
            objQL.FromDate = dtpFromDate.Value;
            objQL.ToDate = dtpToDate.Value;
            ds = objQL.SP_Expenses_Report();

            if (ds.Tables[0].Rows.Count > 0)
            {
                SrNo = 1; ExpesesTotal = 0;
                lblTotalCountExpenses.Text = "Total Count-"+ds.Tables[0].Rows.Count.ToString();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvExpenses.Rows.Add();
                    dgvExpenses.Rows[i].Cells["clmSrNoExpeses"].Value = SrNo.ToString();
                    dgvExpenses.Rows[i].Cells["clmDateExpenses"].Value = ds.Tables[0].Rows[i]["Date"].ToString();
                    dgvExpenses.Rows[i].Cells["clmExpenses"].Value = ds.Tables[0].Rows[i]["Head"].ToString();
                    dgvExpenses.Rows[i].Cells["clmPaymentType"].Value = ds.Tables[0].Rows[i]["Payment Type"].ToString();
                    dgvExpenses.Rows[i].Cells["clmExpensesAmount"].Value = ds.Tables[0].Rows[i]["Amount"].ToString();
                    ExpesesTotal += Convert.ToDouble(ds.Tables[0].Rows[i]["Amount"].ToString());
                    SrNo++;
                }
                txtExpensesTotal.Text = ExpesesTotal.ToString();
            }
        }

        double ExpesesTotal = 0, IncomeTotal = 0, NetProfit = 0;
        private void IncomeView()
        {
            dgvIncome.Rows.Clear();
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,EntryDate,ExpensesHeadId,ExpensesHead,ExpensesDescription,Amount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,UserId from Expenses where CancelTag=0 and EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
            
            //objBL.Query = "select ID,CommanId,SaveType,EntryDate,BillNumber,PatientId,Amount,Tax,TaxAmount,Discount,TotalAmount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,BillStatus,PrintFlag,PrintCount,UserId from Bill where CancelTag=0 and EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
            //ds = objBL.ReturnDataSet();

            objQL.FromDate = dtpFromDate.Value;
            objQL.ToDate = dtpToDate.Value;
            //objQL.BillParticularsId = 0;
            //objQL.BillType = "Opd";
            ds = objQL.SP_Bill_Report_for_ProfitAndLoss();

            if (ds.Tables[0].Rows.Count > 0)
            {
                SrNo = 1; IncomeTotal = 0;
                lblCount.Text = "Total Count- " + ds.Tables[0].Rows.Count;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvIncome.Rows.Add();
                    dgvIncome.Rows[i].Cells["clmSrNoIncome"].Value = SrNo.ToString();
                    dgvIncome.Rows[i].Cells["clmDateIncome"].Value = ds.Tables[0].Rows[i]["Date"].ToString();
                    dgvIncome.Rows[i].Cells["clmIncome"].Value = ds.Tables[0].Rows[i]["Patient Name"].ToString();
                    dgvIncome.Rows[i].Cells["clmPaymentTypeIncome"].Value = "Cash";// ds.Tables[0].Rows[i]["PaymentType"].ToString();
                    dgvIncome.Rows[i].Cells["clmAmountIncome"].Value = ds.Tables[0].Rows[i]["Amount"].ToString();

                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Amount"])))
                        IncomeTotal += Convert.ToDouble(ds.Tables[0].Rows[i]["Amount"].ToString());
                    SrNo++;
                }
                txtIncomeTotal.Text = IncomeTotal.ToString();
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ExpesesTotal = 0; IncomeTotal = 0; NetProfit = 0;
            IncomeView();
            ExpensesView();
            NetProfit = IncomeTotal - ExpesesTotal;
            txtNetProfit.Text = NetProfit.ToString();
        }

        private void ExcelReport()
        {
            int SRNO = 1;
            TotalExpenses = 0;

            object misValue = System.Reflection.Missing.Value;
            myExcelApp = new Excel.Application();
            myExcelWorkbooks = myExcelApp.Workbooks;

            objRL.ClearExcelPath();
            objRL.isPDF = true;
            objRL.Form_ExcelFileName = "ProfitAndLossReport.xlsx";
            objRL.Form_ReportFileName = "ProfitAndLossReport";

            objRL.Form_DestinationReportFilePath = "\\Profit And Loss Report\\";
            objRL.Path_Comman();


            myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
            Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

            objQL.SP_ClinicInformation_Select_Report();
            myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString();

            myExcelWorksheet.get_Range("A3", misValue).Formula = "Date-" + dtpFromDate.Value.ToString(RedundancyLogics.SystemDateFormat) + " to " + dtpToDate.Value.ToString(RedundancyLogics.SystemDateFormat);
            
            if(IncomeTotal >0)
                myExcelWorksheet.get_Range("C4", misValue).Formula = IncomeTotal.ToString();
            if (ExpesesTotal > 0)
                myExcelWorksheet.get_Range("H4", misValue).Formula = ExpesesTotal.ToString(); 

            RowCount = 7;
            for (int i = 0; i < dgvIncome.Rows.Count; i++)
            {
                //0 EntryDate as 'Date', 
                //1 ExpensesHead as 'Head', 
                //2 ExpensesDescription as 'Naration', 
                //3 PaymentType as 'Payment Type',
                //4 Amount

                AFlag = 1;
                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, objRL.String_To_Date(dgvIncome.Rows[i].Cells["clmDateIncome"].Value.ToString()));
                AFlag = 0;
                Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, dgvIncome.Rows[i].Cells["clmIncome"].Value.ToString());
                AFlag = 1;
                Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, dgvIncome.Rows[i].Cells["clmPaymentTypeIncome"].Value.ToString());
                AFlag = 2;
                Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dgvIncome.Rows[i].Cells["clmAmountIncome"].Value.ToString());
                RowCount++;
                SRNO++;

                if (!string.IsNullOrEmpty(Convert.ToString(dgvIncome.Rows[i].Cells["clmAmountIncome"].Value)))
                    IncomeTotal += Convert.ToDouble(dgvIncome.Rows[i].Cells["clmAmountIncome"].Value.ToString());
            }

            AFlag = 0;
            Fill_Merge_Cell("A", "C", misValue, myExcelWorksheet, "Total");
            AFlag = 2;
            Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, IncomeTotal.ToString());

            RowCount = 7;
            for (int i = 0; i < dgvExpenses.Rows.Count; i++)
            {
                //0 EntryDate as 'Date', 
                //1 ExpensesHead as 'Head', 
                //2 ExpensesDescription as 'Naration', 
                //3 PaymentType as 'Payment Type',
                //4 Amount

                AFlag = 1;
                Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, objRL.String_To_Date(dgvExpenses.Rows[i].Cells["clmDateExpenses"].Value.ToString()));
                AFlag = 0;
                Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, dgvExpenses.Rows[i].Cells["clmExpenses"].Value.ToString());
                AFlag = 1;
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dgvExpenses.Rows[i].Cells["clmPaymentType"].Value.ToString());
                AFlag = 2;
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dgvExpenses.Rows[i].Cells["clmExpensesAmount"].Value.ToString());
                RowCount++;
                SRNO++;

                if (!string.IsNullOrEmpty(Convert.ToString(dgvExpenses.Rows[i].Cells["clmExpensesAmount"].Value)))
                    TotalExpenses += Convert.ToDouble(dgvExpenses.Rows[i].Cells["clmExpensesAmount"].Value.ToString());
            }

            AFlag = 0;
            Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, "Total");
            AFlag = 2;
            Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, TotalExpenses.ToString());

            myExcelWorkbook.Save();

            string PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
            const int xlQualityStandard = 0;
            myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
            myExcelWorkbook.Close(true, misValue, misValue);
            myExcelApp.Quit();

            //objRL.ShowMessage(22, 1);

            //DialogResult dr1;
            //dr1 = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
            //if (dr1 == DialogResult.Yes)
            System.Diagnostics.Process.Start(PDFReport);
            objRL.DeleteExcelFile();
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

        int AFlag = 0; bool BorderFlag = false; bool CellFlag = false; bool AlignFlag = false; bool boldflag = false;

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

            //Cell1 = Cell1 + RowCount;
            //Cell2 = Cell2 + RowCount;
            //Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            //AlingRange1.Merge(val1);
            //myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            //Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);

            //if (FlagBill == false)
            //    AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            //else
            //    AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            //DrawBorder(AlingRange2);

            //if (MH_Value == true)
            //    AlingRange2.RowHeight = 60;
        }
    }
}
