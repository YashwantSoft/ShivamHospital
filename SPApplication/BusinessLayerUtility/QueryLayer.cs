using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BusinessLayerUtility
{
    public class QueryLayer
    {
        BusinessLayer objBL = new BusinessLayer();

        public MySqlDataAdapter objDA;
        public MySqlCommand cmd;

        private static string username;
        private static string password;
        private static string fullname;
        private static string mobileno;
        private static int userid;
        private static int tableid;

        private static int id;           //bigint,
        private static int designationid;//int(11), 
        private static string gender; //tinytext,
        private static DateTime dob;  //date, 
        private static int age;// 				int(11), 
        private static string bloodgroup;// 			tinytext, 
        private static string currentaddress;//		longtext,
        private static string asabove; 	//		tinytext, 
        private static string permenentaddress;// 	longtext,
        private static string mobileno1;		//	longtext, 
        private static string mobileno2;		//	longtext, 
        private static string emailid; 			//longtext, 
        private static string qualification;	//	mediumtext, 
        private static string regno;			//	mediumtext, 
        private static string speciality;		//	mediumtext, 
        private static string experience; 		//	mediumtext, 
        private static DateTime dateofjoining;	//date, 
        private static int isfollowup;
        private static string complaints;
        private static string menstrualhistory;
        private static string ga;
        private static DateTime lmp;
        private static DateTime edd;
        private static string previoushistory;
        private static string weight;
        private static string pulse;
        private static string ge;
        private static string rs;
        private static string spo2;
        private static string cvs;
        private static string pa;
        private static string uterus;
        private static string ps;
        private static string pv;
        private static string diagnosis;
        private static string investigation;
        //private static string pspv;
        //private static string diagnosis;
        private static string temperature;
        private static string advice;
        private static string patientstatus;
        private static string procedurename;
        private static string remarks;
        private static DateTime followupdate;
        private static string lmpflag;
        private static string lmpnote;

        private static string usertype; 		//	mediumtext, 
        private static int modifieduserid;// 		int(11),
        private static int deleteflag;//			int
        private static int patientid;
        private static double balance;
        private static int commanid;// 						bigint(20), 
        private static DateTime entrydate;// 						date, 
        private static DateTime entrytime;// 						date, 
        private static string search;


        private static DateTime billdate;// 						date, 
        private static int tokennumber;
        private static string certificatename;// 				longtext, 
        private static string whomitmayconcern;// 				longtext,
        private static string thisistocertifythat;// 			longtext, 
        private static string thisistocertifythatdescription;// 	longtext, 
        private static string sonof;// 							longtext, 
        private static string sonofdescription;// 				longtext, 
        private static string aged;// 							text, 
        private static string ofplace;// 						text, 
        private static string category;// 						text, 
        private static string opdno;// 						text, 
        private static int opdid;
        private static int followupid;
        private static string admitedon;// 						text, 
        private static string admitedondescription;//			text, 
        private static string dischargeon;// 					text, 
        private static string dignosis;// 						text, 
        private static string dignosisdescription;// 			text, 
        private static string certificatecaption;// 				text, 
        //   private static string remarks;// 						text, 
        private static DateTime datee;
        private static string broughthospitalon;

        private static string dateofinjury;
        private static string timeofinjury;
        private static string placeofinjury;
        private static string salutation;

        private static string casepaperno;
        private static string patientname;
        private static string ipdno;
        private static string address;
        private static string contactno;

        private static DateTime doa;
        private static string refby;
        // private static string diagnosis;
        private static string chiefcomplaint;
        private static string machine;
        private static string exercise;
        private static string billparticulars;
        private static double rate;
        private static double shootqty;
        private static string clinicaldiagnosis;
        private static string clinicalfindings;
        private static string clinicalhistory;
        private static string drugschedule;
        private static string expenseshead;
        //private static string investigation;
        private static string medicinename;
        private static string medicinepipe;
        private static bool searchmedicine;
        private static string medicinetype;
        private static string dose;
        private static string compositions;
        private static string drugchedule;
        private static string duration;
        private static string remark;
        private static string miscellaneousheadmain;
        private static string otrequirements;
        private static string surgery;
        private static string treatment;
        private static string patienttype;
        private static string reason;
        private static string lastname;
        private static string firstname;
        private static string middlename;
        private static string sex;
        private static string occupation;
        private static string email;
        private static string mobilenumber;
        private static string filerackno;
        private static string doctor;
        private static string documentspath;
        private static bool searchflag;
        private static bool idflag;
        private static string searchtext;
        private static string tablename;
        private static string query;
        private static int doctorid;
        private static string reportpath;
        private static int categoryid;
        private static int billparticularsid;
        private static double amount;
        private static double tax;
        private static double taxamount;
        private static double discount;
        private static double totalamount;
        private static double totalbillamount;
        private static string paymenttype;
        private static string charitywelfare;
        private static DateTime chequedate;
        private static string chequebankname;
        private static string chequenumber;
        private static DateTime neftdate;
        private static string neftbankname;
        private static string neftaccountNumber;
        private static string billstatus;
        private static string printflag;
        private static string printcount;
        private static string savetype;
        private static int billid;
        private static string qty;
        private static string aadharcardno;
        private static string pancardno;
        private static string desgnation;
        private static string chiefcomplaints;
        // private static string advice;
        private static bool investigationpreviousflag;
        private static int medicineid;
        private static string provisionaldiagnosis;
        private static int isenglish;
        private static int dcflag;
        private static string refbillno;

        private static string injurycertificateid;
        private static string natureofinjury;
        private static string dimensionsofinjury;
        private static string durationofinjury;
        private static string modeofinjury;
        private static string comments;

        private static DateTime fromdate;
        private static DateTime todate;
        private static string querystring;

        private static string nameofsurgery;
        private static string dateofsurgery;
        private static string dateofdischarge;
        private static string surgonname;
        private static string anesthesiologists;
        private static string typeofanesthesiologist;
        //private static string clinicalhistory;
        private static string invistigations;
        //private static string clinicalfindings;
        private static string detailsofoperation;
        private static string treatmentondischarge;
        private static string nextappointent;
        private static string hb;
        private static string tlc;
        private static string pltct;
        private static string urineroutine;
        private static string bsl;
        private static string others;
        private static string ecg;
        private static string xray;
        private static string ct;
        private static string mri;
        private static string usg;
        private static string issurgery;
        private static string dateofadmission;
        private static string savetypeoption;
        private static int expensesheadid;
        private static string expensesdescription;

        private static int miscellaneousheadid;
        private static string miscellaneoushead;
        private static string miscellaneousdescription;

        private static string isregister;
        private static DateTime appointmentdatetime;

        private static DateTime admitdatetime;
        private static string ward;
        private static int wardid;
        private static string roomnumber;
        private static string bednumber;
        private static string ismlc;
        private static string doctorname;
        private static string nameofdrug;
        private static string since;
        private static string howmanytimesperday;

        private static string drugcategory;
        private static string howmuch;
        private static string howmanyyears;
        private static string whendidyoulastuse;

        private static string meal;
        private static string schedule;
        private static string medicinetypeentry;

        private static string bp;
        //  private static string pulse;
        //private static string cvs;
        private static string padvice;
        private static string allergies;
        private static string medicine;
        private static string description;
        private static string filepath;
        private static string filename;
        private static string fee;
        private static string paidfee;
        private static string pendingfee;
        private static string notes;
        private static int appointmentid;
        private static int bpid;
        private static int pulseid;
        private static int rsid;
        private static int cvsid;
        private static int adviceid;
        private static int allergiesid;
        private static int treatmentid;
        private static string macaddress;
        private static string reporttype;
        private static int teethnumber;
        private static string examination;
        private static string procedures;
        private static string clinicname;
        private static string clinicaddress;
        private static string cliniccontactnumber;
        private static string clinicemailid;
        private static string clinicsignaturename;
        private static int preprintedformat;
        private static DateTime issueddate;
        private static DateTime systemdate;
        private static DateTime biosdate;
        private static DateTime expireddate;
        private static int checkflag;

        private static int companyid;
        private static string primaryaccount;
        private static string bankaddress;
        private static string accounttype;
        private static string accountholdername;
        private static string ifsccode;

        private static int ipdid;

        private static string maritalstatus;
        private static int yearsback;
        private static string abortion;
        private static string ld;
        private static string tubectomy;
        private static int tempflag;
        private static int obstetrichistoryid;
        private static string delivery;
        private static string baby;
        private static string register;
        private static string status;

        private static DateTime admitdate;
        private static DateTime admittime;
        private static DateTime dischargedate;
        private static DateTime dischargetime;

        private static int gravida;
        private static string husbandname;
        private static string husbandmobileno;

        private static DateTime deliverydate;
        private static DateTime deliverytime;
        private static string babysex;
        private static string deliverytype;

        private static string wifeof;
        private static string wifeofmobileno;
        private static string caste;
        private static double weeks;
        private static int nos;
        private static string method;
        private static string indication;

        private static DateTime abortiondate;
        private static string previouschild;

        private static int investigationid;
        private static string report;
        private static string typecd;
        private static string billtype;

        private static bool presflag;

        private static string ipdcasepaperno; 
        public bool PresFlag
        {
            get { return presflag; }
            set { presflag = value; }
        }

        private static string opdipdflag;

        public string OPDIPDFlag
        {
            get { return opdipdflag; }
            set { opdipdflag = value; }
        }

        public string BillType
        {
            get { return billtype; }
            set { billtype = value; }
        }

        public string TypeCD
        {
            get { return typecd; }
            set { typecd = value; }
        }

        public int InvestigationId
        {
            get { return investigationid; }
            set { investigationid = value; }
        }

        public string Report
        {
            get { return report; }
            set { report = value; }
        }
 
        public DateTime AbortionDate
        {
            get { return abortiondate; }
            set { abortiondate = value; }
        }

        public string PreviousChild
        {
            get { return previouschild; }
            set { previouschild = value; }
        }

        public string WifeOf
        {
            get { return wifeof; }
            set { wifeof = value; }
        }

        public string WifeOfMobileNo
        {
            get { return wifeofmobileno; }
            set { wifeofmobileno = value; }
        }

        public string Caste
        {
            get { return caste; }
            set { caste = value; }
        }

        public double Weeks
        {
            get { return weeks; }
            set { weeks = value; }
        }

        public int Nos
        {
            get { return nos; }
            set { nos = value; }
        }

        public string Method
        {
            get { return method; }
            set { method = value; }
        }

        public string Indication
        {
            get { return indication; }
            set { indication = value; }
        }

        public DateTime DeliveryDate
        {
            get { return deliverydate; }
            set { deliverydate = value; }
        }

        public DateTime DeliveryTime
        {
            get { return deliverytime; }
            set { deliverytime = value; }
        }
        public string BabySex
        {
            get { return babysex; }
            set { babysex = value; }
        }

        public string DeliveryType
        {
            get { return deliverytype; }
            set { deliverytype = value; }
        }

        public int Gravida
        {
            get { return gravida; }
            set { gravida = value; }
        }

        public string HusbandName
        {
            get { return husbandname; }
            set { husbandname = value; }
        }

        public string HusbandMobileNo
        {
            get { return husbandmobileno; }
            set { husbandmobileno = value; }
        }
        public DateTime AdmitDate
        {
            get { return admitdate; }
            set { admitdate = value; }
        }

        public DateTime AdmitTime
        {
            get { return admittime; }
            set { admittime = value; }
        }

        public DateTime DischargeDate
        {
            get { return dischargedate; }
            set { dischargedate = value; }
        }

        public DateTime DischargeTime
        {
            get { return dischargetime; }
            set { dischargetime = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public string IPDCasePaperNo
        {
            get { return ipdcasepaperno; }
            set { ipdcasepaperno = value; }
        }



        public string Register
        {
            get { return register; }
            set { register = value; }
        }

        public string MaritalStatus
        {
            get { return maritalstatus; }
            set { maritalstatus = value; }
        }

        public int YearsBack
        {
            get { return yearsback; }
            set { yearsback = value; }
        }

        public string Abortion
        {
            get { return abortion; }
            set { abortion = value; }
        }

        public string LD
        {
            get { return ld; }
            set { ld = value; }
        }

        public string Tubectomy
        {
            get { return tubectomy; }
            set { tubectomy = value; }
        }

        public int TempFlag
        {
            get { return tempflag; }
            set { tempflag = value; }
        }

        public int ObstetricHistoryId
        {
            get { return obstetrichistoryid; }
            set { obstetrichistoryid = value; }
        }

        public string Delivery
        {
            get { return delivery; }
            set { delivery = value; }
        }

        public string Baby
        {
            get { return baby; }
            set { baby = value; }
        }

        public int IpdId
        {
            get { return ipdid; }
            set { ipdid = value; }
        }

        public int CompanyId
        {
            get { return companyid; }
            set { companyid = value; }
        }

        public string PrimaryAccount
        {
            get { return primaryaccount; }
            set { primaryaccount = value; }
        }


        public string BankAddress
        {
            get { return clinicname; }
            set { clinicname = value; }
        }

        public string AccountNumber
        {
            get { return accountnumber; }
            set { accountnumber = value; }
        }

        public string AccountType
        {
            get { return accounttype; }
            set { accounttype = value; }
        }

        public string AccountHolderName
        {
            get { return accountholdername; }
            set { accountholdername = value; }
        }

        public string IFSCCode
        {
            get { return ifsccode; }
            set { ifsccode = value; }
        }


        public DateTime IssuedDate
        {
            get { return issueddate; }
            set { issueddate = value; }
        }

        public DateTime SystemDate
        {
            get { return systemdate; }
            set { systemdate = value; }
        }

        public DateTime BiosDate
        {
            get { return biosdate; }
            set { biosdate = value; }
        }

        public DateTime ExpiredDate
        {
            get { return expireddate; }
            set { expireddate = value; }
        }

        public string ClinicName
        {
            get { return clinicname; }
            set { clinicname = value; }
        }

        public string ClinicAddress
        {
            get { return clinicaddress; }
            set { clinicaddress = value; }
        }

        public string ClinicContactNumber
        {
            get { return cliniccontactnumber; }
            set { cliniccontactnumber = value; }
        }

        public string ClinicEmailId
        {
            get { return clinicemailid; }
            set { clinicemailid = value; }
        }

        public string ClinicSignatureName
        {
            get { return clinicsignaturename; }
            set { clinicsignaturename = value; }
        }

        public int PrePrintedFormat
        {
            get { return preprintedformat; }
            set { preprintedformat = value; }
        }

        public int TreatmentId
        {
            get { return treatmentid; }
            set { treatmentid = value; }
        }

        public int AllergiesId
        {
            get { return allergiesid; }
            set { allergiesid = value; }
        }

        public int AdviceId
        {
            get { return adviceid; }
            set { adviceid = value; }
        }

        public int CVSId
        {
            get { return cvsid; }
            set { cvsid = value; }
        }

        public int RSId
        {
            get { return rsid; }
            set { rsid = value; }
        }

        public int PulseId
        {
            get { return pulseid; }
            set { pulseid = value; }
        }

        public int BPId
        {
            get { return bpid; }
            set { bpid = value; }
        }

        public int AppointmentId
        {
            get { return appointmentid; }
            set { appointmentid = value; }
        }

        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }

        public string PendingFee
        {
            get { return pendingfee; }
            set { pendingfee = value; }
        }

        public string ReportType
        {
            get { return reporttype; }
            set { reporttype = value; }
        }

        public string Examination
        {
            get { return examination; }
            set { examination = value; }
        }

        public string Procedures
        {
            get { return procedures; }
            set { procedures = value; }
        }

        public int TeethNumber
        {
            get { return teethnumber; }
            set { teethnumber = value; }
        }

        public string PaidFee
        {
            get { return paidfee; }
            set { paidfee = value; }
        }

        public string Fee
        {
            get { return fee; }
            set { fee = value; }
        }

        public string Medicine
        {
            get { return medicine; }
            set { medicine = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string FilePath
        {
            get { return filepath; }
            set { filepath = value; }
        }

        public string FileName
        {
            get { return filename; }
            set { filename = value; }
        }

        public string Allergies
        {
            get { return allergies; }
            set { allergies = value; }
        }

        public string PAdvice
        {
            get { return padvice; }
            set { padvice = value; }
        }

        public string CVS
        {
            get { return cvs; }
            set { cvs = value; }
        }

        public string Pulse
        {
            get { return pulse; }
            set { pulse = value; }
        }

        public string BP
        {
            get { return bp; }
            set { bp = value; }
        }

        public string MedicineTypeEntry
        {
            get { return medicinetypeentry; }
            set { medicinetypeentry = value; }
        }

        public string DrugCategory
        {
            get { return drugcategory; }
            set { drugcategory = value; }
        }

        public string HowMuch
        {
            get { return howmuch; }
            set { howmuch = value; }
        }

        public string HowManyYears
        {
            get { return howmanyyears; }
            set { howmanyyears = value; }
        }

        public string WhenDidYouLastUse
        {
            get { return whendidyoulastuse; }
            set { whendidyoulastuse = value; }
        }

        public DateTime AdmitDateTime
        {
            get { return admitdatetime; }
            set { admitdatetime = value; }
        }

        public string Ward
        {
            get { return ward; }
            set { ward = value; }
        }
        public int WardId
        {
            get { return wardid; }
            set { wardid = value; }
        }

        public string RoomNumber
        {
            get { return roomnumber; }
            set { roomnumber = value; }
        }

        public string BedNumber
        {
            get { return bednumber; }
            set { bednumber = value; }
        }

        public string IsMLC
        {
            get { return ismlc; }
            set { ismlc = value; }
        }


        public string IsRegister
        {
            get { return isregister; }
            set { isregister = value; }
        }

        public DateTime AppointmentDateTime
        {
            get { return appointmentdatetime; }
            set { appointmentdatetime = value; }
        }

        public int MiscellaneousHeadId
        {
            get { return miscellaneousheadid; }
            set { miscellaneousheadid = value; }
        }

        public string MiscellaneousHead
        {
            get { return miscellaneoushead; }
            set { miscellaneoushead = value; }
        }

        public string MiscellaneousDescription
        {
            get { return miscellaneousdescription; }
            set { miscellaneousdescription = value; }
        }

        public string ExpensesDescription
        {
            get { return expensesdescription; }
            set { expensesdescription = value; }
        }

        public string ExpensesHead
        {
            get { return expenseshead; }
            set { expenseshead = value; }
        }

        public int ExpensesHeadId
        {
            get { return expensesheadid; }
            set { expensesheadid = value; }
        }

        public string DateOfAdmission
        {
            get { return dateofadmission; }
            set { dateofadmission = value; }
        }

        public string SaveTypeOption
        {
            get { return savetypeoption; }
            set { savetypeoption = value; }
        }

        public string IsSurgery
        {
            get { return issurgery; }
            set { issurgery = value; }
        }

        public string USG
        {
            get { return usg; }
            set { usg = value; }
        }

        public string MRI
        {
            get { return mri; }
            set { mri = value; }
        }

        public string CT
        {
            get { return ct; }
            set { ct = value; }
        }

        public string XRAY
        {
            get { return xray; }
            set { xray = value; }
        }

        public string ECG
        {
            get { return ecg; }
            set { ecg = value; }
        }

        public string Others
        {
            get { return others; }
            set { others = value; }
        }

        public string BSL
        {
            get { return bsl; }
            set { bsl = value; }
        }

        public string UrineRoutine
        {
            get { return urineroutine; }
            set { urineroutine = value; }
        }

        public string PltCt
        {
            get { return pltct; }
            set { pltct = value; }
        }

        public string TLC
        {
            get { return tlc; }
            set { tlc = value; }
        }

        public string Hb
        {
            get { return hb; }
            set { hb = value; }
        }

        public string NextAppointent
        {
            get { return nextappointent; }
            set { nextappointent = value; }
        }

        public string TreatmentOnDischarge
        {
            get { return treatmentondischarge; }
            set { treatmentondischarge = value; }
        }

        public string DetailsOfOperation
        {
            get { return detailsofoperation; }
            set { detailsofoperation = value; }
        }

        public string ClinicalFindings
        {
            get { return clinicalfindings; }
            set { clinicalfindings = value; }
        }

        public string Invistigations
        {
            get { return invistigations; }
            set { invistigations = value; }
        }

        public string ClinicalHistory
        {
            get { return clinicalhistory; }
            set { clinicalhistory = value; }
        }

        public string TypeOfAnesthesiologist
        {
            get { return typeofanesthesiologist; }
            set { typeofanesthesiologist = value; }
        }


        public string Anesthesiologists
        {
            get { return anesthesiologists; }
            set { anesthesiologists = value; }
        }

        public string SurgonName
        {
            get { return surgonname; }
            set { surgonname = value; }
        }

        public string DateOfDischarge
        {
            get { return dateofdischarge; }
            set { dateofdischarge = value; }
        }

        public string DateOfSurgery
        {
            get { return dateofsurgery; }
            set { dateofsurgery = value; }
        }

        public string NameOfSurgery
        {
            get { return nameofsurgery; }
            set { nameofsurgery = value; }
        }

        public string QueryString
        {
            get { return querystring; }
            set { querystring = value; }
        }

        public DateTime ToDate
        {
            get { return todate; }
            set { todate = value; }
        }
        public DateTime FromDate
        {
            get { return fromdate; }
            set { fromdate = value; }
        }
        public string RefBillNo
        {
            get { return refbillno; }
            set { refbillno = value; }
        }
        public string Comments
        {
            get { return comments; }
            set { comments = value; }
        }
        public string ModeOfInjury
        {
            get { return modeofinjury; }
            set { modeofinjury = value; }
        }
        public string DurationOfInjury
        {
            get { return durationofinjury; }
            set { durationofinjury = value; }
        }
        public string DimensionsOfInjury
        {
            get { return dimensionsofinjury; }
            set { dimensionsofinjury = value; }
        }
        public string NatureOfInjury
        {
            get { return natureofinjury; }
            set { natureofinjury = value; }
        }

        public string InjuryCertificateId
        {
            get { return injurycertificateid; }
            set { injurycertificateid = value; }
        }

        public int IsEnglish
        {
            get { return isenglish; }
            set { isenglish = value; }
        }
        public int DCFlag
        {
            get { return dcflag; }
            set { dcflag = value; }
        }
        public int MedicineId
        {
            get { return medicineid; }
            set { medicineid = value; }
        }

        public string ProvisionalDiagnosis
        {
            get { return provisionaldiagnosis; }
            set { provisionaldiagnosis = value; }
        }

        public bool InvestigationPreviousFlag
        {
            get { return investigationpreviousflag; }
            set { investigationpreviousflag = value; }
        }

        public string Advice
        {
            get { return advice; }
            set { advice = value; }
        }

        public string PatientStatus
        {
            get { return patientstatus; }
            set { patientstatus = value; }
        }

        public string ProcedureName
        {
            get { return procedurename; }
            set { procedurename = value; }
        }

        public string ChiefComplaints
        {
            get { return chiefcomplaints; }
            set { chiefcomplaints = value; }
        }

        public string Designation
        {
            get { return desgnation; }
            set { desgnation = value; }
        }

        public string Qty
        {
            get { return qty; }
            set { qty = value; }
        }

        public string Meal
        {
            get { return meal; }
            set { meal = value; }
        }


        public string Schedule
        {
            get { return schedule; }
            set { schedule = value; }
        }


        public int BillId
        {
            get { return billid; }
            set { billid = value; }
        }

        public string SaveType
        {
            get { return savetype; }
            set { savetype = value; }
        }

        public double Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        public double Tax
        {
            get { return tax; }
            set { tax = value; }
        }

        public double TaxAmount
        {
            get { return taxamount; }
            set { taxamount = value; }
        }
        public double Discount
        {
            get { return discount; }
            set { discount = value; }
        }

        public double TotalAmount
        {
            get { return totalamount; }
            set { totalamount = value; }
        }

        public double TotalBillAmount
        {
            get { return totalbillamount; }
            set { totalbillamount = value; }
        }
        public string PaymentType
        {
            get { return paymenttype; }
            set { paymenttype = value; }
        }

        public string CharityWelfare
        {
            get { return charitywelfare; }
            set { charitywelfare = value; }
        }

        public DateTime ChequeDate
        {
            get { return chequedate; }
            set { chequedate = value; }
        }

        public string ChequeBankName
        {
            get { return chequebankname; }
            set { chequebankname = value; }
        }

        public string ChequeNumber
        {
            get { return chequenumber; }
            set { chequenumber = value; }
        }

        public DateTime NEFTDate
        {
            get { return neftdate; }
            set { neftdate = value; }
        }

        public string NEFTBankName
        {
            get { return neftbankname; }
            set { chequebankname = value; }
        }

        public string NEFTAccountNumber
        {
            get { return neftaccountNumber; }
            set { neftaccountNumber = value; }
        }

        public string BillStatus
        {
            get { return billstatus; }
            set { billstatus = value; }
        }
        public string PrintFlag
        {
            get { return printflag; }
            set { printflag = value; }
        }

        public string PrintCount
        {
            get { return printcount; }
            set { printcount = value; }
        }

        public int BillParticularsId
        {
            get { return billparticularsid; }
            set { billparticularsid = value; }
        }

        public int CategoryId
        {
            get { return categoryid; }
            set { categoryid = value; }
        }

        public string ReportPath
        {
            get { return reportpath; }
            set { reportpath = value; }
        }

        public int DoctorId
        {
            get { return doctorid; }
            set { doctorid = value; }
        }

        public string DoctorName
        {
            get { return doctorname; }
            set { doctorname = value; }
        }

        public string Query
        {
            get { return query; }
            set { query = value; }
        }

        public string TableName
        {
            get { return tablename; }
            set { tablename = value; }
        }

        public string SearchText
        {
            get { return searchtext; }
            set { searchtext = value; }
        }

        public bool SearchFlag
        {
            get { return searchflag; }
            set { searchflag = value; }
        }

        public bool IDFlag
        {
            get { return idflag; }
            set { idflag = value; }
        }

        public string DocumentsPath
        {
            get { return documentspath; }
            set { documentspath = value; }
        }

        public string Doctor
        {
            get { return doctor; }
            set { doctor = value; }
        }

        public string FileRackNo
        {
            get { return filerackno; }
            set { filerackno = value; }
        }

        public string MobileNumber
        {
            get { return mobilenumber; }
            set { mobilenumber = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public string Occupation
        {
            get { return occupation; }
            set { occupation = value; }
        }

        public string AadharCardNo
        {
            get { return aadharcardno; }
            set { aadharcardno = value; }
        }

        public string PANCardNo
        {
            get { return pancardno; }
            set { pancardno = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        private static string agey;
        public string AgeY
        {
            get { return agey; }
            set { agey = value; }
        }

        public DateTime DOB
        {
            get { return dob; }
            set { dob = value; }
        }

        public string Sex
        {
            get { return sex; }
            set { sex = value; }
        }

        public string MiddleName
        {
            get { return middlename; }
            set { middlename = value; }
        }

        public string FirstName
        {
            get { return firstname; }
            set { firstname = value; }
        }

        public string LastName
        {
            get { return lastname; }
            set { lastname = value; }
        }

        public string IPDNo
        {
            get { return ipdno; }
            set { ipdno = value; }
        }

        public string PatientType
        {
            get { return patienttype; }
            set { patienttype = value; }
        }

        //public string PatientStatus
        //{
        //    get { return patientstatus; }
        //    set { patientstatus = value; }
        //}
        public string Reason
        {
            get { return reason; }
            set { reason = value; }
        }

        
        public DateTime EntryDate
        {
            get { return entrydate; }
            set { entrydate = value; }
        }

        public DateTime EntryTime
        {
            get { return entrytime; }
            set { entrytime = value; }
        }

        public int IsFollowup
        {
            get { return isfollowup; }
            set { isfollowup = value; }
        }

        public string Complaints
        {
            get { return complaints; }
            set { complaints = value; }
        }

        public string MenstrualHistory
        {
            get { return menstrualhistory; }
            set { menstrualhistory = value; }
        }

        public string GA
        {
            get { return ga; }
            set { ga = value; }
        }

        public DateTime LMP
        {
            get { return lmp; }
            set { lmp = value; }
        }

        public DateTime EDD
        {
            get { return edd; }
            set { edd = value; }
        }

        public string PreviousHistory
        {
            get { return previoushistory; }
            set { previoushistory = value; }
        }

        public string Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        //public string BP
        //{
        //    get { return bp; }
        //    set { bp = value; }
        //}

        //public string Pulse
        //{
        //    get { return pulse; }
        //    set { pulse = value; }
        //}

        public string GE
        {
            get { return ge; }
            set { ge = value; }
        }

        public string RS
        {
            get { return rs; }
            set { rs = value; }
        }

        public string Temperature
        {
            get { return temperature; }
            set { temperature = value; }
        }

        public string SPO2
        {
            get { return spo2; }
            set { spo2 = value; }
        }



        public string PA
        {
            get { return pa; }
            set { pa = value; }
        }

        public string Uterus
        {
            get { return uterus; }
            set { uterus = value; }
        }

        public string PS
        {
            get { return ps; }
            set { ps = value; }
        }

        public string PV
        {
            get { return pv; }
            set { pv = value; }
        }

        public string Diagnosis
        {
            get { return diagnosis; }
            set { diagnosis = value; }
        }

        public string Investigation
        {
            get { return investigation; }
            set { investigation = value; }
        }

        public string Remarks
        {
            get { return remarks; }
            set { remarks = value; }
        }

        public DateTime FollowupDate
        {
            get { return followupdate; }
            set { followupdate = value; }
        }

        public string LMPFlag
        {
            get { return lmpflag; }
            set { lmpflag = value; }
        }

     
        public string LMPNote
        {
            get { return lmpnote; }
            set { lmpnote = value; }
        }

        public DateTime BillDate
        {
            get { return billdate; }
            set { billdate = value; }
        }

        public int TokenNumber
        {
            get { return tokennumber; }
            set { tokennumber = value; }
        }

        public string Treatment
        {
            get { return treatment; }
            set { treatment = value; }
        }

        public string Surgery
        {
            get { return surgery; }
            set { surgery = value; }
        }

        public string OTRequirements
        {
            get { return otrequirements; }
            set { otrequirements = value; }
        }

        public string MiscellaneousHeadMain
        {
            get { return miscellaneousheadmain; }
            set { miscellaneousheadmain = value; }
        }


        public string Compositions
        {
            get { return compositions; }
            set { compositions = value; }
        }
        public string Dose
        {
            get { return dose; }
            set { dose = value; }
        }

        public string DrugSchedule
        {
            get { return drugchedule; }
            set { drugchedule = value; }
        }

        public string Duration
        {
            get { return duration; }
            set { duration = value; }
        }

        public string Remark
        {
            get { return remark; }
            set { remark = value; }
        }

        public string MedicineType
        {
            get { return medicinetype; }
            set { medicinetype = value; }
        }

        public string MedicineName
        {
            get { return medicinename; }
            set { medicinename = value; }
        }

        public string MedicinePipe
        {
            get { return medicinepipe; }
            set { medicinepipe = value; }
        }

        public bool SearchMedicine
        {
            get { return searchmedicine; }
            set { searchmedicine = value; }
        }

        public string ClinicalDiagnosis
        {
            get { return clinicaldiagnosis; }
            set { clinicaldiagnosis = value; }
        }

        //public string MenstrualHistory
        //{
        //    get { return menstrualhistory; }
        //    set { menstrualhistory = value; }
        //}

        public string ChiefComplaint
        {
            get { return chiefcomplaint; }
            set { chiefcomplaint = value; }
        }

        public double ShootQty
        {
            get { return shootqty; }
            set { shootqty = value; }
        }

        public double Rate
        {
            get { return rate; }
            set { rate = value; }
        }

        public string BillParticulars
        {
            get { return billparticulars; }
            set { billparticulars = value; }
        }

        public DateTime DOA
        {
            get { return doa; }
            set { doa = value; }
        }

        public string Refby
        {
            get { return refby; }
            set { refby = value; }
        }

        public string Machine
        {
            get { return machine; }
            set { machine = value; }
        }
        public string Exercise
        {
            get { return exercise; }
            set { exercise = value; }
        }

        public string ContactNo
        {
            get { return contactno; }
            set { contactno = value; }
        }

        public string CasePaperNo
        {
            get { return casepaperno; }
            set { casepaperno = value; }
        }

        public string PatientName
        {
            get { return patientname; }
            set { patientname = value; }
        }


        public string BroughtHospitalOn
        {
            get { return broughthospitalon; }
            set { broughthospitalon = value; }
        }
        public string DischargeOn
        {
            get { return dischargeon; }
            set { dischargeon = value; }
        }
        public string DateOfInjury
        {
            get { return dateofinjury; }
            set { dateofinjury = value; }
        }
        public string TimeOfInjury
        {
            get { return timeofinjury; }
            set { timeofinjury = value; }
        }
        public string PlaceOfInjury
        {
            get { return placeofinjury; }
            set { placeofinjury = value; }
        }
        public string Salutation
        {
            get { return salutation; }
            set { salutation = value; }
        }

        public DateTime DateE
        {
            get { return datee; }
            set { datee = value; }
        }

        public string CertificateCaption
        {
            get { return certificatecaption; }
            set { certificatecaption = value; }
        }

        public string DignosisDescription
        {
            get { return dignosisdescription; }
            set { dignosisdescription = value; }
        }

        public string Dignosis
        {
            get { return dignosis; }
            set { dignosis = value; }
        }

        public string AdmitedOnDescription
        {
            get { return admitedondescription; }
            set { admitedondescription = value; }
        }

        public string AdmitedOn
        {
            get { return admitedon; }
            set { admitedon = value; }
        }

        public string OPDNo
        {
            get { return opdno; }
            set { opdno = value; }
        }

        public int OPDId
        {
            get { return opdid; }
            set { opdid = value; }
        }

        public int FollowUpId
        {
            get { return followupid; }
            set { followupid = value; }
        }

        public string Category
        {
            get { return category; }
            set { category = value; }
        }

        public string OfPlace
        {
            get { return ofplace; }
            set { ofplace = value; }
        }

        public string Aged
        {
            get { return aged; }
            set { aged = value; }
        }

        public string SonOfDescription
        {
            get { return sonofdescription; }
            set { sonofdescription = value; }
        }

        public string SonOf
        {
            get { return sonof; }
            set { sonof = value; }
        }

        public string ThisIsToCertifyThatDescription
        {
            get { return thisistocertifythatdescription; }
            set { thisistocertifythatdescription = value; }
        }

        public string ThisIsToCertifyThat
        {
            get { return thisistocertifythat; }
            set { thisistocertifythat = value; }
        }

        public string WhomItMayConcern
        {
            get { return whomitmayconcern; }
            set { whomitmayconcern = value; }
        }

        public string CertificateName
        {
            get { return certificatename; }
            set { certificatename = value; }
        }

        public int PatientId
        {
            get { return patientid; }
            set { patientid = value; }
        }

        private static string typeopdipd;
        public string TypeOPDIPD
        {
            get { return typeopdipd; }
            set { typeopdipd = value; }
        }

        public string Search
        {
            get { return search; }
            set { search = value; }
        }


        public double Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        public int CommanId
        {
            get { return commanid; }
            set { commanid = value; }
        }
        public int DesignationId
        {
            get { return designationid; }
            set { designationid = value; }
        }

        public string Gender
        {
            get { return gender; }
            set { gender = value; }
        }

        public string BloodGroup
        {
            get { return bloodgroup; }
            set { bloodgroup = value; }
        }

        public string CurrentAddress
        {
            get { return currentaddress; }
            set { currentaddress = value; }
        }

        public string AsAbove
        {
            get { return asabove; }
            set { asabove = value; }
        }

        public string PermenentAddress
        {
            get { return permenentaddress; }
            set { permenentaddress = value; }
        }

        public string MobileNo1
        {
            get { return mobileno1; }
            set { mobileno1 = value; }
        }

        public string MobileNo2
        {
            get { return mobileno2; }
            set { mobileno2 = value; }
        }

        public string EmailId
        {
            get { return emailid; }
            set { emailid = value; }
        }

        public string Qualification
        {
            get { return qualification; }
            set { qualification = value; }
        }

        public string RegNo
        {
            get { return regno; }
            set { regno = value; }
        }

        public string Speciality
        {
            get { return speciality; }
            set { speciality = value; }
        }

        public string Experience
        {
            get { return experience; }
            set { experience = value; }
        }

        public DateTime DateOfJoining
        {
            get { return dateofjoining; }
            set { dateofjoining = value; }
        }

        public string UserType
        {
            get { return usertype; }
            set { usertype = value; }
        }

        public int ModifiedUserId
        {
            get { return modifieduserid; }
            set { modifieduserid = value; }
        }

        public int DeleteFlag
        {
            get { return deleteflag; }
            set { deleteflag = value; }
        }

        public int TableId
        {
            get { return tableid; }
            set { tableid = value; }
        }

     

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string UserName
        {
            get { return username; }
            set { username = value; }
        }

        public string FullName
        {
            get { return fullname; }
            set { fullname = value; }
        }

        public string MobileNo
        {
            get { return mobileno; }
            set { mobileno = value; }
        }
        public string NameOfDrug
        {
            get { return nameofdrug; }
            set { nameofdrug = value; }
        }

        public string HowManyTimesPerDay
        {
            get { return howmanytimesperday; }
            set { howmanytimesperday = value; }
        }

        public string Since
        {
            get { return since; }
            set { since = value; }
        }

        public string MACAddress
        {
            get { return macaddress; }
            set { macaddress = value; }
        }

        public int CheckFlag
        {
            get { return checkflag; }
            set { checkflag = value; }
        }

        private static DateTime paymentdate;
        private static double paidamount;
        private static string naration;
        private static string paymentmode;
        private static int bankid;
        private static string bankname;
        private static string accountnumber;
        private static DateTime transactiondate;
        private static string partybank;
        private static string partybankaccountnumber;

        public DateTime PaymentDate
        {
            get { return paymentdate; }
            set { paymentdate = value; }
        }

        public double PaidAmount
        {
            get { return paidamount; }
            set { paidamount = value; }
        }

        public string Naration
        {
            get { return naration; }
            set { naration = value; }
        }

        public string PaymentMode
        {
            get { return paymentmode; }
            set { paymentmode = value; }
        }

        public int BankId
        {
            get { return bankid; }
            set { bankid = value; }
        }

        public string BankName
        {
            get { return bankname; }
            set { bankname = value; }
        }

        public DateTime TransactionDate
        {
            get { return transactiondate; }
            set { transactiondate = value; }
        }

        public string PartyBank
        {
            get { return partybank; }
            set { partybank = value; }
        }

        public string PartyBankAccountNumber
        {
            get { return partybankaccountnumber; }
            set { partybankaccountnumber = value; }
        }

        public DataSet SP_License_Details_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_License_Details_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SystemDate_V", SystemDate);
            cmd.Parameters.AddWithValue("@CheckFlag_V", CheckFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_License_Details_Save()
        {
            int Result = 0;
            objBL.Connect();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_License_Details_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IssuedDate_V", IssuedDate);
            cmd.Parameters.AddWithValue("@SystemDate_V", SystemDate);
            cmd.Parameters.AddWithValue("@BiosDate_V", BiosDate);
            cmd.Parameters.AddWithValue("@ExpiredDate_V", ExpiredDate);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_Appointment_UpdateStatus()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Appointment_UpdateStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", AppointmentId);
            cmd.Parameters.AddWithValue("@Password_V", Password);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet Get_MaxID_Query()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = Query;
            cmd.CommandType = CommandType.Text;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();

            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_SelectAll_Data_By_TableName()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_SelectAll_Data_By_TableName";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TableName_V", TableName);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Select_Login()
        {
            DataSet ds = new DataSet();
            try
            {
                objBL.Connect();

                cmd = new MySqlCommand();
                cmd.CommandText = "SP_Select_Login";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName_V", UserName);
                cmd.Parameters.AddWithValue("@Password_V", Password);
                cmd.Connection = objBL.objCon; ;
                objDA = new MySqlDataAdapter(cmd);
                objDA.Fill(ds);
                objBL.objCon.Close();
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.ToString());
            }
            return ds;
        }


        public void SP_SpectialistsMaster_FillGrid(System.Windows.Forms.ComboBox cmb)
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_SpectialistsMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                cmb.DataSource = ds.Tables[0];
                cmb.DisplayMember = "Speciallists";
                cmb.ValueMember = "ID";
                cmb.SelectedIndex = -1;
            }
            objBL.objCon.Close();
        }

        public int SP_ChangePassword()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ChangePassword";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@Password_V", Password);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Select_Login_By_ID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Select_Login_By_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Select_UserType_In_Cashier_Receiption()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Select_UserType_In_Cashier_Receiption";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Select_Login_CheckExist_By_FullName_MobileNumber()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Select_Login_CheckExist_By_FullName_MobileNumber";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FullName_V", FullName);
            cmd.Parameters.AddWithValue("@MobileNo_V", MobileNo);
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Login_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Login_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@DesignationId_V", DesignationId);
            cmd.Parameters.AddWithValue("@FullName_V", FullName);
            cmd.Parameters.AddWithValue("@Gender_V", Gender);
            cmd.Parameters.AddWithValue("@DOB_V", DOB);
            cmd.Parameters.AddWithValue("@Age_V", Age);
            cmd.Parameters.AddWithValue("@BloodGroup_V", BloodGroup);
            cmd.Parameters.AddWithValue("@CurrentAddress_V", CurrentAddress);
            cmd.Parameters.AddWithValue("@AsAbove_V", AsAbove);
            cmd.Parameters.AddWithValue("@PermenentAddress_V", PermenentAddress);
            cmd.Parameters.AddWithValue("@MobileNo1_V", MobileNo1);
            cmd.Parameters.AddWithValue("@MobileNo2_V", MobileNo2);
            cmd.Parameters.AddWithValue("@EmailId_V", EmailId);
            cmd.Parameters.AddWithValue("@Qualification_V", Qualification);
            cmd.Parameters.AddWithValue("@RegNo_V", RegNo);
            cmd.Parameters.AddWithValue("@Speciality_V", Speciality);
            cmd.Parameters.AddWithValue("@Experience_V", Experience);
            cmd.Parameters.AddWithValue("@DateOfJoining_V", DateOfJoining);
            cmd.Parameters.AddWithValue("@UserName_V", UserName);
            cmd.Parameters.AddWithValue("@Password_V", Password);
            cmd.Parameters.AddWithValue("@UserType_V", UserType);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_FillGrid_Login_By_DesignationId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_FillGrid_Login_By_DesignationId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DesignationId_V", DesignationId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_FillGrid_Designation()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_FillGrid_Designation";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_FillGrid_PatientCertificate()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_FillGrid_PatientCertificate";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_PatientCertificate_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PatientCertificate_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@IPDNo_V", IPDNo);
            cmd.Parameters.AddWithValue("@OPDNo_V", OPDNo);
            cmd.Parameters.AddWithValue("@CertificateName_V", CertificateName);
            cmd.Parameters.AddWithValue("@WhomItMayConcern_V", WhomItMayConcern);
            cmd.Parameters.AddWithValue("@ThisIsToCertifyThat_V", ThisIsToCertifyThat);
            cmd.Parameters.AddWithValue("@ThisIsToCertifyThatDescription_V", ThisIsToCertifyThatDescription);
            cmd.Parameters.AddWithValue("@CurrentAddress_V", CurrentAddress);
            cmd.Parameters.AddWithValue("@SonOf_V", SonOf);
            cmd.Parameters.AddWithValue("@SonOfDescription_V", SonOfDescription);
            cmd.Parameters.AddWithValue("@OfPlace_V", OfPlace);
            cmd.Parameters.AddWithValue("@Category_V", Category);
            cmd.Parameters.AddWithValue("@AdmitedOn_V", AdmitedOn);
            cmd.Parameters.AddWithValue("@AdmitedOnDescription_V", AdmitedOnDescription);
            cmd.Parameters.AddWithValue("@DischargeOn_V", DischargeOn);
            cmd.Parameters.AddWithValue("@Dignosis_V", Dignosis);
            cmd.Parameters.AddWithValue("@DignosisDescription_V", DignosisDescription);
            cmd.Parameters.AddWithValue("@CertificateCaption_V", CertificateCaption);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            // cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);

            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_InjuryCertificate_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InjuryCertificate_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@IPDNo_V", IPDNo);
            cmd.Parameters.AddWithValue("@OPDNo_V", OPDNo);
            cmd.Parameters.AddWithValue("@ThisIsToCertifyThat_V", ThisIsToCertifyThat);
            cmd.Parameters.AddWithValue("@SonOf_V", SonOf);
            cmd.Parameters.AddWithValue("@SonOfDescription_V", SonOfDescription);
            cmd.Parameters.AddWithValue("@BroughtToOurHospitalOn_V", BroughtHospitalOn);
            cmd.Parameters.AddWithValue("@DischargedOn_V", DischargeOn);
            cmd.Parameters.AddWithValue("@DateOfInjury_V", DateOfInjury);
            cmd.Parameters.AddWithValue("@TimeOfInjury_V", TimeOfInjury);
            cmd.Parameters.AddWithValue("@PlaceOfInjury_V", PlaceOfInjury);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_InjuryCertificateTransaction_Insert()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InjuryCertificateTransaction_Insert";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@InjuryCertificateId_V", InjuryCertificateId);
            cmd.Parameters.AddWithValue("@NatureOfInjury_V", NatureOfInjury);
            cmd.Parameters.AddWithValue("@DimensionsOfInjury_V", DimensionsOfInjury);
            cmd.Parameters.AddWithValue("@DurationOfInjury_V", DurationOfInjury);
            cmd.Parameters.AddWithValue("@ModeOfInjury_V", ModeOfInjury);
            cmd.Parameters.AddWithValue("@Comments_V", Comments);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_InjuryCertificateTransaction_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InjuryCertificateTransaction_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@InjuryCertificateId_V", InjuryCertificateId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_PhysiotherapyCertificate_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PhysiotherapyCertificate_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@IPDNo_V", IPDNo);
            cmd.Parameters.AddWithValue("@OPDNo_V", OPDNo);
            cmd.Parameters.AddWithValue("@DOA_V", DOA);
            cmd.Parameters.AddWithValue("@Refby_V", Refby);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@ChiefComplaint_V", ChiefComplaint);
            cmd.Parameters.AddWithValue("@Machine_V", Machine);
            cmd.Parameters.AddWithValue("@Exercise_V", Exercise);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_BillParticularsMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillParticularsMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@BillParticulars_V", BillParticulars);
            cmd.Parameters.AddWithValue("@Rate_V", Rate);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_BillParticularsMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillParticularsMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BillParticulars_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_BillParticularsMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillParticularsMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@BillParticulars_V", BillParticulars);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_PhysiotherapyCertificate_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PhysiotherapyCertificate_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }
        public DataSet SP_InjuryCertificate_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InjuryCertificate_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }
        public DataSet SP_InjuryCertificateTransaction_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InjuryCertificateTransaction_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@InjuryCertificateId_V", InjuryCertificateId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Category_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Category_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }



        public DataSet SP_ClinicalDiagnosisMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalDiagnosisMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ClinicalDiagnosis_V", ClinicalDiagnosis);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_ChiefComplaintMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ChiefComplaintMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ChiefComplaint_V", ChiefComplaint);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_AdviceMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_AdviceMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Advice_V", Advice);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_ProcedureMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ProcedureMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ProcedureName_V", ProcedureName);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_PreviousHistoryMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PreviousHistoryMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@PreviousHistory_V", PreviousHistory);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_RemarksMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_RemarksMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_ClinicalDiagnosisMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalDiagnosisMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ClinicalDiagnosis_V", ClinicalDiagnosis);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_ClinicalDiagnosisMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalDiagnosisMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ClinicalDiagnosis_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public void Fill_ComboBox_ClinicalDiagnosis(System.Windows.Forms.ComboBox cmb)
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalDiagnosisMaster_FillGrid_ComboBox";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                cmb.DataSource = ds.Tables[0];
                cmb.DisplayMember = "ClinicalDiagnosis";
                cmb.ValueMember = "ID";
                cmb.SelectedIndex = -1;
            }
            objBL.objCon.Close();

        }

        public DataSet SP_AdviceMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_AdviceMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Advice_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_ProcedureMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ProcedureMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProcedureName_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_PreviousHistoryMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PreviousHistoryMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PreviousHistory_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_RemarksMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_RemarksMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Remarks_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        //MenstrualHistoryMaster 05-05-2021
        public DataSet SP_MenstrualHistoryMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MenstrualHistoryMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MenstrualHistory_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_MenstrualHistoryMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MenstrualHistoryMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@MenstrualHistory_V", MenstrualHistory);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_MenstrualHistoryMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MenstrualHistoryMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@MenstrualHistory_V", MenstrualHistory);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_ClinicInformation_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicInformation_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_ClinicInformation_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicInformation_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id_V", TableId);
            cmd.Parameters.AddWithValue("@ClinicName_V", ClinicName);
            cmd.Parameters.AddWithValue("@Address_V", ClinicAddress);
            cmd.Parameters.AddWithValue("@ContactNumber_V", ClinicContactNumber);
            cmd.Parameters.AddWithValue("@EmailId_V", ClinicEmailId);
            cmd.Parameters.AddWithValue("@SignatureName_V", ClinicSignatureName);
            cmd.Parameters.AddWithValue("@PrePrintedFormat_V", PrePrintedFormat);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }


        public int SP_ClinicalFindingsDC_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalFindingsDC_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ClinicalFindings_V", ClinicalFindings);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_ClinicalFindingsDC_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalFindingsDC_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_ClinicalHistoryDC_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalHistoryDC_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ClinicalHistory_V", ClinicalHistory);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_ClinicalHistoryDC_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalHistoryDC_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_DiagnosisDC_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicalHistoryDC_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_DiagnosisDC_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DiagnosisDC_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_DrugScheduleMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DrugScheduleMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@DrugSchedule_V", DrugSchedule);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_DrugScheduleMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DrugScheduleMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_EmailList_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_EmailList_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EmailId_V", EmailId);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_EmailList_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_EmailList_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_EmailList_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_EmailList_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EmailId_V", EmailId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_ExpensesHead_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ExpensesHead_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ExpensesHeadMain_V", ExpensesHead);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_ExpencesHead_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ExpensesHead_FillGrid";
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@ExpensesHead_V", ExpensesHead);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_ExpensesHead_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ExpensesHead_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ExpensesHeadMain_V", ExpensesHead);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_InvestigationMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InvestigationMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Investigation_V", Investigation);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_InvestigationMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InvestigationMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Investigation_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_InvestigationMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_InvestigationMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Investigation_V", ExpensesHead);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }



        public DataSet SP_Medicine_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Medicine_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineName_V", MedicineName);
            cmd.Parameters.AddWithValue("@SearchMedicine_V", SearchMedicine);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Medicine_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Medicine_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@MedicineType_V", MedicineType);
            cmd.Parameters.AddWithValue("@MedicineName_V", MedicineName);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_MedicineMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MedicineMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@MedicineType_V", MedicineType);
            cmd.Parameters.AddWithValue("@MedicineName_V", MedicineName);
            cmd.Parameters.AddWithValue("@Compositions_V", Compositions);
            cmd.Parameters.AddWithValue("@Dose_V", Dose);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_MedicineMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MedicineMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineName_V", MedicineName);
            cmd.Parameters.AddWithValue("@SearchMedicine_V", SearchMedicine);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_MedicineMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MedicineMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@MedicineType_V", MedicineType);
            cmd.Parameters.AddWithValue("@MedicineName_V", MedicineName);
            cmd.Parameters.AddWithValue("@Compositions_V", Compositions);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public void SP_MedicineType_Save_With_CheckExist()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MedicineType_Save_With_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineTypeEntry_V", MedicineTypeEntry);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            cmd.ExecuteNonQuery();
        }

        public int SP_MiscellaneousHead_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MiscellaneousHead_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@MiscellaneousHeadMain_V", MiscellaneousHeadMain);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_MiscellaneousHead_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MiscellaneousHead_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_MiscellaneousHead_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MiscellaneousHead_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@MiscellaneousHeadMain_V", MiscellaneousHeadMain);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_OTRequirementsMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OTRequirementsMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@OTRequirements_V", OTRequirements);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_OTRequirementsMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OTRequirementsMaster_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OTRequirementsMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OTRequirementsMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@OTRequirements_V", OTRequirements);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_SurgeryDC_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_SurgeryDC_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Surgery_V", Surgery);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_SurgeryDC_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_SurgeryDC_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_SurgeryDC_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_SurgeryDC_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Surgery_V", Surgery);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_TreatmentDC_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentDC_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Treatment_V", Treatment);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_TreatmentDC_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentDC_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_TreatmentDC_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentDC_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Treatment_V", Treatment);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }



        public int SP_TreatmentMaster_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentMaster_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Treatment_V", Treatment);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_TreatmentMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentMaster_FillGrid";
            cmd.Parameters.AddWithValue("@Treatment_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_ChiefComplaintMaster_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ChiefComplaintMaster_FillGrid";
            cmd.Parameters.AddWithValue("@ChiefComplaint_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }
        public DataSet SP_TreatmentMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Treatment_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ChiefComplaint_V", ChiefComplaint);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_ChiefComplaintMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ChiefComplaintMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ChiefComplaint_V", ChiefComplaint);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_AdviceMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_AdviceMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Advice_V", Advice);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_ProcedureMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ProcedureMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@ProcedureName_V", ProcedureName);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_PreviousHistoryMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PreviousHistoryMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@PreviousHistory_V", PreviousHistory);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_RemarksMaster_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_RemarksMaster_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Patient_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patient_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@CasePaperNo_V", CasePaperNo);
            cmd.Parameters.AddWithValue("@PatientName_V", PatientName);
            cmd.Parameters.AddWithValue("@Address_V", Address);
            cmd.Parameters.AddWithValue("@MobileNumber_V", MobileNumber);
            cmd.Parameters.AddWithValue("@EmailId_V", EmailId);
            cmd.Parameters.AddWithValue("@Sex_V", Sex);
            cmd.Parameters.AddWithValue("@Age_V", Age);
            cmd.Parameters.AddWithValue("@DOB_V", DOB);
            cmd.Parameters.AddWithValue("@Balance_V", Balance);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_Patient_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patient_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_OPD_Patient_Delete_Alert()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_Patient_Delete_Alert";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", TableId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Patient_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patient_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@IDFlag_V", IDFlag);
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Parameters.AddWithValue("@ID_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Patient_Search_All()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patient_Search_All";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", PatientId);
            cmd.Parameters.AddWithValue("@Search_V", Search);
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public void Fill_Patient_ListBox(ListBox lb)
        {
            lb.DataSource = null;
            DataSet ds = new DataSet();
            ds = SP_Patient_Search_All();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lb.Visible = true;
                lb.DataSource = ds.Tables[0];
                lb.DisplayMember = "FullName";
                lb.ValueMember = "ID";
            }
        }

        public void Set_Patient_ReachTextBox(RichTextBox rtb)
        {
            String setString = string.Empty;

            setString = "Patient Id -\t " + PatientId.ToString() + "\n" +
                                "Patient Name -\t" + PatientName.ToString() + "\n" +
                                "Address -\t " + Address.ToString() + "\n" +
                                "Mobile No -\t " + MobileNo.ToString() + "\n" +
                                "Sex - \t\t" + Sex.ToString() + "\n" +
                                "Age - \t\t" + Age.ToString() + "\n" +
                                "DOB - \t\t" + DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

            rtb.Text = setString.ToString();
        }

        public void Set_Patient_ReachTextBox_ByPatientId(RichTextBox rtb,int PatientId_F)
        {
            Get_Patient_Records_By_Id(PatientId_F);
            String setString = string.Empty;
            setString = "Patient Id -\t " + PatientId.ToString() + "\n" +
                                "Patient Name - \t" + PatientName.ToString() + "\n" +
                                "Address -\t " + Address.ToString() + "\n" +
                                "Mobile No -\t " + MobileNo.ToString() + "\n" +
                                "Sex - \t\t" + Sex.ToString() + "\n" +
                                "Age - \t\t" + Age.ToString() + "\n" +
                                "DOB - \t\t" + DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY) + "\n" +
                                "Email Id - \t" + EmailId;

            rtb.Text = setString.ToString();
        }

        private void ClearPatientRecords()
        {
            PatientId = 0;
            PatientName = "";
            FullName = "";
            Address = "";
            MobileNo = "";
            Sex = "";
        }

        public void Get_Patient_Records_By_Id(int Patient_F)
        {
            if (Patient_F != 0)
            {
                ClearPatientRecords();
                DataSet ds = new DataSet();
                PatientId = Patient_F;
                Search="Id";
                ds = SP_Patient_Search_All();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
                        PatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["PatientName"].ToString())))
                        PatientName = ds.Tables[0].Rows[0]["PatientName"].ToString();
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["FullName"].ToString())))
                        FullName = ds.Tables[0].Rows[0]["FullName"].ToString();
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Address"].ToString())))
                        Address = ds.Tables[0].Rows[0]["Address"].ToString();
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MobileNumber"].ToString())))
                        MobileNo = ds.Tables[0].Rows[0]["MobileNumber"].ToString();
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Sex"].ToString())))
                        Sex = ds.Tables[0].Rows[0]["Sex"].ToString();
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Age"].ToString())))
                        Age = Convert.ToInt32(ds.Tables[0].Rows[0]["Age"].ToString());
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["DOB"].ToString())))
                        DOB = Convert.ToDateTime(ds.Tables[0].Rows[0]["DOB"].ToString());
                    if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["EmailId"].ToString())))
                        EmailId = Convert.ToString(ds.Tables[0].Rows[0]["EmailId"].ToString());
                }
                else
                    ClearPatientRecords();
            }
        }

        public DataSet SP_DesignationMaster_By_Designation()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DesignationMaster_By_Designation";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Designation_V", Designation);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Patient_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patient_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LastName_V", LastName);
            cmd.Parameters.AddWithValue("@FirstName_V", FirstName);
            cmd.Parameters.AddWithValue("@MiddleName_V", MiddleName);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_IPDPatient_Insert()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDPatient_Insert";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_Patient_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDPatient_Insert";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_OPDPatient_Select_By_PatientId_EntryDate()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDPatient_Select_By_PatientId_EntryDate";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_OPDPatient_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDPatient_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@DoctorId_V", DoctorId);
            cmd.Parameters.AddWithValue("@ReportPath_V", ReportPath);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Bill_Select_By_CommanId_EntryDate()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Select_By_CommanId_EntryDate";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@CategoryId_V", CategoryId);
            cmd.Parameters.AddWithValue("@BillTypeId_V", BillParticularsId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_BillParticulars_FillGrid_All()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillParticulars_FillGrid_All";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Bill_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@BillDate_V", BillDate);
            cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Amount_V", Amount);
            cmd.Parameters.AddWithValue("@Tax_V", Tax);
            cmd.Parameters.AddWithValue("@TaxAmount_V", TaxAmount);
            cmd.Parameters.AddWithValue("@Discount_V", Discount);
            cmd.Parameters.AddWithValue("@TotalAmount_V", TotalAmount);
            cmd.Parameters.AddWithValue("@PaymentMode_V", PaymentMode);
            cmd.Parameters.AddWithValue("@BankId_V", BankId);
            cmd.Parameters.AddWithValue("@BankName_V", BankName);
            cmd.Parameters.AddWithValue("@AccountNumber_V", AccountNumber);
            cmd.Parameters.AddWithValue("@TransactionDate_V", TransactionDate);
            cmd.Parameters.AddWithValue("@ChequeNumber_V", ChequeNumber);
            cmd.Parameters.AddWithValue("@PartyBank_V", PartyBank);
            cmd.Parameters.AddWithValue("@PartyBankAccountNumber_V", PartyBankAccountNumber);
            cmd.Parameters.AddWithValue("@BillStatus_V", BillStatus);
            cmd.Parameters.AddWithValue("@PrintFlag_V", PrintFlag);
            cmd.Parameters.AddWithValue("@PrintCount_V", PrintCount);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_Bill_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_BillTransaction_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillTransaction_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BillId_V", BillId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_BillTransaction_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillTransaction_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@BillId_V", BillId);
            cmd.Parameters.AddWithValue("@CategoryId_V", CategoryId);
            cmd.Parameters.AddWithValue("@BillTypeId_V", BillParticularsId);
            cmd.Parameters.AddWithValue("@Rate_V", Rate);
            cmd.Parameters.AddWithValue("@Qty_V", Qty);
            cmd.Parameters.AddWithValue("@ShootQty_V", ShootQty);
            cmd.Parameters.AddWithValue("@Amount_V", Amount);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public void SP_ComboBox_All(System.Windows.Forms.ComboBox cmb, string TName, string ValueMember, string DisplayMember)
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ComboBox_All";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ValueMember_V", ValueMember);
            cmd.Parameters.AddWithValue("@DisplayMember_V", DisplayMember);
            cmd.Parameters.AddWithValue("@TableName_V", TName);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                cmb.DataSource = ds.Tables[0];
                cmb.DisplayMember = DisplayMember;
                cmb.ValueMember = ValueMember;
                cmb.SelectedIndex = -1;
            }
            objBL.objCon.Close();
        }

        public DataSet SP_Select_Staff_By_Designation()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Select_Staff_By_Designation";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Designation_V", Designation);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Patinet_Select_by_PatientId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patinet_Select_by_PatientId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        public DataSet SP_Patient_Select_by_PatientId_PatientName()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patient_Select_by_PatientId_PatientName";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", PatientId);
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }



        public int SP_Patient_Balance_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Patient_Balance_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", PatientId);
            cmd.Parameters.AddWithValue("@Balance_V", Balance);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_OPD_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }


        public DataSet SP_BPMaster_Save_With_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BPMaster_Save_With_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BP_V", BP);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        public int SP_OPDPatient_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDPatient_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@DoctorId_V", DoctorId);
            cmd.Parameters.AddWithValue("@ReportPath_V", ReportPath);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@ModifiedUserId_V", ModifiedUserId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_PulseMaster_Save_With_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PulseMaster_Save_With_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Pulse_V", Pulse);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_PulseMaster_Select_By_Id()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PulseMaster_Select_By_Id";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", PulseId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_PulseMaster_By_Text()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PulseMaster_By_Text";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Pulse_V", Pulse);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_RSMaster_By_Text()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_RSMaster_By_Text";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RS_V", RS);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_RSMaster_Save_With_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_RSMaster_Save_With_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RS_V", RS);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_RSMaster_Select_By_ID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_RSMaster_Select_By_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", RSId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_CVSMaster_By_Text()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_CVSMaster_By_Text";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CVS_V", CVS);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_CVSMaster_Save_With_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_CVSMaster_Save_With_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CVS_V", CVS);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }



        public DataSet SP_AllergiesMaster_By_Text()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_AllergiesMaster_By_Text";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Allergies_V", Allergies);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_TreatmentMaster_By_Text()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentMaster_By_Text";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Treatment_V", Treatment);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_TreatmentMaster_Save_With_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentMaster_Save_With_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Treatment_V", Treatment);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }
        public DataSet SP_TreatmentMaster_Select_By_ID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_TreatmentMaster_Select_By_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TreatmentId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        public DataSet SP_AllergiesMaster_Save_With_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_AllergiesMaster_Save_With_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Allergies_V", Allergies);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_AllergiesMaster_Select_By_ID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_AllergiesMaster_Select_By_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", AllergiesId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_MedicineMaster_Select_By_MedicineName()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MedicineMaster_Select_By_MedicineName";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineName_V", MedicineName);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_CVSMaster_Select_By_ID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_CVSMaster_Select_By_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", CVSId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPDPatient_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDPatient_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPDPatient_CheckExist()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDPatient_CheckExist";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPDPatient_FillGrid_by_OPDId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDPatient_FillGrid_by_OPDId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_OPDAll_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDAll_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@ChiefComplaintsOPD_V", ChiefComplaints);
            cmd.Parameters.AddWithValue("@ClinicalDiagnosisOPD_V", ClinicalDiagnosis);
            cmd.Parameters.AddWithValue("@InvestigationOPD_V", Investigation);
            cmd.Parameters.AddWithValue("@AdviceOPD_V", Advice);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            //cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_OPDAll_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDAll_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@InvestigationPreviousFlag_V", InvestigationPreviousFlag);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Prescription_FillGrid_By_PatientId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Prescription_FillGrid_By_PatientId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Medicine_By_SearchText()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Medicine_By_SearchText";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Medicine_By_Id()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Medicine_By_Id";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Login_By_Id()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Login_By_Id";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Prescription_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Prescription_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_Prescription_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Prescription_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@MedicineId_V", MedicineId);
            cmd.Parameters.AddWithValue("@ProvisionalDiagnosis_V", ProvisionalDiagnosis);
            cmd.Parameters.AddWithValue("@Advice_V", Advice);
            cmd.Parameters.AddWithValue("@Qty_V", Qty);
            cmd.Parameters.AddWithValue("@IsEnglish_V", IsEnglish);
            cmd.Parameters.AddWithValue("@DCFlag_V", DCFlag);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Prescription_FillGrid_By_CommanId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Prescription_FillGrid_By_CommanId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Bill_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            if(BillType =="Opd")
                cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@OpdId_V", IpdId);

            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Bill_FillGrid_By_TableId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_FillGrid_By_TableId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_BillTransaction_FillGrid_By_BillID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillTransaction_FillGrid_By_BillID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BillId_V", BillId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_BillTransaction_Insert()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillTransaction_Insert";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BillDate_V", BillDate);
            cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            cmd.Parameters.AddWithValue("@BillId_V", BillId);
            cmd.Parameters.AddWithValue("@CategoryId_V", CategoryId);
            cmd.Parameters.AddWithValue("@BillParticularsMasterId_V", BillParticularsId);
            cmd.Parameters.AddWithValue("@Rate_V", Rate);
            cmd.Parameters.AddWithValue("@Qty_V", Qty);
            cmd.Parameters.AddWithValue("@Amount_V", Amount);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        //public int SP_Patient_Update_Balance()
        //{
        //    int Result = 0;
        //    objBL.Connect();
        //    DataSet ds = new DataSet();
        //    cmd = new MySqlCommand();
        //    cmd.CommandText = "SP_Patient_Update_Balance";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@ID_V", PatientId);
        //    cmd.Parameters.AddWithValue("@Balance_V", Balance);
        //    cmd.Connection = objBL.objCon; ;
        //    Result = cmd.ExecuteNonQuery();
        //    return Result;
        //}

        public int SP_Bill_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", BillId);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_BillParticularsMaster_By_ID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BillParticularsMaster_By_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Bill_And_BillTransaction_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_And_BillTransaction_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Collection_Report_User_Wise()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Collection_Report_User_Wise";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);

            QueryString = "CONCAT(' ', B.EntryDate between '2019-01-10' and '2019-01-10', ' ')";
            cmd.Parameters.AddWithValue("@QueryString_V", QueryString);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Expenses_FillGrid_Report()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Expenses_FillGrid_Report";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@QueryString_V", QueryString);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_DischargeCard_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DischargeCard_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        //public int SP_Bill_And_BillTransaction_Delete()
        //{
        //    int Result = 0;
        //    objBL.Connect();
        //    DataSet ds = new DataSet();
        //    cmd = new MySqlCommand();
        //    cmd.CommandText = "SP_Bill_And_BillTransaction_Delete";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@ID_V", TableId);
        //    cmd.Connection = objBL.objCon;;
        //    Result = cmd.ExecuteNonQuery();
        //    return Result;
        //}

        public int SP_DischargeCard_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DischargeCard_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@SaveType_V", SaveType);
            cmd.Parameters.AddWithValue("@SaveTypeOption_V", SaveTypeOption);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@DateOfAdmission_V", DateOfAdmission);
            cmd.Parameters.AddWithValue("@DoctorId_V", DoctorId);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@NameOfSurgery_V", NameOfSurgery);
            cmd.Parameters.AddWithValue("@DateOfSurgery_V", DateOfSurgery);
            cmd.Parameters.AddWithValue("@DateOfDischarge_V", DateOfDischarge);
            cmd.Parameters.AddWithValue("@SurgonName_V", SurgonName);
            cmd.Parameters.AddWithValue("@Anesthesiologists_V", Anesthesiologists);
            cmd.Parameters.AddWithValue("@TypeOfAnesthesiologist_V", TypeOfAnesthesiologist);
            cmd.Parameters.AddWithValue("@ClinicalHistory_V", ClinicalHistory);
            //cmd.Parameters.AddWithValue("@Invistigations_V", Invistigations);
            cmd.Parameters.AddWithValue("@ClinicalFindings_V", ClinicalFindings);
            cmd.Parameters.AddWithValue("@DetailsOfOperation_V", DetailsOfOperation);
            cmd.Parameters.AddWithValue("@TreatmentOnDischarge_V", TreatmentOnDischarge);
            cmd.Parameters.AddWithValue("@NextAppointent_V", NextAppointent);
            cmd.Parameters.AddWithValue("@Hb_V", Hb);
            cmd.Parameters.AddWithValue("@TLC_V", TLC);
            cmd.Parameters.AddWithValue("@PltCt_V", PltCt);
            cmd.Parameters.AddWithValue("@UrineRoutine_V", UrineRoutine);
            cmd.Parameters.AddWithValue("@BSL_V", BSL);
            cmd.Parameters.AddWithValue("@Others_V", Others);
            cmd.Parameters.AddWithValue("@ECG_V", ECG);
            cmd.Parameters.AddWithValue("@XRAY_V", XRAY);
            cmd.Parameters.AddWithValue("@CT_V", CT);
            cmd.Parameters.AddWithValue("@MRI_V", MRI);
            cmd.Parameters.AddWithValue("@USG_V", USG);
            cmd.Parameters.AddWithValue("@IsSurgery_V", IsSurgery);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }


        public DataSet SP_Expenses_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Expenses_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        public int SP_Expenses_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Expenses_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@ExpensesHeadId_V", ExpensesHeadId);
            cmd.Parameters.AddWithValue("@ExpensesHead_V", ExpensesHead);
            cmd.Parameters.AddWithValue("@ExpensesDescription_V", ExpensesDescription);
            cmd.Parameters.AddWithValue("@Amount_V", Amount);
            cmd.Parameters.AddWithValue("@PaymentType_V", PaymentType);
            cmd.Parameters.AddWithValue("@ChequeDate_V", ChequeDate);
            cmd.Parameters.AddWithValue("@ChequeBankName_V", ChequeBankName);
            cmd.Parameters.AddWithValue("@ChequeNumber_V", ChequeNumber);
            cmd.Parameters.AddWithValue("@NEFTDate_V", NEFTDate);
            cmd.Parameters.AddWithValue("@NEFTBankName_V", NEFTBankName);
            cmd.Parameters.AddWithValue("@NEFTAccountNumber_V", NEFTAccountNumber);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Miscellaneous_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Miscellaneous_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);

            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Miscellaneous_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Miscellaneous_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@MiscellaneousHeadId_V", MiscellaneousHeadId);
            cmd.Parameters.AddWithValue("@MiscellaneousHead_V", MiscellaneousHead);
            cmd.Parameters.AddWithValue("@MiscellaneousDescription_V", MiscellaneousDescription);
            cmd.Parameters.AddWithValue("@Amount_V", Amount);
            cmd.Parameters.AddWithValue("@PaymentType_V", PaymentType);
            cmd.Parameters.AddWithValue("@ChequeDate_V", ChequeDate);
            cmd.Parameters.AddWithValue("@ChequeBankName_V", ChequeBankName);
            cmd.Parameters.AddWithValue("@ChequeNumber_V", ChequeNumber);
            cmd.Parameters.AddWithValue("@NEFTDate_V", NEFTDate);
            cmd.Parameters.AddWithValue("@NEFTBankName_V", NEFTBankName);
            cmd.Parameters.AddWithValue("@NEFTAccountNumber_V", NEFTAccountNumber);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_Appointment_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Appointment_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@TokenNumber_V", TokenNumber);
            cmd.Parameters.AddWithValue("@AppointmentDate_V", AppointmentDateTime);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@PatientType_V", PatientType);
            cmd.Parameters.AddWithValue("@PatientName_V", PatientName);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Appointment_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Appointment_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);

            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Appointment_CheckExist_AppointmentDate()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Appointment_CheckExist_AppointmentDate";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentDate_V", AppointmentDateTime);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Appointment_List_For_OPD()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Appointment_List_For_OPD";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_MedicineMaster_By_Id()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MedicineMaster_By_Id";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", MedicineId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_BP_Select_by_Text()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BP_Select_by_Text";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_BPMaster_Select_By_ID()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BPMaster_Select_By_ID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", BPId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Appointment_Token_Number()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Appointment_Token_Number";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentDate_V", EntryDate);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        //OPD
        public DataSet SP_OPD_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPD_ObstetricHistory_PreviousHistory()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_ObstetricHistory_PreviousHistory";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPD_CopyFromLast()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_CopyFromLast";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPD_Search_By_CasePaperNo()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_Search_By_CasePaperNo";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", OPDId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        
        public DataSet SP_OPD_FillGrid_DataGridView()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_FillGrid_DataGridView";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_IPD_FollowUp_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_FollowUp_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPD_Report()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_Report";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Appointment_Details_By_Id()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Appointment_Details_By_Id";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", appointmentid);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_OPD_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPD_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@EntryTime_V", EntryTime);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@IsFollowup_V", IsFollowup);
            cmd.Parameters.AddWithValue("@Complaints_V", Complaints);
            cmd.Parameters.AddWithValue("@MenstrualHistory_V", MenstrualHistory);
            cmd.Parameters.AddWithValue("@GA_V", GA);
            cmd.Parameters.AddWithValue("@LMP_V", LMP);
            cmd.Parameters.AddWithValue("@EDD_V", EDD);
            cmd.Parameters.AddWithValue("@PreviousHistory_V", PreviousHistory);
            cmd.Parameters.AddWithValue("@Weight_V", Weight);
            cmd.Parameters.AddWithValue("@BP_V", BP);
            cmd.Parameters.AddWithValue("@Pulse_V", Pulse);
            cmd.Parameters.AddWithValue("@GE_V", GE);
            cmd.Parameters.AddWithValue("@RS_V", RS);
            cmd.Parameters.AddWithValue("@Temperature_V", Temperature);
            cmd.Parameters.AddWithValue("@SPO2_V", SPO2);
            cmd.Parameters.AddWithValue("@CVS_V", CVS);
            cmd.Parameters.AddWithValue("@PA_V", PA);
            cmd.Parameters.AddWithValue("@Uterus_V", Uterus);
            cmd.Parameters.AddWithValue("@PS_V", PS);
            cmd.Parameters.AddWithValue("@PV_V", PV);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@Investigation_V", Investigation);
            cmd.Parameters.AddWithValue("@Advice_V", Advice);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Parameters.AddWithValue("@FollowupDate_V", FollowupDate);
            cmd.Parameters.AddWithValue("@LMPFlag_V", LMPFlag);
            cmd.Parameters.AddWithValue("@LMPNote_V", LMPNote);
            cmd.Parameters.AddWithValue("@PatientType_V", PatientType);
            cmd.Parameters.AddWithValue("@Abortion_V", Abortion);
            cmd.Parameters.AddWithValue("@Tubectomy_V", Tubectomy);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPD_FollowUp_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_FollowUp_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@EntryTime_V", EntryTime);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Weight_V", Weight);
            cmd.Parameters.AddWithValue("@BP_V", BP);
            cmd.Parameters.AddWithValue("@Pulse_V", Pulse);
            cmd.Parameters.AddWithValue("@GE_V", GE);
            cmd.Parameters.AddWithValue("@RS_V", RS);
            cmd.Parameters.AddWithValue("@Temperature_V", Temperature);
            cmd.Parameters.AddWithValue("@SPO2_V", SPO2);
            cmd.Parameters.AddWithValue("@CVS_V", CVS);
            cmd.Parameters.AddWithValue("@PA_V", PA);
            cmd.Parameters.AddWithValue("@Uterus_V", Uterus);
            cmd.Parameters.AddWithValue("@PS_V", PS);
            cmd.Parameters.AddWithValue("@PV_V", PV);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@Advice_V", Advice);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Parameters.AddWithValue("@FollowupDate_V", FollowupDate);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPD_FollowUp_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_FollowUp_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }
       

        public int SP_ObstetricHistoryBaby_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObstetricHistoryBaby_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Parameters.AddWithValue("@ObstetricHistoryId_V", ObstetricHistoryId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_ObstetricHistory_ObstetricHistoryBaby_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObstetricHistory_ObstetricHistoryBaby_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id_V", ObstetricHistoryId);
            cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_ObstetricHistory_ObstetricHistoryBaby_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObstetricHistory_ObstetricHistoryBaby_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id_V", ObstetricHistoryId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_obstetrichistory_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_obstetrichistory_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            cmd.Parameters.AddWithValue("@SearchFlag", SearchFlag);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_ObsHistory_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObsHistory_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_ObstetricHistoryBaby_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObstetricHistoryBaby_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ObstetricHistoryId_V", ObstetricHistoryId);
            cmd.Parameters.AddWithValue("@SearchFlag", SearchFlag);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_ObstetricHistory_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_obstetrichistory_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", ObstetricHistoryId);
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Parameters.AddWithValue("@MaritalStatus_V", MaritalStatus);
            cmd.Parameters.AddWithValue("@YearsBack_V", YearsBack);
            cmd.Parameters.AddWithValue("@Abortion_V", Abortion);
            cmd.Parameters.AddWithValue("@LD_V", LD);
            cmd.Parameters.AddWithValue("@Tubeckomy_V", Tubectomy);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@TempFlag_V", TempFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_ObstetricHistoryBaby_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObstetricHistoryBaby_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Parameters.AddWithValue("@ObstetricHistoryId_V", ObstetricHistoryId);
            cmd.Parameters.AddWithValue("@Delivery_V", Delivery);
            cmd.Parameters.AddWithValue("@Baby_V", Baby);
            cmd.Parameters.AddWithValue("@Age_V", Age);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@TempFlag_V", TempFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_ObsHistory_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObsHistory_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Parameters.AddWithValue("@MaritalStatus_V", MaritalStatus);
            cmd.Parameters.AddWithValue("@YearsBack_V", YearsBack);
            cmd.Parameters.AddWithValue("@Delivery_V", Delivery);
            cmd.Parameters.AddWithValue("@Baby_V", Baby);
            cmd.Parameters.AddWithValue("@Age_V", AgeY);
            cmd.Parameters.AddWithValue("@Abortion_V", Abortion);
            cmd.Parameters.AddWithValue("@LD_V", LD);
            cmd.Parameters.AddWithValue("@Tubeckomy_V", Tubectomy);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_ObsHistory_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ObsHistory_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_OPDMedicine_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDMedicine_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Parameters.AddWithValue("@MedicineId_V", MedicineId);
            cmd.Parameters.AddWithValue("@DrugSchedule_V", DrugSchedule);
            cmd.Parameters.AddWithValue("@Duration_V", Duration);
            cmd.Parameters.AddWithValue("@Remark_V", Remark);
            cmd.Parameters.AddWithValue("@Qty_V", Qty);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_PrescriptionComman_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PrescriptionComman_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Type_V", TypeOPDIPD);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_PrescriptionComman_FillGrid_New_With_Patient()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PrescriptionComman_FillGrid_New_With_Patient";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_PrescriptionCommanMedicine_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PrescriptionCommanMedicine_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PrescriptionCommanId_V", CommanId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_PrescriptionCommanMedicine_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PrescriptionCommanMedicine_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PrescriptionCommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@MedicineId_V", MedicineId);
            cmd.Parameters.AddWithValue("@DrugSchedule_V", DrugSchedule);
            cmd.Parameters.AddWithValue("@Duration_V", Duration);
            cmd.Parameters.AddWithValue("@Remark_V", Remark);
            cmd.Parameters.AddWithValue("@Qty_V", Qty);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_PrescriptionCommanMedicine_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PrescriptionCommanMedicine_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PrescriptionCommanId_V", CommanId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_PrescriptionComman_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PrescriptionComman_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@Type_V", TypeOPDIPD);
            cmd.Parameters.AddWithValue("@OpdIpdId_V", CommanId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@IsEnglish_V", IsEnglish);
            cmd.Parameters.AddWithValue("@Advice_V", Advice);
            cmd.Parameters.AddWithValue("@FollowUpDate_V", FollowupDate);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_FollowUpMedicine_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_FollowUpMedicine_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FollowUpId_V", FollowUpId);
            cmd.Parameters.AddWithValue("@MedicineId_V", MedicineId);
            cmd.Parameters.AddWithValue("@DrugSchedule_V", DrugSchedule);
            cmd.Parameters.AddWithValue("@Duration_V", Duration);
            cmd.Parameters.AddWithValue("@Remark_V", Remark);
            cmd.Parameters.AddWithValue("@Qty_V", Qty);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPDMedicine_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDMedicine_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IPDId_V", IpdId);
            cmd.Parameters.AddWithValue("@MedicineId_V", MedicineId);
            cmd.Parameters.AddWithValue("@DrugSchedule_V", DrugSchedule);
            cmd.Parameters.AddWithValue("@Duration_V", Duration);
            cmd.Parameters.AddWithValue("@Remark_V", Remark);
            cmd.Parameters.AddWithValue("@Qty_V", Qty);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_OPDFiles_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDFiles_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TeethNumber_V", TeethNumber);
            cmd.Parameters.AddWithValue("@Examination_V", Examination);
            cmd.Parameters.AddWithValue("@Procedures_V", Procedures);
            cmd.Parameters.AddWithValue("@Treatment_V", Treatment);
            cmd.Parameters.AddWithValue("@ReportDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@ReportType_V", ReportType);
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Description_V", Description);
            cmd.Parameters.AddWithValue("@FilePath_V", FilePath);
            cmd.Parameters.AddWithValue("@FileName_V", FileName);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_OPDFiles_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDFiles_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_OPDFiles_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDFiles_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_OPDFiles_Select_By_TeethNumber()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDFiles_Select_By_TeethNumber";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Parameters.AddWithValue("@TeethNumber_V", TeethNumber);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        public int SP_OPDMedicine_Delete_By_OPDId()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDMedicine_Delete_By_OPDId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_FollowUpMedicine_Delete_By_FollowUpId()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_FollowUpMedicine_Delete_By_FollowUpId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FollowUpId_V", FollowUpId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }


        public DataSet SP_OPDMedicine_Select_By_OPDId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_OPDMedicine_Select_By_OPDId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OPDId_V", OPDId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_FollowUpMedicine_Select_By_FollowUpId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_FollowUpMedicine_Select_By_FollowUpId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FollowUpId_V", FollowUpId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_IPDMedicine_Select_By_OPDId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDMedicine_Select_By_OPDId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IPDId_V", IpdId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_IPDPatient_Insert_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDPatient_Insert_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@AdmitDateTime_V", AdmitDateTime);
            cmd.Parameters.AddWithValue("@DoctorId_V", DoctorId);
            cmd.Parameters.AddWithValue("@WardId_V", WardId);
            cmd.Parameters.AddWithValue("@RoomNumber_V", RoomNumber);
            cmd.Parameters.AddWithValue("@BedNumber_V", BedNumber);
            cmd.Parameters.AddWithValue("@IsMLC_V", IsMLC);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_IPDPatient_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDPatient_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            //cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            //cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            //cmd.Parameters.AddWithValue("@ToDate_V", ToDate);

            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        public int SP_IPD_Procedure_Save_Update()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_Procedure_Save_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Parameters.AddWithValue("@SaveType_V", SaveType);
            cmd.Parameters.AddWithValue("@SaveTypeOption_V", SaveTypeOption);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@DateOfAdmission_V", DateOfAdmission);
            cmd.Parameters.AddWithValue("@AdmitDateAndTime_V", AdmitDateTime);
            cmd.Parameters.AddWithValue("@DoctorName_V", DoctorName);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@ClinicalHistory_V", ClinicalHistory);
            cmd.Parameters.AddWithValue("@ClinicalFindings_V", ClinicalFindings);
            cmd.Parameters.AddWithValue("@IsSurgery_V", IsSurgery);
            cmd.Parameters.AddWithValue("@Surgery_V", Surgery);
            cmd.Parameters.AddWithValue("@DateOfSurgery_V", DateOfSurgery);
            cmd.Parameters.AddWithValue("@SurgonName_V", SurgonName);
            cmd.Parameters.AddWithValue("@Anesthesiologists_V", Anesthesiologists);
            cmd.Parameters.AddWithValue("@TypeOfAnesthesiologist_V", TypeOfAnesthesiologist);
            cmd.Parameters.AddWithValue("@DetailsOfOperation_V", DetailsOfOperation);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_IPD_Procedure_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_Procedure_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CommanId_V", CommanId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        public DataSet SP_Fee_Pending_Report()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Fee_Pending_Report";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@SearchText_V", SearchText);
            cmd.Parameters.AddWithValue("@ID_V", PatientId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Bill_Report()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Report";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@BillParticularsMasterId_V", BillParticularsId);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Bill_Report_for_ProfitAndLoss()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Report_for_ProfitAndLoss";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            //cmd.Parameters.AddWithValue("@BillParticularsMasterId_V", BillParticularsId);
            //cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }


        
        public DataSet SP_Expenses_Report()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Expenses_Report";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchFlag_V", SearchFlag);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Backups_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Backups_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("Flag", SearchFlag);
            cmd.Parameters.AddWithValue("@Date_V", EntryDate);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Backups_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Backups_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("Flag", SearchFlag);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_MACAddressTable_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MACAddressTable_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@macaddress_V", MACAddress);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public void SP_ClinicInformation_Select_Report()
        {
            ClinicName = "";
            ClinicAddress = "";
            ClinicContactNumber = "";
            ClinicEmailId = "";
            ClinicSignatureName = "";
            PrePrintedFormat = 0;

            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_ClinicInformation_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                ClinicName = ds.Tables[0].Rows[0]["ClinicName"].ToString();
                ClinicAddress = ds.Tables[0].Rows[0]["Address"].ToString();
                ClinicContactNumber = ds.Tables[0].Rows[0]["ContactNumber"].ToString();
                ClinicEmailId = ds.Tables[0].Rows[0]["EmailId"].ToString();
                ClinicSignatureName = ds.Tables[0].Rows[0]["SignatureName"].ToString();
                PrePrintedFormat = Convert.ToInt32(ds.Tables[0].Rows[0]["PrePrintedFormat"].ToString());
            }
            objBL.objCon.Close();
        }

        public DataSet SP_Payment_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Payment_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);

            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@OpdId_V", IpdId);

            cmd.Parameters.AddWithValue("@BillType_V", BillType);

            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_Payment_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Payment_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@PaymentDate_V", PaymentDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@PaidAmount_V", PaidAmount);
            cmd.Parameters.AddWithValue("@Naration_V", Naration);
            cmd.Parameters.AddWithValue("@PaymentMode_V", PaymentMode);
            cmd.Parameters.AddWithValue("@BankId_V", BankId);
            cmd.Parameters.AddWithValue("@BankName_V", BankName);
            cmd.Parameters.AddWithValue("@AccountNumber_V", AccountNumber);
            cmd.Parameters.AddWithValue("@TransactionDate_V", TransactionDate);
            cmd.Parameters.AddWithValue("@ChequeNumber_V", ChequeNumber);
            cmd.Parameters.AddWithValue("@PartyBank_V", PartyBank);
            cmd.Parameters.AddWithValue("@PartyBankAccountNumber_V", PartyBankAccountNumber);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);

            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@OpdId_V", IpdId);

            cmd.Parameters.AddWithValue("@BillType_V", BillType);

            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_Payment_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Payment_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_Bill_Report_By_PatientID_Date()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Report_By_PatientID_Date";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_Payment_By_PatientId_By_Date()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Payment_By_PatientId_By_Date";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);

            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@OpdId_V", IpdId);

            cmd.Parameters.AddWithValue("@BillType_V", BillType);

            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public double SP_Bill_Sum_Amount()
        {
            double BillSum = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Bill_Sum_Amount";
            cmd.CommandType = CommandType.StoredProcedure;
            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@OpdId_V", IpdId);
            
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                    BillSum = Convert.ToDouble(ds.Tables[0].Rows[0][0].ToString());
            }
            else
                BillSum = 0;

            objBL.objCon.Close();
            return BillSum;
        }

        public double SP_Payment_Sum_Amount()
        {
            double BillSum = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_Payment_Sum_Amount";
            cmd.CommandType = CommandType.StoredProcedure;
            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@OpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@OpdId_V", IpdId);

            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                    BillSum = Convert.ToDouble(ds.Tables[0].Rows[0][0].ToString());
            }
            else
                BillSum = 0;

            objBL.objCon.Close();
            return BillSum;
        }

        public DataSet SP_EmailCredentials_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_EmailCredentials_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_EmailCredentials_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_EmailCredentials_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@EmailId_V", EmailId);
            cmd.Parameters.AddWithValue("@Password_V", Password);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_BankDetails_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BankDetails_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@CompanyId_V", CompanyId);
            cmd.Parameters.AddWithValue("@PrimaryAccount_V", PrimaryAccount);
            cmd.Parameters.AddWithValue("@BankName_V", BankName);
            cmd.Parameters.AddWithValue("@BankAddress_V", BankAddress);
            cmd.Parameters.AddWithValue("@AccountNumber_V", AccountNumber);
            cmd.Parameters.AddWithValue("@AccountType_V", AccountType);
            cmd.Parameters.AddWithValue("@AccountHolderName_V", AccountHolderName);
            cmd.Parameters.AddWithValue("@IFSCCode_V", IFSCCode);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_BankDetails_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BankDetails_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_BankDetails_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BankDetails_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public void SP_BankDetails_Select_BankId()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_BankDetails_Select_BankId";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", BankId);
            cmd.Connection = objBL.objCon;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            if (ds.Tables[0].Rows.Count > 0)
            {
                BankId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                BankName = ds.Tables[0].Rows[0]["BankName"].ToString();
                AccountNumber = ds.Tables[0].Rows[0]["AccountNumber"].ToString();
                BankAddress = ds.Tables[0].Rows[0]["BankAddress"].ToString();
                AccountType = ds.Tables[0].Rows[0]["AccountType"].ToString();
                AccountHolderName = ds.Tables[0].Rows[0]["AccountHolderName"].ToString();
                IFSCCode = ds.Tables[0].Rows[0]["IFSCCode"].ToString();
            }
        }

        public void SP_PaymentModeMaster_Select(System.Windows.Forms.ComboBox cmb)
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_PaymentModeMaster_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();

            if (ds.Tables[0].Rows.Count > 0)
            {
                cmb.DataSource = ds.Tables[0];
                cmb.DisplayMember = "PaymentMode";
                cmb.ValueMember = "PaymentMode";
                cmb.SelectedIndex = -1;
            }
        }

        //IPD_CurrentMedications

        public DataSet SP_IPD_CurrentMedications_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_CurrentMedications_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_IPD_Substance_Select()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_Substance_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_IPD_CurrentMedications_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_CurrentMedications_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPD_Substance_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_Substance_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPD_CurrentMedications_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_CurrentMedications_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@NameOfDrug_V", NameOfDrug);
            cmd.Parameters.AddWithValue("@Dose_V", Dose);
            cmd.Parameters.AddWithValue("@HowManyTimesPerDay_V", HowManyTimesPerDay);
            cmd.Parameters.AddWithValue("@Since_V", Since);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPD_Substance_Save()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_Substance_Save";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@DrugCategory_V", DrugCategory);
            cmd.Parameters.AddWithValue("@HowMuch_V", HowMuch);
            cmd.Parameters.AddWithValue("@HowManyYears_V", HowManyYears);
            cmd.Parameters.AddWithValue("@WhenDidYouLastUse_V", WhenDidYouLastUse);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public MySqlDataReader SP_HowManyTimesPerDayMaster_Select()
        {
            objBL.Connect();
            MySqlDataReader dr;
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_HowManyTimesPerDayMaster_Select";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            dr = cmd.ExecuteReader();
            objBL.objCon.Close();
            return dr;
        }

        public MySqlDataReader SP_MedicineMaster_SelectAll()
        {
            objBL.Connect();
            MySqlDataReader dr;
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MedicineMaster_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            dr = cmd.ExecuteReader();
            objBL.objCon.Close();
            return dr;
        }

        public MySqlDataReader SP_DrugCategoryMaster_SelectAll()
        {
            objBL.Connect();
            MySqlDataReader dr;
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DrugCategoryMaster_SelectAll";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = objBL.objCon; ;
            dr = cmd.ExecuteReader();
            objBL.objCon.Close();
            return dr;
        }

        public void Fill_Patient_ListBox(ListBox lb, string SearchText, string SearchType)
        {
            lb.DataSource = null;
            DataSet ds = new DataSet();
            if (SearchType == "Text")
                objBL.Query = "select ID,LaborName,Address,MobileNo,AadharNo,PanNo from CompanyLaborMaster where CancelTag=0 and LaborName like '%" + SearchText + "%'";
            else
                objBL.Query = "select ID,LaborName,Address,MobileNo,AadharNo,PanNo from CompanyLaborMaster where CancelTag=0";

            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lb.Visible = true;
                lb.DataSource = ds.Tables[0];
                lb.DisplayMember = "LaborName";
                lb.ValueMember = "ID";
            }
        }

        public int SP_IPD_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IPDCasePaperNo_V", CasePaperNo);
            cmd.Parameters.AddWithValue("@EntryDate_V", EntryDate);
            cmd.Parameters.AddWithValue("@EntryTime_V", EntryTime);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@AdmitDate_V", AdmitDate);
            cmd.Parameters.AddWithValue("@AdmitTime_V", AdmitTime);
            cmd.Parameters.AddWithValue("@Ward_V", Ward);
            cmd.Parameters.AddWithValue("@Procedures_V", Procedures);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@Treatment_V", Treatment);
            cmd.Parameters.AddWithValue("@Advice_V", Advice);
            cmd.Parameters.AddWithValue("@PatientStatus_V", PatientStatus);
            cmd.Parameters.AddWithValue("@Reason_V", Reason);
            cmd.Parameters.AddWithValue("@Status_V", Status);
            cmd.Parameters.AddWithValue("@DischargeDate_V", DischargeDate);
            cmd.Parameters.AddWithValue("@DischargeTime_V", DischargeTime);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPDInvestigationReport_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDInvestigationReport_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;

            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@IpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@IpdId_V", IpdId);

           // cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@InvestigationId_V", InvestigationId);
            cmd.Parameters.AddWithValue("@Result_V", Report);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPDInvestigationReport_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDInvestigationReport_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@IpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@IpdId_V", IpdId);

            cmd.Parameters.AddWithValue("@BillType_V", BillType);

            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_IPDInvestigationReport_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDInvestigationReport_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;

            if (BillType == "Opd")
                cmd.Parameters.AddWithValue("@IpdId_V", OPDId);
            else
                cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            
            cmd.Parameters.AddWithValue("@InvestigationId_V", InvestigationId);
            cmd.Parameters.AddWithValue("@BillType_V", BillType);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_IndoorRegister_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IndoorRegister_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@AdmitDate_V", AdmitDate);
            cmd.Parameters.AddWithValue("@AdmitTime_V", AdmitTime);
            cmd.Parameters.AddWithValue("@DischargeDate_V", DischargeDate);
            cmd.Parameters.AddWithValue("@DischargeTime_V", DischargeTime);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_IPD_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Register_V", Register);
            cmd.Parameters.AddWithValue("@Status_V", Status);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public DataSet SP_IPD_FillGrid_Report()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_FillGrid_Report";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Register_V", Register);
            cmd.Parameters.AddWithValue("@Status_V", Status);
            cmd.Parameters.AddWithValue("@FromDate_V", FromDate);
            cmd.Parameters.AddWithValue("@ToDate_V", ToDate);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }

        public int SP_DeliveryRegister_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_DeliveryRegister_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Gravida_V", Gravida);
            cmd.Parameters.AddWithValue("@HusbandName_V", HusbandName);
            cmd.Parameters.AddWithValue("@HusbandMobileNo_V", HusbandMobileNo);
            cmd.Parameters.AddWithValue("@Address_V", Address);
            cmd.Parameters.AddWithValue("@DeliveryDate_V", DeliveryDate);
            cmd.Parameters.AddWithValue("@DeliveryTime_V", DeliveryTime);
            cmd.Parameters.AddWithValue("@BabySex_V", BabySex);
            cmd.Parameters.AddWithValue("@Weight_V", Weight);
            cmd.Parameters.AddWithValue("@DeliveryType_V", DeliveryType);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_MTPRegister_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_MTPRegister_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@WifeOf_V", WifeOf);
            cmd.Parameters.AddWithValue("@WifeOfMobileNo_V", WifeOfMobileNo);
            cmd.Parameters.AddWithValue("@Age_V", Age);
            cmd.Parameters.AddWithValue("@Address_V", Address);
            cmd.Parameters.AddWithValue("@Gravida_V", Gravida);
            cmd.Parameters.AddWithValue("@Caste_V", Caste);
            cmd.Parameters.AddWithValue("@LMP_V", LMP);
            cmd.Parameters.AddWithValue("@Weeks_V", Weeks);
            cmd.Parameters.AddWithValue("@BabySex_V", BabySex);
            cmd.Parameters.AddWithValue("@Nos_V", Nos);
            cmd.Parameters.AddWithValue("@Method_V", Method);
            cmd.Parameters.AddWithValue("@Indication_V", Indication);
            cmd.Parameters.AddWithValue("@MaritalStatus_V", MaritalStatus);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_AbortionRegister_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_AbortionRegister_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Gravida_V", Gravida);
            cmd.Parameters.AddWithValue("@Caste_V", Caste);
            cmd.Parameters.AddWithValue("@Age_V", Age);
            cmd.Parameters.AddWithValue("@Diagnosis_V", Diagnosis);
            cmd.Parameters.AddWithValue("@LMP_V", LMP);
            cmd.Parameters.AddWithValue("@Weeks_V", Weeks);
            cmd.Parameters.AddWithValue("@AbortionDate_V", AbortionDate);
            cmd.Parameters.AddWithValue("@PreviousChild_V", PreviousChild);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Parameters.AddWithValue("@DeleteFlag_V", DeleteFlag);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPDCertificateDischarge_Insert_Update_Delete()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDCertificateDischarge_Insert_Update_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", TableId);
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Type_V", TypeCD);
            cmd.Parameters.AddWithValue("@AdmitDate_V", AdmitDate);
            cmd.Parameters.AddWithValue("@AdmitTime_V", AdmitTime);
            cmd.Parameters.AddWithValue("@DischargeDate_V", DischargeDate);
            cmd.Parameters.AddWithValue("@DischargeTime_V", DischargeDate);
            cmd.Parameters.AddWithValue("@Remarks_V", Remarks);
            cmd.Parameters.AddWithValue("@UserId_V", BusinessLayer.UserId_Static);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public int SP_IPD_Update_Status_Discharge()
        {
            int Result = 0;
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPD_Update_Status_Discharge";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_V", IpdId);
            cmd.Connection = objBL.objCon; ;
            Result = cmd.ExecuteNonQuery();
            return Result;
        }

        public DataSet SP_IPDCertificateDischarge_FillGrid()
        {
            objBL.Connect();
            DataSet ds = new DataSet();
            cmd = new MySqlCommand();
            cmd.CommandText = "SP_IPDCertificateDischarge_FillGrid";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IpdId_V", IpdId);
            cmd.Parameters.AddWithValue("@PatientId_V", PatientId);
            cmd.Parameters.AddWithValue("@Type_V", TypeCD);
            cmd.Connection = objBL.objCon; ;
            objDA = new MySqlDataAdapter(cmd);
            objDA.Fill(ds);
            objBL.objCon.Close();
            return ds;
        }
    }
}
