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


namespace SEApplication
{
    public partial class Prescription : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();
        bool SaveUpdateFlag = false;

        public Prescription()
        {
            InitializeComponent();
        }

        private void Prescription_Load(object sender, EventArgs e)
        {
            RowIndexStatic = 0;
            objRL.FillColor(lblHeader);
            cbEnglish.Checked = false;
            Fill_Prescription();
        }

        protected void Fill_Prescription()
        {
            DataSet dsCM = new DataSet();
            //.ToString("dd/MM/yyyy")
            objBL.Query = "select ID,CommanId,EntryDate,NameOfMedicine,Dose,DrugSchedule,Duration,Remark,ProvisionalDiagnosis,Advice,Qty,IsEnglish,UserId from Prescription where CommanId=" + RedundancyLogics.Comman_ID + " and CancelTag=0";
            dsCM = objBL.ReturnDataSet();

            if (dsCM.Tables[0].Rows.Count > 0)
            {
                SaveUpdateFlag = true;
                RowIndexStatic = 0;
                for (int i = 0; i < dsCM.Tables[0].Rows.Count; i++)
                {
                    dgvMedicine.Rows.Add();
                    dgvMedicine.Rows[RowIndexStatic].Cells[2].Value = dsCM.Tables[0].Rows[i]["NameOfMedicine"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells[3].Value = dsCM.Tables[0].Rows[i]["Dose"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells[4].Value = dsCM.Tables[0].Rows[i]["DrugSchedule"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells[5].Value = dsCM.Tables[0].Rows[i]["Duration"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells[6].Value = dsCM.Tables[0].Rows[i]["Remark"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells[7].Value = dsCM.Tables[0].Rows[i]["Qty"].ToString();
                    RowIndexStatic++;
                }
                SrNo_Medicine();

                txtProvisionalDiagnosis.Text = dsCM.Tables[0].Rows[0]["ProvisionalDiagnosis"].ToString();
                txtAdvice.Text = dsCM.Tables[0].Rows[0]["Advice"].ToString();
            }
            else
                SaveUpdateFlag = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        //1-0-0
        //1-0-1
        //1-1-1
        //1-1-0
        //0-0-1
        //0-1-0
        //1-1-1-1
        //1-1-1-1-1
        //SOS

        //X 1 Day.
        //X 2 Days.
        //X 3 Days.
        //X 5 Days.
        //X 7 Days.
        //X 10 Days.
        //X 15 Days.
        //X 3 weeks.
        //X 1 month.
        //X 1 1/2 month.
        //X 2 months.
        //X 3 months.
        //X 6 months.

        //After Breakfast
        //After Food
        //After Dinner
        //After Lunch
        //Before Breakfast
        //Before Food
        //Before Dinner
        //Before Lunch
        //On Empty Stomach
        //One Hour Before Food
        //One Hour Before Sleep
        //15 min Before Food
        //As and When Required
        //Local Application
        //Stat Dose

        int IsEnglish = 0;

        private void CalculateQty()
        {
            if (cmbDrugSchedule.SelectedIndex > -1 && cmbDuration.Text != "")
            {
                int Duration = 0, Schedule = 0, QtyFinal = 0;

                if (cmbDrugSchedule.Text == "1-0-0" || cmbDrugSchedule.Text == "0-0-1" || cmbDrugSchedule.Text == "0-1-0")
                    Schedule = 1;
                else if (cmbDrugSchedule.Text == "1-0-1" || cmbDrugSchedule.Text == "1-1-0")
                    Schedule = 2;
                else if (cmbDrugSchedule.Text == "1-1-1")
                    Schedule = 3;
                else if (cmbDrugSchedule.Text == "1-1-1-1")
                    Schedule = 4;
                else if (cmbDrugSchedule.Text == "1-1-1-1-1")
                    Schedule = 5;
                else
                    Schedule = 0;

                if (cmbDuration.Text == "X 1 Day.")
                    Duration = 1;
                else if (cmbDuration.Text == "X 2 Days.")
                    Duration = 2;
                else if (cmbDuration.Text == "X 3 Days.")
                    Duration = 3;
                else if (cmbDuration.Text == "X 4 Days.")
                    Duration = 4;
                else if (cmbDuration.Text == "X 5 Days.")
                    Duration = 5;
                else if (cmbDuration.Text == "X 7 Days.")
                    Duration = 7;
                else if (cmbDuration.Text == "X 10 Days.")
                    Duration = 10;
                else if (cmbDuration.Text == "X 15 Days.")
                    Duration = 15;
                else if (cmbDuration.Text == "X 3 weeks.")
                    Duration = 14;
                else if (cmbDuration.Text == "X 1 month.")
                    Duration = 30;
                else if (cmbDuration.Text == "X 1 1/2 month.")
                    Duration = 45;
                else if (cmbDuration.Text == "X 2 months.")
                    Duration = 60;
                else if (cmbDuration.Text == "X 3 months.")
                    Duration = 90;
                else if (cmbDuration.Text == "X 6 months.")
                    Duration = 183;
                else if (cmbDuration.Text == "X 1 year.")
                    Duration = 365;

                QtyFinal = Duration * Schedule;
                txtQty.Text = QtyFinal.ToString();
            }
        }

        protected void Clear_Medicine()
        {
            txtSearchMedicine.Text = "";
            txtNameOfMedicine.Text = "";
            txtMedicineType.Text = "";
            txtDose.Text = "";
            cmbDrugSchedule.SelectedIndex = -1;
            cmbDuration.SelectedIndex = -1;
            cmbRemark.SelectedIndex = -1;
            txtQty.Text = "";
            txtSearchMedicine.Focus();
        }

        protected void ClearMedicineSave()
        {
            Clear_Medicine();
            txtSearchMedicine.Text = "";
            txtSearchMedicine.Focus();
        }

        protected void ClearAll()
        {
            cbSelectAll.Checked = false;
            RowIndexStatic = 0;
            dgvMedicine.Rows.Clear();
            Clear_Medicine();
            ClearMedicineSave();
            txtSearchMedicine.Text = "";
            objEP.Clear();
            txtSearchMedicine.Focus();
        }

        private void txtSearchMedicine_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchMedicine.Text != "")
            {
                SearchMedicine();
            }
            else
            {
                lbNameOfMedicine.Visible = false;
                Clear_Medicine();
            }
        }

        protected void SearchMedicine()
        {
            lbNameOfMedicine.Visible = false;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,MedicineType,MedicineName + '         '+Dose as [MedicineName] from Medicine where MedicineName like '%" + txtSearchMedicine.Text + "%' and CancelTag=0";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbNameOfMedicine.Visible = true;
                lbNameOfMedicine.DataSource = ds.Tables[0];
                lbNameOfMedicine.ValueMember = "ID";
                lbNameOfMedicine.DisplayMember = "MedicineName";
            }
        }

        private void lbNameOfMedicine_Click(object sender, EventArgs e)
        {
            Fill_Medicine();
        }

        private void txtSearchMedicine_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtSearchMedicine.Text != "" && lbNameOfMedicine.Items.Count > 0)
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
                    lbNameOfMedicine.Focus();
            }
        }

