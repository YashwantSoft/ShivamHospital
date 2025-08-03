using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BusinessLayerUtility;
using System.Windows.Forms;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Configuration;
using System.Globalization;
using System.Threading;
using System.Diagnostics;
using System.Data.OleDb;

namespace BusinessLayerUtility
{
    public class RedundancyLogics
    {
        BusinessLayer objBL = new BusinessLayer();
        ToolTip objTT = new ToolTip();

        public static string Sex_Static;
        public static double SerumCreatinine;

        public static string EmailAddress_Static;
        public static string EmailPassword_Static;

        public static int Comman_ID;
        public static int Patient_ID;

        public static int IPD_ID;
        public static int IPD_PatientId;
        public static string IPD_RegistrationNo;
        public static string IPD_InchargeCosultant;
        public static DateTime AdmitDate;

        public static string SaveType;
        public static string SaveTypeOption;

        public static int OPD_ID;
        public static int OPD_PatientId;
        public static string OPD_RegistrationNo;
        public static string OPD_InchargeCosultant;

        public static string PatientFullName;
        public static string PatientRegistrationNumber;
        public static string PatientAddress;
        public static string PatientMobileNumber;
        public static string PatientAge;

        public static string SystemDateFormat;
        public static string DateFormatMMDDYYYY="MM/dd/yyyy";

        private static bool dcflagclick;
        private static string setstringdoubleclick;

        public static int patientid;

        public string Salutation = "", LastName = "", EmailAddress = "", FileRackNo = "", DoctorName = "", Sex = "", OutputLabel = "";

