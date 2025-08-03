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
using SPApplication.Comman;

namespace SPApplication.OPD
{
    public partial class Appointment : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        bool FlagDelete = false;
        int TableID = 0;
        string Register = ""; string Sex = ""; int PatientId = 0;
        int RowCount = 0;

        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        string PatientName = "", MobileNumber = "", Address = "";

        public Appointment()
        {
            InitializeComponent();
            objRL.FillColor_Buttons(btnSave, btnClear, btnDelete, btnReport, btnExit);
            objRL.FillColor(lblHeader);
            objRL.FillColor_Buttons_PlusMinus(btnAddPatient);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearAll()
        {
            gbRegisterPatientDetails.Visible = true;
            dtpAppointmentDate.Value = DateTime.Now;
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
        }

        private void ClearDate()
        {
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
        }

        private void ClearPatient()
        {
            txtPatientRegNo.Text = "";
            txtFullName.Text = "";
            txtAddress.Text = "";
            txtMobileNo.Text = "";
            lbSearchPatient.Visible = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            dtpAppointmentDate.CustomFormat = "dd/MM/yyyy hh:mm:ss";
            cbToday.Checked = true;

            ClearAll();
            //objRL.Fill_Staff("Doctor", cmbDoctorName);
            Get_Token_Number();
            dtpAppointmentDate.Focus();
        }

        private void Get_Token_Number()
        {
            TokenNumber = 0;
            DataSet ds = new DataSet();
            objBL.Query = "select MAX(TokenNumber) from Appointment where CancelTag=0 and EntryDate=#" + DateTime.Now.Date.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# ";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0][0])))
                    TokenNumber = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()) + 1;
                else
                    TokenNumber = 1;

                txtTokenNumber.Text = TokenNumber.ToString();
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

        private void Call_Patient_Details()
        {
            if (lbSearchPatient.Items.Count > 0)
            {
                PatientId = Convert.ToInt32(lbSearchPatient.SelectedValue);
                Fill_Patient_Details();
            }
        }

        private void Fill_Patient_ListBox()
        {
            lbSearchPatient.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge from Patient where CancelTag=0 and  PatientName like '%" + txtPatientSearch.Text + "%'  order by PatientName desc";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbSearchPatient.Visible = true;
                lbSearchPatient.DataSource = ds.Tables[0];
                lbSearchPatient.DisplayMember = "PatientName";
                lbSearchPatient.ValueMember = "ID";
            }
        }

