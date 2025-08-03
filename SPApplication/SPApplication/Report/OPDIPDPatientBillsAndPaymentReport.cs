using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayerUtility;
using Microsoft.Office.Interop.Excel;
using SPApplication.Authentication;

namespace SPApplication.Report
{
    public partial class OPDIPDPatientBillsAndPaymentReport : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();
        int PatientId = 0, TableId = 0;

        public OPDIPDPatientBillsAndPaymentReport()
        {
            InitializeComponent();
            objDL.Set_Report_Design(this, lblHeader, btnView, btnReport, btnClear, btnExit, objQL.BillType + ": " + BusinessResources.LBL_HEADER_PATIENTBILLPAYMENTREPORT);
        }

        bool IDFlag = false, SearchFlag = false;
        string SearchBy = string.Empty;

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSearchID.Text != "")
            {
                SearchFlag = true;
                SearchBy = "ID";
                IDFlag = true;
                PatientId = Convert.ToInt32(txtSearchID.Text);
                Fill_Patient_Details();

            }
            else
            {
                PatientId = 0;
                IDFlag = false;
                SearchFlag = false;
            }
        }

        string PatientName = string.Empty;
        string EmailId = string.Empty;
        string PatientDetails = string.Empty;

        private void Fill_Patient_Details()
        {
            if (PatientId != 0)
            {
                DataSet ds = new DataSet();
                objQL.PatientId = PatientId;
                objQL.SearchText = "";
                ds = objQL.SP_Patient_Select_by_PatientId_PatientName();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbSearchPatient.Visible = false;
                    PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    objRL.PatientId = PatientId;

                    objQL.Set_Patient_ReachTextBox_ByPatientId(rtbDetails, PatientId);
                    lbSearchPatient.Visible = false;
                    PatientName = objQL.PatientName; // ds.Tables[0].Rows[0]["PatientName"].ToString();
                 
                    //rtbDetails.Text = PatientDetails.ToString();

                    //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Balance"])))
                    //    txtPendingAmount.Text = ds.Tables[0].Rows[0]["Balance"].ToString();

                    //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Balance"])))
                    //    objQL.Balance = Convert.ToDouble(ds.Tables[0].Rows[0]["Balance"].ToString());

                    //PatientDetails = "Patient ID-           " + ds.Tables[0].Rows[0]["ID"].ToString() + System.Environment.NewLine;
                    //PatientDetails += "Case Paper No.-  " + ds.Tables[0].Rows[0]["CasePaperNo"].ToString() + System.Environment.NewLine;
                    //PatientDetails += "Patient Name-    " + ds.Tables[0].Rows[0]["PatientName"].ToString() + System.Environment.NewLine;
                    //PatientDetails += "Address-             " + ds.Tables[0].Rows[0]["Address"].ToString() + System.Environment.NewLine;
                    //PatientDetails += "Mobile No.-        " + ds.Tables[0].Rows[0]["MobileNumber"].ToString() + System.Environment.NewLine;
                    //PatientDetails += "Sex/Age-               " + ds.Tables[0].Rows[0]["SexAge"].ToString() + System.Environment.NewLine;
                    //PatientDetails += "EmailId-               " + ds.Tables[0].Rows[0]["EmailId"].ToString();

                    //if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["EmailId"])))
                     if (!string.IsNullOrEmpty(Convert.ToString(objQL.EmailId)))
                    {
                        EmailId = objQL.EmailId.ToString();
                        lblEmailId.Text = EmailId.ToString();
                        cbEmail.Visible = true;
                    }
                    else
                    {
                        cbEmail.Checked = false;
                        cbEmail.Visible = false;
                        EmailId = "";
                        lblEmailId.Text = "";
                    }
                }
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
            rtbDetails.Text = "";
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

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Call_Patient_Details();
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            Call_Patient_Details();
        }

        private void Call_Patient_Details()
        {
            if (lbSearchPatient.Items.Count > 0)
            {
                PatientId = Convert.ToInt32(lbSearchPatient.SelectedValue);
                Fill_Patient_Details();
            }
        }

        double   TreatmentAmount = 0, PaymentAmount = 0;
        private void btnView_Click(object sender, EventArgs e)
        {
            if (PatientId != 0)
            {
                TreatmentAmount = 0; PaymentAmount = 0;
                TreatmentPayment();
                Payment();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        int SrNo = 1, dgvReceiptRow = 0;

        private void TreatmentPayment()
        {
            SrNo = 1;
            dgvReceiptRow = 0;
            TreatmentAmount = 0;
            dgvTreatment.Rows.Clear();
            DataSet ds = new DataSet();
            objQL.FromDate = dtpFromDate.Value;
            objQL.ToDate = dtpToDate.Value;
            objQL.PatientId = PatientId;
            ds = objQL.SP_Bill_Report_By_PatientID_Date();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCountReceipt.Text = "Total Count : " + ds.Tables[0].Rows.Count;

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvTreatment.Rows.Add();
                    dgvTreatment.Rows[dgvReceiptRow].Cells["clmSrNoTreatment"].Value = SrNo.ToString();
                    dgvTreatment.Rows[dgvReceiptRow].Cells["clmDateTreatment"].Value = ds.Tables[0].Rows[i]["Date"].ToString();
                    dgvTreatment.Rows[dgvReceiptRow].Cells["clmParticularsTreatment"].Value = "Bill No-" + ds.Tables[0].Rows[i]["ID"].ToString();
                    dgvTreatment.Rows[dgvReceiptRow].Cells["clmPaymentModeTreatment"].Value = ds.Tables[0].Rows[i]["PaymentType"].ToString();
                    dgvTreatment.Rows[dgvReceiptRow].Cells["clmAmountTreatment"].Value = ds.Tables[0].Rows[i]["Amount"].ToString();
                    TreatmentAmount += Convert.ToDouble(ds.Tables[0].Rows[i]["Amount"].ToString());
                    dgvReceiptRow++;
                    SrNo++;
                }
                txtTreatmentTotal.Text = TreatmentAmount.ToString();
            }
        }

        private void Payment()
        {
            SrNo = 1;
            dgvReceiptRow = 0;
            PaymentAmount = 0;
            dgvPayment.Rows.Clear();
            DataSet ds = new DataSet();
            objQL.FromDate = dtpFromDate.Value;
            objQL.ToDate = dtpToDate.Value;
            objQL.PatientId = PatientId;
            ds = objQL.SP_Payment_By_PatientId_By_Date();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCountReceipt.Text = "Total Count : " + ds.Tables[0].Rows.Count;

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvPayment.Rows.Add();
                    dgvPayment.Rows[dgvReceiptRow].Cells["clmSrNoPayment"].Value = SrNo.ToString();
                    dgvPayment.Rows[dgvReceiptRow].Cells["clmDatePayment"].Value = ds.Tables[0].Rows[i]["PaymentDate"].ToString();
                    dgvPayment.Rows[dgvReceiptRow].Cells["clmParticularsPayment"].Value = ds.Tables[0].Rows[i]["Naration"].ToString();
                    dgvPayment.Rows[dgvReceiptRow].Cells["clmPaymentModePayment"].Value = ds.Tables[0].Rows[i]["PaymentMode"].ToString();
                    dgvPayment.Rows[dgvReceiptRow].Cells["clmAmountPayment"].Value = ds.Tables[0].Rows[i]["PaidAmount"].ToString();
                    PaymentAmount += Convert.ToDouble(ds.Tables[0].Rows[i]["PaidAmount"].ToString());
                    dgvReceiptRow++;
                    SrNo++;
                }
                txtPaymentTotal.Text = PaymentAmount.ToString();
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

        private void ClearAll()
        {
            dgvTreatment.Rows.Clear();
            dgvPayment.Rows.Clear();
            txtPatientSearch.Text = "";
            txtSearchID.Text = "";
            lbSearchPatient.DataSource = null;
            rtbDetails.Text = "";
            txtPendingAmount.Text = "";
            txtTreatmentTotal.Text = "";
            txtPaymentTotal.Text = "";
            cbToday.Checked = true;
            cbEmail.Checked = false;
            cbToday.Focus();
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

        private void PatientPaymentReport_Load(object sender, EventArgs e)
        {
            ClearAll();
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

        private void btnReport_Click(object sender, EventArgs e)
        {
            using (new CursorWait())
            {
                ExcelReport();
            }
        }

        int RowCount = 6, SRNO = 1, AFlag = 0;
        bool MH_Value = false;
        Microsoft.Office.Interop.Excel.Application myExcelApp;
        Microsoft.Office.Interop.Excel.Workbooks myExcelWorkbooks;
        Microsoft.Office.Interop.Excel.Workbook myExcelWorkbook;
        DateTime dtString;
        string DateString = "";

        private void ExcelReport()
        {
            object misValue = System.Reflection.Missing.Value;

            if (dgvTreatment.Rows.Count > 0)
            {

                //objRL.FillCompanyData();

                myExcelApp = new Microsoft.Office.Interop.Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;

                objRL.Form_ExcelFileName = "PatientPendingPayment.xlsx";
                objRL.Form_DestinationReportFilePath = "Patient Pending Payment\\" + PatientName + "\\";

                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Microsoft.Office.Interop.Excel.Worksheet myExcelWorksheet = (Microsoft.Office.Interop.Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString();
                myExcelWorksheet.get_Range("A2", misValue).Formula = "Treatment and Paid Amount Report- " + dtpFromDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " To Date: " + dtpToDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                myExcelWorksheet.get_Range("A3", misValue).Formula = "Patient Name-" + PatientName.ToString();
                myExcelWorksheet.get_Range("J2", misValue).Formula = "Date-" + DateTime.Now.Date.ToString("dd/MMM/yyyy");
                RowCount = 6;


                SRNO = 1;
                for (int i = 0; i < dgvTreatment.Rows.Count; i++)
                {
                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    dtString = Convert.ToDateTime(dgvTreatment.Rows[i].Cells["clmDateTreatment"].Value);
                    DateString = dtString.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, DateString);
                    AFlag = 0;
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, dgvTreatment.Rows[i].Cells["clmParticularsTreatment"].Value.ToString());
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dgvTreatment.Rows[i].Cells["clmPaymentModeTreatment"].Value.ToString());
                    AFlag = 2;
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, dgvTreatment.Rows[i].Cells["clmAmountTreatment"].Value.ToString());
                    RowCount++;
                    SRNO++;
                    AFlag = 0;
                }

                Fill_Merge_Cell("A", "D", misValue, myExcelWorksheet, "Treatment Total");
                AFlag = 2;
                Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, TreatmentAmount.ToString());

                SRNO = 1; RowCount = 6;
                for (int i = 0; i < dgvPayment.Rows.Count; i++)
                {
                    AFlag = 1;
                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, SRNO.ToString());
                    dtString = Convert.ToDateTime(dgvPayment.Rows[i].Cells["clmDatePayment"].Value);
                    DateString = dtString.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, DateString);
                    AFlag = 0;
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dgvPayment.Rows[i].Cells["clmParticularsPayment"].Value.ToString());
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dgvPayment.Rows[i].Cells["clmPaymentModePayment"].Value.ToString());
                    AFlag = 2;
                    Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, dgvPayment.Rows[i].Cells["clmAmountPayment"].Value.ToString());
                    RowCount++;
                    SRNO++;
                    AFlag = 0;
                }
                AFlag = 0;
                Fill_Merge_Cell("G", "J", misValue, myExcelWorksheet, "Total Payment Received");
                AFlag = 2;
                Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, PaymentAmount.ToString());
                RowCount++;
                AFlag = 0;
                Fill_Merge_Cell("G", "J", misValue, myExcelWorksheet, "Total Pending Amount");
                AFlag = 2;
                Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, txtPendingAmount.Text.ToString());

                myExcelWorkbook.Save();

                string PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                const int xlQualityStandard = 0;
                myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);

                myExcelWorkbook.Close(true, misValue, misValue);
                myExcelApp.Quit();

                System.Diagnostics.Process.Start(PDFReport);

                if (!string.IsNullOrEmpty(EmailId) && cbEmail.Checked)
                {
                    objRL.EmailId_RL = EmailId;
                    objRL.Subject_RL = "Patient Treatment and Payment Details Report";
                    //string body = "<div><p>Dear " + objRL.CustomerName_Customer + " <p/><br/> <p>Please find attachment of pdf file.</p><br/><p>Thanks,</p><br/><p>" + objRL.CI_CompanyName + "</p></div>";
                    string body = "<div><p>Dear " + PatientName + ",<p/><p>Please find attachment of pdf file.</p><p>Thanks,</p><p>" + objQL.ClinicName.ToString() + "</p></div>";

                    objRL.Body_RL = body;// "Dear " + RedundancyLogics.SupplierName + ", " + System.Environment.NewLine + " PFA..!" + System.Environment.NewLine + " Thanks, " + System.Environment.NewLine + " " + objRL.CompanyName;
                    objRL.FilePath_RL = PDFReport;
                    objRL.SendEMail();
                }
                objRL.DeleteExcelFile();
            }
        }

        protected void DrawBorder(Range Functionrange)
        {
            Borders borders = Functionrange.Borders;
            //borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Microsoft.Office.Interop.Excel.XlBorderWeight.xlHairline;
            borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop].LineStyle = Microsoft.Office.Interop.Excel.XlBorderWeight.xlHairline;
            borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Microsoft.Office.Interop.Excel.XlBorderWeight.xlHairline;
            borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].LineStyle = Microsoft.Office.Interop.Excel.XlBorderWeight.xlHairline;
            borders.Weight = 1D;
        }

        bool AmountFlag = false;
        protected void Fill_Merge_Cell(string Cell1, string Cell2, object val1, Microsoft.Office.Interop.Excel.Worksheet myExcelWorksheet, string SetValue)
        {
            Cell1 = Cell1 + RowCount;
            Cell2 = Cell2 + RowCount;
            Microsoft.Office.Interop.Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            AlingRange1.Merge(val1);
            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            Microsoft.Office.Interop.Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);

            if (AFlag == 0)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            else if (AFlag == 1)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            else if (AFlag == 2)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            DrawBorder(AlingRange2);

            if (MH_Value == true)
            {
                AlingRange2.RowHeight = 40;
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                AlingRange2.WrapText = true;
            }
        }

        private void cbEmail_CheckedChanged(object sender, EventArgs e)
        {
            if (cbEmail.Checked)
            {
                bool EmailFlag=false;
                DataSet ds = new DataSet();
                ds = objQL.SP_EmailCredentials_Select();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EmailId"].ToString()) && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Password"].ToString()))
                    {
                        lblEmailId.Visible = true;
                        lblEmailId.Text = EmailId.ToString();
                        EmailFlag = false;
                    }
                    else
                        EmailFlag = true;
                }
                else
                    EmailFlag = true;

                if (EmailFlag)
                {
                    EmailCredentials objForm = new EmailCredentials();
                    objForm.ShowDialog(this);
                }
            }
            else
            {
                lblEmailId.Visible = false;
                lblEmailId.Text = "";
            }
        }
    }
}
