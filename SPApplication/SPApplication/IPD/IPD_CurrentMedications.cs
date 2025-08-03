using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;
using MySql.Data.MySqlClient;

namespace SEApplication
{
    public partial class IPD_CurrentMedications : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        bool SaveUpdateFlagMedicine = false, SaveUpdateFlagSubstance = false;
        int IpdId = 0, Result = 0;

        public IPD_CurrentMedications()
        {
            InitializeComponent();
            objDL.SetDesign3Buttons(this, lblHeader, btnSave, btnClear, btnExit, BusinessResources.LBL_HEADER_CURRENTMEDICATIONS);
            IpdId = objQL.IpdId;
        }

        private void CurrentMedications_Load(object sender, EventArgs e)
        {
            Fill_Data();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        protected void Fill_Data()
        {
            DataSet dsCM = new DataSet();
            //objBL.Query = "select ID,PatientId,NameOfDrug,Dose,HowManyTimesPerDay,Since,UserId from CurrentMedications where PatientId=" + objQL.PatientId + " and CancelTag=0";
            //dsCM = objBL.ReturnDataSet();
            objQL.IpdId = Convert.ToInt32(IpdId);
            dsCM = objQL.SP_IPD_CurrentMedications_Select();
            if (dsCM.Tables[0].Rows.Count > 0)
            {
                SaveUpdateFlagMedicine = true;
                for (int i = 0; i < dsCM.Tables[0].Rows.Count; i++)
                {
                    dgvCurrentMedication.Rows.Add();
                    dgvCurrentMedication.Rows[i].Cells["clmNameofDrug"].Value = dsCM.Tables[0].Rows[i]["NameOfDrug"].ToString();
                    dgvCurrentMedication.Rows[i].Cells["clmDose"].Value = dsCM.Tables[0].Rows[i]["Dose"].ToString();
                    dgvCurrentMedication.Rows[i].Cells["clmHowManyTimesPerDay"].Value = dsCM.Tables[0].Rows[i]["HowManyTimesPerDay"].ToString();
                    dgvCurrentMedication.Rows[i].Cells["clmSince"].Value = dsCM.Tables[0].Rows[i]["Since"].ToString();
                }
            }
            else
                SaveUpdateFlagMedicine = false;

            DataSet dsSubstance = new DataSet();
            //objBL.Query = "select ID,PatientId,DrugCategory,HowMuch,HowManyYears,WhenDidYouLastUse,UserId from Substance where PatientId=" + objQL.PatientId + " and CancelTag=0";
            //dsSubstance = objBL.ReturnDataSet();
            objQL.IpdId = Convert.ToInt32(IpdId);
            dsSubstance = objQL.SP_IPD_Substance_Select();
            if (dsSubstance.Tables[0].Rows.Count > 0)
            {
                SaveUpdateFlagSubstance = true;
                for (int i = 0; i < dsSubstance.Tables[0].Rows.Count; i++)
                {
                    dgvSubstance.Rows.Add();
                    dgvSubstance.Rows[i].Cells["clmDrugCategory"].Value = dsSubstance.Tables[0].Rows[i]["DrugCategory"].ToString();
                    dgvSubstance.Rows[i].Cells["clmHowOftenDidYouUseThis"].Value = dsSubstance.Tables[0].Rows[i]["HowMuch"].ToString();
                    dgvSubstance.Rows[i].Cells["clmHowManyYearsDidYouUseThis"].Value = dsSubstance.Tables[0].Rows[i]["HowManyYears"].ToString();
                    dgvSubstance.Rows[i].Cells["clmWhenDidYouLastUseThis"].Value = dsSubstance.Tables[0].Rows[i]["WhenDidYouLastUse"].ToString();
                }
            }
            else
                SaveUpdateFlagSubstance = false;

            SrNo_CurrentMedication();
            SrNo_Substance();
        }

        string NameOfDrug_I = string.Empty, Dose_I = string.Empty, HowManyTimesPerDay_I = string.Empty, Since_I = string.Empty;
        string DrugCategory_I = string.Empty, HowMuch_I = string.Empty, HowManyYears_I = string.Empty, WhenDidYouLastUse_I = string.Empty;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveUpdateFlagMedicine)
            {
                //objBL.Query = "delete from CurrentMedications where PatientId=" + objQL.PatientId + " and CancelTag=0";
                //objBL.Function_ExecuteNonQuery();
                objQL.IpdId = Convert.ToInt32(IpdId);
                Result = objQL.SP_IPD_CurrentMedications_Delete();
            }

            if (SaveUpdateFlagSubstance)
            {
                //objBL.Query = "delete from Substance where PatientId=" + objQL.PatientId + " and CancelTag=0";
                //objBL.Function_ExecuteNonQuery();

                objQL.IpdId = Convert.ToInt32(IpdId);
                Result = objQL.SP_IPD_Substance_Delete();
            }

