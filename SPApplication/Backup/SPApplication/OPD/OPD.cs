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
using SPApplication.Comman;
using System.Diagnostics;

namespace SPApplication.Master
{
    public partial class OPD_Registration : Form
    {
        public OPD_Registration()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        ToolTip objTT = new ToolTip();
        int RowCount_Grid = 0, CurrentRowIndex = 0;

        private void PatientVisit_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
            dtpDate.CustomFormat = "dd/MM/yyyy";
            Set_ToolTip();
            Flag_Grid_Date = false;
            objRL.Fill_Staff("Doctor", cmbInchargeCosultant);
            objRL.Fill_Staff("Doctor", cmbReferenceBy);
            SearchBy = "";
            Fill_Grid();
            RedundancyLogics.SaveType = "OPD";
            gbButtons.Visible = false;
            txtPatientSearch.Focus();
        }

        private void ClearAll()
        {
            objEP.Clear();
            TableId = 0;
            CommanId = 0;
            RedundancyLogics.Comman_ID = 0;
            gbButtons.Visible = false;
            gbRegistrationDetails.Visible = false;

            Clear_PatientDetails();
            rtbPatientDetails.Text = "";
           
            txtOPDRegNo.Text = "";
            cmbInchargeCosultant.SelectedIndex = -1;
            cmbReferenceBy.Text = "";
            txtSearchByCellNo.Text = "";
            txtPatientSearch.Text = "";
            txtSearchByName.Text = "";
            txtSearchByID.Text = "";
            gbPatientDetails.Visible = true;
            gbPatientDetails.Enabled = true;
            txtPatientSearch.Focus();
        }

        private void Set_ToolTip()
        {
            objTT.SetToolTip(btnBasicInformation, "Basic Information");
            //objTT.SetToolTip(btnMedicalHistory, "Medical History");
            //objTT.SetToolTip(btnPersonalHistory, "Personal History");
            //objTT.SetToolTip(btnCurrentMedications, "Current Medications");
            //objTT.SetToolTip(btnLocalExamination, "Examination");
            objTT.SetToolTip(btnInvistigationDone, "Invistigation");
            objTT.SetToolTip(btnPrescription, "Prescription");
            objTT.SetToolTip(btnFollowUp, "Follow Up");
            //objTT.SetToolTip(btnCertificate, "Certificate");
            objTT.SetToolTip(btnPrint, "Print");
            objTT.SetToolTip(btnSendEmail, "Send Mail");
            objTT.SetToolTip(btnExit, "Exit");
        }

