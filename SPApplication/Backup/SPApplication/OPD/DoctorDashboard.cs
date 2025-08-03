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
using System.Data.OleDb;

namespace SPApplication.OPD
{
    public partial class DoctorDashboard : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        bool FlagDelete = false, ReturnFlag = false;
        int TableID = 0;
        string Register = ""; string Sex = ""; int PatientId = 0;
        int RowCount = 0;
        int RowCount_Grid = 0, CurrentRowIndex = 0;
        int TreatmentId = 0;
        int MedicineId = 0;
        double Fee = 0, PaidFee = 0, Balance = 0, TotalPending = 0;
        int TokenNumber = 0;
        int DoctorId = 0;
        string TokenPatientName = string.Empty;
        int AppointmentId = 0;
        string PatientName = string.Empty;
        string DoctorName = string.Empty;
        string MobileNumber = string.Empty;
        double FeeTotal = 0, PaidFeeTotal = 0, PendingFeeTotal = 0;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public DoctorDashboard()
        {
            InitializeComponent();
            objRL.FillColor_Buttons(btnSave, btnClear, btnDelete, btnReport, btnExit);
            //objRL.FillColor(lblHeader);
            objRL.FillColor_Buttons_PlusMinus(btnSavePatient);
            objRL.FillColor_Buttons_PlusMinus(btnTreatment);
        }

        private void FillAppointmentList()
        {
            lbTokenList.DataSource = null;
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,EntryDate,IsRegister,AppointmentDate,PatientId,TokenNumber &'-'& PatientName as [ConcatAll],Address,Sex,MobileNumber,CloseTag,UserId from Appointment where CancelTag=0 and =#" + + "#  ";

            objBL.Query = "select A.ID,A.EntryDate as [Date],A.TokenNumber &'-'& PatientName as [ConcatAll],A.AppointmentDate as [Appointment Date and Time],A.PatientId,P.Address,P.MobileNumber as [Mobile No],P.SexAge from Appointment A inner join Patient P on P.ID=A.PatientId where A.CancelTag=0 and P.CancelTag=0 and A.EntryDate=#" + DateTime.Now.Date.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and P.ID Not In(select PatientId from OPD where EntryDate=#" + dtpDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#)";

            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbTokenList.DataSource = ds.Tables[0];
                lbTokenList.DisplayMember = "ConcatAll";
                lbTokenList.ValueMember = "ID";
            }
        }

        private string state = string.Empty;
        
        private void DoctorDashboard_Load(object sender, EventArgs e)
        {
            FillAppointmentList();
            rtbTreatment.Text = "";
            Get_OPD_Number();
            cbToday.Checked = true;
            FillGrid();
            //SimpleTest();
            //state = System.Drawing.Color.Blue.ToString();
            //txtAdvice.Text = state.ToString();
        }

        int OPDNumber = 0;