        private void Fill_Patient_Details()
        {
            if (PatientId != 0)
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge from Patient where CancelTag=0 and ID=" + PatientId + "";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbSearchPatient.Visible = false;
                    txtPatientRegNo.Text = ds.Tables[0].Rows[0]["ID"].ToString();
                    txtFullName.Text = ds.Tables[0].Rows[0]["PatientName"].ToString();
                    txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                    txtMobileNo.Text = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                    txtSexRegister.Text = ds.Tables[0].Rows[0]["SexAge"].ToString();
                    lbSearchPatient.Visible = false;
                }
            }
        }

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        private void lbSearchPatient_Leave(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                SaveDB();
                FillGrid();
                ClearAll();
                objRL.ShowMessage(7, 1);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        protected void SaveDB()
        {
            PatientName = txtFullName.Text;
            MobileNumber = txtMobileNo.Text;
            Address = txtAddress.Text;
            Sex = txtSexRegister.Text;

            if (cbIsSpecial.Checked)
                PatientType = "Special";
            else
                PatientType = "Regular";

            if (TableID != 0)
                if (FlagDelete == true)
                    objBL.Query = "update Appointment set CancelTag=1 where ID=" + TableID + "";
                else
                    objBL.Query = "update Appointment set EntryDate='" + DateTime.Now.Date.ToShortDateString() + "',TokenNumber=" + txtTokenNumber.Text + ",AppointmentDate='" + dtpAppointmentDate.Value + "',PatientId=" + PatientId + ",PatientType='" + PatientType + "',UserId=" + BusinessLayer.UserId_Static + " where ID=" + TableID + "";
            else
                objBL.Query = "insert into Appointment(EntryDate,TokenNumber,AppointmentDate,PatientId,PatientType,UserId) values('" + DateTime.Now.Date.ToShortDateString() + "'," + txtTokenNumber.Text + ",'" + dtpAppointmentDate.Value + "'," + PatientId + ",'" + PatientType + "'," + BusinessLayer.UserId_Static + ")";

            objBL.Function_ExecuteNonQuery();
        }

        int TokenNumber = 1;

        private bool Validation()
        {
            return false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                DialogResult dr;
                dr = MessageBox.Show("Do yo want to delete this record", "Delete Record", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    FlagDelete = true;
                    SaveDB();
                    ClearAll();
                    FillGrid();
                    objRL.ShowMessage(9, 1);
                }
                else
                    ClearAll();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        protected void FillGrid()
        {
            dgvAppointment.DataSource = null;
            DataSet ds = new DataSet();
            if (!SearchFlag)
                objBL.Query = "select A.ID,A.EntryDate as [Date],A.TokenNumber as [Token Number],A.AppointmentDate as [Appointment Date and Time],A.PatientId as [Patient ID],P.PatientName as [Patient Name],P.Address,P.MobileNumber as [Mobile No],P.SexAge,A.PatientType from Appointment A inner join Patient P on P.ID=A.PatientId where A.CancelTag=0 and P.CancelTag=0 and A.EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# ";
            else
                objBL.Query = "select A.ID,A.EntryDate as [Date],A.TokenNumber as [Token Number],A.AppointmentDate as [Appointment Date and Time],A.PatientId as [Patient ID],P.PatientName as [Patient Name],P.Address,P.MobileNumber as [Mobile No],P.SexAge,A.PatientType from Appointment A inner join Patient P on P.ID=A.PatientId where A.CancelTag=0 and P.CancelTag=0 and A.EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and P.PatientName like '%" + txtSearchPatientGrid.Text + "%'  ";

            ds = objBL.ReturnDataSet();
            {
                //0 A.ID,
                //1 A.EntryDate,
                //2 A.TokenNumber,
                //3 A.AppointmentDate,
                //4 A.PatientId,
                //5 P.PatientName,
                //6 P.Address,
                //7 P.MobileNumber,
                //8 P.SexAge
                //9 A.Patient Type

                dgvAppointment.DataSource = ds.Tables[0];
                lblTotalCount.Text = "Total Count-" + ds.Tables[0].Rows.Count;
                dgvAppointment.Columns[0].Visible = false;
                
                dgvAppointment.Columns[1].Width = 120;
                dgvAppointment.Columns[2].Width = 110;
                dgvAppointment.Columns[3].Width = 200;
                dgvAppointment.Columns[4].Width = 90;
                dgvAppointment.Columns[5].Width = 200;
                dgvAppointment.Columns[6].Width = 200;
                dgvAppointment.Columns[7].Width = 150;
                dgvAppointment.Columns[8].Width = 100;
            }
        }

        private void cbToday_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToday.Checked == true)
            {
                ClearDate();
                FillGrid();
            }
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            FillGrid();
        }

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
            FillGrid();
        }

        bool SearchFlag = false;

        private void txtSearchPatientGrid_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchPatientGrid.Text != "")
                SearchFlag = true;
            else
                SearchFlag = false;

            FillGrid();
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

            if (MH_Value == true)
                AlingRange2.RowHeight = 60;
        }


        private void btnReport_Click(object sender, EventArgs e)
        {
            if (dgvAppointment.Rows.Count > 0)
            {
                //0 A.ID,
                //1 A.EntryDate,
                //2 A.TokenNumber,
                //3 A.AppointmentDate,
                //4 A.PatientId,
                //5 P.PatientName,
                //6 P.Address,
                //7 P.MobileNumber,
                //8 P.SexAge
                //9 A.Patient Type

                RowCount = 4;
                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "Appointment.xlsx";
                objRL.Form_ReportFileName = "Appointment-" + RedundancyLogics.OPD_RegistrationNo + "-";
                objRL.Form_DestinationReportFilePath = "\\Appointment\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                //A3
                myExcelWorksheet.get_Range("A3", misValue).Formula = "Appointment Date from: " + dtpFromDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "-to-" + dtpToDate.Value.ToString(RedundancyLogics.SystemDateFormat);

                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Token.No.");
                Fill_Merge_Cell("B", "C", misValue, myExcelWorksheet, "Date & Time");
                Fill_Merge_Cell("D", "F", misValue, myExcelWorksheet, "Name of Patient");
                Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, "Sex/Age");
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, "Mobile");
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Patient Type");
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "Address");
                RowCount++;

                for (int i = 0; i < dgvAppointment.Rows.Count; i++)
                {
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, dgvAppointment.Rows[i].Cells[2].Value.ToString());
                    Fill_Merge_Cell("B", "C", misValue, myExcelWorksheet, dgvAppointment.Rows[i].Cells[3].Value.ToString());
                    Fill_Merge_Cell("D", "F", misValue, myExcelWorksheet, dgvAppointment.Rows[i].Cells[5].Value.ToString());
                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, dgvAppointment.Rows[i].Cells[8].Value.ToString());
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dgvAppointment.Rows[i].Cells[7].Value.ToString());
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dgvAppointment.Rows[i].Cells[9].Value.ToString());
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dgvAppointment.Rows[i].Cells[6].Value.ToString());
                    RowCount++;
                    //SRNO++;
                }

                RowCount++;
                myExcelWorkbook.Save();

                string PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                const int xlQualityStandard = 0;
                myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                myExcelWorkbook.Close(true, misValue, misValue);
                myExcelApp.Quit();

                objRL.ShowMessage(22, 1);

                DialogResult dr;
                dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                    System.Diagnostics.Process.Start(PDFReport);
                objRL.DeleteExcelFile();
            }
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            Master.StaffMaster objForm = new StaffMaster();
            objForm.ShowDialog(this);
        }



        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            Patient objForm = new Patient();
            objForm.ShowDialog(this);
        }

        string PatientType = "Regular";

        private void cbIsSpecial_CheckedChanged(object sender, EventArgs e)
        {
            if (cbIsSpecial.Checked)
                PatientType = "Special";
            else
                PatientType = "Regular";
        }
    }
}