            if (dgvCurrentMedication.Rows.Count > 0)
            {
                for (int i = 0; i < dgvCurrentMedication.Rows.Count; i++)
                {
                    NameOfDrug_I = string.Empty; Dose_I = string.Empty; HowManyTimesPerDay_I = string.Empty; Since_I = string.Empty;

                    if (dgvCurrentMedication.Rows[i].Cells["clmNameofDrug"].Value != null && dgvCurrentMedication.Rows[i].Cells["clmDose"].Value != null && dgvCurrentMedication.Rows[i].Cells["clmHowManyTimesPerDay"].Value != null && dgvCurrentMedication.Rows[i].Cells["clmSince"].Value != null)
                    {
                        NameOfDrug_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmNameofDrug"].Value));
                        Dose_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmDose"].Value));
                        HowManyTimesPerDay_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmHowManyTimesPerDay"].Value));
                        Since_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmSince"].Value));

                        objQL.IpdId = Convert.ToInt32(IpdId);
                        objQL.NameOfDrug = NameOfDrug_I;
                        objQL.Dose = Dose_I;
                        objQL.HowManyTimesPerDay = HowManyTimesPerDay_I;
                        objQL.Since = Since_I;
                       
                        Result = objQL.SP_IPD_CurrentMedications_Save();

                        //objBL.Query = "insert into CurrentMedications(PatientId,NameOfDrug,Dose,HowManyTimesPerDay,Since,UserId) values(" + objQL.PatientId + ",'" + dgvCurrentMedication.Rows[i].Cells[1].Value.ToString() + "','" + dgvCurrentMedication.Rows[i].Cells[2].Value.ToString() + "','" + dgvCurrentMedication.Rows[i].Cells[3].Value.ToString() + "','" + dgvCurrentMedication.Rows[i].Cells[4].Value.ToString() + "', " + BusinessLayer.UserId_Static + ")";
                        //objBL.Function_ExecuteNonQuery();
                    }
                }
            }

            
            if (dgvSubstance.Rows.Count > 0)
            {
                for (int i = 0; i < dgvSubstance.Rows.Count; i++)
                {
                    if (dgvSubstance.Rows[i].Cells["clmDrugCategory"].Value != null && dgvSubstance.Rows[i].Cells["clmHowOftenDidYouUseThis"].Value != null && dgvSubstance.Rows[i].Cells["clmHowManyYearsDidYouUseThis"].Value != null && dgvSubstance.Rows[i].Cells["clmWhenDidYouLastUseThis"].Value != null)
                    {
                        DrugCategory_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmDrugCategory"].Value));
                        HowMuch_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmHowOftenDidYouUseThis"].Value));
                        HowManyYears_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmHowManyYearsDidYouUseThis"].Value));
                        WhenDidYouLastUse_I = objRL.CheckNullReturnString(Convert.ToString(dgvCurrentMedication.Rows[i].Cells["clmWhenDidYouLastUseThis"].Value));

                        objQL.IpdId = Convert.ToInt32(IpdId);
                        objQL.DrugCategory = DrugCategory_I;
                        objQL.HowMuch = HowMuch_I;
                        objQL.HowManyYears = HowManyYears_I;
                        objQL.WhenDidYouLastUse = WhenDidYouLastUse_I;
                       
                        Result = objQL.SP_IPD_Substance_Save();

                        //objBL.Query = "insert into Substance(PatientId,DrugCategory,HowMuch,HowManyYears,WhenDidYouLastUse,UserId) values(" + objQL.PatientId + ",'" + dgvSubstance.Rows[i].Cells[1].Value.ToString() + "','" + dgvSubstance.Rows[i].Cells[2].Value.ToString() + "','" + dgvSubstance.Rows[i].Cells[3].Value.ToString() + "','" + dgvSubstance.Rows[i].Cells[4].Value.ToString() + "', " + BusinessLayer.UserId_Static + ")";
                        //objBL.Function_ExecuteNonQuery();
                    }
                }
            }
            objRL.ShowMessage(7, 1);
            this.Hide();
            //GeneralExamination objForm = new GeneralExamination();
            //objForm.ShowDialog(this);
        }

        protected void SrNo_CurrentMedication()
        {
            if (dgvCurrentMedication.Rows.Count > 0)
            {
                int SrNo = 1;

                for (int i = 0; i < dgvCurrentMedication.Rows.Count; i++)
                {
                    if (dgvCurrentMedication.Rows[i].Cells[1].Value != null && dgvCurrentMedication.Rows[i].Cells[2].Value != null && dgvCurrentMedication.Rows[i].Cells[3].Value != null && dgvCurrentMedication.Rows[i].Cells[4].Value != null)
                    {
                        dgvCurrentMedication.Rows[i].Cells[0].Value = SrNo.ToString();
                        SrNo++;
                    }
                }
            }
        }

        protected void SrNo_Substance()
        {
            if (dgvSubstance.Rows.Count > 0)
            {
                int SrNo = 1;

                for (int i = 0; i < dgvSubstance.Rows.Count; i++)
                {
                    if (dgvSubstance.Rows[i].Cells[1].Value != null && dgvSubstance.Rows[i].Cells[2].Value != null && dgvSubstance.Rows[i].Cells[3].Value != null && dgvSubstance.Rows[i].Cells[4].Value != null)
                    {
                        dgvSubstance.Rows[i].Cells[0].Value = SrNo.ToString();
                        SrNo++;
                    }
                }
            }
        }

        private void dgvCurrentMedication_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            SrNo_CurrentMedication();
        }

        private void dgvSubstance_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            SrNo_Substance();
        }

        public AutoCompleteStringCollection HowManyTimesPerDayCaption()
        {
            AutoCompleteStringCollection asc = new AutoCompleteStringCollection();
            try
            {
                MySqlDataReader dr;
                dr = objQL.SP_HowManyTimesPerDayMaster_Select(); //cmd.ExecuteReader();
                if ((dr != null) && (dr.HasRows))
                    while (dr.Read())
                        asc.Add(dr.GetValue(0).ToString());
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return asc;
        }

        public AutoCompleteStringCollection FillMedicine_AutoComplete()
        {
            AutoCompleteStringCollection asc = new AutoCompleteStringCollection();
            try
            {
                //objBL.Connect();
                //OleDbDataReader dr;
                //OleDbCommand cmd;
                //string Query = "Select Distinct MedicineName from Medicine";// where MedicineName like '%"+ss+"%'";
                //cmd = new OleDbCommand(Query, objBL.objCon);
                //objBL.objCon.Open();
                //dr = cmd.ExecuteReader();
                //if ((dr != null) && (dr.HasRows))
                //    while (dr.Read())
                //        asc.Add(dr.GetValue(0).ToString());
                //dr.Close();
                //cmd.Dispose();
                //objBL.objCon.Close();

                objBL.Connect();
                MySqlDataReader dr;
                dr = objQL.SP_MedicineMaster_SelectAll();
                 
                if ((dr != null) && (dr.HasRows))
                    while (dr.Read())
                        asc.Add(dr.GetValue(0).ToString());
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return asc;
        }

        private void dgvCurrentMedication_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvCurrentMedication.CurrentCell.ColumnIndex == 1)
            {
                TextBox prodCode = e.Control as TextBox;
                if (prodCode != null)
                {
                    prodCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    prodCode.AutoCompleteCustomSource = FillMedicine_AutoComplete();
                    prodCode.AutoCompleteSource = AutoCompleteSource.CustomSource;

                }
            }
            if (dgvCurrentMedication.CurrentCell.ColumnIndex == 3)
            {
                TextBox prodCode = e.Control as TextBox;
                if (prodCode != null)
                {
                    prodCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    prodCode.AutoCompleteCustomSource = HowManyTimesPerDayCaption();
                    prodCode.AutoCompleteSource = AutoCompleteSource.CustomSource;
                }
            }
        }

        public AutoCompleteStringCollection DrugCategoryCaption_AutoComplete()
        {
            AutoCompleteStringCollection asc = new AutoCompleteStringCollection();
            try
            {
                //objBL.Connect();
                //OleDbDataReader dr;
                //OleDbCommand cmd;
                //string Query = "Select Distinct DrugCategoryCaption from DrugCategory";// where MedicineName like '%"+ss+"%'";
                //cmd = new OleDbCommand(Query, objBL.objCon);
                //objBL.objCon.Open();
                //dr = cmd.ExecuteReader();
                //if ((dr != null) && (dr.HasRows))
                //    while (dr.Read())
                //        asc.Add(dr.GetValue(0).ToString());
                //dr.Close();
                //cmd.Dispose();
                //objBL.objCon.Close();

                objBL.Connect();
                MySqlDataReader dr;

               
                dr = objQL.SP_DrugCategoryMaster_SelectAll(); // cmd.ExecuteReader();
                if ((dr != null) && (dr.HasRows))
                    while (dr.Read())
                        asc.Add(dr.GetValue(0).ToString());
                dr.Close();
                
                objBL.objCon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return asc;
        }

        private void dgvCurrentMedication_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            SrNo_CurrentMedication();
        }

        private void dgvCurrentMedication_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            SrNo_CurrentMedication();
        }

        private void dgvSubstance_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SrNo_Substance();
        }

        private void dgvSubstance_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            SrNo_Substance();
        }

        private void dgvSubstance_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            SrNo_Substance();
        }

        private void dgvSubstance_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvSubstance.CurrentCell.ColumnIndex == 1)
            {
                TextBox prodCode = e.Control as TextBox;
                if (prodCode != null)
                {
                    prodCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    prodCode.AutoCompleteCustomSource = DrugCategoryCaption_AutoComplete();
                    prodCode.AutoCompleteSource = AutoCompleteSource.CustomSource;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }
    }
}
