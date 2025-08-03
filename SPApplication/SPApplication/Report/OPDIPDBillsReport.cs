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
    public partial class OPDIPDBillsReport : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        bool FlagToday = false;
        int RowCount = 18;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public OPDIPDBillsReport()
        {
            InitializeComponent();
            objDL.Set_Report_Design(this, lblHeader, btnView, btnReport, btnClear, btnExit, objQL.BillType + " " + BusinessResources.LBL_HEADER_BILLSREPORT);
            btnReport.Text = BusinessResources.BTN_REPORT;
            btnView.Text = BusinessResources.BTN_VIEW;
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
            cbSelectAll.Checked = true;
            cmbParticulars.SelectedIndex = -1;
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
            dataGridView1.DataSource = null;
            lblTotalCount.Text = "";
            btnReport.Enabled = false;
            dataGridView1.DataSource = null;
            cbToday.Focus();
        }

        private void Fill_Particulars()
        {
            cmbParticulars.DataSource = null;
            DataSet ds = new DataSet();
            objQL.SearchFlag = false;
            objQL.SearchText = "";
            ds = objQL.SP_BillParticularsMaster_FillGrid();
            if (ds.Tables[0].Rows.Count > 0)
            {
                cmbParticulars.DataSource = ds.Tables[0];
                cmbParticulars.ValueMember = "ID";
                cmbParticulars.DisplayMember = "BillParticulars";
                cmbParticulars.SelectedIndex = -1;
            }
        }

        private void BillCollectionReport_Load(object sender, EventArgs e)
        {
            ClearAll();
            Fill_Particulars();
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            cbToday.Checked = true;
            cbSelectAll.Checked = true;
             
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
                objQL.FromDate = dtpFromDate.Value;
                objQL.ToDate = dtpToDate.Value;

                if (!cbSelectAll.Checked)
                    objQL.BillParticularsId = Convert.ToInt32(cmbParticulars.SelectedValue);
                else
                    objQL.BillParticularsId = 0;
 
                ds = objQL.SP_Bill_Report();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblTotalCount.Text = "Total Count-" + ds.Tables[0].Rows.Count.ToString();
                    dataGridView1.DataSource = ds.Tables[0];

                    //0 B.BillDate as 'Date',
                    //1 B.ID as 'Bill ID',
                    //2 B.OpdId as 'OPD ID',
                    //3 B.PatientId,
                    //4 P.PatientName,
                    //5 P.MobileNumber,
                    //6 BPM.BillParticulars,
                    //7 BT.Amount 

                    dataGridView1.Columns[0].Width = 100;
                    dataGridView1.Columns[1].Width = 80;
                    dataGridView1.Columns[2].Width = 80;
                    dataGridView1.Columns[3].Width = 120;
                    dataGridView1.Columns[4].Width = 220;
                    dataGridView1.Columns[5].Width = 110;
                    dataGridView1.Columns[6].Width = 250;
                    dataGridView1.Columns[7].Width = 100;

                    lblTotalCount.Text = "Total Count-" + dataGridView1.Rows.Count.ToString();
                    double TotalFee = 0;
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[7].Value)))
                            TotalFee += Convert.ToDouble(dataGridView1.Rows[i].Cells[7].Value);
                    }
                    lblTotalFee.Text = "Total Fee-" + TotalFee.ToString();
                    btnReport.Enabled = true;
                }
                else
                {
                    objRL.ShowMessage(30, 4);
                    return;
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Report();
        }

        double TotalFee = 0;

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

        private void ExcelReport()
        {
            using (new CursorWait())
            {
                int SRNO = 1;
                RowCount = 5;
                TotalFee = 0;


                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "BillCollectionReport.xlsx";
                objRL.Form_ReportFileName = "BillCollectionReport";
                objRL.Form_DestinationReportFilePath = "\\Bill Collection Report\\" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY) + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString();

                myExcelWorksheet.get_Range("A3", misValue).Formula = "Date-" + dtpFromDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " to " + dtpToDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                //0 B.BillDate as 'Date',
                //1 B.ID as 'Bill ID',
                //2 B.OpdId as 'OPD ID',
                //3 B.PatientId,
                //4 P.PatientName,
                //5 P.MobileNumber,
                //6 BPM.BillParticulars,
                //7 BT.Amount 
                
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    // "select B.ID,B.CommanId,B.SaveType,B.EntryDate,B.BillNumber,B.PatientId,P.LastName  +' '+ P.FirstName  +' '+ P.MiddleName as FullName,B.Amount,B.Tax,B.TaxAmount,B.Discount,B.TotalAmount,B.PaymentType,B.ChequeDate,B.ChequeBankName,B.ChequeNumber,B.NEFTDate,B.NEFTBankName,B.NEFTAccountNumber,B.BillStatus,B.PrintFlag,B.PrintCount,B.UserId from Bill B inner join Patient P on P.ID=B.PatientId " + ConcatOption + " and B.EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    AFlag = 0;
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, objRL.String_To_Date(dataGridView1.Rows[i].Cells[0].Value.ToString()));
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[1].Value.ToString());
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[2].Value.ToString());
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[3].Value.ToString());
                    Fill_Merge_Cell("F", "G", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[4].Value.ToString());
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[5].Value.ToString());
                    Fill_Merge_Cell("I", "K", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[6].Value.ToString());
                    AFlag = 2;
                    Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[7].Value.ToString());
                    AFlag = 0;
                    RowCount++;
                    SRNO++;

                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[7].Value)))
                        TotalFee += Convert.ToDouble(dataGridView1.Rows[i].Cells[7].Value.ToString());
                }

                //RowCount++;
                Fill_Merge_Cell("A", "K", misValue, myExcelWorksheet, "Total");
                AFlag = 2;
                Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, TotalFee.ToString());
                AFlag = 0;

                RowCount++;

                myExcelWorkbook.Save();

                string PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                const int xlQualityStandard = 0;
                myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                myExcelWorkbook.Close(true, misValue, misValue);
                myExcelApp.Quit();

                //objRL.ShowMessage(22, 1);
                System.Diagnostics.Process.Start(PDFReport);

                //DialogResult dr1;
                //dr1 = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                //if (dr1 == DialogResult.Yes)
                //    System.Diagnostics.Process.Start(PDFReport);
                objRL.DeleteExcelFile();
                ClearAll();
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

        private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (cbSelectAll.Checked)
            {
                cmbParticulars.SelectedIndex = -1;
                cmbParticulars.Enabled = false;
            }
            else
            {
                cmbParticulars.SelectedIndex = -1;
                cmbParticulars.Enabled = true;
                Fill_Particulars();
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ExcelReport();
        }
    }
}