        public string InvertedText(string ValueText)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(ValueText)))
                return ValueText.Replace("'", "''");
            else
                return ValueText = "";
        }

        public void ReportException(string FilePath, Exception exName)
        {
            //[System.Runtime.InteropServices.COMException] = {"The specified file is read only. (Exception from HRESULT: 0x80071779)"}
            //ABC = exName.Message.ToString();

            string ABC = exName.GetType().ToString();

            if (!string.IsNullOrEmpty(Convert.ToString(ABC)))
            {
                if (ABC == "System.Runtime.InteropServices.COMException")
                    ShowMessage(23, 4);

                foreach (Process clsProcess in Process.GetProcesses())
                    if (clsProcess.ProcessName.Equals("EXCEL"))  //Process Excel?
                        clsProcess.Kill();
            }
        }

        public void Fill_Patient_RichTextBox(RichTextBox rtb)
        {
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,Category,CompanyName,ItemName,BatchNumber,HSNCode,Contain,UOM,Price,Cost,MRP,ProfitMarginPer,ProfitMarginAmount,CGST,SGST,IGST from Item where CancelTag=0 and ID=" + RedundancyLogics.ItemId_RL + "";
            objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,UserId from Patient where CancelTag=0 and ID=" + PatientId + "";

            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());

                PatientRegistrationNumber = ds.Tables[0].Rows[0]["ID"].ToString();
                //PatientRegistrationNumber = PatientId;
                //EntryDate_RT = ds.Tables[0].Rows[0]["EntryDate"].ToString();
                //Salutation = ds.Tables[0].Rows[0]["Salutation"].ToString();
                //LastName = ds.Tables[0].Rows[0]["LastName"].ToString();
                //FirstName = ds.Tables[0].Rows[0]["FirstName"].ToString();
                //MiddleName = ds.Tables[0].Rows[0]["MiddleName"].ToString();

                PatientFullName = ds.Tables[0].Rows[0]["PatientName"].ToString();

                //PatientFullName = Salutation + " " + LastName + " " + FirstName + " " + MiddleName;
                Sex = ds.Tables[0].Rows[0]["SexAge"].ToString();
                Sex_Static = Sex;
                //DateOfBirth = Convert.ToDateTime(ds.Tables[0].Rows[0]["DOB"].ToString());
                PatientAge = ds.Tables[0].Rows[0]["SexAge"].ToString();
                PatientAddress = ds.Tables[0].Rows[0]["Address"].ToString();
                //Occupation = ds.Tables[0].Rows[0]["Occupation"].ToString();
                PatientMobileNumber = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                //EmailAddress = ds.Tables[0].Rows[0]["Email"].ToString();
                //FileRackNo = ds.Tables[0].Rows[0]["FileRackNo"].ToString();
                //DoctorName = ds.Tables[0].Rows[0]["Doctor"].ToString();
                Set_Label();
                rtb.Text = OutputLabel;
            }
        }

        public void Set_Label()
        {
            OutputLabel = StringFormatSet("Patient ID:      ", PatientId.ToString()) + "\n" +
                          StringFormatSet("Patient Name:    ", PatientFullName) + "\n" +
                          StringFormatSet("Sex/Age:         ", PatientAge) + "\n" +
                          StringFormatSet("MobileNumber:    ", PatientMobileNumber) + "\n" +
                          StringFormatSet("Address:             ", PatientAddress) ;
                          //StringFormatSet("Doctor:          ", DoctorName);
        }

        public string StringFormatSet(string Value1, string Value2)
        {
            return String.Format("{0}\t{1}", Value1, Value2);
        }

        public int PatientId
        {
            get { return patientid; }
            set { patientid = value; }
        }

        public string SetStringDoubleClick
        {
            get { return setstringdoubleclick; }
            set { setstringdoubleclick = value; }
        }

        private static string treatmentadd;
        public string Treatment_Add
        {
            get { return treatmentadd; }
            set { treatmentadd = value; }
        }

        public bool DCFlagClick
        {
            get { return dcflagclick; }
            set { dcflagclick = value; }
        }

        public void FillColor(Label lblBackColor)
        {
            lblBackColor.BackColor = System.Drawing.Color.SeaShell;
            lblBackColor.ForeColor = System.Drawing.Color.Brown;
        }

        public bool ReturnSystemDateFormat()
        {
            SystemDateFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            if (SystemDateFormat != "dd/MM/yyyy")
                return false;
            else
                return true;
        }


        public void EmailValidations()
        {
            objBL.Query = "select ID,EmailId,Password from EmailCredentials where CancelTag=0";
            DataSet ds = new DataSet();
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EmailId"].ToString()) && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Password"].ToString()))
                {
                    //TableID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    EmailAddress_Static = ds.Tables[0].Rows[0]["EmailId"].ToString();
                    EmailPassword_Static = ds.Tables[0].Rows[0]["Password"].ToString();
                }
            }
        }

        public void Fill_UOM(ComboBox cmb)
        {
            objBL.Query = "select ID,UnitOfMessurement from UOM where CancelTag=0";
            objBL.FillComboBox(cmb, "UnitOfMessurement", "ID");
        }

        public void Add_Tool_Tip(Button b1, Button b2, Button b3, Button b4)
        {
            objTT.SetToolTip(b1, "Save");
            objTT.SetToolTip(b2, "Clear");
            objTT.SetToolTip(b3, "Delete");
            objTT.SetToolTip(b4, "Exit");

            b1.BackColor = System.Drawing.Color.SeaShell;
            b1.ForeColor = System.Drawing.Color.SeaShell;

        }

        public void FillColor_Buttons(Button b1, Button b2, Button b3, Button b4, Button b5)
        {
            b1.BackColor = System.Drawing.Color.SeaShell;
            b2.BackColor = System.Drawing.Color.SeaShell;
            b3.BackColor = System.Drawing.Color.SeaShell;
            b4.BackColor = System.Drawing.Color.SeaShell;
            b5.BackColor = System.Drawing.Color.SeaShell;

            b1.ForeColor = System.Drawing.Color.Brown;
            b2.ForeColor = System.Drawing.Color.Brown;
            b3.ForeColor = System.Drawing.Color.Brown;
            b4.ForeColor = System.Drawing.Color.Brown;
            b5.ForeColor = System.Drawing.Color.Brown;

            b1.FlatStyle = FlatStyle.Flat;
            b2.FlatStyle = FlatStyle.Flat;
            b3.FlatStyle = FlatStyle.Flat;
            b4.FlatStyle = FlatStyle.Flat;
            b5.FlatStyle = FlatStyle.Flat;

            b1.Text = "&SAVE";
            b2.Text = "&CLEAR";
            b3.Text = "&DELETE";
            b4.Text = "&REPORT";
            b5.Text = "E&XIT";
        }


        public void FillColor_Buttons_PlusMinus(Button b1)
        {
            b1.FlatStyle = FlatStyle.Flat;
            b1.BackColor = System.Drawing.Color.SeaShell;
            b1.ForeColor = System.Drawing.Color.Brown;
        }

        private string MessageString(int MsgValue)
        {
            string MsgString = "";

            switch (MsgValue)
            {
                case 1:
                    MsgString = "Success";
                    break;
                case 2:
                    MsgString = "Warning";
                    break;
                case 3:
                    MsgString = "Question";
                    break;
                case 4:
                    MsgString = "Error";
                    break;
                case 5:
                    MsgString = "Stop";
                    break;
                case 6:
                    MsgString = "Hand";
                    break;
                case 7:
                    MsgString = "Saved Successfully";
                    break;
                case 8:
                    MsgString = "Updated Successfully";
                    break;
                case 9:
                    MsgString = "Deleted Successfully";
                    break;
                case 10:
                    MsgString = "Password changed successfully.";
                    break;
                case 11:
                    MsgString = "Error occured in change password.";
                    break;
                case 12:
                    MsgString = "Already exist.";
                    break;
                case 13:
                    MsgString = "Enter only numeric value.";
                    break;
                case 14:
                    MsgString = "Enter only text value.";
                    break;
                case 15:
                    MsgString = "Enter only text and numeric value.";
                    break;
                case 16:
                    MsgString = "Enter only decimal value.";
                    break;
                case 17:
                    MsgString = "Enter appropriate values";
                    break;
                case 18:
                    MsgString = "E-mail address format is not correct.";
                    break;
                case 19:
                    MsgString = "Enter user name or password";
                    break;
                case 20:
                    MsgString = "Invalid user name or password";
                    break;
                case 21:
                    MsgString = "Please enter correct system date e.g. dd/MM/yyyy";
                    break;
                case 22:
                    MsgString = "Report Generated Successfully";
                    break;
            }
            return MsgString;
        }

        string MString = "", CapString = "";
        public void ShowMessage(int MsgValue, int CapValue)
        {
            MString = ""; CapString = "";
            MString = MessageString(MsgValue);
            CapString = MessageString(CapValue);

            if (CapString == "Success")
                MessageBox.Show(MString, CapString, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            else if (CapString == "Warning")
                MessageBox.Show(MString, CapString, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (CapString == "Question")
                MessageBox.Show(MString, CapString, MessageBoxButtons.OK, MessageBoxIcon.Question);
            else if (CapString == "Error")
                MessageBox.Show(MString, CapString, MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (CapString == "Stop")
                MessageBox.Show(MString, CapString, MessageBoxButtons.OK, MessageBoxIcon.Stop);
            else
                MessageBox.Show(MString, CapString, MessageBoxButtons.OK, MessageBoxIcon.Hand);
        }

        public void ErrorMessge(string MsgValue)
        {
            MString = MsgValue;
            CapString = MessageString(4);
            MessageBox.Show(MString, CapString, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void NumericValue(object sender, KeyPressEventArgs e, TextBox tb)
        {
            if (tb.Text.Length == 0)
            {
                if (e.KeyChar == 32)
                    e.Handled = true;
                else
                    e.Handled = false;
            }
            if (!(char.IsDigit(e.KeyChar)) && !char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == 32 && tb.Text.Length != 0)
                    e.Handled = false;
                else
                {
                    e.Handled = true;
                    ShowMessage(13, 4);
                }
            }
        }

        public void TxtValue(object sender, KeyPressEventArgs e, TextBox tb)
        {

            if (tb.Text.Length == 0)
            {
                if (e.KeyChar == 32)
                    e.Handled = true;
                else
                    e.Handled = false;
            }
            if (!(char.IsLetter(e.KeyChar)) && !char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == 32 && tb.Text.Length != 0)
                    e.Handled = false;
                else
                {
                    e.Handled = true;
                    ShowMessage(14, 4);
                }
            }
        }

        public void TxtNumericValue(object sender, KeyPressEventArgs e, TextBox tb)
        {
            int a = tb.SelectionStart;
            if (a == 0)
            {
                if (e.KeyChar == 32)
                    e.Handled = true;
                else
                    e.Handled = false;
            }
            if (!(char.IsLetter(e.KeyChar)) && !(char.IsDigit(e.KeyChar)) && !(char.IsControl(e.KeyChar)) && !(e.KeyChar == 46))
            {
                if (e.KeyChar == 32 && a != 0)
                    e.Handled = false;
                else
                {
                    e.Handled = true;
                    ShowMessage(15, 4);
                }
            }
        }

        public void FloatValue(object sender, KeyPressEventArgs e, TextBox tb)
        {
            if (tb.Text.Length == 0)
            {
                if (e.KeyChar == 32)
                    e.Handled = true;
                else
                    e.Handled = false;
            }
            if (!(char.IsDigit(e.KeyChar)) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                ShowMessage(16, 4);
            }
            if (tb.Text.Contains(".") && e.KeyChar == 46)
            {
                e.Handled = true;
            }
        }

        public void MobileNumber_KeyPress(object sender, KeyPressEventArgs e, TextBox tb)
        {
            if (tb.Text.Length == 0)
            {
                if (e.KeyChar == 32)
                    e.Handled = true;
                else
                    e.Handled = false;
            }
            if (!(char.IsDigit(e.KeyChar)) && !char.IsControl(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != '+')
            {
                e.Handled = true;
                ShowMessage(16, 4);
            }
        }


        public string PlanID = "", PlanDate = "", ClientId = "", ClientName = "", Address = "", MobileNumber = "";
        public string Occupation = "", IsReference = "", ReferenceId = "", ReferenceClientName = "", RefAddress = "", RefMobileNumber = "";
        public string RefEmailId = "", SiteAddress = "", PlanName = "", AreaInFt = "", AreaInMeter = "", PlanRate = "";
        public string Amount = "", FilePath = "", PaymentComplete = "";

        public void ClearAll_PlanDetails()
        {
            PlanID = ""; PlanDate = ""; ClientId = ""; ClientName = ""; Address = ""; MobileNumber = ""; FilePath = ""; PaymentComplete = "";
            Occupation = ""; IsReference = ""; ReferenceId = ""; ReferenceClientName = ""; RefAddress = ""; RefMobileNumber = "";
            RefEmailId = ""; SiteAddress = ""; PlanName = ""; AreaInFt = ""; AreaInMeter = ""; PlanRate = ""; Amount = "";
        }

        public string OPDNo_TC = "", Surname = "", FirstName = "", MiddleName = "", Gender = "", Age = "";
        public static DateTime RegistrationDate, DateOfBirth;
        public int CommanId = 0;

        public void Get_Patient_Details(DataSet ds)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    CommanId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    RegistrationDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["RegistrationDate"].ToString());
                    Surname = ds.Tables[0].Rows[0]["Surname"].ToString();
                    FirstName = ds.Tables[0].Rows[0]["FirstName"].ToString();
                    MiddleName = ds.Tables[0].Rows[0]["MiddleName"].ToString();
                    Address = ds.Tables[0].Rows[0]["Address"].ToString();
                    MobileNumber = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                    Occupation = ds.Tables[0].Rows[0]["Occupation"].ToString();
                    Gender = ds.Tables[0].Rows[0]["Gender"].ToString();
                    Age = ds.Tables[0].Rows[0]["Age"].ToString();
                }
            }
        }

        public string Return_Remove_Space(string strName)
        {
            strName = strName.Replace(" ", "");
            return strName;
        }

        public string RegNumber = "";

        public void Return_Registration_Number(string DoctorName)
        {
            RegNumber = "";
            DataSet ds = new DataSet();
            objBL.Query = "select ID,DoctorName,Address,MobileNumber,Gender,RegistrationNumber,Qualification,Specialists from Doctor where DoctorName='" + DoctorName + "' and CancelTag=0";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["RegistrationNumber"].ToString()))
                    RegNumber = ds.Tables[0].Rows[0]["RegistrationNumber"].ToString();
            }
        }

        public void Fill_Occupation(ComboBox cmb)
        {
            objBL.Query = "select ID,OccupationCaption from Occupation where CancelTag=0";
            objBL.FillComboBox(cmb, "OccupationCaption", "ID");
        }

        //public string Return_Date_String_DDMMYYYY(DateTime dt)
        //{
        //    string ReturnDate;
        //    ReturnDate = dt.ToString("dd-MM-yyyy");
        //    return ReturnDate;
        //}

        //public string Return_Date_String_MMDDYYYY(DateTime dt)
        //{
        //    string ReturnDate;
        //    ReturnDate = dt.ToString(RedundancyLogics.SystemDateFormat);
        //    return ReturnDate;
        //}

        //public DateTime Return_Date_DDMMYYYY(string DateString)
        //{
        //    DateTime ReturnDate;
        //    string DDMMYYYY_String = DateTime.ParseExact(DateString, "dd/MM/yyyy", null).ToString(RedundancyLogics.SystemDateFormat);
        //    ReturnDate = Convert.ToDateTime(DDMMYYYY_String);
        //    return ReturnDate;
        //}

        //public DateTime Return_Date_MMDDYYYY(string DateString)
        //{
        //    DateTime ReturnDate;
        //    string MMDDYYYY_String = DateTime.ParseExact(DateString, RedundancyLogics.SystemDateFormat, null).ToString("dd/MM/yyyy");
        //    ReturnDate = Convert.ToDateTime(MMDDYYYY_String);
        //    return ReturnDate;
        //}

        //public string Return_Date_String_DDMMYYYY_withTime(DateTime dt)
        //{
        //    string ReturnDate;
        //    ReturnDate = dt.ToString("dd-MM-yyyy hh:mm:ss tt");
        //    return ReturnDate;
        //}

        //public DateTime AllDate(string DateString)
        //{
        //    return DateTime.Parse(DateString, new CultureInfo("en-CA"));
        //}

        public void Fill_Doctor(ComboBox cmb)
        {
            objBL.Query = "select ID,DoctorName from Doctor where CancelTag=0";
            objBL.FillComboBox(cmb, "DoctorName", "ID");
        }

        public string GetPath(string KeyName)
        {
            string RPath = "";
            RPath = ConfigurationManager.AppSettings["ServerPath"];

            if (!string.IsNullOrEmpty(RPath))
                RPath = RPath + ConfigurationManager.AppSettings[KeyName];

            return RPath;
        }

        public double BMI_Value_RL = 0, eGFRValue_RL = 0;
        public int CalculateYear_Age_RL = 0;

        public void CalculateBMI_Value(string Weight_F, string Height_F)
        {
            double HeightValue = 0, WeightValue = 0;

            if (Weight_F != "" && Height_F != "")
            {
                HeightValue = 0; WeightValue = 0;
                double.TryParse(Height_F, out HeightValue);
                double.TryParse(Weight_F, out WeightValue);
                HeightValue = HeightValue / 100;
                BMI_Value_RL = (WeightValue / (HeightValue * HeightValue));
                BMI_Value_RL = Math.Round(BMI_Value_RL, 2);

                if (Sex_Static == "Female")
                {
                    if (RedundancyLogics.SerumCreatinine != 0)
                        eGFRValue_RL = Convert.ToDouble(Convert.ToDouble((140 - Convert.ToInt32(CalculateYear_Age_RL)) * WeightValue) / (72 * RedundancyLogics.SerumCreatinine)) * 0.85;
                    else
                        eGFRValue_RL = 0;
                }
                else
                {
                    if (RedundancyLogics.SerumCreatinine != 0)
                        eGFRValue_RL = Convert.ToDouble(Convert.ToDouble((140 - Convert.ToInt32(CalculateYear_Age_RL)) * WeightValue) / (72 * RedundancyLogics.SerumCreatinine));
                    else
                        eGFRValue_RL = 0;
                }

                if (eGFRValue_RL != 0)
                    eGFRValue_RL = Math.Round(eGFRValue_RL, 2);
                else
                    eGFRValue_RL = 0;
            }
        }

        public int ReturnMaxID(string TableName)
        {
            int Maxid = 0;
            objBL.Query = "select Max(ID) from " + TableName + "";
            DataSet ds = new DataSet();
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                    Maxid = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
            Maxid += 1;
            return Maxid;
        }

        public int ReturnMaxID_Fix(string TableName)
        {
            int Maxid = 0;
            objBL.Query = "select Max(ID) from " + TableName + "";
            DataSet ds = new DataSet();
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                    Maxid = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
        
            return Maxid;
        }

        public void Fill_Staff(string Desgnation,ComboBox cmb)
        {
            DataSet ds = new DataSet();
            objBL.Query = "select S.ID,S.DesignationId,S.FullName,S.Gender,S.DOB,S.Age,S.BloodGroup,S.CurrentAddress,S.AsAbove,S.PermenentAddress,S.MobileNo1,S.MobileNo2,S.EmailId,S.Qualification,S.RegNo,S.Speciality,S.Experience,S.DateOfJoining from Staff S inner join DesignationMaster D on D.ID=S.DesignationId where S.CancelTag=0 and D.Designation='" + Desgnation + "'";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                cmb.DataSource = ds.Tables[0];
                cmb.DisplayMember = "FullName";
                cmb.ValueMember = "ID";
            }
        }

        public int Fill_Staff_DesignationID(string Desgnation)
        {
            int DesignationId = 0;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Designation from DesignationMaster where CancelTag=0 and Designation='" + Desgnation + "'";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
                DesignationId = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
            else
                DesignationId = 0;

            return DesignationId;
        }

        public void Fill_Company(ComboBox cmb)
        {
            objBL.Query = "select ID,CompanyName from CompanyMaster where CancelTag=0";
            objBL.FillComboBox(cmb, "CompanyName", "ID");
        }

        public void ClearExcelPath()
        {
            RL_ExcelFormatPath = "";
            RL_DestinationPath = "";
            Form_ReportFileName = "";
            Form_DestinationReportFilePath = "";
            Form_ExcelFileName = "";
            isPDF = false;
        }

        public string RL_ExcelFormatPath = "";
        public string RL_DestinationPath = "";

        public string Form_ReportFileName = "";
        public string Form_DestinationReportFilePath = "";
        public string Form_ExcelFileName = "";
        public bool isPDF = false;
        string CurrentDate_String = DateTime.Now.Date.ToString("dd-MM-yyyy");

        public string SetDateFormat_ForReport = "dd-MM-yyyy";
        public string SetDateFormat = "dd/MM/yyyy";

        public void Path_Comman()
        {
            if (isPDF)
            {
                if (!string.IsNullOrEmpty(Form_ExcelFileName))
                {
                    RL_ExcelFormatPath = GetPath("ExcelFormat") + Form_ExcelFileName;
                    FileInfo objFIExcel = new FileInfo(RL_ExcelFormatPath);
                    RL_DestinationPath = GetPath("ReportPath") + Form_DestinationReportFilePath + CurrentDate_String + @"\";
                    DirectoryInfo DI = new DirectoryInfo(RL_DestinationPath);
                    DI.Create();
                    RL_DestinationPath += Form_ReportFileName + CurrentDate_String + ".xlsx";

                    FileInfo objFIDelete = new FileInfo(RL_DestinationPath);
                    if (objFIDelete.Exists == true)
                        objFIDelete.Delete();
                    objFIExcel.CopyTo(RL_DestinationPath);
                }
            }
            else
            {
                RL_DestinationPath = GetPath("ReportPath") + Form_DestinationReportFilePath + CurrentDate_String + @"\";
                DirectoryInfo DI = new DirectoryInfo(RL_DestinationPath);
                DI.Create();
            }
        }

        public string String_To_Date(string CDate)
        {
            DateTime dt = Convert.ToDateTime(CDate);
            return dt.ToString(SetDateFormat);
        }

        public void  DeleteExcelFile()
        {
            if (!string.IsNullOrEmpty(RL_DestinationPath))
            {
                FileInfo fiDelete = new FileInfo(RL_DestinationPath);
                fiDelete.Delete();
            }
        }

        public string PDFFilePath = "";

        public string DrugScheduleReturn(string SendDose)
        {
            string ReturnDose = "";

            if (SendDose == "1-0-0")
                ReturnDose = "सकाळी १";
            else if (SendDose == "1-0-1")
                ReturnDose = "सकाळी १, रात्री १";
            else if (SendDose == "1-1-1")
                ReturnDose = "सकाळी १, दुपारी १, रात्री १";
            else if (SendDose == "1-1-0")
                ReturnDose = "सकाळी १, दुपारी १";
            else if (SendDose == "0-0-1")
                ReturnDose = "रात्री १";
            else if (SendDose == "0-1-0")
                ReturnDose = "दुपारी १";
            else if (SendDose == "0-1-0")
                ReturnDose = "सकाळी १, दुपारी १, संध्याकाळी १, रात्री १";
            else if (SendDose == "1-1-1-1-1")
                ReturnDose = "दार दोन तासाने १";
            else if (SendDose == "SOS")
                ReturnDose = "गरज वाटेल तेव्हा";

            return ReturnDose;
        }

        public string DurationScheduleReturn(string SendDose)
        {
            string ReturnDose = "";

            if (SendDose == "X 1 Day.")
                ReturnDose = "१ दिवस";
            else if (SendDose == "X 2 Days.")
                ReturnDose = "२ दिवस";
            else if (SendDose == "X 3 Days.")
                ReturnDose = "३ दिवस";
            else if (SendDose == "X 5 Days.")
                ReturnDose = "५ दिवस";
            else if (SendDose == "X 7 Days.")
                ReturnDose = "७ दिवस";
            else if (SendDose == "X 10 Days.")
                ReturnDose = "१० दिवस";
            else if (SendDose == "X 15 Days.")
                ReturnDose = "१५ दिवस";
            else if (SendDose == "X 3 weeks.")
                ReturnDose = "३ आठवडे";
            else if (SendDose == "X 7 Days.")
                ReturnDose = "७ दिवस";
            else if (SendDose == "X 1 1/2 month.")
                ReturnDose = "१/२ महिना";
            else if (SendDose == "X 2 months.")
                ReturnDose = "२ महिने";
            else if (SendDose == "X 3 months.")
                ReturnDose = "३ महिने";
            else if (SendDose == "X 6 months.")
                ReturnDose = "६ महिने";
            else if (SendDose == "X 6 months.")
                ReturnDose = "६ महिने";

            return ReturnDose;
        }

        public string RemarkReturn(string SendDose)
        {
            string ReturnDose = "";

            if (SendDose == "After Breakfast")
                ReturnDose = "नाश्त्यानंतर";
            else if (SendDose == "After Food")
                ReturnDose = "जेवल्यानंतर";
            else if (SendDose == "After Dinner")
                ReturnDose = "रात्री जेवल्यानंतर";
            else if (SendDose == "After Lunch")
                ReturnDose = "दुपारी जेवल्यानंतर";
            else if (SendDose == "Before Breakfast")
                ReturnDose = "नाश्त्याच्या आधी";
            else if (SendDose == "Before Food")
                ReturnDose = "जेवणाच्या आधी";
            else if (SendDose == "Before Dinner")
                ReturnDose = "रात्री जेवणाच्या आधी";
            else if (SendDose == "Before Lunch")
                ReturnDose = "दुपारी जेवणाच्या आधी";
            else if (SendDose == "On Empty Stomach")
                ReturnDose = "अनोश्या पोटी";
            else if (SendDose == "One Hour Before Food")
                ReturnDose = "१ तास जेवणाच्या आधी";
            else if (SendDose == "One Hour Before Sleep")
                ReturnDose = "१ तास झोपायच्या आधी";
            else if (SendDose == "15 min Before Food")
                ReturnDose = "जेवायच्या आधी १५ मिनिटे";
            else if (SendDose == "As and When Required")
                ReturnDose = "जास्त गरज वाटेल तेव्हा";

            return ReturnDose;
        }

        //public AutoCompleteStringCollection AC_BP()
        //{
        //    OleDbDataReader cmd = new SqlCommand("SELECT FirstName FROM Employees", con);
        //    ob.Open();
        //    OleDbDataReader reader = cmd.ExecuteReader();
        //    AutoCompleteStringCollection MyCollection = new AutoCompleteStringCollection();
        //    while (reader.Read())
        //    {
        //        MyCollection.Add(reader.GetString(0));
        //    }
        //    txtFirstName.AutoCompleteCustomSource = MyCollection;
        //    con.Close();
        //}

    }
}