        protected void Fill_Grid()
        {
            DataSet ds = new DataSet();

            if (SearchBy == "Mobile Number")
                objBL.Query = "select ID,Format([AdmitDateTime],'dd/MM/yyyy') as [Admit Date],PatientId,PatientName as [Patient Name],MobileNumber as [Mobile Number],OPDRegNo as [OPD Reg No],InchargeConsultant as [Incharge Consultant],ReferenceBy as [Reference By] from OPDPatient where MobileNumber like '%" + txtSearchByCellNo.Text + "%' and CancelTag=0 order by AdmitDateTime desc";
            else if (SearchBy == "Name")
                objBL.Query = "select ID,Format([AdmitDateTime],'dd/MM/yyyy') as [Admit Date],PatientId,PatientName as [Patient Name],MobileNumber as [Mobile Number],OPDRegNo as [OPD Reg No],InchargeConsultant as [Incharge Consultant],ReferenceBy as [Reference By] from OPDPatient where PatientName like '%" + txtSearchByName.Text + "%' and CancelTag=0 order by AdmitDateTime desc";
            else if (SearchBy == "ID")
                objBL.Query = "select ID,Format([AdmitDateTime],'dd/MM/yyyy') as [Admit Date],PatientId,PatientName as [Patient Name],MobileNumber as [Mobile Number],OPDRegNo as [OPD Reg No],InchargeConsultant as [Incharge Consultant],ReferenceBy as [Reference By] from OPDPatient where PatientId=" + PatientId + " and CancelTag=0 order by AdmitDateTime desc";
            else if (SearchBy == "ID Search")
                objBL.Query = "select ID,Format([AdmitDateTime],'dd/MM/yyyy') as [Admit Date],PatientId,PatientName as [Patient Name],MobileNumber as [Mobile Number],OPDRegNo as [OPD Reg No],InchargeConsultant as [Incharge Consultant],ReferenceBy as [Reference By] from OPDPatient where OPDRegNo like '%" + txtSearchByID.Text + "%'  and CancelTag=0 order by AdmitDateTime desc";
            else
                objBL.Query = "select ID,Format([AdmitDateTime],'dd/MM/yyyy') as [Admit Date],PatientId,PatientName as [Patient Name],MobileNumber as [Mobile Number],OPDRegNo as [OPD Reg No],InchargeConsultant as [Incharge Consultant],ReferenceBy as [Reference By] from OPDPatient where CancelTag=0 and AdmitDateTime=#" + DateTime.Now.Date.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# order by AdmitDateTime desc";

            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dgvMain.DataSource = ds.Tables[0];
                dgvMain.Columns[0].Visible = false;
                dgvMain.Columns[2].Visible = false;
                dgvMain.Columns[3].Width = 200;
                dgvMain.Columns[4].Width = 150;
                dgvMain.Columns[5].Width = 150;
                dgvMain.Columns[6].Width = 200;
                dgvMain.Columns[7].Width = 200;
            }
        }

        protected bool ValidationButton()
        {
            objEP.Clear();
            if (ValidationSaveButton())
            {
                objRL.ShowMessage(17, 4);
                return true;
            }
            else
                return false;
        }

        private void btnBasicInformation_Click(object sender, EventArgs e)
        {
            if (!ValidationButton())
            {
                PatientInformation objForm = new PatientInformation();
                objForm.ShowDialog(this);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        protected void Clear_PatientDetails()
        {
            objEP.Clear();
            CommanId = 0;
            dtpDate.Value = DateTime.Now.Date;
            rtbPatientDetails.Text = "";
            txtSearchByCellNo.Text = "";
        }

        private void btnInvistigationDone_Click(object sender, EventArgs e)
        {
            if (!ValidationButton())
            {
                OPDAll objForm = new OPDAll();
                objForm.ShowDialog(this);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void btnProvisionalDiagnosis_Click(object sender, EventArgs e)
        {
            if (!ValidationButton())
            {
                Prescription objForm = new Prescription();
                objForm.ShowDialog(this);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void txtSearchByName_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchByName.Text != "")
            {
                SearchBy = "Name";
                Fill_Grid();
            }
        }

        string SearchBy = "";

        RedundancyLogics objRL = new RedundancyLogics();
        bool Flag_Grid_Date = false;

        private void dgvMain_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RowCount_Grid = dgvMain.Rows.Count;
                CurrentRowIndex = dgvMain.CurrentRow.Index;
                RedundancyLogics.Comman_ID = 0;

                Flag_Grid_Date = false;

                if (RowCount_Grid >= 0 && CurrentRowIndex >= 0)
                {
                    btnViewReport.Visible = true;
                    btnSave.Visible = false;
                    TableId = Convert.ToInt32(dgvMain.Rows[e.RowIndex].Cells[0].Value.ToString());
                    Report_TableId = Convert.ToInt32(dgvMain.Rows[e.RowIndex].Cells[0].Value.ToString());
                    RedundancyLogics.Comman_ID = Convert.ToInt32(dgvMain.Rows[e.RowIndex].Cells[0].Value.ToString());
                    dtpDate.Value = Convert.ToDateTime(dgvMain.Rows[e.RowIndex].Cells[1].Value.ToString());
                    PatientId = Convert.ToInt32(dgvMain.Rows[e.RowIndex].Cells[2].Value.ToString());
                    Fill_Patient_Details();
                    
                    txtOPDRegNo.Text = dgvMain.Rows[e.RowIndex].Cells[5].Value.ToString();
                    cmbInchargeCosultant.Text = dgvMain.Rows[e.RowIndex].Cells[6].Value.ToString();
                    cmbReferenceBy.Text = dgvMain.Rows[e.RowIndex].Cells[7].Value.ToString();
                    gbButtons.Visible = true;
                    gbPatientDetails.Enabled = false;
                    gbRegistrationDetails.Enabled = false;
                    gbRegistrationDetails.Visible = true;
                    FillData_Display();
                    btnFollowUp.Enabled = true;
                }
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.ToString());
                return;
            }
            finally
            {
                GC.Collect();
            }
        }

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            if (!ValidationButton())
            {
                Prescription objForm = new Prescription();
                objForm.ShowDialog(this);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void btnCertificate_Click(object sender, EventArgs e)
        {
            if (!ValidationButton())
            {
                //Certificate objForm = new Certificate();
                //objForm.ShowDialog(this);
                MedicolegalRecord objForm = new MedicolegalRecord();
                objForm.ShowDialog(this);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        bool FlagMedicoLegal = false;
        private void btnPrint_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = MessageBox.Show("Do you want to download this report", "Report View", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                FlagMail = false;
                ExcelReport();
                MedicoLegalRecord_Excel();
            }
            else
            {
                return;
            }
        }

        string ID,  PatientRegistrationNumber_Print = "", Salutation_Print = "", LastName_Print = "", FirstName_Print = "", MiddleName_Print = "", Sex_Print = "", DOB_Print = "", DrugAllergies_Print = "", Age_Print = "", IfYesToWhatDrugs_Print = "", Occupation_Print = "", Address_Print = "", Email_Print = "", MobileNumber_Print = "", MobileNumberEC_Print = "", VisitCount_Print = "";
        string ReportPath = "", ExcelFormatPath = "", ReportName = "";
        string CurrentDate_String = "";
        bool FlagMail = false;
        string InchargeConsultant = "";

        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        private void MedicoLegalRecord_Excel()
        {
            if (FlagMedicoLegal == true)
            {
                DataSet dsRelevant = new DataSet();
                //objBL.Query = "select ID,CommanId,SaveType,EntryDate,AnyOtherRelevantInformation,MedicolegalRecord,PoliceStation,Constable,BuckleNumber,TreatmentGivenInAccidentAndEmergency,ConsultantInformed,UserId from MedicolegalRecord where CommanId=" + RedundancyLogics.Comman_ID + " and SaveType='" + RedundancyLogics.SaveType + "' and EntryDate=#" + RedundancyLogics.AdmitDate.ToString(RedundancyLogics.SystemDateFormat) + "#";
                objBL.Query = "select ID,CommanId,SaveType,EntryDate,AnyOtherRelevantInformation,MedicolegalRecord,MLCNo,MLCDate,CertificateNo,CertificateDate,ExaminationDateAndTime,AssaultDate,IdentificationMarks,DetailsOfInjuries,AgeOfInjury,CauseOfInjury,NameOfInstitution,NameOfMO,Designation,MORegNo,ReceivedTheCertificateNo,PoliceStation,Constable,BuckleNumber,TreatmentGivenInAccidentAndEmergency,ConsultantInformed,Mediclaim,NameOfInsurer,PolicyNo,AgeOfInsurer,ExpiryDateOfPolicy,NameOfInsuranceCompany,NameOfTPA,UserId from MedicolegalRecord where CommanId=" + RedundancyLogics.Comman_ID + " and EntryDate=#" + RedundancyLogics.AdmitDate.ToString(RedundancyLogics.SystemDateFormat) + "#";
                dsRelevant = objBL.ReturnDataSet();

                if (dsRelevant.Tables[0].Rows.Count > 0)
                {
                    if (dsRelevant.Tables[0].Rows[0]["MedicolegalRecord"].ToString() == "Yes")
                    {
                        object misValue = System.Reflection.Missing.Value;
                        myExcelApp = new Excel.Application();
                        myExcelWorkbooks = myExcelApp.Workbooks;

                        ExcelFormatPath = objRL.GetPath("ExcelFormat");
                        ExcelFormatPath += "MedicolegalCertificate.xlsx";

                        FileInfo fi = new FileInfo(ExcelFormatPath);
                        //fi.IsReadOnly = false;

                        CurrentDate_String = DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat);

                        //ReportPath = "D:\\Surya Hospital Reports\\Data\\" + txtHospRegNo.Text + "\\First Vistit\\" + CurrentDate_String + "\\";
                        ReportPath = objRL.GetPath("ReportPath");

                        ReportPath += "OPD\\Medicolegal Records\\" + CurrentDate_String + "\\" + RedundancyLogics.OPD_RegistrationNo + "\\";

                        //ReportPath += "\\First Visit\\Medicolegal Records\\" + CurrentDate_String + "\\";
                        //ReportPath += "\\First Visit\\Medicolegal Records\\" + CurrentDate_String + "\\";

                        DirectoryInfo DI = new DirectoryInfo(ReportPath);
                        DI.Create();

                        DateTime dt = DateTime.Now.Date;
                        string dtString = dt.ToString("dd-MM-yyyy");
                        //ReportName = txtFirstName.Text+"-"+ RedundancyLogics.Patient_Hospital_Reg_No_Static+"-First Visit";

                        ReportName = RedundancyLogics.OPD_RegistrationNo + "-" + CurrentDate_String;
                        ReportPath = ReportPath + ReportName + ".xlsx";

                        FileInfo allExist = new FileInfo(ReportPath);

                        if (allExist.Exists == true)
                            allExist.Delete();

                        fi.CopyTo(ReportPath);

                        myExcelWorkbook = myExcelWorkbooks.Open(ReportPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                        Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                        myExcelWorksheet.get_Range("A8", misValue).Formula = "M. L. C. No: : " + dsRelevant.Tables[0].Rows[0]["MLCNo"].ToString();
                        myExcelWorksheet.get_Range("A9", misValue).Formula = "Date: " + dsRelevant.Tables[0].Rows[0]["MLCDate"].ToString();

                        myExcelWorksheet.get_Range("F8", misValue).Formula = "Certificate No.: " + dsRelevant.Tables[0].Rows[0]["CertificateNo"].ToString();
                        myExcelWorksheet.get_Range("F9", misValue).Formula = "Date: " + dsRelevant.Tables[0].Rows[0]["CertificateDate"].ToString();

                        myExcelWorksheet.get_Range("A10", misValue).Formula = "Patient Reg.No.: " + PatientRegistrationNumber_Print;

                        myExcelWorksheet.get_Range("A11", misValue).Formula = "Name: " + ConcatName;
                        myExcelWorksheet.get_Range("A12", misValue).Formula = "Address : " + Address_Print;
                        myExcelWorksheet.get_Range("A14", misValue).Formula = "Mobile Number: " + MobileNumberEC_Print;

                        myExcelWorksheet.get_Range("A15", misValue).Formula = "Sex : " + Sex_Print;
                        myExcelWorksheet.get_Range("C15", misValue).Formula = "Occupation: " + Occupation_Print;
                        myExcelWorksheet.get_Range("A16", misValue).Formula = "DOB: " + DOB_Print;
                        myExcelWorksheet.get_Range("C16", misValue).Formula = "Age : " + Age_Print + "years.";

                        myExcelWorksheet.get_Range("F10", misValue).Formula = "Examination Date and Time: " + dsRelevant.Tables[0].Rows[0]["ExaminationDateAndTime"].ToString();
                        myExcelWorksheet.get_Range("F11", misValue).Formula = "Assault Date and Time: " + dsRelevant.Tables[0].Rows[0]["AssaultDate"].ToString();

                        myExcelWorksheet.get_Range("F12", misValue).Formula = "Identification Marks: " + dsRelevant.Tables[0].Rows[0]["IdentificationMarks"].ToString();

                        myExcelWorksheet.get_Range("A17", misValue).Formula = "Details of Injuries: " + dsRelevant.Tables[0].Rows[0]["DetailsOfInjuries"].ToString();

                        myExcelWorksheet.get_Range("A26", misValue).Formula = "Age of Injury: " + dsRelevant.Tables[0].Rows[0]["AgeOfInjury"].ToString();
                        myExcelWorksheet.get_Range("A27", misValue).Formula = "Cause of Injury: " + dsRelevant.Tables[0].Rows[0]["CauseOfInjury"].ToString();

                        myExcelWorksheet.get_Range("A29", misValue).Formula = "Name of the Institution: " + dsRelevant.Tables[0].Rows[0]["NameOfInstitution"].ToString();

                        myExcelWorksheet.get_Range("F30", misValue).Formula = "Name of M. O.: " + dsRelevant.Tables[0].Rows[0]["NameOfMO"].ToString();
                        myExcelWorksheet.get_Range("F31", misValue).Formula = "Designation: " + dsRelevant.Tables[0].Rows[0]["Designation"].ToString();
                        myExcelWorksheet.get_Range("A27", misValue).Formula = "Reg.No.: " + dsRelevant.Tables[0].Rows[0]["MORegNo"].ToString();

                        myExcelWorksheet.get_Range("A34", misValue).Formula = "Recived the Certification No.: " + dsRelevant.Tables[0].Rows[0]["ReceivedTheCertificateNo"].ToString();
                        myExcelWorksheet.get_Range("A35", misValue).Formula = "PSI/Constable Name.: " + dsRelevant.Tables[0].Rows[0]["Constable"].ToString();
                        myExcelWorksheet.get_Range("F34", misValue).Formula = "Date.: " + dsRelevant.Tables[0].Rows[0]["MLCDate"].ToString();
                        myExcelWorksheet.get_Range("F35", misValue).Formula = "Buckle Number.: " + dsRelevant.Tables[0].Rows[0]["BuckleNumber"].ToString();

                        myExcelWorkbook.Save();

                        string filename = ReportPath.Replace(".xlsx", ".pdf");
                        string NewPath = filename;
                        ReportDestination = NewPath;
                        const int xlQualityStandard = 0;
                        myExcelWorkbook.ExportAsFixedFormat(
                        XlFixedFormatType.xlTypePDF,
                        filename, xlQualityStandard, true, false,
                        Type.Missing, Type.Missing, false, Type.Missing);

                        myExcelWorkbook.Close(true, misValue, misValue);
                        myExcelApp.Quit();

                        FileInfo fiDelete = new FileInfo(ReportPath);
                        fiDelete.Delete();
                    }
                }
            }
        }

        string ConcatName = ""; int SRNO = 1;

        protected void ExcelReport()
        {
            try
            {
                if (!ValidationButton())
                {
                    Cursor.Current = Cursors.WaitCursor;

                    foreach (Process clsProcess in Process.GetProcesses())
                    {
                        if (clsProcess.ProcessName.Equals("EXCEL"))
                        {
                            clsProcess.Kill();
                            break;
                        }
                    }

                    RowCount = 24;
                    MH_Value = false;

                    DataSet ds = new DataSet();
                    objBL.Query = "select ID,PatientRegistrationNumber,EntryDate,Salutation,LastName,FirstName,MiddleName,Sex,DOB,DrugAllergies,Age,IfYesToWhatDrugs,Occupation,Address,Email,MobileNumber,UserId from Patient where CancelTag=0 and ID=" + RedundancyLogics.Patient_ID + "";
                    ds = objBL.ReturnDataSet();

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ID = ds.Tables[0].Rows[0]["ID"].ToString();
                        InchargeConsultant = RedundancyLogics.OPD_InchargeCosultant;
                        PatientRegistrationNumber_Print = ds.Tables[0].Rows[0]["PatientRegistrationNumber"].ToString();
                        Salutation_Print = ds.Tables[0].Rows[0]["Salutation"].ToString();
                        LastName_Print = ds.Tables[0].Rows[0]["LastName"].ToString();
                        FirstName_Print = ds.Tables[0].Rows[0]["FirstName"].ToString();
                        MiddleName_Print = ds.Tables[0].Rows[0]["MiddleName"].ToString();
                        Sex_Print = ds.Tables[0].Rows[0]["Sex"].ToString();
                        DOB_Print = objRL.String_To_Date(ds.Tables[0].Rows[0]["DOB"].ToString());
                        DrugAllergies_Print = ds.Tables[0].Rows[0]["DrugAllergies"].ToString();
                        Age_Print = ds.Tables[0].Rows[0]["Age"].ToString();
                        IfYesToWhatDrugs_Print = ds.Tables[0].Rows[0]["IfYesToWhatDrugs"].ToString();
                        Occupation_Print = ds.Tables[0].Rows[0]["Occupation"].ToString();
                        Address_Print = ds.Tables[0].Rows[0]["Address"].ToString();
                        Email_Print = ds.Tables[0].Rows[0]["Email"].ToString();
                        MobileNumber_Print = ds.Tables[0].Rows[0]["MobileNumber"].ToString();

                        if (Flag_Grid_Date == false)
                            RedundancyLogics.AdmitDate = DateTime.Now.Date;

                        object misValue = System.Reflection.Missing.Value;
                        myExcelApp = new Excel.Application();
                        myExcelWorkbooks = myExcelApp.Workbooks;

                        objRL.ClearExcelPath();
                        objRL.isPDF = true;
                        objRL.Form_ExcelFileName = "OPDAll.xlsx";
                        objRL.Form_ReportFileName = RedundancyLogics.OPD_RegistrationNo + "-";
                        objRL.Form_DestinationReportFilePath = "\\OPD\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                        objRL.Path_Comman();

                        myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                        Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                        ConcatName = Salutation_Print + FirstName_Print + " " + MiddleName_Print + " " + LastName_Print;
                        myExcelWorksheet.get_Range("C7", misValue).Formula = ConcatName;
                        myExcelWorksheet.get_Range("C8", misValue).Formula = Address_Print;
                        myExcelWorksheet.get_Range("C10", misValue).Formula = MobileNumber_Print;
                        myExcelWorksheet.get_Range("C11", misValue).Formula = DOB_Print;
                        myExcelWorksheet.get_Range("C12", misValue).Formula = Age_Print + " years."; ;
                        myExcelWorksheet.get_Range("C13", misValue).Formula = Sex_Print;

                        myExcelWorksheet.get_Range("I7", misValue).Formula = DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat);
                        myExcelWorksheet.get_Range("I8", misValue).Formula = RedundancyLogics.OPD_RegistrationNo;
                        myExcelWorksheet.get_Range("I9", misValue).Formula = PatientRegistrationNumber_Print;
                        myExcelWorksheet.get_Range("I10", misValue).Formula = InchargeConsultant;
                        if (!string.IsNullOrEmpty(DrugAllergies_Print))
                        {
                            myExcelWorksheet.get_Range("I11", misValue).Formula = DrugAllergies_Print;
                            myExcelWorksheet.get_Range("I12", misValue).Formula = IfYesToWhatDrugs_Print;
                        }
                        else
                        {
                            myExcelWorksheet.get_Range("G11", misValue).Formula = "";
                            myExcelWorksheet.get_Range("G12", misValue).Formula = "";
                        }

                        RowCount = 15;

                        DataSet dsTreatment = new DataSet();
                        //objBL.Query = "select ID,Treatment,Details from TPlanTreatment where CancelTag=0 and CommanId=" + RedundancyLogics.Comman_ID + "";
                        objBL.Query = "select ID,CommanId,ChiefComplaintsOPD,ClinicalDiagnosisOPD,InvestigationOPD,AdviceOPD,UserId from OPDAll where CommanId=" + RedundancyLogics.Comman_ID + " and CancelTag=0";

                        dsTreatment = objBL.ReturnDataSet();
                        if (dsTreatment.Tables[0].Rows.Count > 0)
                        {
                            ////myExcelWorksheet.get_Range("A7", misValue).Formula = "Chief Complaint, Clinical Diagnosis and Investigation";
                            //myExcelWorksheet.get_Range("C8", misValue).Formula = RedundancyLogics.PatientFullName;
                            //myExcelWorksheet.get_Range("C9", misValue).Formula = RedundancyLogics.PatientAddress;
                            //myExcelWorksheet.get_Range("C11", misValue).Formula = RedundancyLogics.PatientMobileNumber;
                            //myExcelWorksheet.get_Range("C12", misValue).Formula = RedundancyLogics.PatientAge;
                            //myExcelWorksheet.get_Range("F12", misValue).Formula = RedundancyLogics.Sex_Static;

                            //myExcelWorksheet.get_Range("I8", misValue).Formula = DateTime.Now.Date.ToString("dd/MM/yyyy");
                            //myExcelWorksheet.get_Range("I9", misValue).Formula = RedundancyLogics.OPD_RegistrationNo;
                            //myExcelWorksheet.get_Range("I10", misValue).Formula = RedundancyLogics.PatientRegistrationNumber;
                            //myExcelWorksheet.get_Range("I11", misValue).Formula = "Dr.Amit Amar Jamdade";
                            //myExcelWorksheet.get_Range("I12", misValue).Formula = "17193";

                            //objRL.Return_Registration_Number(objRL.DoctorName.ToString());
                            //myExcelWorksheet.get_Range("I12", misValue).Formula = objRL.RegNumber.ToString();

                            //RowCount = 14;

                            string ChiefComplaint_Print = string.Empty;
                            string ClinicalDiagnosis_Print = string.Empty;
                            string Investigation_Print = string.Empty;
                            string Advice_Print = string.Empty;

                            if (!string.IsNullOrEmpty(Convert.ToString(dsTreatment.Tables[0].Rows[0]["ChiefComplaintsOPD"])))
                                ChiefComplaint_Print = dsTreatment.Tables[0].Rows[0]["ChiefComplaintsOPD"].ToString();
                            if (!string.IsNullOrEmpty(Convert.ToString(dsTreatment.Tables[0].Rows[0]["ClinicalDiagnosisOPD"])))
                                ClinicalDiagnosis_Print = dsTreatment.Tables[0].Rows[0]["ClinicalDiagnosisOPD"].ToString();
                            if (!string.IsNullOrEmpty(Convert.ToString(dsTreatment.Tables[0].Rows[0]["InvestigationOPD"])))
                                Investigation_Print = dsTreatment.Tables[0].Rows[0]["InvestigationOPD"].ToString();
                            if (!string.IsNullOrEmpty(Convert.ToString(dsTreatment.Tables[0].Rows[0]["AdviceOPD"])))
                                Advice_Print = dsTreatment.Tables[0].Rows[0]["AdviceOPD"].ToString();



                            if (ChiefComplaint_Print != "")
                            {
                                //RowCount = 12;
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Chief Complaint: ");
                                RowCount++; MH_Value = true;
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, ChiefComplaint_Print.ToString());
                                RowCount++; RowCount++; MH_Value = false;
                            }

                            if (ClinicalDiagnosis_Print != "")
                            {

                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Clinical Diagnosis: ");
                                RowCount++;
                                MH_Value = true;
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, ClinicalDiagnosis_Print.ToString());
                                RowCount++; RowCount++; MH_Value = false;
                            }

                            if (Investigation_Print != "")
                            {
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Investigation: ");
                                RowCount++; MH_Value = true;
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, Investigation_Print.ToString());
                                RowCount++; RowCount++; MH_Value = false;
                            }

                            if (Advice_Print != "")
                            {
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Advice: ");
                                RowCount++; MH_Value = true;
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, Advice_Print.ToString());
                                RowCount++; RowCount++; MH_Value = false;

                            }
                            RowCount++;
                        }
                        RowCount++;
                         

                        int IsEnglish = 0;
                        DataSet dsCM = new DataSet();
                        objBL.Query = "select ID,CommanId,EntryDate,NameOfMedicine,Dose,DrugSchedule,Duration,Remark,ProvisionalDiagnosis,Advice,Qty,IsEnglish,UserId from Prescription where CommanId=" + RedundancyLogics.Comman_ID + " and CancelTag=0";
                        dsCM = objBL.ReturnDataSet();

                        if (dsCM.Tables[0].Rows.Count > 0)
                        {
                            Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Prescription: ");
                            RowCount++;

                            IsEnglish = Convert.ToInt32(dsCM.Tables[0].Rows[0]["IsEnglish"].ToString());

                            if (dsCM.Tables[0].Rows[0]["ProvisionalDiagnosis"].ToString() != "")
                            {
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Provisional Diagnosis: " + dsCM.Tables[0].Rows[0]["ProvisionalDiagnosis"].ToString());
                                RowCount++; RowCount++;
                            }

                            Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                            Fill_Merge_Cell("B", "C", misValue, myExcelWorksheet, "Name of Medicine");
                            //Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, "Dose");

                            if (IsEnglish == 0)
                            {
                                Fill_Merge_Cell("D", "F", misValue, myExcelWorksheet, "वेळापत्रक");
                                Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, "कालावधी");
                                Fill_Merge_Cell("H", "I", misValue, myExcelWorksheet, "शेरा");
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "संख्या");
                            }
                            else
                            {
                                Fill_Merge_Cell("D", "F", misValue, myExcelWorksheet, "Drug Schedule");
                                Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, "Duration");
                                Fill_Merge_Cell("H", "I", misValue, myExcelWorksheet, "Remark");
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "Qty");
                            }
                            RowCount++;
                            SRNO = 1;

                            for (int i = 0; i < dsCM.Tables[0].Rows.Count; i++)
                            {
                                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                                Fill_Merge_Cell("B", "C", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["NameOfMedicine"].ToString());
                                //Fill_Merge_Cell("D", "D", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Dose"].ToString());
                                if (IsEnglish == 0)
                                {
                                    Fill_Merge_Cell("D", "F", misValue, myExcelWorksheet, objRL.DrugScheduleReturn(dsCM.Tables[0].Rows[i]["DrugSchedule"].ToString()));
                                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, objRL.DurationScheduleReturn(dsCM.Tables[0].Rows[i]["Duration"].ToString()));
                                    Fill_Merge_Cell("H", "I", misValue, myExcelWorksheet, objRL.RemarkReturn(dsCM.Tables[0].Rows[i]["Remark"].ToString()));
                                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Qty"].ToString());
                                }
                                else
                                {
                                    Fill_Merge_Cell("D", "F", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["DrugSchedule"].ToString());
                                    Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Duration"].ToString());
                                    Fill_Merge_Cell("H", "I", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Remark"].ToString());
                                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dsCM.Tables[0].Rows[i]["Qty"].ToString());
                                }
                                RowCount++;
                                SRNO++;
                            }
                            RowCount++;

                            if (dsCM.Tables[0].Rows[0]["Advice"].ToString() != "")
                            {
                                Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Advice: " + dsCM.Tables[0].Rows[0]["Advice"].ToString());
                                RowCount++; RowCount++;
                            }
                        }

                        string BillNumber = "", Amount = "", Tax = "", TaxAmount = "", Discount = "", TotalAmount = "", PaymentType = "", ChequeDate = "", ChequeBankName = "", ChequeNumber = "", NEFTDate = "", NEFTBankName = "", NEFTAccountNumber = "", BillStatus = "", PrintFlag = "", PrintCount = "";
                        DataSet dsBill = new DataSet();
                        objBL.Query = "select ID,CommanId,SaveType,EntryDate,BillNumber,PatientId,Amount,Tax,TaxAmount,Discount,TotalAmount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,BillStatus,PrintFlag,PrintCount,UserId from Bill where CancelTag=0 and SaveType='" + RedundancyLogics.SaveType + "' and CommanId=" + RedundancyLogics.Comman_ID + "";
                        dsBill = objBL.ReturnDataSet();
                        if (dsBill.Tables[0].Rows.Count > 0)
                        {
                            Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Bill: ");
                            RowCount++;
                            int BillTableID = Convert.ToInt32(dsBill.Tables[0].Rows[0]["ID"].ToString());
                            BillNumber = dsBill.Tables[0].Rows[0]["BillNumber"].ToString();

                            Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Bill Number: " + BillNumber);
                            RowCount++;

                            Amount = dsBill.Tables[0].Rows[0]["Amount"].ToString();
                            Tax = dsBill.Tables[0].Rows[0]["Tax"].ToString();
                            TaxAmount = dsBill.Tables[0].Rows[0]["TaxAmount"].ToString();
                            Discount = dsBill.Tables[0].Rows[0]["Discount"].ToString();
                            TotalAmount = dsBill.Tables[0].Rows[0]["TotalAmount"].ToString();
                            PaymentType = dsBill.Tables[0].Rows[0]["PaymentType"].ToString();
                            ChequeDate = dsBill.Tables[0].Rows[0]["ChequeDate"].ToString();
                            ChequeBankName = dsBill.Tables[0].Rows[0]["ChequeBankName"].ToString();
                            ChequeNumber = dsBill.Tables[0].Rows[0]["ChequeNumber"].ToString();
                            NEFTDate = dsBill.Tables[0].Rows[0]["NEFTDate"].ToString();
                            NEFTBankName = dsBill.Tables[0].Rows[0]["NEFTBankName"].ToString();
                            NEFTAccountNumber = dsBill.Tables[0].Rows[0]["NEFTAccountNumber"].ToString();
                            BillStatus = dsBill.Tables[0].Rows[0]["BillStatus"].ToString();
                            PrintFlag = dsBill.Tables[0].Rows[0]["PrintFlag"].ToString();
                            PrintCount = dsBill.Tables[0].Rows[0]["PrintCount"].ToString();

                            DataSet dsBillParticulars = new DataSet();
                            objBL.Query = "select ID,BillId,BillType,Rate,Qty,Amount from BillTransaction where CancelTag=0 and BillId=" + BillTableID + "";
                            dsBillParticulars = objBL.ReturnDataSet();
                            if (dsBillParticulars.Tables[0].Rows.Count > 0)
                            {
                                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                                Fill_Merge_Cell("B", "G", misValue, myExcelWorksheet, "Particulars");
                                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, "Rate");
                                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Qty/Days");
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "Amount");
                                RowCount++;
                                SRNO = 1;

                                for (int i = 0; i < dsBillParticulars.Tables[0].Rows.Count; i++)
                                {
                                    FlagBill = false;
                                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                                    Fill_Merge_Cell("B", "G", misValue, myExcelWorksheet, dsBillParticulars.Tables[0].Rows[i]["BillType"].ToString());
                                    FlagBill = true;
                                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dsBillParticulars.Tables[0].Rows[i]["Rate"].ToString());
                                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dsBillParticulars.Tables[0].Rows[i]["Qty"].ToString());
                                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dsBillParticulars.Tables[0].Rows[i]["Amount"].ToString());
                                    RowCount++;
                                    SRNO++;
                                }

                                FlagBill = false;
                                int StoreCount = 0;
                                StoreCount = RowCount;

                                FlagBill = false;
                                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Amount");
                                FlagBill = true;
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, Amount);
                                RowCount++;

                                FlagBill = false;
                                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Tax");
                                FlagBill = true;
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, Tax);
                                RowCount++;

                                FlagBill = false;
                                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Tax Amount");
                                FlagBill = true;
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, TaxAmount);
                                RowCount++;

                                FlagBill = false;
                                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Discount");
                                FlagBill = true;
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, Discount);
                                RowCount++;

                                FlagBill = false;
                                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Total Amount");
                                FlagBill = true;
                                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, TotalAmount);
                                RowCount++;

                                FlagBill = false;
                                RowCount = StoreCount;

                                Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Payment Type: ");
                                Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, PaymentType);
                                RowCount++;

                                if (PaymentType == "CHEQUE")
                                {
                                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Cheque Date: ");
                                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, ChequeDate);
                                    RowCount++;

                                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Bank Name: ");
                                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, ChequeBankName);
                                    RowCount++;

                                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Cheque Number: ");
                                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, ChequeNumber);
                                    RowCount++;
                                }
                                if (PaymentType == "NEFT")
                                {
                                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Date: ");
                                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, NEFTDate);
                                    RowCount++;

                                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Bank Name: ");
                                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, NEFTBankName);
                                    RowCount++;

                                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Account No.: ");
                                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, NEFTAccountNumber);
                                    RowCount++;
                                }
                                Fill_Merge_Cell("A", "H", misValue, myExcelWorksheet, "Amount In Words: " + words(Convert.ToInt32(TotalAmount)));
                            }
                        }
                        //myExcelWorksheet.Range["A2:E2"].Style.Font.Size = 10;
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
                        {
                            System.Diagnostics.Process.Start(PDFReport);
                            objBL.Query = "update OPDPatient set ReportPath='" + PDFReport + "' where ID=" + RedundancyLogics.Comman_ID + " and CancelTag=0";
                            objBL.Function_ExecuteNonQuery();
                        }
                        objRL.DeleteExcelFile();
                    }
                }
            }
            finally { Cursor.Current = Cursors.Default; }
        }
        bool FlagBill = true;

        public string words(int numbers)
        {
            int number = numbers;
            if (number == 0) return "Zero Only";
            if (number == -2147483648) return "Minus Two Hundred and Fourteen Crore Seventy Four Lakh Eighty Three Thousand Six Hundred and Forty Eight";
            int[] num = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (number < 0)
            {
                sb.Append("Minus ");
                number = -number;
            }
            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
"Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
"Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
"Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };
            num[0] = number % 1000; // units
            num[1] = number / 1000;
            num[2] = number / 100000;
            num[1] = num[1] - 100 * num[2]; // thousands
            num[3] = number / 10000000; // crores
            num[2] = num[2] - 100 * num[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (num[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (num[i] == 0) continue;
                u = num[i] % 10; // ones
                t = num[i] / 10;
                h = num[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    //if (h > 0 || i == 0) sb.Append("and ");
                    if (h > 0 || i == 0) sb.Append("and ");
                    if (t == 0)
                        sb.Append(words0[u]);
                    else if (t == 1)
                        sb.Append(words1[u]);
                    else
                        sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd() + " Only";
        }

        bool FlagRowBreak = false;
        string ReportDestination = "";
        protected void RowCount_Function()
        {
            if (SetCount == ColumnCount)
            {
                FlagRowBreak = false;
                RowCount = MainTempCount;
            }
            else
            {
                if (SetCount == ConvertRowCount)
                {
                    FlagRowBreak = true;
                    MainTempCount = RowCount;
                    RowCount = TempRowCount;
                    //RowCount++;
                    SetCount++;
                }
                else
                {
                    if (FlagRowBreak == false)
                        FlagRowBreak = false;

                    SetCount++;
                    RowCount++;
                }
            }
        }

        int ColumnCount = 0;
        int ConvertRowCount = 0;
        int SetCount = 0;
        int MainTempCount = 0;
        int TempRowCount = 0;

        int RowCount = 18;
        bool MH_Value = false;

        private void BorderAround(Microsoft.Office.Interop.Excel.Range range)
        {
            Excel.Borders borders = range.Borders;
            borders[Excel.XlBordersIndex.xlInsideVertical].LineStyle = Excel.XlLineStyle.xlContinuous;
            borders[Excel.XlBordersIndex.xlInsideVertical].LineStyle = Excel.XlLineStyle.xlContinuous;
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSendEmail_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = MessageBox.Show("Do you want to send report on Mail.?", "Mail", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                FlagMail = true;
                ExcelReport();
                SendMail();
            }
            else
                return;
        }

        private void SendMail()
        {
            try
            {
                objRL.EmailValidations();
                MailMessage message = new MailMessage();
                SmtpClient smtpClient = new SmtpClient();
                MailAddress fromAddress = new MailAddress(RedundancyLogics.EmailAddress_Static);
                message.From = fromAddress;
                message.To.Add(Email_Print);
                System.Net.Mail.Attachment attachment;
                attachment = new System.Net.Mail.Attachment(ReportDestination);
                message.Attachments.Add(attachment);
                message.Subject = "Report-" + DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat);
                message.IsBodyHtml = true;
                message.Body = "Hi " + FirstName_Print + System.Environment.NewLine + "Your visit report.";
                smtpClient.Port = 587;
                smtpClient.Host = "smtp.gmail.com";
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new System.Net.NetworkCredential(RedundancyLogics.EmailAddress_Static, RedundancyLogics.EmailPassword_Static);
                smtpClient.Send(message);
                MessageBox.Show("Mail Send Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("err: " + ex.Message);
            }
        }

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            ClearPatient();
            dgvMain.DataSource = null;
            if (txtPatientSearch.Text != "")
                Fill_Patient_ListBox();
            else
                lbSearchPatient.Visible = false;
        }

        private void lbSearchPatient_Leave(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        private void ClearPatient()
        {
            CommanId = 0;
            rtbPatientDetails.Text = "";
            lbSearchPatient.Visible = false;
            gbButtons.Visible = false;
            gbRegistrationDetails.Visible = false;
        }

        int OPDId = 0, CommanId = 0;

        private void Get_OPD_Reg_No()
        {
            OPDId = objRL.ReturnMaxID("OPDPatient");
            txtOPDRegNo.Text = "EDC-OPD-" + DateTime.Now.Date.Year + "-" + DateTime.Now.Month + "-" + OPDId;
        }

        protected bool ValidationSaveButton()
        {
            objEP.Clear();
            if (PatientId == 0)
            {
                txtPatientSearch.Focus();
                objEP.SetError(txtPatientSearch, "Select Patient");
                return true;
            }
            else if (txtOPDRegNo.Text == "")
            {
                txtOPDRegNo.Focus();
                objEP.SetError(txtOPDRegNo, "Ënter Hospital Registration No.");
                return true;
            }
            else if (cmbInchargeCosultant.SelectedIndex == -1)
            {
                cmbInchargeCosultant.Focus();
                objEP.SetError(cmbInchargeCosultant, "Select Incharge Cosultant");
                return true;
            }
            else
                return false;
        }

        int TableId = 0, Result = 0, PatientId = 0;

        private void SaveDB()
        {
            DialogResult dr;
            dr = MessageBox.Show("Do yo want to save this OPD patient record.?", "Save Record", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                if (TableId == 0)
                {
                    int FirstVisit = 0;
                    if (dgvMain.Rows.Count == 0)
                        FirstVisit = 1;
                    else
                    {
                        //lblVisitStatus.Text = "Follow Up";
                    }

                    objBL.Query = "insert into OPDPatient(AdmitDateTime,PatientId,PatientName,MobileNumber,OPDRegNo,InchargeConsultant,ReferenceBy,FirstVisit,UserId) values('" + dtpDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "'," + PatientId + ",'" + RedundancyLogics.PatientFullName + "','" + RedundancyLogics.PatientMobileNumber + "','" + txtOPDRegNo.Text + "','" + cmbInchargeCosultant.Text + "','" + cmbReferenceBy.Text + "','" + FirstVisit + "'," + BusinessLayer.UserId_Static + ")";
                    Result = objBL.Function_ExecuteNonQuery();
                    Fill_Grid();
                    gbButtons.Visible = true;
                    TableId = objRL.ReturnMaxID_Fix("OPDPatient");
                }
                else
                    gbButtons.Visible = true;
            }
        }

        private void FillData_Display()
        {
            RedundancyLogics.Comman_ID = TableId;
            RedundancyLogics.OPD_RegistrationNo = txtOPDRegNo.Text;
            RedundancyLogics.Patient_ID = PatientId;
            RedundancyLogics.AdmitDate = dtpDate.Value;
            RedundancyLogics.SaveType = "OPD";
            RedundancyLogics.SaveTypeOption = "OPD First Visit";
            RedundancyLogics.Sex_Static = Sex;
            //RedundancyLogics.PatientFullName = txtFullName.Text;
            RedundancyLogics.OPD_InchargeCosultant = cmbInchargeCosultant.Text;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidationSaveButton())
            {
                SaveDB();
                FillData_Display();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void txtSearchByID_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchByCellNo.Text != "")
            {
                SearchBy = "ID Search";
                Fill_Grid();
            }
        }

        private void txtSearchByCellNo_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchByCellNo.Text != "")
            {
                SearchBy = "Mobile Number";
                Fill_Grid();
            }
        }

        private void lbSearchPatient_Click(object sender, EventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            Master.StaffMaster objForm = new StaffMaster();
            objForm.ShowDialog(this);

            objRL.Fill_Staff("Doctor", cmbInchargeCosultant);
            objRL.Fill_Staff("Doctor", cmbReferenceBy);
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
            DataSet ds = new DataSet();
            objBL.Query = "select ID,PatientRegistrationNumber,EntryDate,Salutation+' '+ FirstName+' '+ MiddleName+' '+ LastName as FullName,Sex,DOB,DrugAllergies,Age,IfYesToWhatDrugs,Occupation,Address,Email,MobileNumber,UserId from Patient where CancelTag=0 and  LastName like '%" + txtPatientSearch.Text + "%' or FirstName like '%" + txtPatientSearch.Text + "%' or MiddleName like '%" + txtPatientSearch.Text + "%' order by FirstName desc";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbSearchPatient.Visible = true;
                lbSearchPatient.DataSource = ds.Tables[0];
                lbSearchPatient.DisplayMember = "FullName";
                lbSearchPatient.ValueMember = "ID";
            }
        }

        string Sex = "";
        private void Fill_Patient_Details()
        {
            if (PatientId != 0)
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,PatientRegistrationNumber,EntryDate,Salutation +' '+ FirstName +' '+ MiddleName +' '+ LastName as FullName,Sex,DOB,DrugAllergies,Age,IfYesToWhatDrugs,Occupation,Address,Email,MobileNumber,UserId from Patient where CancelTag=0 and ID=" + PatientId + "";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lbSearchPatient.Visible = false;
                    PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    objRL.PatientId = PatientId;

                    //txtPatientRegNo.Text = ds.Tables[0].Rows[0]["PatientRegistrationNumber"].ToString();
                    //RedundancyLogics.PatientRegistrationNumber = txtPatientRegNo.Text.ToString();
                    //txtFullName.Text = ds.Tables[0].Rows[0]["FullName"].ToString();
                    //txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                    //txtMobileNo.Text = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                    //dtpDOB.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["DOB"].ToString());
                    //lblSex.Text = "Sex-" + ds.Tables[0].Rows[0]["Sex"].ToString();
                    //Sex = ds.Tables[0].Rows[0]["Sex"].ToString();

                    //RedundancyLogics.PatientAddress = txtAddress.Text;
                    //RedundancyLogics.PatientMobileNumber = txtMobileNo.Text;
                    //RedundancyLogics.PatientAge = ds.Tables[0].Rows[0]["Age"].ToString() + " years.";
                    //RedundancyLogics.DateOfBirth = dtpDOB.Value;

                    //lblAge.Text = "Age-" + ds.Tables[0].Rows[0]["Age"].ToString() + " years.";

                    objRL.Fill_Patient_RichTextBox(rtbPatientDetails);
                    rtbPatientDetails.Text = objRL.OutputLabel;

                    lbSearchPatient.Visible = false;
                    gbRegistrationDetails.Visible = true;
                    gbRegistrationDetails.Enabled = true;
                    Get_OPD_Reg_No();
                    SearchBy = "ID";
                    Fill_Grid();
                    Get_Visit_Details();
                    //RedundancyLogics.PatientFullName = txtFullName.Text;
                    btnSave.Visible = true;
                }
            }
        }

        private void Get_Visit_Details()
        {
            btnViewReport.Visible = false;
            //lblVisitStatus.Text = "First Visit";
            DataSet ds = new DataSet();
            objBL.Query = "select ID,AdmitDateTime,PatientId,PatientName,MobileNumber,OPDRegNo,InchargeConsultant,ReferenceBy,FirstVisit,UserId from OPDPatient where CancelTag=0 and PatientId=" + PatientId + " and FirstVisit=1";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    Report_TableId = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
                    btnViewReport.Visible = true;
                    //lblVisitStatus.Text = "Follow Up";
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            SearchBy = "";
            Fill_Grid();
            btnSave.Visible = false;
            btnViewReport.Visible = false;
            txtPatientSearch.Focus();
        }

        private void txtPatientSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtPatientSearch.Text != "" && lbSearchPatient.Items.Count > 0)
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
                    lbSearchPatient.Focus();
            }
        }

        private void btnMinusReference_Click(object sender, EventArgs e)
        {
            cmbReferenceBy.SelectedIndex = -1;
        }

        int Report_TableId = 0;
        private void btnViewReport_Click(object sender, EventArgs e)
        {
            if (Report_TableId != 0)
            {
                DialogResult dr;
                dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    string ViewReport = "";
                    DataSet ds = new DataSet();
                    objBL.Query = "select ReportPath from OPDPatient where CancelTag=0 and ID=" + Report_TableId + "";
                    ds = objBL.ReturnDataSet();

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        ViewReport = ds.Tables[0].Rows[0][0].ToString();
                        if (ViewReport != "")
                            System.Diagnostics.Process.Start(ViewReport);
                    }
                    else
                    {
                        ViewReport = "";
                        return;
                    }
                }
            }
        }

        private void lbSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (lbSearchPatient.Items.Count > 0)
                Call_Patient_Details();
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            objRL.DCFlagClick = true;
            Patient objForm = new Patient();
            objForm.ShowDialog(this);

            ClearPatient();
            if (objRL.PatientId != 0)
            {
                PatientId = Convert.ToInt32(objRL.PatientId);
                Fill_Patient_Details();
            }
            else
            {
                SearchBy = "";
                Fill_Grid();
            }
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            Bill objForm = new Bill();
            objForm.ShowDialog(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtSearchPatientId_TextChanged(object sender, EventArgs e)
        {
            ClearPatient();
            if (txtSearchPatientId.Text.Trim() != "")
            {
                PatientId = Convert.ToInt32(txtSearchPatientId.Text);
                Fill_Patient_Details();
            }
            else
            {
                SearchBy = "";
                Fill_Grid();
            }
        }

        private void txtSearchPatientId_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtSearchPatientId);
        }
    }
}