        protected void Fill_Medicine()
        {
            if (lbNameOfMedicine.Items.Count > 0)
            {
                txtNameOfMedicine.Text = lbNameOfMedicine.Text;
                lbNameOfMedicine.Visible = false;
                DataSet ds = new DataSet();
                objBL.Query = "select ID,MedicineType,MedicineName,Dose from Medicine where ID=" + lbNameOfMedicine.SelectedValue + " and CancelTag=0";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtMedicineType.Text = ds.Tables[0].Rows[0]["MedicineType"].ToString();
                    txtNameOfMedicine.Text = ds.Tables[0].Rows[0]["MedicineName"].ToString();
                    txtDose.Text = ds.Tables[0].Rows[0]["Dose"].ToString();
                    txtDose.Focus();
                }
            }
        }

        private void lbNameOfMedicine_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Fill_Medicine();
            }
        }

        protected bool Validation()
        {
            objEP.Clear();
            if (txtNameOfMedicine.Text == "")
            {
                objEP.SetError(txtNameOfMedicine, "Enter Medicine Name");
                txtNameOfMedicine.Focus();
                return true;
            }
            //else if (txtDose.Text == "")
            //{
            //    objEP.SetError(txtDose, "Enter Dose");
            //    txtDose.Focus();
            //    return true;
            //}
            else if (cmbDrugSchedule.SelectedIndex == -1)
            {
                objEP.SetError(cmbDrugSchedule, "Select Drug Schedule");
                cmbDrugSchedule.Focus();
                return true;
            }
            else if (cmbDuration.SelectedIndex == -1)
            {
                objEP.SetError(cmbDuration, "Select Drug Schedule");
                cmbDuration.Focus();
                return true;
            }
            else if (cmbRemark.SelectedIndex == -1)
            {
                objEP.SetError(cmbRemark, "Select Drug Schedule");
                cmbRemark.Focus();
                return true;
            }
            else if (txtQty.Text == "")
            {
                objEP.SetError(txtQty, "Select Qty");
                txtQty.Focus();
                return true;
            }
            else
                return false;
        }

        static int RowIndexStatic;

        protected void SrNo_Medicine()
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                int SrNo = 1;

                for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                {
                    if (dgvMedicine.Rows[i].Cells[2].Value != null && dgvMedicine.Rows[i].Cells[3].Value != null && dgvMedicine.Rows[i].Cells[4].Value != null && dgvMedicine.Rows[i].Cells[5].Value != null && dgvMedicine.Rows[i].Cells[6].Value != null)
                    {
                        dgvMedicine.Rows[i].Cells[1].Value = SrNo.ToString();
                        SrNo++;
                    }
                }
            }
        }
        private void btnAddToList_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                //RowIndexStatic = 0;
                dgvMedicine.Rows.Add();
                dgvMedicine.Rows[RowIndexStatic].Cells[2].Value = txtMedicineType.Text +"- "+ txtNameOfMedicine.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells[3].Value = txtDose.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells[4].Value = cmbDrugSchedule.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells[5].Value = cmbDuration.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells[6].Value = cmbRemark.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells[7].Value = txtQty.Text;
                RowIndexStatic++;
                SrNo_Medicine();
                ClearMedicineSave();
            }
        }

        private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                {
                    if (cbSelectAll.Checked == true)
                        dgvMedicine.Rows[i].Cells[0].Value = true;
                    else
                        dgvMedicine.Rows[i].Cells[0].Value = false;
                }
            }
        }

        private void btnGridDelete_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> selectedRows = (from row in dgvMedicine.Rows.Cast<DataGridViewRow>()
                                                  where Convert.ToBoolean(row.Cells["clmCheckBox"].Value) == true
                                                  select row).ToList();
            if (MessageBox.Show(string.Format("Do you want to delete {0} rows?", selectedRows.Count), "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
                for (int i = dgvMedicine.Rows.Count - 1; i >= 0; i--)
                {
                    if ((bool)dgvMedicine.Rows[i].Cells[0].FormattedValue)
                    {
                        dgvMedicine.Rows.RemoveAt(i);
                        RowIndexStatic--;

                        if (RowIndexStatic < 0)
                            RowIndexStatic = 0;
                    }
                }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveUpdateFlag == true)
            {
                objBL.Query = "delete from Prescription where CommanId=" + RedundancyLogics.Comman_ID + " and CancelTag=0";
                objBL.Function_ExecuteNonQuery();
            }

            if (dgvMedicine.Rows.Count > 0)
            {
                DateTime SaveDate;
                if (SaveUpdateFlag == true)
                    SaveDate = RedundancyLogics.AdmitDate;
                else
                    SaveDate = DateTime.Now.Date;

                if (cbEnglish.Checked == true)
                    IsEnglish = 1;
                else
                    IsEnglish = 0;

                for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                {
                    if (dgvMedicine.Rows[i].Cells[2].Value != null && dgvMedicine.Rows[i].Cells[3].Value != null && dgvMedicine.Rows[i].Cells[4].Value != null && dgvMedicine.Rows[i].Cells[5].Value != null && dgvMedicine.Rows[i].Cells[6].Value != null)
                    {
                        objBL.Query = "insert into Prescription(CommanId,EntryDate,NameOfMedicine,Dose,DrugSchedule,Duration,Remark,ProvisionalDiagnosis,Advice,Qty,IsEnglish,UserId) values(" + RedundancyLogics.Comman_ID + ",'" + SaveDate.ToString(RedundancyLogics.SystemDateFormat) + "','" + dgvMedicine.Rows[i].Cells[2].Value.ToString() + "','" + dgvMedicine.Rows[i].Cells[3].Value.ToString() + "','" + dgvMedicine.Rows[i].Cells[4].Value.ToString() + "','" + dgvMedicine.Rows[i].Cells[5].Value.ToString() + "','" + dgvMedicine.Rows[i].Cells[6].Value.ToString() + "','" + txtProvisionalDiagnosis.Text + "','" + txtAdvice.Text + "'," + dgvMedicine.Rows[i].Cells["clmQty"].Value.ToString() + "," + IsEnglish + ", " + BusinessLayer.UserId_Static + ")";
                        objBL.Function_ExecuteNonQuery();
                    }
                }
                objRL.ShowMessage(7, 1);
                Report();
            }
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            Medicine objForm = new Medicine();
            objForm.ShowDialog(this);
        }

        int RowCount = 18;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        string Salutation_Print = "", FirstName_Print = "", MiddleName_Print = "", LastName_Print = "", PatientHospitalNumber_Print = "";
        string EntryDate_Print = "", InchargeConsultant = "", Sex_Print = "", DOB_Print = "", Age_Print = "", MobileNumber_Print = "";
        string Doctor_RegNo = "", DoctorName = "", Doctor_Mobile = "", Doctor_Qualification = "";
        
        protected void GetDoctorDetails()
        {
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,DoctorName,Address,MobileNumber,Gender,RegistrationNumber,Qualification,Specialists from Doctor where CancelTag=0 and DoctorName='" + InchargeConsultant + "'";
            //objBL.Query = "select ID,DoctorName,Address,MobileNumber,Gender,RegistrationNumber,Qualification,Specialists from Doctor where CancelTag=0 and DoctorName='" + InchargeConsultant + "'";
            objBL.Query = "select S.ID,S.DesignationId,S.FullName,S.Gender,S.DOB,S.Age,S.BloodGroup,S.CurrentAddress,S.AsAbove,S.PermenentAddress,S.MobileNo1,S.MobileNo2,S.EmailId,S.Qualification,S.RegNo,S.Speciality,S.Experience,S.DateOfJoining from Staff S inner join DesignationMaster D on D.ID=S.DesignationId where S.CancelTag=0 and D.Designation='Doctor' and S.FullName='"+RedundancyLogics.OPD_InchargeCosultant+"'";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DoctorName = ds.Tables[0].Rows[0]["FullName"].ToString();
                Doctor_Qualification = ds.Tables[0].Rows[0]["Qualification"].ToString();
                Doctor_RegNo = ds.Tables[0].Rows[0]["RegNo"].ToString();
                Doctor_Mobile = ds.Tables[0].Rows[0]["MobileNo1"].ToString();
            }
        }

        string ProvisionalDiagnosis = "", Advice = "";

        //protected void Report()
        //{
        //    if (!Validation())
        //    {
        //        try
        //        {
        //            string ReportDate = DateTime.Now.Date.ToString("dd-MM-yyyy");
        //            FileName = txtCertificateNo.Text + ".pdf";
        //            ReportDestination = @"E:\Reports\" + ReportDate + "\\";
        //            objTC.GetFolderPath(ReportDestination);

        //            Report.crtReport pp = new Report.crtReport();
        //            ReportDocument rpt;
        //            rpt = new Report.crtReport();

        //            BusinessLogic.Query = "select ID,CertificateDate,ClientId,ClientName,Address,CertificateType,ItemName,Weight,Percentage,PrintFlag from Certificate where CancelTag=0 and ID=" + txtCertificateNo.Text + "";

        //            DataSet ds = new DataSet();
        //            ds.Clear();

        //            OleDbCommand cmd;
        //            OleDbConnection objCon;
        //            OleDbDataAdapter da;

        //            objCon = new OleDbConnection(BusinessLogic.ConString);
        //            cmd = new OleDbCommand(BusinessLogic.Query, objCon);
        //            da = new OleDbDataAdapter(cmd);
        //            da.Fill(ds, "ReportDataTable");

        //            if (ds != null)
        //            {
        //                string AmountInWords = "";
        //                rpt.SetDataSource(ds);

        //                AmountInWords = Get_Word_Value();
        //                rpt.SetParameterValue("AmountInWords", (object)AmountInWords);

        //                string DateString = "";
        //                DateString = dtpEntryDate.Value.ToString("dd/MMM/yyyy");
        //                rpt.SetParameterValue("ReportDate", (object)DateString);

        //                string TypeCertificate = "";
        //                TypeCertificate = cmbCertificateType.Text.ToUpper() + " SAMPLE CERTIFICATE";
        //                rpt.SetParameterValue("TypeCertificate", (object)TypeCertificate);

        //                string Duplicate = ".";

        //                if (PrintTag == 1)
        //                    Duplicate = "Duplicate";

        //                rpt.SetParameterValue("Duplicate", (object)Duplicate);

        //                string Path = ReportDestination + FileName;
        //                rpt.ExportToDisk(ExportFormatType.PortableDocFormat, Path);
        //                System.Diagnostics.Process.Start(Path);
        //            }
        //        }
        //        catch (Exception ex1)
        //        {
        //            MessageBox.Show(ex1.ToString());
        //        }
        //        finally
        //        {
        //            GC.Collect();
        //        }
        //    }
        //    else
        //    {
        //        objBL.ShowMessageBox(10, 9);
        //        return;
        //    }
        //}

        string Address_Print = "";


        //1-0-0
        //1-0-1
        //1-1-1
        //1-1-0
        //0-0-1
        //0-1-0
        //1-1-1-1
        //1-1-1-1-1
        //SOS

         
        private void btnPrint_Click(object sender, EventArgs e)
        {
            Report();
        }

        private void Report()
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                RowCount = 12;
                DataSet dsCM = new DataSet();
                objBL.Query = "select ID,CommanId,EntryDate,NameOfMedicine,Dose,DrugSchedule,Duration,Remark,ProvisionalDiagnosis,Advice,Qty,IsEnglish,UserId from Prescription where CommanId=" + RedundancyLogics.Comman_ID + " and CancelTag=0";
                dsCM = objBL.ReturnDataSet();

                if (dsCM.Tables[0].Rows.Count > 0)
                {
                    DataSet ds = new DataSet();
                    objBL.Query = "select ID,PatientRegistrationNumber,EntryDate,Salutation,LastName,FirstName,MiddleName,Sex,DOB,DrugAllergies,Age,IfYesToWhatDrugs,Occupation,Address,Email,MobileNumber,UserId from Patient where CancelTag=0 and ID=" + RedundancyLogics.Patient_ID + "";

                    ds = objBL.ReturnDataSet();

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        InchargeConsultant = RedundancyLogics.OPD_InchargeCosultant;
                        GetDoctorDetails();
                        PatientHospitalNumber_Print = ds.Tables[0].Rows[0]["PatientRegistrationNumber"].ToString();
                        EntryDate_Print = RedundancyLogics.AdmitDate.ToString("dd/MM/yyyy hh:MM:ss tt");
                        Salutation_Print = ds.Tables[0].Rows[0]["Salutation"].ToString();
                        LastName_Print = ds.Tables[0].Rows[0]["LastName"].ToString();
                        FirstName_Print = ds.Tables[0].Rows[0]["FirstName"].ToString();
                        MiddleName_Print = ds.Tables[0].Rows[0]["MiddleName"].ToString();
                        Address_Print = ds.Tables[0].Rows[0]["Address"].ToString();
                        Sex_Print = ds.Tables[0].Rows[0]["Sex"].ToString();
                        DOB_Print = ds.Tables[0].Rows[0]["DOB"].ToString();
                        Age_Print = ds.Tables[0].Rows[0]["Age"].ToString();
                        MobileNumber_Print = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                        IsEnglish = Convert.ToInt32(dsCM.Tables[0].Rows[0]["IsEnglish"].ToString());
                        ProvisionalDiagnosis = dsCM.Tables[0].Rows[0]["ProvisionalDiagnosis"].ToString();
                        Advice = dsCM.Tables[0].Rows[0]["Advice"].ToString();
                    }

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

                    string ConcatName = "";
                    ConcatName = "नाव: " + Salutation_Print + FirstName_Print + " " + MiddleName_Print + " " + LastName_Print;

                    myExcelWorksheet.get_Range("C6", misValue).Formula = RedundancyLogics.PatientFullName;
                    myExcelWorksheet.get_Range("C7", misValue).Formula = RedundancyLogics.PatientAddress;
                    myExcelWorksheet.get_Range("C9", misValue).Formula = RedundancyLogics.PatientMobileNumber;
                    //myExcelWorksheet.get_Range("C12", misValue).Formula = RedundancyLogics.DateOfBirth;
                    myExcelWorksheet.get_Range("C10", misValue).Formula = RedundancyLogics.PatientAge;

                    myExcelWorksheet.get_Range("G6", misValue).Formula = DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat);
                    myExcelWorksheet.get_Range("G7", misValue).Formula = RedundancyLogics.OPD_RegistrationNo;
                    myExcelWorksheet.get_Range("G8", misValue).Formula = RedundancyLogics.PatientRegistrationNumber;
                    myExcelWorksheet.get_Range("G9", misValue).Formula = RedundancyLogics.OPD_InchargeCosultant;
                    myExcelWorksheet.get_Range("G10", misValue).Formula = Sex_Print;
                    
                    //myExcelWorksheet.get_Range("A15", misValue).Formula = "Rx";

                    if (ProvisionalDiagnosis != "")
                    {
                        RowCount = 12;
                        Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Provisional Diagnosis: " + ProvisionalDiagnosis);
                        RowCount++; RowCount++;
                    }

                    AFlag = 0;
                    //Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                    Fill_Merge_Cell("A", "C", misValue, myExcelWorksheet, "Medicine");
                    //Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, "Dose");

                    if (IsEnglish == 0)
                    {
                        AFlag = 1;
                        Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, "मात्रा");
                        Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, "कालावधी");
                        Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, "संख्या");
                        Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, "शेरा");
                        AFlag = 0;
                    }
                    else
                    {
                        AFlag = 1;
                        Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, "Dosage");
                        Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, "Duration");
                        Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, "Qty");
                        Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, "Remarks");
                        AFlag = 0;
                    }


                    RowCount++;
                    int SRNO = 1;

                    for (int i = 0; i < dsCM.Tables[0].Rows.Count; i++)
                    {
                        //Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());

                        AFlag = 0;
                        if(!string.IsNullOrEmpty(Convert.ToString(dsCM.Tables[0].Rows[i]["Dose"])))
                            Fill_Merge_Cell("A", "C", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["NameOfMedicine"].ToString() + "-" + dsCM.Tables[0].Rows[i]["Dose"].ToString());
                        else
                            Fill_Merge_Cell("A", "C", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["NameOfMedicine"].ToString());

                        //Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Dose"].ToString());

                        if (IsEnglish == 0)
                        {
                            AFlag = 1;
                            //Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, objRL.DrugScheduleReturn(dsCM.Tables[0].Rows[i]["DrugSchedule"].ToString()));
                            Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["DrugSchedule"].ToString());
                            //Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, objRL.DurationScheduleReturn(dsCM.Tables[0].Rows[i]["Duration"].ToString()));
                            Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, objRL.DurationScheduleReturn(dsCM.Tables[0].Rows[i]["Duration"].ToString()));
                            Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Qty"].ToString());
                            Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, objRL.RemarkReturn(dsCM.Tables[0].Rows[i]["Remark"].ToString()));
                            AFlag = 0;
                        }
                        else
                        {
                            AFlag = 1;
                            Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["DrugSchedule"].ToString());
                            Fill_Merge_Cell("E", "E", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Duration"].ToString());
                            Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Qty"].ToString());
                            Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Remark"].ToString());
                            AFlag = 0;
                        }
                        RowCount++;
                        SRNO++;
                    }

                    RowCount++;
                    if (Advice != "")
                    {
                        Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Advice: " + Advice);
                        RowCount++;
                    }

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
            }
        }

        int AFlag = 0; 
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
            //AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            ////DrawBorder(AlingRange2);

            if (AFlag == 0)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            if (AFlag == 1)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            if (AFlag == 2)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            if (MH_Value == true)
                AlingRange2.RowHeight = 60;
        }


        private void btnGridClear_Click(object sender, EventArgs e)
        {
            Clear_Medicine();
        }

        private void cbEnglish_CheckedChanged(object sender, EventArgs e)
        {
            if (cbEnglish.Checked == true)
                IsEnglish = 1;
            else
                IsEnglish = 0;
        }

        private void dgvMedicine_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbDrugSchedule_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CalculateQty();
        }

        private void cmbDuration_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CalculateQty();
        }
    }
}
