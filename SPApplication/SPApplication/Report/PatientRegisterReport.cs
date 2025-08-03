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
    public partial class PatientRegisterReport : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int PatientId = 0, RowCount_Grid = 0, CurrentRowIndex = 0, TableId = 0;

        bool IDFlag = false, SearchFlag = false, FlagToday = false;
        string SearchBy = string.Empty, Register = string.Empty, Status = string.Empty;
        int RowCount = 18;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public PatientRegisterReport()
        {
            InitializeComponent();
            objDL.Set_Report_Design(this, lblHeader, btnView, btnReport, btnClear, btnExit, BusinessResources.LBL_REPORT_PATIENTREGISTERREPORT);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            FillGrid();
        }

        private void ClearAll()
        {
            cbToday.Checked = true;
            cmbStatus.SelectedIndex = -1;
            cmbRegister.SelectedIndex = -1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        double BillAmount = 0;
        string BillNumber = string.Empty;
        int IpdId = 0;

        private void Get_BillAmount_IndoorPatient()
        {
            BillAmount = 0;
            BillNumber = string.Empty;
            DataSet ds = new DataSet();
            objQL.BillType = "Ipd";
            objQL.PatientId = PatientId;
            objQL.IpdId = IpdId;
            ds = objQL.SP_Bill_FillGrid();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Bill Id"].ToString())))
                    BillNumber = Convert.ToString(ds.Tables[0].Rows[0]["Bill Id"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["TotalAmount"].ToString())))
                    BillAmount = Convert.ToDouble(ds.Tables[0].Rows[0]["TotalAmount"].ToString());
            }
        }

        protected void FillGrid()
        {
            if (cmbRegister.SelectedIndex > -1)
            {
                lblTotalCount.Text = "";
                btnReport.Enabled = false;
                dataGridView1.DataSource = null;
                DataSet ds = new DataSet();
                objQL.SearchText = "";
                objQL.SearchFlag = false;
                objQL.PatientId = PatientId;
                objQL.Register = cmbRegister.Text;
                Register = objQL.Register;
                objQL.Status = cmbStatus.Text;
                objQL.FromDate = dtpFromDate.Value;
                objQL.ToDate = dtpToDate.Value;
                ds = objQL.SP_IPD_FillGrid_Report();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    dataGridView1.DataSource = ds.Tables[0];

                    // IPD Register
                    //0	I.Id as 'IPD ID',
                    //1	I.EntryDate as 'Date',
                    //2	I.EntryTime as 'Time',
                    //3	I.Status, 
                    //4	I.Register,
                    //5	 I.PatientId, 
                    //6	P.PatientName as "Patient Name",
                    //7	P.Address as "Address",
                    //8	P.MobileNumber as "Mobile No",
                    //9	P.EmailId as "Email Id", 
                    //10	P.Sex, 
                    //11	P.DOB, 
                    //12	 P.Age,

                    dataGridView1.Columns[9].Visible = false;
                    dataGridView1.Columns[11].Visible = false;
                    dataGridView1.Columns[13].Visible = false;
                    dataGridView1.Columns[0].Width = 80;
                    dataGridView1.Columns[1].Width = 80;
                    dataGridView1.Columns[2].Width = 80;
                    dataGridView1.Columns[3].Width = 80;
                    dataGridView1.Columns[4].Width = 100;
                    dataGridView1.Columns[5].Width = 100;
                    dataGridView1.Columns[6].Width = 200;
                    dataGridView1.Columns[7].Width = 150;
                    dataGridView1.Columns[8].Width = 120;
                    dataGridView1.Columns[10].Width = 80;
                    dataGridView1.Columns[12].Width = 80;

                    if (Register == BusinessResources.INDOOR_REGISTER)
                    {
                        //13	IR.Id as 'IndoorId',
                        //14  IR.Diagnosis, 
                        //15  IR.AdmitDate as 'Admit Date', 
                        //16  IR.AdmitTime as 'Admit Time', 
                        //17  IR.DischargeDate as 'Discharge Date',  
                        //18  IR.DischargeTime as 'Discharge Time' 
                       //19   I.Id as 'Bill Amount',
                       //20 I.Id as 'Bill No'

                       // gbIndoorRegister.Visible = true;
                        dataGridView1.Columns[14].Width = 150;
                        dataGridView1.Columns[15].Width = 120;
                        dataGridView1.Columns[16].Width = 120;
                        dataGridView1.Columns[17].Width = 120;
                        dataGridView1.Columns[18].Width = 120;

                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["IPD ID"].ToString())))
                            {
                                IpdId = Convert.ToInt32(ds.Tables[0].Rows[i]["IPD ID"].ToString());
                                PatientId = Convert.ToInt32(ds.Tables[0].Rows[i]["PatientId"].ToString());
                                Get_BillAmount_IndoorPatient();

                                dataGridView1.Rows[i].Cells[19].Value = BillAmount.ToString() ;
                                dataGridView1.Rows[i].Cells[20].Value = BillNumber.ToString();
                            }
                        }
                    }
                    else if (Register == BusinessResources.DELIVERY_REGISTER)
                    {
                      //  gbDeliveryRegister.Visible = true;
                        //13	DR.Id as 'DeliveryId', 
                        //14	DR.Gravida, 
                        //15	DR.HusbandName as 'Husband Name', 
                        //16	DR.HusbandMobileNo as 'Husband Mobile No', 
                        //17	DR.Address, 
                        //18	DR.DeliveryDate as 'Delivery Date', 
                        //19	DR.DeliveryTime as 'Delivery Time', 
                        //20	DR.BabySex as 'Baby Sex', 
                        //21	DR.Weight as 'Baby Weight', 
                        //22	DR.DeliveryType as 'Delivery Type'
                        dataGridView1.Columns[14].Width = 80;
                        dataGridView1.Columns[15].Width = 120;
                        dataGridView1.Columns[16].Width = 120;
                        dataGridView1.Columns[17].Width = 150;
                        dataGridView1.Columns[18].Width = 120;
                        dataGridView1.Columns[19].Width = 120;
                        dataGridView1.Columns[20].Width = 120;
                        dataGridView1.Columns[21].Width = 120;
                        dataGridView1.Columns[22].Width = 120;
                    }
                    else if (Register == BusinessResources.MTP_REGISTER)
                    {
                       // gbMTPRegister.Visible = true;
                        //13	MR.Id as 'MTP Id',
                        //14	MR.WifeOf as 'Wife of', 
                        //15	MR.WifeOfMobileNo as 'Mobile No', 
                        //16	MR.Age,
                        //17	MR.Address, 
                        //18	MR.Gravida, 
                        //19	MR.Caste, 
                        //20	MR.LMP, 
                        //21	MR.Weeks, 
                        //22	MR.BabySex as 'Baby Sex', 
                        //23	MR.Nos, 
                        //24	MR.Method, 
                        //25	MR.Indication,
                        //26	MR.MaritalStatus as 'Marital Status'
                        dataGridView1.Columns[14].Width = 150;
                        dataGridView1.Columns[15].Width = 120;
                        dataGridView1.Columns[16].Width = 50;
                        dataGridView1.Columns[17].Width = 150;
                        dataGridView1.Columns[18].Width = 100;
                        dataGridView1.Columns[19].Width = 100;
                        dataGridView1.Columns[20].Width = 100;
                        dataGridView1.Columns[21].Width = 100;
                        dataGridView1.Columns[22].Width = 120;
                        dataGridView1.Columns[23].Width = 60;
                        dataGridView1.Columns[24].Width = 120;
                        dataGridView1.Columns[25].Width = 120;
                        dataGridView1.Columns[26].Width = 120;
                    }
                    else if (Register == BusinessResources.ABORTION_REGISTER)
                    {
                        //gbAbortionRegister.Visible = true;
                        //13	AR.Id as 'AbortionId',
                        //14	AR.Gravida, 
                        //15	AR.Caste, 
                        //16	AR.Age, 
                        //17	AR.Diagnosis, 
                        //18	AR.LMP, 
                        //19	AR.Weeks, 
                        //20	AR.AbortionDate as 'Abortion Date', 
                        //21	AR.PreviousChild as 'Previous Child'
                        dataGridView1.Columns[14].Width = 100;
                        dataGridView1.Columns[15].Width = 100;
                        dataGridView1.Columns[16].Width = 50;
                        dataGridView1.Columns[17].Width = 200;
                        dataGridView1.Columns[18].Width = 100;
                        dataGridView1.Columns[19].Width = 100;
                        dataGridView1.Columns[20].Width = 120;
                        dataGridView1.Columns[21].Width = 120;
                    }
                    lblTotalCount.Text = "Total-" + dataGridView1.Rows.Count.ToString();
                    dataGridView1.DefaultCellStyle.SelectionBackColor = objDL.GetBackgroundColor();
                    btnReport.Enabled = true;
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

        private void RegisterReport_Load(object sender, EventArgs e)
        {
            ClearAll();
        }

        double TotalAmount = 0; int SRNO = 1;
        DateTime DischargeDate, AdmitDate;

        private void IndoorRegister_Report()
        {
            using (new CursorWait())
            {
                SRNO = 1;
                RowCount = 4;
                TotalAmount = 0; 

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "IndoorRegister.xlsx";
                objRL.Form_ReportFileName = "IndoorRegisterReport";
                objRL.Form_DestinationReportFilePath = "\\Indoor Register Report\\" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY) + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;
               
                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString() + ", " + objQL.ClinicAddress.ToString() + ", " + objQL.ClinicContactNumber;

                myExcelWorksheet.get_Range("A2", misValue).Formula = "Indoor Register From Date-" + dtpFromDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " to " + dtpToDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) +" Report Date-" +DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY);
                //0	I.Id as 'IPD ID',
                //1	I.EntryDate as 'Date',
                //2	I.EntryTime as 'Time',
                //3	I.Status, 
                //4	I.Register,
                //5	 I.PatientId, 
                //6	P.PatientName as "Patient Name",
                //7	P.Address as "Address",
                //8	P.MobileNumber as "Mobile No",
                //9	P.EmailId as "Email Id", 
                //10	P.Sex, 
                //11	P.DOB, 
                //12	 P.Age,
                //13	IR.Id as 'IndoorId',
                //14  IR.Diagnosis, 
                //15  IR.AdmitDate as 'Admit Date', 
                //16  IR.AdmitTime as 'Admit Time', 
                //17  IR.DischargeDate as 'Discharge Date',  
                //18  IR.DischargeTime as 'Discharge Time' 
                //19   I.Id as 'Bill Amount',
                //20 I.Id as 'Bill No'
                
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[0].Value.ToString())));
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[6].Value.ToString())));
                    AFlag = 1;
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[7].Value.ToString())));
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[8].Value.ToString())));
                    AFlag = 0;
                    Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[14].Value.ToString())));
                    AFlag = 1;
                    DischargeDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[15].Value.ToString());
                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, DischargeDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));
                    AdmitDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[17].Value.ToString());
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, AdmitDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[20].Value.ToString());
                    AFlag = 2;
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[19].Value.ToString());
                    RowCount++;
                    SRNO++;

                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[19].Value)))
                        TotalAmount += Convert.ToDouble(dataGridView1.Rows[i].Cells[19].Value.ToString());
                }
                AFlag = 0;
                Fill_Merge_Cell("A", "I", misValue, myExcelWorksheet, "Total Amount");
                AFlag = 2;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, TotalAmount.ToString());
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
               // objRL.DeleteExcelFile();
                ClearAll();
            }
        }
        
        private void DeliveryRegister_Report()
        {
            using (new CursorWait())
            {
                SRNO = 1;
                RowCount = 4;
                TotalAmount = 0;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "DeliveryRegister.xlsx";
                objRL.Form_ReportFileName = "DeliveryRegisterReport";
                objRL.Form_DestinationReportFilePath = "\\Delivery Register Report\\" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY) + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString() + ", " + objQL.ClinicAddress.ToString() + ", " + objQL.ClinicContactNumber;

                myExcelWorksheet.get_Range("A2", misValue).Formula = "Delivery Register From Date-" + dtpFromDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " to " + dtpToDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " Report Date-" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY);

                //0	I.Id as 'IPD ID',
                //1	I.EntryDate as 'Date',
                //2	I.EntryTime as 'Time',
                //3	I.Status, 
                //4	I.Register,
                //5	 I.PatientId, 
                //6	P.PatientName as "Patient Name",
                //7	P.Address as "Address",
                //8	P.MobileNumber as "Mobile No",
                //9	P.EmailId as "Email Id", 
                //10	P.Sex, 
                //11	P.DOB, 
                //12	 P.Age,
                //13	DR.Id as 'DeliveryId', 
                //14	DR.Gravida, 
                //15	DR.HusbandName as 'Husband Name', 
                //16	DR.HusbandMobileNo as 'Husband Mobile No', 
                //17	DR.Address, 
                //18	DR.DeliveryDate as 'Delivery Date', 
                //19	DR.DeliveryTime as 'Delivery Time', 
                //20	DR.BabySex as 'Baby Sex', 
                //21	DR.Weight as 'Baby Weight', 
                //22	DR.DeliveryType as 'Delivery Type'

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[0].Value.ToString())));
                    AFlag = 0;
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[6].Value.ToString())));
                    AFlag = 1;
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[12].Value.ToString())));
                    AFlag = 0;
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[14].Value.ToString())));
                    Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[15].Value.ToString())));
                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[17].Value.ToString())));
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[16].Value.ToString())));
                    AFlag = 1;
                    DischargeDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[18].Value.ToString());
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, DischargeDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));
                    AdmitDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[19].Value.ToString());
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, AdmitDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));

                    Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[20].Value.ToString())));
                    Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[21].Value.ToString())));
                    Fill_Merge_Cell("M", "M", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[22].Value.ToString())));
                     
                    RowCount++;
                    SRNO++;
                }
         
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
                // objRL.DeleteExcelFile();
                ClearAll();
            }
        }

        private void MTPRegister_Report()
        {
            using (new CursorWait())
            {
                SRNO = 1;
                RowCount = 5;
                TotalAmount = 0;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "MTPRegister.xlsx";
                objRL.Form_ReportFileName = "MTPRegisterReport";
                objRL.Form_DestinationReportFilePath = "\\MTP Register Report\\" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY) + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString() + ", " + objQL.ClinicAddress.ToString() + ", " + objQL.ClinicContactNumber;

                myExcelWorksheet.get_Range("A2", misValue).Formula = "MTP Register From Date-" + dtpFromDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " to " + dtpToDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " Report Date-" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY);

                //0	I.Id as 'IPD ID',
                //1	I.EntryDate as 'Date',
                //2	I.EntryTime as 'Time',
                //3	I.Status, 
                //4	I.Register,
                //5	 I.PatientId, 
                //6	P.PatientName as "Patient Name",
                //7	P.Address as "Address",
                //8	P.MobileNumber as "Mobile No",
                //9	P.EmailId as "Email Id", 
                //10 P.Sex, 
                //11 P.DOB, 
                //12 P.Age,
                //13	MR.Id as 'MTP Id',
                //14	MR.WifeOf as 'Wife of', 
                //15	MR.WifeOfMobileNo as 'Mobile No', 
                //16	MR.Age,
                //17	MR.Address, 
                //18	MR.Gravida, 
                //19	MR.Caste, 
                //20	MR.LMP, 
                //21	MR.Weeks, 
                //22	MR.BabySex as 'Baby Sex', 
                //23	MR.Nos, 
                //24	MR.Method, 
                //25	MR.Indication,
                //26	MR.MaritalStatus as 'Marital Status'

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    DischargeDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[1].Value.ToString());
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, DischargeDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));
                  //  Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[1].Value.ToString())));
                    AFlag = 0;
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[6].Value.ToString())));
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[14].Value.ToString())));
                    AFlag = 1;
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[16].Value.ToString())));
                    Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[18].Value.ToString())));
                    AFlag = 0;
                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[19].Value.ToString())));
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[17].Value.ToString())));
                    AFlag = 0;
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[15].Value.ToString())));
                    AFlag = 1;
                    DischargeDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[20].Value.ToString());
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, DischargeDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));
                    Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[21].Value.ToString())));

                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[22].Value.ToString())))
                    {
                        string checkMF = Convert.ToString(dataGridView1.Rows[i].Cells[22].Value.ToString());

                        if(checkMF=="Male")
                            Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, "1");
                        else
                            Fill_Merge_Cell("M", "M", misValue, myExcelWorksheet, "0");

                        if (checkMF == "Female")
                            Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, "1");
                        else
                            Fill_Merge_Cell("M", "M", misValue, myExcelWorksheet, "0");
                    }
                    AFlag = 0;
                    Fill_Merge_Cell("N", "N", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[24].Value.ToString())));
                    Fill_Merge_Cell("O", "O", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[25].Value.ToString())));
                    Fill_Merge_Cell("P", "P", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[26].Value.ToString())));
                    RowCount++;
                    SRNO++;
                }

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
                // objRL.DeleteExcelFile();
                ClearAll();
            }
        }

        private void AbortionRegister_Report()
        {
            using (new CursorWait())
            {
                SRNO = 1;
                RowCount = 5;
                TotalAmount = 0;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "AbortionRegister.xlsx";
                objRL.Form_ReportFileName = "AbortionRegisterReport";
                objRL.Form_DestinationReportFilePath = "\\Abortion Register Report\\" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY) + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString() + ", " + objQL.ClinicAddress.ToString() + ", " + objQL.ClinicContactNumber;

                myExcelWorksheet.get_Range("A2", misValue).Formula = "Abortion Register From Date-" + dtpFromDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " to " + dtpToDate.Value.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + " Report Date-" + DateTime.Now.Date.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY);

                //0	I.Id as 'IPD ID',
                //1	I.EntryDate as 'Date',
                //2	I.EntryTime as 'Time',
                //3	I.Status, 
                //4	I.Register,
                //5	 I.PatientId, 
                //6	P.PatientName as "Patient Name",
                //7	P.Address as "Address",
                //8	P.MobileNumber as "Mobile No",
                //9	P.EmailId as "Email Id", 
                //10 P.Sex, 
                //11 P.DOB, 
                //12 P.Age,
                //13	AR.Id as 'AbortionId',
                //14	AR.Gravida, 
                //15	AR.Caste, 
                //16	AR.Age, 
                //17	AR.Diagnosis, 
                //18	AR.LMP, 
                //19	AR.Weeks, 
                //20	AR.AbortionDate as 'Abortion Date', 
                //21	AR.PreviousChild as 'Previous Child'

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    AFlag = 1;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    DischargeDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[1].Value.ToString());
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, DischargeDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));
                    //Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[1].Value.ToString())));
                    AFlag = 0;
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[6].Value.ToString())));
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[12].Value.ToString())));
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[8].Value.ToString())));
                    Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[7].Value.ToString())));
                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[14].Value.ToString())));
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[17].Value.ToString())));
                    AFlag = 1;
                    DischargeDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[18].Value.ToString());
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, DischargeDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, objRL.CheckNullReturnString(Convert.ToString(dataGridView1.Rows[i].Cells[19].Value.ToString())));
                    DischargeDate = Convert.ToDateTime(dataGridView1.Rows[i].Cells[20].Value.ToString());
                    Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, DischargeDate.ToString(BusinessResources.DATEFORMAT_DDMMMYYYY));

                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[21].Value.ToString())))
                    {
                        string checkMF = Convert.ToString(dataGridView1.Rows[i].Cells[21].Value.ToString());

                        if (checkMF == "Male")
                            Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, "1");
                        else
                            Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, "0");

                        if (checkMF == "Female")
                            Fill_Merge_Cell("M", "M", misValue, myExcelWorksheet, "1");
                        else
                            Fill_Merge_Cell("M", "M", misValue, myExcelWorksheet, "0");
                    }
                    RowCount++;
                    SRNO++;
                }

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
                // objRL.DeleteExcelFile();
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
            if (dataGridView1.Rows.Count > 0)
            {
                if (Register == BusinessResources.INDOOR_REGISTER)
                {
                    IndoorRegister_Report();
                }
                else if (Register == BusinessResources.DELIVERY_REGISTER)
                {
                    DeliveryRegister_Report();
                }
                else if (Register == BusinessResources.MTP_REGISTER)
                {
                    MTPRegister_Report();
                }
                else if (Register == BusinessResources.ABORTION_REGISTER)
                {
                    AbortionRegister_Report();
                }
                else
                {

                }
            }
        }
    }
}
