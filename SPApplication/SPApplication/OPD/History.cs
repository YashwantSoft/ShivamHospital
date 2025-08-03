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
using Excel = Microsoft.Office.Interop.Excel;

namespace SPApplication.OPD
{
    public partial class History : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int IDCount = 0, OPDId = 0, TotalVisit = 0, AFlag = 0;
        int RowCount_Grid = 0, CurrentRowIndex = 0;
        int dgvCount = 0; int VisitId = 0; int RowCount = 0;

        string ExaminationConcat = string.Empty;
        string TreatmentConcat = string.Empty;
        string PrescriptionConcat = string.Empty;

        DateTime VisitDateTime;

        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        public History()
        {
            InitializeComponent();
            objDL.SetLabelDesign(lblHeader, BusinessResources.LBL_HEADER_PATIENTHISTORY);
            objDL.SetButtonDesign(btnReport, BusinessResources.BTN_REPORT);
            objDL.SetButtonDesign(btnExit, BusinessResources.BTN_EXIT);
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

        private void ClearAll()
        {
            dataGridView1.Rows.Clear();
            Complaints_View = string.Empty;
            MenstrualHistory_View = string.Empty;
            PhysicalExamination_View = string.Empty;
            Weight_View = string.Empty;
            BP_View = string.Empty;
            Pulse_View = string.Empty;
            GE_View = string.Empty;
            RespRate_View = string.Empty;
            Temperature_View = string.Empty;
            SPO2_View = string.Empty;
            CVS_View = string.Empty;
            PA_View = string.Empty;
            Uterus_View = string.Empty;
            PSPV_View = string.Empty;
            Diagnosis_View = string.Empty;
            Investigation_View = string.Empty;
            Advice_View = string.Empty;
            Remarks_View = string.Empty;

            SrNo_Text = string.Empty;
            Medicine_Text = string.Empty;
            Schedule_Text = string.Empty;
            Remarks_Text = string.Empty;
            Duration_Text = string.Empty;
            Qty_Text = string.Empty;
        }

        string Complaints_View = string.Empty;
        string MenstrualHistory_View = string.Empty;
        string PhysicalExamination_View = string.Empty;
        string Weight_View = string.Empty;
        string BP_View = string.Empty;
        string Pulse_View = string.Empty;
        string GE_View = string.Empty;
        string RespRate_View = string.Empty;
        string Temperature_View = string.Empty;
        string SPO2_View = string.Empty;
        string CVS_View = string.Empty;
        string PA_View = string.Empty;
        string Uterus_View = string.Empty;
        string PSPV_View = string.Empty;
        string Diagnosis_View = string.Empty;
        string Investigation_View = string.Empty;
        string Advice_View = string.Empty;
        string Remarks_View = string.Empty;

        string SrNo_Text = string.Empty;
        string Medicine_Text = string.Empty;
        string Schedule_Text = string.Empty;
        string Remarks_Text = string.Empty;
        string Duration_Text = string.Empty;
        string Qty_Text = string.Empty;

        private void ClearForLoop()
        {
            MenstrualHistory_View = string.Empty;
            PhysicalExamination_View = string.Empty;
            Weight_View = string.Empty;
            BP_View = string.Empty;
            Pulse_View = string.Empty;
            GE_View = string.Empty;
            RespRate_View = string.Empty;
            Temperature_View = string.Empty;
            SPO2_View = string.Empty;
            CVS_View = string.Empty;
            PA_View = string.Empty;
            Uterus_View = string.Empty;
            PSPV_View = string.Empty;
            Diagnosis_View = string.Empty;
            Investigation_View = string.Empty;
            Advice_View = string.Empty;
            Remarks_View = string.Empty;
            ExaminationConcat = string.Empty;
            TreatmentConcat = string.Empty;
            PrescriptionConcat = string.Empty;
        }

        int OPDIDObstestric = 0, OPDIDObstestricBaby = 0;
        static int DataGridIndex;

        int Age = 0;
        string Delivery = string.Empty;
        string Baby = string.Empty;
     
        private void Get_Patient_History()
        {
            ClearAll();
            DataSet dsHistory = new DataSet();
            objQL.PatientId = objRL.PatientId;
            dsHistory = objQL.SP_OPD_ObstetricHistory_PreviousHistory();
            if (dsHistory.Tables[0].Rows.Count > 0)
            {
                if (objRL.CheckNullReturnString(Convert.ToString(dsHistory.Tables[0].Rows[0]["OPD ID"])) != "")
                    OPDIDObstestric = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(dsHistory.Tables[0].Rows[0]["OPD ID"])));
                if (objRL.CheckNullReturnString(Convert.ToString(dsHistory.Tables[0].Rows[0]["Previous History"])) != "")
                    txtPreviousHistory.Text = objRL.CheckNullReturnString(Convert.ToString(dsHistory.Tables[0].Rows[0]["Previous History"]));

                DataSet dsObstestric = new DataSet();
                objQL.OPDId = OPDIDObstestric;
                objQL.SearchFlag = true;
                dsObstestric = objQL.SP_obstetrichistory_Select();

                if (dsObstestric.Tables[0].Rows.Count > 0)
                {
                    if (objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["ID"])) != "")
                        OPDIDObstestricBaby = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["ID"])));

                    if (objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["MaritalStatus"])) != "" || objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["YearsBack"])) != "")
                        txtYearsBack.Text = objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["MaritalStatus"])) + objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["YearsBack"]));

                    if (objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["Abortion"])) != "")
                        txtAbortion.Text = objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["Abortion"]));

                    if (objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["LD"])) != "")
                        txtLD.Text = objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["LD"]));

                    if (objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["Tubeckomy"])) != "")
                        txtTubeckomy.Text = objRL.CheckNullReturnString(Convert.ToString(dsObstestric.Tables[0].Rows[0]["Tubeckomy"]));

                    DataSet dsBaby = new DataSet();
                    objQL.SearchFlag = true;
                    objQL.ObstetricHistoryId = OPDIDObstestricBaby;
                    dsBaby = objQL.SP_ObstetricHistoryBaby_Select();
                    dgvBaby.Rows.Clear();
                    DataGridIndex = 0;
                    if (dsBaby.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsBaby.Tables[0].Rows.Count; i++)
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString())))
                                Delivery = Convert.ToString(dsBaby.Tables[0].Rows[i]["Delivery"].ToString());
                            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                                Baby = Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString());
                            if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Baby"].ToString())))
                                Age = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Age"].ToString());

                            dgvBaby.Rows.Add();
                            dgvBaby.Rows[DataGridIndex].Cells[1].Value = Delivery.ToString();
                            dgvBaby.Rows[DataGridIndex].Cells[2].Value = Baby.ToString();
                            dgvBaby.Rows[DataGridIndex].Cells[3].Value = Age.ToString();
                            DataGridIndex++;
                        }
                        SetSrNo();
                    }
                }
            }

            DataSet ds = new DataSet();
            objQL.SearchText = "";
            objQL.SearchFlag = false;
            objQL.PatientId = objRL.PatientId;

            ds = objQL.SP_OPD_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                TotalVisit = ds.Tables[0].Rows.Count;
                lblTotalVisit.Text = "TOTAL VISIT-" + ds.Tables[0].Rows.Count;
                dgvCount = 0;

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    VisitId = 0;
                    ClearForLoop();

                    VisitId = Convert.ToInt32(ds.Tables[0].Rows[i]["OPD ID"].ToString());
                    VisitDateTime = Convert.ToDateTime(ds.Tables[0].Rows[i]["Date"]);

                    Complaints_View = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Complaints"]));

                    //Menstrual History
                    MenstrualHistory_View = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Menstrual History"]));

                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["GA"])) != "")
                        MenstrualHistory_View += "\nGA: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["GA"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["LMP"])) != "")
                    {
                        DateTime LMP = Convert.ToDateTime(ds.Tables[0].Rows[i]["LMP"].ToString());
                        MenstrualHistory_View += "\n LMP: " + LMP.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    }
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["EDD"])) != "")
                    {
                        DateTime EDD = Convert.ToDateTime(ds.Tables[0].Rows[i]["EDD"].ToString());
                        MenstrualHistory_View += "\n EDD: " + EDD.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);
                    }

                    //Physical Examination
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Weight"])) != "")
                        PhysicalExamination_View = "Weight: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Weight"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["BP"])) != "")
                        PhysicalExamination_View += "\n BP: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["BP"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Pulse"])) != "")
                        PhysicalExamination_View += "\n Pulse: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Pulse"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["GE"])) != "")
                        PhysicalExamination_View += "\n GE: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["GE"])) ;
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["RS"])) != "")
                        PhysicalExamination_View += "\n RS: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["RS"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Temperature"])) != "")
                        PhysicalExamination_View += "\n Temperature: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Temperature"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["SPO2"])) != "")
                        PhysicalExamination_View += "\n SPO2: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["SPO2"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["CVS"])) != "")
                        PhysicalExamination_View += "\n CVS: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["CVS"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PA"])) != "")
                        PhysicalExamination_View += "\n PA: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PA"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Uterus"])) != "")
                        PhysicalExamination_View += "\n Uterus: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Uterus"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PS"])) != "")
                        PhysicalExamination_View += "\n PS: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PS"]));
                    if (objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PV"])) != "")
                        PhysicalExamination_View += "\n PV: " + objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["PV"]));

                    Diagnosis_View = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Diagnosis"]));
                    Investigation_View = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Investigation"]));
                    Advice_View = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Advice"]));
                    Remarks_View = objRL.CheckNullReturnString(Convert.ToString(ds.Tables[0].Rows[i]["Remarks"]));

                    DataSet dsPrescription = new DataSet();
                    objQL.OPDId = VisitId;
                    dsPrescription = objQL.SP_OPDMedicine_Select_By_OPDId();

                    if (dsPrescription.Tables[0].Rows.Count > 0)
                    {
                        for (int j = 0; j < dsPrescription.Tables[0].Rows.Count; j++)
                        {
                            Medicine_Text = string.Empty;
                            Schedule_Text = string.Empty;
                            Remarks_Text = string.Empty;
                            Duration_Text = string.Empty;
                            Qty_Text = string.Empty;

                            Medicine_Text = dsPrescription.Tables[0].Rows[j]["MedicineName"].ToString();
                            Schedule_Text = dsPrescription.Tables[0].Rows[j]["DrugSchedule"].ToString();
                            Remarks_Text = dsPrescription.Tables[0].Rows[j]["Remark"].ToString();
                            Duration_Text = dsPrescription.Tables[0].Rows[j]["Duration"].ToString();
                            Qty_Text = dsPrescription.Tables[0].Rows[j]["Qty"].ToString();

                            if (!string.IsNullOrEmpty(Convert.ToString(PrescriptionConcat)))
                                PrescriptionConcat += Medicine_Text + " | " + Schedule_Text + " | " + Remarks_Text + " | " + Duration_Text + " | " + Qty_Text + System.Environment.NewLine;
                            else
                                PrescriptionConcat = Medicine_Text + " | " + Schedule_Text + " | " + Remarks_Text + " | " + Duration_Text + " | " + Qty_Text + System.Environment.NewLine;
                        }
                    }

                    dataGridView1.RowTemplate.Height = 180;
                    dataGridView1.Rows.Add();
                    dataGridView1.Rows[dgvCount].Cells["clmId"].Value = VisitId.ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmVisitDate"].Value = VisitDateTime.ToString("dd/MMM/yyyy");
                    dataGridView1.Rows[dgvCount].Cells["clmComplaints"].Value = Complaints_View.ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmMenstrualHistory"].Value = MenstrualHistory_View .ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmPhysicalExamination"].Value = PhysicalExamination_View.ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmDiagnosis"].Value = Diagnosis_View.ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmInvestigation"].Value = Investigation_View.ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmAdvice"].Value = Advice_View.ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmRemarks"].Value = Remarks_View.ToString();
                    dataGridView1.Rows[dgvCount].Cells["clmMedicine"].Value = PrescriptionConcat.ToString();
                    dgvCount++;

                }
                dataGridView1.DefaultCellStyle.SelectionBackColor = objDL.GetBackgroundColor();
                //dataGridView1.RowHeadersDefaultCellStyle.BackColor = objDL.GetBackgroundColor();
            }
        }

        int SrNo = 1;
        private void SetSrNo()
        {
            SrNo = 1;
            if (dgvBaby.Rows.Count > 0)
            {
                for (int i = 0; i < dgvBaby.Rows.Count; i++)
                {
                    dgvBaby.Rows[i].Cells[0].Value = SrNo.ToString();
                    SrNo++;
                }
            }
        }

    

        private void History_Load(object sender, EventArgs e)
        {
            btnReport.Enabled = false;
            if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
            {
                lblHeader.Text = "VISIT HISTORY OF " + objQL.PatientName.ToString();
                Get_Patient_History();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (IDCount > 0)
            {
                IDCount--;
                Get_Patient_History();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (IDCount < TotalVisit - 1 && TotalVisit > 1)
            {
                IDCount++;
                Get_Patient_History();
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            objQL.OPDId = OPDId;
            OPDReport();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RowCount_Grid = dataGridView1.Rows.Count;
                CurrentRowIndex = dataGridView1.CurrentRow.Index;

                if (RowCount_Grid >= 0 && CurrentRowIndex >= 0)
                {
                    btnReport.Enabled = true;
                    OPDId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    VisitDateTime = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value);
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

        string PDFReport = string.Empty;
        string ConcatAll = string.Empty;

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


        public void OPDReport()
        {
            using (new CursorWait())
            {
                RedundancyLogics.AdmitDate = DateTime.Now.Date;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "OPDReport.xlsx";
                objRL.Form_ReportFileName = "OPDReport-" + RedundancyLogics.OPD_RegistrationNo + "-";
                objRL.Form_DestinationReportFilePath = "\\OPDReport\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                string RegNo = string.Empty;
                string DoctorName = string.Empty;
                string Qualification = string.Empty;

                DataSet dsLogin = new DataSet();
                objQL.TableId = BusinessLayer.UserId_Static;
                dsLogin = objQL.SP_Login_By_Id();

                if (dsLogin.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["FullName"].ToString()))
                        DoctorName = dsLogin.Tables[0].Rows[0]["FullName"].ToString();

                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["RegNo"].ToString()))
                        RegNo = dsLogin.Tables[0].Rows[0]["RegNo"].ToString();

                    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["Qualification"].ToString()))
                        Qualification = dsLogin.Tables[0].Rows[0]["Qualification"].ToString();
                }

                objQL.SP_ClinicInformation_Select_Report();
                myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString();
                myExcelWorksheet.get_Range("A2", misValue).Formula = objQL.ClinicAddress.ToString() + "- " + objQL.ClinicContactNumber.ToString();

                myExcelWorksheet.get_Range("A3", misValue).Formula = "Visit History";
                myExcelWorksheet.get_Range("C4", misValue).Formula = objQL.PatientName;
                myExcelWorksheet.get_Range("C5", misValue).Formula = objQL.Sex;
                myExcelWorksheet.get_Range("C6", misValue).Formula = objQL.MobileNo;

                myExcelWorksheet.get_Range("I4", misValue).Formula = VisitDateTime.ToString("dd/MMM/yyyy");
                myExcelWorksheet.get_Range("I5", misValue).Formula = DoctorName.ToString();
                myExcelWorksheet.get_Range("I6", misValue).Formula = OPDId.ToString();

                RowCount = 8;
                CellFlag = true;

                ConcatAll = string.Empty;
                //Examination
                if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[CurrentRowIndex].Cells[2].Value)))
                {
                    ConcatAll = "Examination \n" + dataGridView1.Rows[CurrentRowIndex].Cells[2].Value.ToString() + "\n \n";
                    //myExcelWorksheet.get_Range("A7", misValue).Formula = "Examination";
                    //Fill_Merge_Cell("A7", "B7", misValue, myExcelWorksheet, "Examination");
                    //Fill_Merge_Cell("A7", "J14", misValue, myExcelWorksheet, "Examination \n" + dataGridView1.Rows[CurrentRowIndex].Cells[2].Value.ToString());
                }

                if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[CurrentRowIndex].Cells[3].Value)))
                {
                    ConcatAll += "Treatment \n" + dataGridView1.Rows[CurrentRowIndex].Cells[3].Value.ToString() + "\n \n";
                    //Fill_Merge_Cell("A18", "B18", misValue, myExcelWorksheet, "Treatment");
                    //myExcelWorksheet.get_Range("A18", misValue).Formula = "Treatment";
                    //Fill_Merge_Cell("A16", "J22", misValue, myExcelWorksheet, "Treatment \n"+ dataGridView1.Rows[CurrentRowIndex].Cells[3].Value.ToString());
                }

                if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[CurrentRowIndex].Cells[4].Value)))
                {
                    ConcatAll += "Prescription \n" + dataGridView1.Rows[CurrentRowIndex].Cells[4].Value.ToString() + "\n \n";
                    //myExcelWorksheet.get_Range("A32", misValue).Formula = "Prescription";
                    //Fill_Merge_Cell("A32", "B32", misValue, myExcelWorksheet, "Prescription");
                    //Fill_Merge_Cell("A23", "J30", misValue, myExcelWorksheet, "Prescription \n" + dataGridView1.Rows[CurrentRowIndex].Cells[4].Value.ToString());
                }

                if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[CurrentRowIndex].Cells[5].Value)))
                {
                    ConcatAll += "Advice / Notes \n" + dataGridView1.Rows[CurrentRowIndex].Cells[5].Value.ToString() + "\n \n";
                    //Fill_Merge_Cell("A42", "B42", misValue, myExcelWorksheet, "Advice / Notes");
                    //myExcelWorksheet.get_Range("A42", misValue).Formula = "Advice / Notes";
                    //Fill_Merge_Cell("A31", "J38", misValue, myExcelWorksheet, "Advice / Notes \n" + dataGridView1.Rows[CurrentRowIndex].Cells[5].Value.ToString());
                }


                Fill_Merge_Cell("A8", "J30", misValue, myExcelWorksheet, ConcatAll);

                //AFlag = 1;
                ////Fill_Merge_Cell("H46", "J46", misValue, myExcelWorksheet, "Signature");
                ////Fill_Merge_Cell("H47", "J47", misValue, myExcelWorksheet, DoctorName.ToString());
                ////Fill_Merge_Cell("H48", "J48", misValue, myExcelWorksheet, Qualification.ToString());
                ////Fill_Merge_Cell("H49", "J49", misValue, myExcelWorksheet, "Reg.No-" + RegNo.ToString());
                //AFlag = 0;

                myExcelWorkbook.Save();
                PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");

                try
                {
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
                catch (Exception ex1)
                {
                    objRL.ShowMessage(27, 4);
                    return;
                }
            }
        }

        bool CellFlag = false;
        protected void Fill_Merge_Cell(string Cell1, string Cell2, object val1, Excel.Worksheet myExcelWorksheet, string SetValue)
        {
            if (!CellFlag)
            {
                Cell1 = Cell1 + RowCount;
                Cell2 = Cell2 + RowCount;
            }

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

            //DrawBorder(AlingRange2);

            if (MH_Value)
            {
                AlingRange2.RowHeight = 60;
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                AlingRange2.WrapText = true;
            }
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

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
