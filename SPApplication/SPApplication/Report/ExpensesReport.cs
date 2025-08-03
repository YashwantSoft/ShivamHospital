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
    public partial class ExpensesReport : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        bool FlagToday = false;
        double TAmount = 0;

        int RowCount = 0;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        double TotalExpenses = 0;

        public ExpensesReport()
        {
            InitializeComponent();
            objDL.Set_Report_Design(this, lblHeader, btnView, btnReport, btnClear, btnExit, BusinessResources.LBL_HEADER_EXPENSESREPORT);
            //objDL.SetDesignMaster(this, lblHeader, btnReport, btnClear, btnView, btnExit, BusinessResources.LBL_HEADER_EXPENSESREPORT);
            btnReport.Text= BusinessResources.BTN_VIEW;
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


        private void btnView_Click(object sender, EventArgs e)
        {
            Report();
        }

        private void ClearAll()
        {
            objEP.Clear();
            cbToday.Checked = true;
            cbSelectAll.Checked = true;
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
            cmbExpensesHead.SelectedIndex = -1;
            dataGridView1.DataSource = null;
            lblCount.Text = "";
            dtpFromDate.Focus();
        }

        private void ExpensesReport_Load(object sender, EventArgs e)
        {
            ClearAll();
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            FillExpensesHead();
            cbToday.Checked = true;
            cbSelectAll.Checked = true;
            cbSelectAll.Focus();
        }

        private void FillExpensesHead()
        {
            //objBL.Query = "select ID,ExpencesHeadMain from ExpencesHead where CancelTag=0";
            //objBL.FillComboBox(cmbExpensesHead, "ExpencesHeadMain", "ID");
            objQL.SP_ComboBox_All(cmbExpensesHead, "ExpensesHead", "ID", "ExpensesHeadMain");

        }
        private bool Validation()
        {
            objEP.Clear();
            if (dtpToDate.Value.Date < dtpFromDate.Value.Date)
            {
                objEP.SetError(dtpToDate, "Select Proper Date");
                return true;
            }
            else
                return false;
        }

        private void Report()
        {
            dataGridView1.DataSource = null;
            if (!Validation())
            {
                DataSet ds = new DataSet();
                objQL.SearchFlag = false;
                objQL.FromDate = dtpFromDate.Value;
                objQL.ToDate = dtpToDate.Value;
                ds = objQL.SP_Expenses_Report();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    //0 EntryDate as 'Date', 
                    //1 ExpensesHead as 'Head', 
                    //2 ExpensesDescription as 'Naration', 
                    //3 PaymentType as 'Payment Type',
                    //4 Amount

                    lblCount.Text = "Total Count-" + ds.Tables[0].Rows.Count.ToString();
                    dataGridView1.DataSource = ds.Tables[0];
                    dataGridView1.Columns[0].Width = 100;
                    dataGridView1.Columns[1].Width = 300;
                    dataGridView1.Columns[2].Width = 400;
                    dataGridView1.Columns[3].Width = 150;
                    dataGridView1.Columns[4].Width = 100;
                    
                    TAmount = 0;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        TAmount += Convert.ToDouble(ds.Tables[0].Rows[i]["Amount"].ToString());
                    }
                    lblAmount.Text = "Total Amount- "+ TAmount.ToString();
                    btnReport.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Record not found");
                    return;
                }
            }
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

        private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (cbSelectAll.Checked == true)
            {
                cmbExpensesHead.SelectedIndex = -1;
                cmbExpensesHead.Enabled = false;
            }
            else
            {
                cmbExpensesHead.SelectedIndex = -1;
                cmbExpensesHead.Enabled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

     
        private void ExcelReport()
        {
            int SRNO = 1;
            RowCount = 5;
           
                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "Expenses.xlsx";
                objRL.Form_ReportFileName = "ExpensesReport";

                string A1 = string.Empty;

                if (cbSelectAll.Checked == true)
                    A1 = "All";
                else
                    A1 = cmbExpensesHead.Text;

                objRL.Form_DestinationReportFilePath = "\\Expenses Report\\" + A1 + "\\";
                objRL.Path_Comman();


                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString();

                myExcelWorksheet.get_Range("A3", misValue).Formula = "Date-" + dtpFromDate.Value.ToString(RedundancyLogics.SystemDateFormat) + " to " + dtpToDate.Value.ToString(RedundancyLogics.SystemDateFormat);

                //Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                //Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, "Date");
                //Fill_Merge_Cell("C", "D", misValue, myExcelWorksheet, "Expenses Head");
                //Fill_Merge_Cell("E", "H", misValue, myExcelWorksheet, "Description");
                //Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Payment Mode");
                //Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "Amount");

                RowCount++;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    //0 EntryDate as 'Date', 
                    //1 ExpensesHead as 'Head', 
                    //2 ExpensesDescription as 'Naration', 
                    //3 PaymentType as 'Payment Type',
                    //4 Amount

                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, objRL.String_To_Date(dataGridView1.Rows[i].Cells[0].Value.ToString()));
                    AFlag = 0;
                    Fill_Merge_Cell("C", "D", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[1].Value.ToString());
                    Fill_Merge_Cell("E", "H", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[2].Value.ToString());
                    AFlag = 1;
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[3].Value.ToString());
                    AFlag = 2;
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[4].Value.ToString());
                    RowCount++;
                    SRNO++;

                    if(!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[4].Value)))
                        TotalExpenses += Convert.ToDouble(dataGridView1.Rows[i].Cells[4].Value.ToString());                    
                }

                AFlag = 0;
                Fill_Merge_Cell("A", "I", misValue, myExcelWorksheet, "Total");
                AFlag = 2;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, TotalExpenses.ToString());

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
    }
}