        private void Get_OPD_Number()
        {
            OPDNumber = objRL.ReturnMaxID("OPD");
            txtOPDNumber.Text = OPDNumber.ToString();
        }

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            ClearPatient();
            dataGridView1.DataSource = null;
            if (txtPatientSearch.Text != "")
                Fill_Patient_ListBox();
            else
                lbSearchPatient.Visible = false;
        }

        private void Fill_Patient_ListBox()
        {
            lbSearchPatient.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge from Patient where CancelTag=0 and PatientName like '%" + txtPatientSearch.Text + "%' order by PatientName desc";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbSearchPatient.Visible = true;
                lbSearchPatient.DataSource = ds.Tables[0];
                lbSearchPatient.DisplayMember = "PatientName";
                lbSearchPatient.ValueMember = "ID";
            }
        }

        private void Fill_Medicine_ListBox()
        {
            lbMedicine.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,MedicineName from Medicine where CancelTag=0 and MedicineName like '%" + txtMedicineSearch.Text + "%' order by MedicineName desc";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbMedicine.Visible = true;
                lbMedicine.DataSource = ds.Tables[0];
                lbMedicine.DisplayMember = "MedicineName";
                lbMedicine.ValueMember = "ID";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void lbSearchPatient_Leave(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        private void ClearPatient()
        {
            CommanId = 0;
            PatientId = 0;
            lbSearchPatient.Visible = false;
            txtPatientName.Text = "";
            txtAddress.Text = "";
            txtMobileNumber.Text = "";
            txtMFAge.Text = "";
            txtID.Text = "";
        }

        private void ClearMedicine()
        {
            //rtbTreatment.Text = "";
            lbMedicine.Visible = false;
        }

        int OPDId = 0, CommanId = 0;

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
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

        private void Fill_Patient_Details()
        {
            if (PatientId != 0)
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,Balance,UserId from Patient where CancelTag=0 and ID=" + PatientId + "";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbSearchPatient.Visible = false;
                    PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    objRL.PatientId = PatientId;

                    txtID.Text = ds.Tables[0].Rows[0]["ID"].ToString();
                    txtPatientName.Text = ds.Tables[0].Rows[0]["PatientName"].ToString();
                    //RedundancyLogics.PatientRegistrationNumber = txtPatientRegNo.Text.ToString();
                    txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                    txtMobileNumber.Text = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                    txtMFAge.Text = ds.Tables[0].Rows[0]["SexAge"].ToString();
                    //dtpDOB.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["DOB"].ToString());
                    //lblSex.Text = "Sex-" + ds.Tables[0].Rows[0]["Sex"].ToString();

                    if(!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Balance"])))
                    {
                        Balance = Convert.ToDouble(ds.Tables[0].Rows[0]["Balance"].ToString());
                        txtBalance.Text =Balance.ToString();
                    }

                    //RedundancyLogics.PatientAddress = txtAddress.Text;
                    //RedundancyLogics.PatientMobileNumber = txtMobileNo.Text;
                    //RedundancyLogics.PatientAge = ds.Tables[0].Rows[0]["Age"].ToString() + " years.";
                    //RedundancyLogics.DateOfBirth = dtpDOB.Value;

                    //lblAge.Text = "Age-" + ds.Tables[0].Rows[0]["Age"].ToString() + " years.";

                    //objRL.Fill_Patient_RichTextBox(rtbPatientDetails);
                    //rtbPatientDetails.Text = objRL.OutputLabel;

                    lbSearchPatient.Visible = false;
                    btnSave.Visible = true;
                    Get_Patient_Pending_Amount();
                }
            }
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            Patient objForm = new Patient();
            objForm.ShowDialog(this);
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        //private void txtSearchPatientId_TextChanged(object sender, EventArgs e)
        //{
        //    ClearPatient();
        //    if (txtSearchPatientId.Text.Trim() != "")
        //    {
        //        PatientId = Convert.ToInt32(txtSearchPatientId.Text);
        //        Fill_Patient_Details();
        //    }

        //}



        private void btnTreatment_Click(object sender, EventArgs e)
        {
            TreatmentAdd objForm = new TreatmentAdd();
            objForm.ShowDialog(this);

            if (!string.IsNullOrEmpty(objRL.Treatment_Add))
                rtbTreatment.Text = objRL.Treatment_Add.ToString();
        }

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            Medicine objForm = new Medicine();
            objForm.ShowDialog(this);
        }

        private void txtFee_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtFee);
        }

        private void txtPaidFee_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtPaidFee);
        }

        private void txtBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtBalance);
        }

        //private void lbTreatment_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //        Call_Patient_Details();
        //}

        private void Call_Medicine_Details()
        {
            txtMedicineHidden.Text = "";
            if (lbMedicine.Items.Count > 0)
            {
                MedicineId = Convert.ToInt32(lbMedicine.SelectedValue);
                txtMedicineHidden.Text = lbMedicine.Text;
                Fill_Medicine_Details();
            }
        }


        private bool ValidationMedicine()
        {
            objEP.Clear();

            if (txtMedicineSearch.Text == "")
            {
                ReturnFlag = true;
                txtMedicineSearch.Focus();
            }
            else
                ReturnFlag = false;

            if (txtQty.Text == "")
            {
                ReturnFlag = true;
                //txtQty.Focus();
            }
            else
                ReturnFlag = false;

            if (!cbMorning.Checked && !cbAfternoon.Checked && !cbNight.Checked)
            {
                ReturnFlag = true;
                //cbMorning.Focus();
                //cbAfternoon.Focus();
                //cbNight.Focus();
            }
            else
                ReturnFlag = false;

            if (!rbBeforeMeal.Checked && !rbAfterMeal.Checked)
            {
                ReturnFlag = true;
                //rbBeforeMeal.Focus();
                //rbAfterMeal.Focus();
            }
            else
                ReturnFlag = false;

            return ReturnFlag;
        }

        string ScheduleM = string.Empty;
        string ScheduleA = string.Empty;
        string ScheduleN = string.Empty;
        string qty = string.Empty;
        string Timmings = string.Empty;
        string ConcatAll = string.Empty;


        private void Clear_Medicile_Value()
        {
            Qty = string.Empty; 
            Meal = string.Empty; 
            Schedule = string.Empty;
            txtQty.Text = "";
            cbMorning.Checked = false; cbAfternoon.Checked = false; cbNight.Checked = false;
            rbBeforeMeal.Checked = false; rbAfterMeal.Checked = false;
        }

        int MCount = 0;

        private void Fill_Medicine_Details()
        {
            //Clear_Medicile_Value();
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,MedicineType,MedicineName,Dose,Qty,Meal,Schedule from Medicine where CancelTag=0 and MedicineName='" + txtMedicineHidden.Text + "'";
            objBL.Query = "select ID,MedicineType,MedicineName,Dose,Qty,Meal,Schedule from Medicine where CancelTag=0 and MedicineName='" + txtMedicineHidden.Text + "'";

            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["ID"])))
                {
                    MedicineIdArray[MCount] = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    MCount++;
                }
                
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Qty"])))
                    Qty = Convert.ToString(ds.Tables[0].Rows[0]["Qty"]);

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Meal"])))
                    Meal = Convert.ToString(ds.Tables[0].Rows[0]["Meal"]);

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Schedule"])))
                    Schedule = Convert.ToString(ds.Tables[0].Rows[0]["Schedule"]);

                txtQty.Text = Qty;

                if (Meal == "BM")
                    rbBeforeMeal.Checked = true;
                else
                    rbAfterMeal.Checked = true;

                if (Schedule.Length == 3)
                {
                    cbMorning.Checked = true;
                    cbAfternoon.Checked = true;
                    cbNight.Checked = true;
                }
                else if (Schedule.Length < 3)
                {
                    if (Schedule.Contains("M"))
                        cbMorning.Checked = true;
                    if (Schedule.Contains("A"))
                        cbAfternoon.Checked = true;
                    if (Schedule.Contains("N"))
                        cbNight.Checked = true;
                }

                if (cbMorning.Checked)
                    ScheduleM = "1-";
                else
                    ScheduleM = "0-";

                if (cbAfternoon.Checked)
                    ScheduleA = "1-";
                else
                    ScheduleA = "0-";

                if (cbNight.Checked)
                    ScheduleN = "1";
                else
                    ScheduleN = "0";

                qty = txtQty.Text;

                if (rbBeforeMeal.Checked)
                    Timmings = "BM";
                if (rbAfterMeal.Checked)
                    Timmings = "AM";

                ConcatAll = ds.Tables[0].Rows[0]["MedicineName"].ToString() + "  " + ScheduleM + ScheduleA + ScheduleN +"   " + Timmings + "   " + qty + System.Environment.NewLine;

                //if (rtbMedicine.Text != "")
                //    rtbMedicine.Text += ", " + System.Environment.NewLine + ds.Tables[0].Rows[0]["MedicineName"].ToString();
                //else
                //    rtbMedicine.Text = ds.Tables[0].Rows[0]["MedicineName"].ToString();

                //rtbMedicine.Text += ConcatAll.ToString();

                lbMedicineInsert.Items.Add(ConcatAll.ToString());
                MedicineCount++;
                lbMedicine.Visible = false;
                txtMedicineSearch.Text = "";
                txtMedicineSearch.Focus();
            }
            else
            {
                //if (!ValidationMedicine())
                //{
                    Save_Medicine();
                    txtMedicineSearch.Focus();
                //}
                //else
                //{
                //    objRL.ShowMessage(17, 4);
                //    return;
                //}
            }
        }

        int MedicineCount = 0;
        private void txtMedicineSearch_TextChanged(object sender, EventArgs e)
        {
            ClearMedicine();
            txtMedicineHidden.Text = "";
            if (txtMedicineSearch.Text != "")
            {
                txtMedicineHidden.Text = txtMedicineSearch.Text;
                Fill_Medicine_ListBox();
            }
            else
                lbMedicine.Visible = false;
        }

        private void lbMedicine_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_Medicine_Details();
                txtMedicineSearch.Focus();
            }
        }

        private void lbMedicine_Click(object sender, EventArgs e)
        {
            Call_Medicine_Details();
            txtMedicineSearch.Focus();
        }


        private void CalculateFee()
        {
            Fee = 0; PaidFee = 0; TotalPending = 0;

            //double.TryParse(txtPendingFee.Text, out PendingFee);
            double.TryParse(txtFee.Text, out Fee);
            double.TryParse(txtPaidFee.Text, out PaidFee);
            TotalPending = Balance + (Fee - PaidFee);
            txtBalance.Text = TotalPending.ToString();
        }

        private void txtFee_TextChanged(object sender, EventArgs e)
        {
            CalculateFee();
        }

        private void txtPaidFee_TextChanged(object sender, EventArgs e)
        {
            CalculateFee();
        }

        private void Get_Patient_Pending_Amount()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,PendingFee from OPD where CancelTag=0 and ID=" + PatientId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PendingFee"].ToString()))
                    Balance = Convert.ToDouble(ds.Tables[0].Rows[0]["PendingFee"].ToString());
                else
                    Balance = 0;

                txtBalance.Text = Balance.ToString();
            }
        }


        private bool Validation()
        {
            objEP.Clear();

            if (txtOPDNumber.Text == "")
            {
                ReturnFlag = true;
                txtOPDNumber.Focus();
            }
            else
                ReturnFlag = false;

            //if (TokenNumber == 0)
            //{
            //    ReturnFlag = true;
            //    btnTokenNumber.Focus();
            //}
            //else
            //    ReturnFlag = false;

            if (PatientId == 0)
            {
                ReturnFlag = true;
                txtPatientSearch.Focus();
            }
            else
                ReturnFlag = false;

            return ReturnFlag;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                if (TableID != 0)
                    objBL.Query = "update OPD set EntryDate='" + dtpDate.Value.ToShortDateString() + "',TokenNumber=" + TokenNumber + ",PatientId=" + PatientId + ",BP='" + txtBP.Text + "',Pulse='" + txtPulse.Text + "',RS='" + txtRS.Text + "',CVS='" + txtCVS.Text + "',PAdvice='" + txtAdvice.Text + "',Allergies='" + txtAllergies.Text + "',Treatment='" + rtbTreatment.Text + "',Medicine='" + lbMedicine.Text + "',Fee='" + txtFee.Text + "',PaidFee='" + txtPaidFee.Text + "',PendingFee='" + txtBalance.Text + "',Notes='" + txtNote.Text + "',UserId=" + BusinessLayer.UserId_Static + " where ID=" + TableID + "";
                else
                    objBL.Query = "insert into OPD(EntryDate,TokenNumber,PatientId,BP,Pulse,RS,CVS,PAdvice,Allergies,Treatment,Medicine,Fee,PaidFee,PendingFee,Notes,UserId) values('" + dtpDate.Value.ToShortDateString() + "', " + TokenNumber + "," + PatientId + ",'" + txtBP.Text + "','" + txtPulse.Text + "','" + txtRS.Text + "','" + txtCVS.Text + "','" + txtAdvice.Text + "','" + txtAllergies.Text + "','" + rtbTreatment.Text + "','" + lbMedicine.Text + "','" + txtFee.Text + "','" + txtPaidFee.Text + "','" + txtBalance.Text + "','" + txtNote.Text + "'," + BusinessLayer.UserId_Static + ")";

                objBL.Function_ExecuteNonQuery();

                if (Convert.ToInt64(txtBalance.Text) > 0)
                {
                    objBL.Query = "Update Patient Balance='"+txtBalance.Text+"' where ID=" + PatientId + " and CancelTag=0";
                    objBL.Function_ExecuteNonQuery();
                }

                objRL.ShowMessage(7, 1);
                FillGrid();
                FillAppointmentList();
                //if (Result > 0)
                //{
                //    if (TableID != 0)
                //    {
                //        objBL.Query = "delete from PatientOPD_Treatment where OPDId=" + TableID + " and CancelTag=0";
                //        objBL.Function_ExecuteNonQuery();

                //        objBL.Query = "delete from PatientOPD_Medicine where OPDId=" + TableID + " and CancelTag=0";
                //        objBL.Function_ExecuteNonQuery();
                //    }
                //}
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void ClearAll()
        {
            txtOPDNumber.Text = "";
            PatientId = 0;
            TreatmentId = 0;
            MedicineId = 0;
            TokenNumber = 0;
            txtFee.Text = "";
            txtPaidFee.Text = "";
            txtBalance.Text = "";
            txtPatientSearch.Text = "";
            txtMedicineSearch.Text = "";
            ClearPatient();
            txtBP.Text = "";
            txtPulse.Text = "";
            txtRS.Text = "CLEAR";
            txtCVS.Text = "";
            txtAdvice.Text = "";
            txtAllergies.Text = "";
            txtTreatment.Text = "";
            txtQty.Text = "";
            cbMorning.Checked = false;
            cbAfternoon.Checked = false;
            cbNight.Checked = false;
            txtMedicineSearch.Text = "";
            txtFee.Text = "";
            txtPaidFee.Text = "";
            txtBalance.Text = "";
            txtNote.Text = "";
            cbToday.Checked = false;
            cbToday.Checked = true;
            Get_OPD_Number();
        }

        bool GridFlag = false;
        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select O.ID,O.EntryDate as [Date],O.TokenNumber,O.PatientId,P.PatientName,P.Address,P.MobileNumber,P.SexAge,O.BP,O.Pulse,O.RS,O.CVS,O.PAdvice,O.Allergies,O.Treatment,O.Medicine,O.Fee,O.PaidFee,O.PendingFee,O.Notes from OPD O inner join Patient P on P.ID=O.PatientId where P.CancelTag=0 and O.CancelTag=0 and O.EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# order by O.EntryDate desc";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                //0 O.ID,
                //1 O.EntryDate as [Date],
                //2 O.TokenNumber,
                //3 O.PatientId,
                //4 P.PatientName,
                //5 P.Address,
                //6 P.MobileNumber,
                //7 P.SexAge,
                //8 O.BP,
                //9 O.Pulse,
                //10 O.RS,
                //11 O.CVS,
                //12 O.PAdvice,
                //13 O.Allergies,
                //14 O.Treatment,
                //15 O.Medicine,
                //16 O.Fee,
                //17 O.PaidFee,
                //18 O.PendingFee,
                //19 O.Notes

                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[2].Visible = false;
                dataGridView1.Columns[3].Visible = false;

                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    dataGridView1.Columns[i].Width = 100;
                }

                dataGridView1.Columns[4].Width = 200;
                dataGridView1.Columns[5].Width = 150;
                dataGridView1.Columns[6].Width = 150;

                lblTotalCount.Text = "Total Count-" + dataGridView1.Rows.Count.ToString();

                double TotalFee = 0;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[17].Value)))
                        TotalFee += Convert.ToDouble(dataGridView1.Rows[i].Cells[17].Value);
                }
                lblTotalFee.Text = "Total Fee-" + TotalFee.ToString();
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RowCount_Grid = dataGridView1.Rows.Count;
                CurrentRowIndex = dataGridView1.CurrentRow.Index;

                if (RowCount_Grid >= 0 && CurrentRowIndex >= 0)
                {
                    ClearAll();
                    btnDelete.Enabled = true;

                    //0 O.ID,
                    //1 O.EntryDate as [Date],
                    //2 O.TokenNumber,
                    //3 O.PatientId,
                    //4 P.PatientName,
                    //5 P.Address,
                    //6 P.MobileNumber,
                    //7 P.SexAge,
                    //8 O.BP,
                    //9 O.Pulse,
                    //10 O.RS,
                    //11 O.CVS,
                    //12 O.PAdvice,
                    //13 O.Allergies,
                    //14 O.Treatment,
                    //15 O.Medicine,
                    //16 O.Fee,
                    //17 O.PaidFee,
                    //18 O.PendingFee
                    //19 O.Note

                    TableID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    txtOPDNumber.Text = TableID.ToString();
                    PatientId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[3].Value);
                    Fill_Patient_Details();

                    txtBP.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                    GridFlag = true; lbBP.Visible = false;
                    txtPulse.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
                    lbPulse.Visible = false;
                    txtRS.Text = dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();
                    lbRS.Visible = false;
                    txtCVS.Text = dataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
                    lbCVS.Visible = false;
                    txtAdvice.Text = dataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
                    lbAdvice.Visible = false;
                    txtAllergies.Text = dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();
                    lbAllergies.Visible = false;
                    rtbTreatment.Text = dataGridView1.Rows[e.RowIndex].Cells[14].Value.ToString();
                    lbTreatment.Visible = false;
                    //lbMedicine.Text = dataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
                    //lbMedicine.Visible = false;
                    lbMedicineInsert.Text = dataGridView1.Rows[e.RowIndex].Cells[15].Value.ToString();
                    txtFee.Text = dataGridView1.Rows[e.RowIndex].Cells[16].Value.ToString();
                    txtPaidFee.Text = dataGridView1.Rows[e.RowIndex].Cells[17].Value.ToString();
                    txtBalance.Text = dataGridView1.Rows[e.RowIndex].Cells[18].Value.ToString();
                    txtNote.Text = dataGridView1.Rows[e.RowIndex].Cells[19].Value.ToString();

                    //lbMedicine.Visible = true;
                    lbMedicineInsert.Visible = true;
                    rtbTreatment.Visible = true;
                }
            }
            catch (Exception ex1)
            {
                objRL.ErrorMessge(ex1.ToString());
                return;
            }
            finally
            {
                GC.Collect();
            }
        }


        private void lbTokenList_Click(object sender, EventArgs e)
        {
            if (lbTokenList.SelectedItems.Count == 1)
            {
                //TokenPatientName = lbTokenList.Text.ToString();//.Text.ToString();//.SelectedItem.ToString();
                //int index2 = TokenPatientName.IndexOf('-');
                //string TN = TokenPatientName.Substring(0, index2);
                //btnTokenNumber.Text = TN.ToString();
                AppointmentId = Convert.ToInt32(lbTokenList.SelectedValue);
                Get_Appointment_Details();
            }
        }

        string Address = string.Empty;
        string MFAge = string.Empty;

        private void Get_Appointment_Details()
        {
            PatientId = 0;
            btnTokenNumber.Text = "";
            txtPatientName.Text = "";
            txtAddress.Text = "";
            txtMobileNumber.Text = "";
            txtMFAge.Text = "";

            PatientName = string.Empty;
            DoctorName = string.Empty;
            MobileNumber = string.Empty;
            DataSet ds = new DataSet();
            objBL.Query = "select A.ID,A.EntryDate,A.TokenNumber,A.AppointmentDate,A.PatientId,P.PatientName,P.Address,P.MobileNumber,P.SexAge,P.Balance,A.UserId from Appointment A inner join Patient P on P.ID=A.PatientId where A.CancelTag=0 and P.CancelTag=0 and A.ID=" + AppointmentId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["PatientName"])))
                {
                    PatientName = ds.Tables[0].Rows[0]["PatientName"].ToString();
                    txtPatientName.Text = PatientName.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Address"])))
                {
                    Address = ds.Tables[0].Rows[0]["Address"].ToString();
                    txtAddress.Text = Address.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["SexAge"])))
                {
                    MFAge = ds.Tables[0].Rows[0]["SexAge"].ToString();
                    txtMFAge.Text = MFAge.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MobileNumber"])))
                {
                    MobileNumber = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                    txtMobileNumber.Text = MobileNumber.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["TokenNumber"])))
                {
                    TokenNumber = Convert.ToInt32(ds.Tables[0].Rows[0]["TokenNumber"].ToString());
                    btnTokenNumber.Text = TokenNumber.ToString();
                }
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["PatientId"])))
                {
                    PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["PatientId"].ToString());
                    Fill_Patient_Details();
                }
                 if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Balance"])))
                {
                    Balance = Convert.ToInt32(ds.Tables[0].Rows[0]["Balance"].ToString());
                    txtBalance.Text = Balance.ToString();
                }
   
            }
        }

        double TotalFee = 0, TotalFeePaid = 0, Balance_Report = 0;

        private void ExcelReport()
        {
            if (dataGridView1.Rows.Count > 0)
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

                    //0 O.ID,
                    //1 O.EntryDate as [Date],
                    //2 O.TokenNumber,
                    //3 O.PatientId,
                    //4 P.PatientName,
                    //5 P.Address,
                    //6 P.MobileNumber,
                    //7 P.SexAge,
                    //8 O.BP,
                    //9 O.Pulse,
                    //10 O.RS,
                    //11 O.CVS,
                    //12 O.PAdvice,
                    //13 O.Allergies,
                    //14 O.Treatment,
                    //15 O.Medicine,
                    //16 O.Fee,
                    //17 O.PaidFee,
                    //18 O.PendingFee,
                    //19 O.Notes

                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                    Fill_Merge_Cell("B", "B", misValue, myExcelWorksheet, "Date");
                    Fill_Merge_Cell("C", "C", misValue, myExcelWorksheet, "Case No.");
                    Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, "Token No.");
                    Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, "Patient Id");
                    Fill_Merge_Cell("F", "G", misValue, myExcelWorksheet, "Patient Name");
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, "Mobile");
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
                        AFlag = 2;
                        Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[16].Value.ToString());
                        Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[17].Value.ToString());
                        Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, dataGridView1.Rows[i].Cells[18].Value.ToString());
                        AFlag = 0;
                        RowCount++;
                        SRNO++;

                        if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[16].Value)))
                            TotalFee += Convert.ToDouble(dataGridView1.Rows[i].Cells[16].Value.ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[17].Value)))
                            TotalFeePaid += Convert.ToDouble(dataGridView1.Rows[i].Cells[17].Value.ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[i].Cells[18].Value)))
                            Balance_Report += Convert.ToDouble(dataGridView1.Rows[i].Cells[18].Value.ToString());
                    }

                    //RowCount++;
                    Fill_Merge_Cell("A", "I", misValue, myExcelWorksheet, "Total");
                    AFlag = 2;
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, TotalFee.ToString());
                    Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, TotalFeePaid.ToString());
                    Fill_Merge_Cell("L", "L", misValue, myExcelWorksheet, Balance_Report.ToString());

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
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ExcelReport();
        }

        int SRNO = 1;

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

        int AFlag = 0;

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

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            if (lbMedicineInsert.Items.Count > 0 && PatientId != 0)
            {
                Report();
            }
        }

        int[] MedicineIdArray=new int[100];
        string Cell = string.Empty;

        private void Report()
        {
            RedundancyLogics.AdmitDate = DateTime.Now.Date;

            object misValue = System.Reflection.Missing.Value;
            myExcelApp = new Excel.Application();
            myExcelWorkbooks = myExcelApp.Workbooks;

            objRL.ClearExcelPath();
            objRL.isPDF = true;
            objRL.Form_ExcelFileName = "Prescription.xlsx";
            objRL.Form_ReportFileName = "Prescription-" + RedundancyLogics.OPD_RegistrationNo + "-";
            objRL.Form_DestinationReportFilePath = "\\Prescription\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
            objRL.Path_Comman();

            myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
            Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

            myExcelWorksheet.get_Range("A1", misValue).Formula = txtPatientName.Text;
            //myExcelWorksheet.get_Range("C6", misValue).Formula = RedundancyLogics.PatientFullName;
            //myExcelWorksheet.get_Range("C7", misValue).Formula = RedundancyLogics.PatientAddress;
            //myExcelWorksheet.get_Range("C9", misValue).Formula = RedundancyLogics.PatientMobileNumber;
            ////myExcelWorksheet.get_Range("C12", misValue).Formula = RedundancyLogics.DateOfBirth;
            //myExcelWorksheet.get_Range("C10", misValue).Formula = RedundancyLogics.PatientAge;

            myExcelWorksheet.get_Range("F1", misValue).Formula = DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat);

            RowCount = 3;

            //for (int i = 0; i < MedicineIdArray.Length; lbMedicineInsert.Items.Count; i++)
            for (int i = 0; i < lbMedicineInsert.Items.Count; i++)
            {
                if (MedicineIdArray[i].ToString() != "0")
                {
                    MedicineName_R = string.Empty;
                    MedicineName_R = MedicineIdArray[i].ToString();
                    Fill_Medicine_Details_Report();

                    Cell = "A" + RowCount;
                    myExcelWorksheet.get_Range(Cell, misValue).Formula = MedicineName_R.ToString();

                    if (Schedule_R.Length == 3)
                    {
                        Cell = "C" + RowCount;
                        myExcelWorksheet.get_Range(Cell, misValue).Formula = "1";

                        Cell = "D" + RowCount;
                        myExcelWorksheet.get_Range(Cell, misValue).Formula = "1";

                        Cell = "E" + RowCount;
                        myExcelWorksheet.get_Range(Cell, misValue).Formula = "1";


                    }
                    else if (Schedule_R.Length < 3)
                    {
                        if (Schedule.Contains("M"))
                        {
                            Cell = "C" + RowCount;
                            myExcelWorksheet.get_Range(Cell, misValue).Formula = "1";
                        }
                        if (Schedule.Contains("A"))
                        {
                            Cell = "D" + RowCount;
                            myExcelWorksheet.get_Range(Cell, misValue).Formula = "1";
                        }
                        if (Schedule.Contains("N"))
                        {
                            Cell = "E" + RowCount;
                            myExcelWorksheet.get_Range(Cell, misValue).Formula = "1";
                        }
                    }

                    int TempCount = 0;
                    if (Meal_R == "BM")
                    {
                        TempCount = RowCount - 1;
                        Cell = "G" + RowCount;
                        myExcelWorksheet.get_Range(Cell, misValue).Formula = ((char)0x221A).ToString();
                        Cell = "H" + TempCount;
                        myExcelWorksheet.get_Range(Cell, misValue).Formula = Qty_R.ToString();
                       
                    }

                    if (Meal_R == "AM")
                    {
                        Cell = "G" + RowCount;
                        myExcelWorksheet.get_Range(Cell, misValue).Formula = ((char)0x221A).ToString();
                        
                        Cell = "H" + RowCount;
                        myExcelWorksheet.get_Range(Cell, misValue).Formula = Qty_R.ToString();
                    }


                    RowCount = RowCount + 2;
                }
            }

            myExcelWorksheet.get_Range("A15", misValue).Formula = txtBP.Text;
            myExcelWorksheet.get_Range("D15", misValue).Formula = txtPulse.Text;
            myExcelWorksheet.get_Range("F15", misValue).Formula = txtRS.Text;
            myExcelWorksheet.get_Range("G15", misValue).Formula = "CSV" + txtCVS.Text;
            myExcelWorksheet.get_Range("A16", misValue).Formula = "Note-" + txtNote.Text;

            //myExcelWorksheet.get_Range("G7", misValue).Formula = txtOPDNumber.Text;
            //myExcelWorksheet.get_Range("G8", misValue).Formula = RedundancyLogics.PatientRegistrationNumber;
            ////myExcelWorksheet.get_Range("G9", misValue).Formula = RedundancyLogics.Patient_ID;
            //myExcelWorksheet.get_Range("B12", misValue).Formula = rtbMedicine.Text;

            myExcelWorkbook.Save();
            PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");

            const int xlQualityStandard = 0;
            myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
            myExcelWorkbook.Close(true, misValue, misValue);
            myExcelApp.Quit();

            //objRL.ShowMessage(22, 1);

            //DialogResult dr;
            //dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
            //if (dr == DialogResult.Yes)
            //    System.Diagnostics.Process.Start(objRL.RL_DestinationPath);

            System.Diagnostics.Process.Start(PDFReport);
            //objRL.DeleteExcelFile();
        }

        string MedicineName_R = string.Empty;
        string MedicineType_R = string.Empty;
        string Dose_R = string.Empty;
        string Qty_R = string.Empty;
        string Meal_R = string.Empty;
        string Schedule_R = string.Empty;
       
        private void Fill_Medicine_Details_Report()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,MedicineType,MedicineName,Dose,Qty,Meal,Schedule from Medicine where CancelTag=0 and ID=" + MedicineName_R + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MedicineType"])))
                    MedicineType_R = ds.Tables[0].Rows[0]["MedicineType"].ToString();

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MedicineName"])))
                    MedicineName_R = ds.Tables[0].Rows[0]["MedicineName"].ToString();

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Dose"])))
                    Dose_R = ds.Tables[0].Rows[0]["Dose"].ToString();

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Qty"])))
                    Qty_R = ds.Tables[0].Rows[0]["Qty"].ToString();

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Meal"])))
                    Meal_R = ds.Tables[0].Rows[0]["Meal"].ToString();

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Schedule"])))
                    Schedule_R = ds.Tables[0].Rows[0]["Schedule"].ToString();
            }
        }

        string PDFReport = string.Empty;




        private void SimpleTest()
        {
            // cmd = new SqlCommand("SELECT FirstName FROM Employees", con);
            //con.Open();

            objBL.Connect();
            objBL.Query = "select  P.PatientName from Appointment A inner join Patient P on P.ID=A.PatientId where A.CancelTag=0 and P.CancelTag=0";
            //objBL.Query = "select PatientName from Appointment";

            OleDbCommand objCmd = new OleDbCommand(objBL.Query, objBL.objCon);
            OleDbDataReader reader = objCmd.ExecuteReader();

            AutoCompleteStringCollection MyCollection = new AutoCompleteStringCollection();
            while (reader.Read())
            {
                MyCollection.Add(reader.GetString(0));
            }
            txtBP.AutoCompleteCustomSource = MyCollection;
            objBL.objCon.Close();
        }

        private void txtBP_TextChanged(object sender, EventArgs e)
        {
            //Call_AC();
            Clear_BP();

            if (txtBP.Text != "")
            {
                if (BPId == 0)
                    Fill_BP_ListBox();
                else
                    BPId = 0;
            }
            else
            {
                BPId = 0;
                lbBP.Visible = false;
            }
        }

        private void Fill_BP_ListBox()
        {
            lbBP.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,BP from BPMaster where CancelTag=0 and BP like '%" + txtBP.Text + "%' order by BP desc";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbBP.Visible = true;
                lbBP.DataSource = ds.Tables[0];
                lbBP.DisplayMember = "BP";
                lbBP.ValueMember = "ID";
            }
        }

        private void Clear_BP()
        {
            //txtBP.Text = "";
            lbBP.Visible = false;
        }

        AutoCompleteStringCollection ACSC = new AutoCompleteStringCollection();

        private void Call_AC()
        {
            try
            {
                objBL.Connect();
                objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,UserId  from Patient where CancelTag=0 and PatientName like '%" + txtBP.Text + "%' order by PatientName desc";
                OleDbCommand objCmd = new OleDbCommand(objBL.Query, objBL.objCon);

                //SqlCommand sqm = new SqlCommand("SELECT Location FROM DBO.Incident WHERE Location LIKE '%@Location%' ", new SqlConnection("data source=.;database=A police control system;uid=sa;pwd=sql"));
                //sqm.Connection.Open();
                //objCmd.Parameters.Add("@Location", OleDbType.VarChar).Value = txtBP.Text;
                //SqlDataReader sdr = sqm.ExecuteReader();

                OleDbDataReader sdr = objCmd.ExecuteReader();

                if (sdr.HasRows == true)
                {
                    while (sdr.Read())
                    {
                        ACSC.Add(sdr["PatientName"].ToString());
                    }
                }
                objBL.objCon.Close();
                txtBP.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtBP.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtBP.AutoCompleteCustomSource = ACSC;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtBP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                lbBP.Focus();
            }

            if (e.KeyCode == Keys.Tab)
            {
                BPId = 0;
                txtPulse.Focus();
            }
        }

        private void lbBP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_BP();
                txtPulse.Focus();
            }
        }

        private void Call_BP()
        {
            if (lbBP.Items.Count > 0)
            {
                BPId = Convert.ToInt32(lbBP.SelectedValue);
                Fill_BP_Details();
            }
        }

        string BP = string.Empty;
        int BPId = 0;

        private void Fill_BP_Details()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,BP from BPMaster where CancelTag=0 and ID=" + BPId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                BP = ds.Tables[0].Rows[0]["BP"].ToString();
                BPId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtBP.Text = BP.ToString();
                lbBP.Visible = false;
            }
        }

        private void txtBP_Leave(object sender, EventArgs e)
        {
            if (txtBP.Text != "")
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,BP from BPMaster where CancelTag=0 and BP='" + txtBP.Text + "'";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into BPMaster(BP,UserId) values('" + txtBP.Text + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                }
            }
        }

        int PulseId = 0; string Pulse = string.Empty;
        private void txtPulse_TextChanged(object sender, EventArgs e)
        {
            Clear_Pulse();

            if (txtPulse.Text != "")
            {
                if (PulseId == 0)
                    Fill_Pulse_ListBox();
                else
                    PulseId = 0;
            }
            else
            {
                PulseId = 0;
                lbPulse.Visible = false;
            }
        }

        private void Clear_Pulse()
        {
            //txtBP.Text = "";
            lbPulse.Visible = false;
        }

        private void Fill_Pulse_ListBox()
        {
            lbPulse.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Pulse from PulseMaster where CancelTag=0 and Pulse like '%" + txtPulse.Text + "%' order by Pulse desc";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbPulse.Visible = true;
                lbPulse.DataSource = ds.Tables[0];
                lbPulse.DisplayMember = "Pulse";
                lbPulse.ValueMember = "ID";
            }
        }

        private void txtPulse_Leave(object sender, EventArgs e)
        {
            if (txtPulse.Text != "")
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,Pulse from PulseMaster where CancelTag=0 and Pulse='" + txtPulse.Text + "'";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into PulseMaster(Pulse,UserId) values('" + txtPulse.Text + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                }
            }
        }

        private void Fill_Pulse_Details()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Pulse from PulseMaster where CancelTag=0 and ID=" + PulseId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                Pulse = ds.Tables[0].Rows[0]["Pulse"].ToString();
                PulseId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtPulse.Text = Pulse.ToString();
                lbPulse.Visible = false;
            }
        }

        private void lbPulse_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_Pulse();
                txtRS.Focus();
            }
        }

        private void Call_Pulse()
        {
            if (lbPulse.Items.Count > 0)
            {
                PulseId = Convert.ToInt32(lbPulse.SelectedValue);
                Fill_Pulse_Details();
            }
        }

        int RSId = 0; string RS = string.Empty;


        private void txtRS_TextChanged(object sender, EventArgs e)
        {
            Clear_RS();

            if (txtRS.Text != "")
            {
                if (RSId == 0)
                    Fill_RS_ListBox();
                else
                    RSId = 0;
            }
            else
            {
                RSId = 0;
                lbRS.Visible = false;
            }
        }

        private void Clear_RS()
        {
            //txtBP.Text = "";
            lbRS.Visible = false;
        }

        private void Fill_RS_ListBox()
        {
            lbRS.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,RS from RSMaster where CancelTag=0 and RS like '%" + txtPulse.Text + "%' order by RS";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbRS.Visible = true;
                lbRS.DataSource = ds.Tables[0];
                lbRS.DisplayMember = "RS";
                lbRS.ValueMember = "ID";
            }
        }

        private void txtRS_Leave(object sender, EventArgs e)
        {
            if (txtRS.Text != "")
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,RS from RSMaster where CancelTag=0 and RS='" + txtRS.Text + "'";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into RSMaster(RS,UserId) values('" + txtRS.Text + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                }
            }
        }

        private void Fill_RS_Details()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,RS from RSMaster where CancelTag=0 and ID=" + RSId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                RS = ds.Tables[0].Rows[0]["RS"].ToString();
                RSId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtRS.Text = RS.ToString();
                lbRS.Visible = false;
            }
        }

        private void lbRS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_CVS();
                txtAdvice.Focus();
            }
        }

        private void Call_RS()
        {
            if (lbRS.Items.Count > 0)
            {
                RSId = Convert.ToInt32(lbRS.SelectedValue);
                Fill_RS_Details();
            }
        }

        private void txtRS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                lbRS.Focus();
            }

            if (e.KeyCode == Keys.Tab)
            {
                RSId = 0;
                txtCVS.Focus();
            }

        }

        private void txtPulse_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                lbPulse.Focus();
            }

            if (e.KeyCode == Keys.Tab)
            {
                PulseId = 0;
                txtRS.Focus();
            }
        }

        int CVSId = 0; string CVS = string.Empty;

        private void txtCSV_TextChanged(object sender, EventArgs e)
        {
            Clear_CVS();

            if (txtCVS.Text != "")
            {
                if (CVSId == 0)
                    Fill_CVS_ListBox();
                else
                    CVSId = 0;
            }
            else
            {
                CVSId = 0;
                lbCVS.Visible = false;
            }
        }

        private void Clear_CVS()
        {
            //txtBP.Text = "";
            lbCVS.Visible = false;
        }

        private void Fill_CVS_ListBox()
        {
            lbCVS.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,CVS from CVSMaster where CancelTag=0 and CVS like '%" + txtCVS.Text + "%' order by CVS";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbCVS.Visible = true;
                lbCVS.DataSource = ds.Tables[0];
                lbCVS.DisplayMember = "CVS";
                lbCVS.ValueMember = "ID";
            }
        }

        private void txtCVS_Leave(object sender, EventArgs e)
        {
            if (txtCVS.Text != "")
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,CVS from CVSMaster where CancelTag=0 and CVS='" + txtCVS.Text + "'";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into CVSMaster(CVS,UserId) values('" + txtCVS.Text + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                }
            }
        }

        private void Fill_CVS_Details()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,CVS from CVSMaster where CancelTag=0 and ID=" + CVSId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                CVS = ds.Tables[0].Rows[0]["CVS"].ToString();
                CVSId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtCVS.Text = CVS.ToString();
                lbCVS.Visible = false;
            }
        }

        private void lbCVS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_CVS();
                txtCVS.Focus();
            }
        }

        private void Call_CVS()
        {
            if (lbCVS.Items.Count > 0)
            {
                CVSId = Convert.ToInt32(lbCVS.SelectedValue);
                Fill_CVS_Details();
            }
        }

        private void txtCVS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                lbCVS.Focus();
            }

            if (e.KeyCode == Keys.Tab)
            {
                CVSId = 0;
                txtCVS.Focus();
            }
        }

        int AdviceId = 0; string Advice = string.Empty;

        private void txtAdvice_TextChanged(object sender, EventArgs e)
        {
            Clear_Advice();

            if (txtAdvice.Text != "")
            {
                if (AdviceId == 0)
                    Fill_Advice_ListBox();
                else
                    AdviceId = 0;
            }
            else
            {
                AdviceId = 0;
                lbAdvice.Visible = false;
            }
        }

        private void Clear_Advice()
        {
            //txtBP.Text = "";
            lbAdvice.Visible = false;
        }

        private void Fill_Advice_ListBox()
        {
            lbAdvice.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Advice from AdviceOPDMaster where CancelTag=0 and Advice like '%" + txtAdvice.Text + "%' order by Advice";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbAdvice.Visible = true;
                lbAdvice.DataSource = ds.Tables[0];
                lbAdvice.DisplayMember = "Advice";
                lbAdvice.ValueMember = "ID";
            }
        }

        private void txtAdvice_Leave(object sender, EventArgs e)
        {
            if (txtAdvice.Text != "")
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,Advice from AdviceOPDMaster where CancelTag=0 and Advice='" + txtAdvice.Text + "'";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into AdviceOPDMaster(Advice,UserId) values('" + txtAdvice.Text + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                }
            }
        }

        private void Fill_Advice_Details()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Advice from AdviceOPDMaster where CancelTag=0 and ID=" + AdviceId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                Advice = ds.Tables[0].Rows[0]["Advice"].ToString();
                AdviceId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtAdvice.Text = Advice.ToString();
                lbAdvice.Visible = false;
            }
        }

        private void lbAdvice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_Advice();
                txtAllergies.Focus();
            }
        }

        private void Call_Advice()
        {
            if (lbAdvice.Items.Count > 0)
            {
                AdviceId = Convert.ToInt32(lbAdvice.SelectedValue);
                Fill_Advice_Details();
            }
        }

        private void txtAdvice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                lbAdvice.Focus();
            }

            if (e.KeyCode == Keys.Tab)
            {
                AdviceId = 0;
                txtAllergies.Focus();
            }
        }

        int AllergiesId = 0; string Allergies = string.Empty;

        private void txtAllergies_TextChanged(object sender, EventArgs e)
        {
            Clear_Allergies();

            if (txtAllergies.Text != "")
            {
                if (AllergiesId == 0)
                    Fill_Allergies_ListBox();
                else
                    AllergiesId = 0;
            }
            else
            {
                AllergiesId = 0;
                lbAllergies.Visible = false;
            }
        }

        private void Clear_Allergies()
        {
            //txtBP.Text = "";
            lbAllergies.Visible = false;
        }

        private void Fill_Allergies_ListBox()
        {
            lbAllergies.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Allergies from AllergiesMaster where CancelTag=0 and Allergies like '%" + txtAllergies.Text + "%' order by Allergies";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbAllergies.Visible = true;
                lbAllergies.DataSource = ds.Tables[0];
                lbAllergies.DisplayMember = "Allergies";
                lbAllergies.ValueMember = "ID";
            }
        }

        private void txtAllergies_Leave(object sender, EventArgs e)
        {
            if (txtAllergies.Text != "")
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,Allergies from AllergiesMaster where CancelTag=0 and Allergies='" + txtAllergies.Text + "'";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into AllergiesMaster(Allergies,UserId) values('" + txtAllergies.Text + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                }
            }
        }

        private void Fill_Allergies_Details()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Allergies from AllergiesMaster where CancelTag=0 and ID=" + AllergiesId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                Allergies = ds.Tables[0].Rows[0]["Allergies"].ToString();
                AllergiesId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtAllergies.Text = Allergies.ToString();
                lbAllergies.Visible = false;
            }
        }

        private void lbAllergies_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_Allergies();
                txtTreatment.Focus();
            }
        }

        private void Call_Allergies()
        {
            if (lbAllergies.Items.Count > 0)
            {
                AllergiesId = Convert.ToInt32(lbAllergies.SelectedValue);
                Fill_Allergies_Details();
            }
        }

        private void txtAllergies_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                lbAllergies.Focus();
            }

            if (e.KeyCode == Keys.Tab)
            {
                AllergiesId = 0;
                txtAllergies.Focus();
            }
        }
        string Treatment = string.Empty;

        private void txtTreatment_TextChanged(object sender, EventArgs e)
        {
            Clear_Treatment();

            if (txtTreatment.Text != "")
            {
                if (TreatmentId == 0)
                    Fill_Treatment_ListBox();
                else
                    TreatmentId = 0;
            }
            else
            {
                TreatmentId = 0;
                lbTreatment.Visible = false;
            }
        }

        private void Clear_Treatment()
        {
            //txtBP.Text = "";
            lbTreatment.Visible = false;
        }

        private void Fill_Treatment_ListBox()
        {
            lbTreatment.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Treatment from TreatmentOPDMaster where CancelTag=0 and Treatment like '%" + txtTreatment.Text + "%' order by Treatment";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbTreatment.DataSource = ds.Tables[0];
                lbTreatment.DisplayMember = "Treatment";
                lbTreatment.ValueMember = "ID";
                lbTreatment.Visible = true;
            }
        }

        private void txtTreatment_Leave(object sender, EventArgs e)
        {
            if (txtTreatment.Text != "")
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,Treatment from TreatmentOPDMaster where CancelTag=0 and Treatment='" + txtTreatment.Text + "'";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into TreatmentOPDMaster(Treatment,UserId) values('" + txtTreatment.Text + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                    rtbTreatment.Text += txtTreatment.Text + System.Environment.NewLine;
                    txtTreatment.Text = "";
                }
            }
        }

        private void Fill_Treatment_Details()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Treatment from TreatmentOPDMaster where CancelTag=0 and ID=" + TreatmentId + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                Treatment = ds.Tables[0].Rows[0]["Treatment"].ToString();
                TreatmentId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtTreatment.Text = Treatment.ToString();

                rtbTreatment.Text += Treatment + System.Environment.NewLine;

                lbAllergies.Visible = false;
                txtTreatment.Text = "";
            }
        }

        private void lbTreatment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                Call_Treatment();
                txtTreatment.Focus();
            }
        }

        private void Call_Treatment()
        {
            if (lbTreatment.Items.Count > 0)
            {
                TreatmentId = Convert.ToInt32(lbTreatment.SelectedValue);
                Fill_Treatment_Details();
            }
        }

        private void Save_Medicine()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(txtQty.Text)))
                Qty = txtQty.Text.ToString();

            if (cbMorning.Checked)
                ScheduleM = "M";
            else
                ScheduleM = "";

            if (cbAfternoon.Checked)
                ScheduleA = "A";
            else
                ScheduleA = "";

            if (cbNight.Checked)
                ScheduleN = "N";
            else
                ScheduleN = "";

            if (rbAfterMeal.Checked)
                Meal = "AM";
            else
                Meal = "BM";

            if (rbAfterMeal.Checked)
                Meal = "BM";
            else
                Meal = "AM";

            Schedule = ScheduleM + ScheduleA + ScheduleN;

            objBL.Query = "insert into Medicine(MedicineName,Qty,Meal,Schedule,UserId) values('" + txtMedicineSearch.Text + "','" + Qty + "','" + Meal + "','" + Schedule + "'," + BusinessLayer.UserId_Static + ")";
            objBL.Function_ExecuteNonQuery();

            //DataSet ds = new DataSet();
            //objBL.Query = "select ID,MedicineName from Medicine where CancelTag=0 and MedicineName='" + txtMedicineSearch.Text + "'";
            //ds = objBL.ReturnDataSet();

            //if (ds.Tables[0].Rows.Count == 0)
            //{
                
            //}
            //else
            //{
            //    objBL.Query = "update Medicine set MedicineName='" + txtMedicineSearch.Text + "',Qty='" + Qty + "',Meal='" + Meal + "',Schedule='" + Schedule + "',UserId=" + BusinessLayer.UserId_Static + " where CancelTag=0 and MedicineName='" + txtMedicineSearch.Text + "'";
            //    objBL.Function_ExecuteNonQuery();
            //}
            Fill_Medicine_Details();
            //rtbMedicine.Text += txtMedicineSearch.Text + System.Environment.NewLine;
            txtMedicineSearch.Text = "";
        }
        private void txtTreatment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                lbTreatment.Focus();
            }

            if (e.KeyCode == Keys.Tab)
            {
                TreatmentId = 0;
                txtTreatment.Focus();
            }
        }

        private void lbTreatment_Click(object sender, EventArgs e)
        {
            Call_Treatment();
        }

        string Qty = "", Morning = "", Afternoon = "", Night = "", Meal = "";

        private void txtMedicineSearch_Leave(object sender, EventArgs e)
        {

        }

        bool FlagToday = false;
        private void cbToday_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToday.Checked)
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

        private void txtMedicineSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                lbMedicine.Focus();
            }

            if (e.KeyCode == Keys.Enter)
            {
                if (txtMedicineSearch.Text != "")
                    Fill_Medicine_Details();
            }
        }

        private void btnSavePatient_Click(object sender, EventArgs e)
        {
            if (!Validation_Patient())
            {
                SaveDB();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        protected bool Validation_Patient()
        {
            objEP.Clear();

            if (txtPatientName.Text == "")
            {
                txtPatientName.Focus();
                objEP.SetError(txtPatientName, "Enter Patient Name");
                return true;
            }
            else if (txtAddress.Text == "")
            {
                txtAddress.Focus();
                objEP.SetError(txtAddress, "Enter Address");
                return true;
            }
            else if (txtMobileNumber.Text == "")
            {
                txtMobileNumber.Focus();
                objEP.SetError(txtMobileNumber, "Enter Mobile Number");
                return true;
            }
            else if (txtMFAge.Text == "")
            {
                txtMFAge.Focus();
                objEP.SetError(txtMFAge, "Enter Gender Age");
                return true;
            }
            else
                return false;
        }

        protected void SaveDB()
        {
            if (PatientId != 0)
                objBL.Query = "update Patient set EntryDate='" + dtpDate.Value.ToShortDateString() + "',PatientName='" + txtPatientName.Text + "',Address='" + txtAddress.Text + "',MobileNumber='" + txtMobileNumber.Text + "',SexAge='" + txtMFAge.Text + "',UserId=" + BusinessLayer.UserId_Static + " where ID=" + PatientId + "";
            else
                objBL.Query = "insert into Patient(EntryDate,PatientName,Address,MobileNumber,SexAge,UserId) values('" + dtpDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "','" + txtPatientName.Text + "','" + txtAddress.Text + "','" + txtMobileNumber.Text + "','" + txtMFAge.Text + "'," + BusinessLayer.UserId_Static + " )";

            int Result = objBL.Function_ExecuteNonQuery();

            if (Result > 0)
            {
                if (PatientId == 0)
                    PatientId = objRL.ReturnMaxID_Fix("Patient");
            }
        }

        private void rbBeforeMeal_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBeforeMeal.Checked)
                Timmings = "BM";
        }

        string Schedule = string.Empty;

        private void rbAfterMeal_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAfterMeal.Checked)
                Timmings = "AM";
        }

        private void cbMorning_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMorning.Checked)
                ScheduleM = "M";
            else
                ScheduleM = "";
        }

        private void cbAfternoon_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMorning.Checked)
                ScheduleA = "A";
            else
                ScheduleA = "";
        }

        private void cbNight_CheckedChanged(object sender, EventArgs e)
        {
            if (cbNight.Checked)
                ScheduleN = "N";
            else
                ScheduleN = "";
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            if (txtQty.Text != "")
                Qty = txtQty.Text;
        }

        private void txtPatientSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
                lbSearchPatient.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            ClearPatient();
            dataGridView1.DataSource = null;
            if (txtSearchID.Text != "")
            {
                PatientId = Convert.ToInt32(txtSearchID.Text);
                Fill_Patient_Details();
            }
        }

        private void txtSearchID_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtSearchID);
        }

        private void lbTokenList_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ClearPatient();
        }
    }
}
