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
using SPApplication.OPD.PatientDetails;
using SPApplication.Master;

namespace SPApplication.Report
{
    public partial class FeeCollectionReport : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();

        bool FlagToday = false;
        double TAmount = 0;
        int RowCount = 18;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public FeeCollectionReport()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            objEP.Clear();
            cbToday.Checked = true;
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
            dataGridView1.DataSource = null;
            lblTotalCount.Text = "";
            dtpFromDate.Focus();
        }

        private void BillCollectionReport_Load(object sender, EventArgs e)
        {
            ClearAll();
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            cbToday.Checked = true;
            objRL.FillColor(lblHeader);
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
                objBL.Query = "select O.ID,O.EntryDate as [Date],O.TokenNumber,O.PatientId,P.PatientName,P.Address,P.MobileNumber,P.SexAge,O.Fee,O.PaidFee,O.PendingFee  from OPD O inner join Patient P on P.ID=O.PatientId where P.CancelTag=0 and O.CancelTag=0 and O.EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# order by O.EntryDate desc";
                ds = objBL.ReturnDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblTotalCount.Text = "Total Count-" + ds.Tables[0].Rows.Count.ToString();
                    dataGridView1.DataSource = ds.Tables[0];

                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[2].Visible = false;
                    dataGridView1.Columns[3].Visible = false;

                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                    {
                        dataGridView1.Columns[i].Width = 150;
                    }
                    //dataGridView1.Columns[4].Width = 200;
                    //dataGridView1.Columns[5].Width = 150;
                    //dataGridView1.Columns[6].Width = 150;

                    lblTotalCount.Text = "Total Count-" + dataGridView1.Rows.Count.ToString();

                    double TotalFee = 0;
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[9].Value)))
                            TotalFee += Convert.ToDouble(dataGridView1.Rows[i].Cells[9].Value);
                    }
                    lblTotalFee.Text = "Total Fee-" + TotalFee.ToString();
                }
                else
                {
                    MessageBox.Show("Record not found");
                    return;
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Report();
            ExcelReport();
        }

        double TotalFee = 0, TotalFeePaid = 0, Balance = 0;

        private void ExcelReport()
        {
            int SRNO = 1;
            RowCount = 4;
            TotalFee = 0; TotalFeePaid = 0; Balance = 0;

            DialogResult dr;
            dr = MessageBox.Show("Do you want to create this report.?", "Report View", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "BillCollectionReport.xlsx";
                objRL.Form_ReportFileName = "BillCollectionReport";
                objRL.Form_DestinationReportFilePath = "\\Bill Collection Report\\" + DateTime.Now.Date.ToString("dd-MMM-yyyy") + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                myExcelWorksheet.get_Range("A3", misValue).Formula = "From Date-" + dtpFromDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "-To Date-" + dtpToDate.Value.ToString(RedundancyLogics.SystemDateFormat);

                //0  O.ID,
                //1  O.EntryDate as [Date],
                //2  O.TokenNumber,
                //3  O.PatientId,
                //4  P.PatientName,
                //5  P.Address,
                //6  P.MobileNumber,
                //7  P.SexAge,
                //8  O.Fee,
                //9  O.PaidFee,
                //10 O.PendingFee,

                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, "Date");
                Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, "Case No");
                Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, "Token Number");
                Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, "Patient Id");
                Fill_Merge_Cell("F", "G", misValue, myExcelWorksheet, "Patient Name");
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, "Mobile Number");
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "SexAge");
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "Fee");
                Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, "Paid Fee");
                Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, "Balance");

                RowCount++;

                
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    // "select B.ID,B.CommanId,B.SaveType,B.EntryDate,B.BillNumber,B.PatientId,P.LastName  +' '+ P.FirstName  +' '+ P.MiddleName as FullName,B.Amount,B.Tax,B.TaxAmount,B.Discount,B.TotalAmount,B.PaymentType,B.ChequeDate,B.ChequeBankName,B.ChequeNumber,B.NEFTDate,B.NEFTBankName,B.NEFTAccountNumber,B.BillStatus,B.PrintFlag,B.PrintCount,B.UserId from Bill B inner join Patient P on P.ID=B.PatientId " + ConcatOption + " and B.EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    AFlag = 0;
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, objRL.String_To_Date(dataGridView1.Rows[i].Cells[1].Value.ToString()));
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[0].Value.ToString());
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[2].Value.ToString());
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[3].Value.ToString());
                    Fill_Merge_Cell("F", "G", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[4].Value.ToString());
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[6].Value.ToString());
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[7].Value.ToString());
                    AFlag=2;
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[8].Value.ToString());
                    Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[9].Value.ToString());
                    Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[10].Value.ToString());
                    AFlag=0;
                    RowCount++;
                    SRNO++;

                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[8].Value)))
                        TotalFee += Convert.ToDouble(dataGridView1.Rows[i].Cells[8].Value.ToString());
                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[9].Value)))
                        TotalFeePaid += Convert.ToDouble(dataGridView1.Rows[i].Cells[9].Value.ToString());
                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[10].Value)))
                        Balance += Convert.ToDouble(dataGridView1.Rows[i].Cells[10].Value.ToString());

                }

                //RowCount++;
                Fill_Merge_Cell("A", "I", misValue, myExcelWorksheet, "Total");
                AFlag=2;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, TotalFee.ToString());
                Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, TotalFeePaid.ToString());
                Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, Balance.ToString());
                AFlag=0;

                RowCount++;

                myExcelWorkbook.Save();

                string PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                const int xlQualityStandard = 0;
                myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                myExcelWorkbook.Close(true, misValue, misValue);
                myExcelApp.Quit();

                objRL.ShowMessage(22, 1);

                DialogResult dr1;
                dr1 = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                if (dr1 == DialogResult.Yes)
                    System.Diagnostics.Process.Start(PDFReport);
                objRL.DeleteExcelFile();
            }
        }

        int AFlag = 0;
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
            Microsoft.Office.Interop.Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            AlingRange1.Merge(val1);
            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            Microsoft.Office.Interop.Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);

            if (AFlag == 0)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            if (AFlag == 1)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            if (AFlag == 2)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            DrawBorder(AlingRange2);

            if (MH_Value)
            {
                AlingRange2.RowHeight = 60;
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                AlingRange2.WrapText = true;
            }
        }
    }
}
