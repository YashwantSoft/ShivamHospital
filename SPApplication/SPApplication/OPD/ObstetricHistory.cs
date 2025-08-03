using BusinessLayerUtility;
using SPApplication.Master;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SPApplication.OPD
{
    public partial class ObstetricHistory : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int ObstetricHistoryId = 0, OpdId = 0, SrNo = 1, Result = 0;
        private static int DataGridIndex;

        public ObstetricHistory()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_OBSTESTRICHISTORY);
            btnAddGrid.BackColor = objDL.GetBackgroundColor();
            btnAddGrid.ForeColor = objDL.GetForeColor();
            btnClearGrid.BackColor = objDL.GetBackgroundColor();
            btnClearGrid.ForeColor = objDL.GetForeColor();
        }

        private void ObstetricHistory_Load(object sender, EventArgs e)
        {
            ClearAll();
            FillGrid();
        }

        int TableIdBaby = 0;
        bool TempFlagSet = false;

        private void FillGrid()
        {
            TempFlag = 0; TempFlagSet = false;
            OpdId = objQL.OPDId;
            if (OpdId == 0)
                objQL.SearchFlag = false;
            else
                objQL.SearchFlag = true;

            DataSet ds = new DataSet();
            objQL.OPDId = OpdId;
            ds = objQL.SP_obstetrichistory_Select();

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Id"].ToString())))
                    ObstetricHistoryId = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString())))
                    cmbMaritalStatus.Text = Convert.ToString(ds.Tables[0].Rows[0]["MaritalStatus"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString())))
                    txtYearsBack.Text = Convert.ToString(ds.Tables[0].Rows[0]["YearsBack"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString())))
                    txtAbortion.Text = Convert.ToString(ds.Tables[0].Rows[0]["Abortion"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString())))
                    txtLD.Text = Convert.ToString(ds.Tables[0].Rows[0]["LD"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString())))
                    txtTubeckomy.Text = Convert.ToString(ds.Tables[0].Rows[0]["Tubeckomy"].ToString());
                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["TempFlag"].ToString())))
                    TempFlag = Convert.ToInt32(ds.Tables[0].Rows[0]["TempFlag"].ToString());

                if (TempFlag == 1)
                    TempFlagSet = true;
                else
                    TempFlagSet = false;

                if (ObstetricHistoryId == 0)
                    objQL.SearchFlag = false;
                else
                    objQL.SearchFlag = true;

                DataSet dsBaby = new DataSet();
                objQL.ObstetricHistoryId = ObstetricHistoryId;
                dsBaby = objQL.SP_ObstetricHistoryBaby_Select();

                dgvBaby.Rows.Clear();
                if (dsBaby.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsBaby.Tables[0].Rows.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dsBaby.Tables[0].Rows[i]["Id"].ToString())))
                            TableIdBaby = Convert.ToInt32(dsBaby.Tables[0].Rows[i]["Id"].ToString());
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
                        dgvBaby.Rows[DataGridIndex].Cells[4].Value = "Delete";
                        dgvBaby.Rows[DataGridIndex].Cells[5].Value = TableIdBaby;
                        DataGridIndex++;
                    }
                    ClearGridItem();
                    SetSrNo();
                }
            }
        }

        private void btnAddAbortion_Click(object sender, EventArgs e)
        {
            MenstrualHistoryMaster objForm = new MenstrualHistoryMaster();
            objForm.ShowDialog(this);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnAddGrid_Click(object sender, EventArgs e)
        {
            AddGrid();
        }

        private bool ValidationGrid()
        {
            objEP.Clear();
            if (cmbMaritalStatus.SelectedIndex == -1)
            {
                cmbMaritalStatus.Focus();
                objEP.SetError(cmbMaritalStatus, "Select Marital Status");
                return true;
            }
            else if (txtYearsBack.Text == "")
            {
                txtYearsBack.Focus();
                objEP.SetError(txtYearsBack, "Enter Years Back");
                return true;
            }
            else if (cmbDelivery.SelectedIndex == -1)
            {
                cmbDelivery.Focus();
                objEP.SetError(cmbDelivery, "Select Delivery");
                return true;
            }
            else if (cmbBaby.SelectedIndex == -1)
            {
                cmbBaby.Focus();
                objEP.SetError(cmbBaby, "Select Baby");
                return true;
            }
            else if (txtAge.Text == "")
            {
                txtAge.Focus();
                objEP.SetError(txtAge, "Enter Age");
                return true;
            }
            else
                return false;
        }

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

        private void ClearGridItem()
        {
            cmbDelivery.SelectedIndex = -1;
            cmbBaby.SelectedIndex = -1;
            txtAge.Text = "";
        }

        private void AddGrid()
        {
            if (!ValidationGrid())
            {
                if (dgvBaby.Rows.Count > 0)
                    DataGridIndex = dgvBaby.Rows.Count;
                else
                    DataGridIndex = 0;

                dgvBaby.Rows.Add();
                dgvBaby.Rows[DataGridIndex].Cells[1].Value = cmbDelivery.Text.ToString();
                dgvBaby.Rows[DataGridIndex].Cells[2].Value = cmbBaby.Text.ToString();
                dgvBaby.Rows[DataGridIndex].Cells[3].Value = txtAge.Text.ToString();
                dgvBaby.Rows[DataGridIndex].Cells[4].Value = "Delete";
                dgvBaby.Rows[DataGridIndex].Cells[5].Value = ObstetricHistoryId;
                DataGridIndex++;
                ClearGridItem();
                SetSrNo();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void dgvBaby_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBaby.CurrentCell.ColumnIndex == 4)
            {
                DialogResult dr;
                dr = objRL.ReturnDialogResult_Delete();
                if (dr == DialogResult.Yes)
                {
                    dgvBaby.Rows.RemoveAt(e.RowIndex);
                    SetSrNo();
                }
            }
        }

        private void ClearAll()
        {
            SrNo = 1;
            ObstetricHistoryId = 0;
            objEP.Clear();
            DataGridIndex = 0;
            cmbMaritalStatus.SelectedIndex = -1;
            txtYearsBack.Text = "";
            cmbDelivery.SelectedIndex = -1;
            cmbBaby.SelectedIndex = -1;
            txtAge.Text = "";
            txtAbortion.Text = "";
            txtLD.Text = "";
            txtTubeckomy.Text = "";
            dgvBaby.Rows.Clear();
        }

        private void btnClearGrid_Click(object sender, EventArgs e)
        {
            cmbDelivery.SelectedIndex = -1;
            cmbBaby.SelectedIndex = -1;
            txtAge.Text = "";
            cmbDelivery.Focus();
        }

        int TableID = 0;
        private void SaveDB()
        {
            if (TableID != 0)
            {
                //objBL.Query= "update obstetrichistory set OpdId="""
            }
        }

        private bool Validation()
        {
            objEP.Clear();
            objEP.Clear();
            if (cmbMaritalStatus.SelectedIndex == -1)
            {
                cmbMaritalStatus.Focus();
                objEP.SetError(cmbMaritalStatus, "Select Marital Status");
                return true;
            }
            else if (txtYearsBack.Text == "")
            {
                txtYearsBack.Focus();
                objEP.SetError(txtYearsBack, "Enter Years Back");
                return true;
            }
            else
                return false;
        }

        int Age = 0, TempFlag = 0;
        string Delivery = string.Empty;
        string Baby = string.Empty;
        bool Temp = false;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                objQL.ObstetricHistoryId = ObstetricHistoryId;
                objQL.OPDId = OpdId;
                objQL.MaritalStatus = cmbMaritalStatus.Text;
                objQL.YearsBack = Convert.ToInt32(txtYearsBack.Text);
                objQL.Abortion = txtAbortion.Text;
                objQL.LD = txtLD.Text;
                objQL.Tubectomy = txtTubeckomy.Text;
               

                if (TempFlagSet || OpdId != 0)
                    objQL.TempFlag = 1;
                else
                    objQL.TempFlag = 0;

                Result = objQL.SP_ObstetricHistory_Insert_Update_Delete();

                if (Result > 0)
                {
                    if (ObstetricHistoryId == 0)
                    {
                        ObstetricHistoryId = objRL.ReturnMaxID_Fix("ObstetricHistory");
                        TableID = ObstetricHistoryId;
                    }
                    else
                    {
                        //ObstetricHistoryId = TableID;
                        objQL.OPDId = OpdId;
                        objQL.ObstetricHistoryId = ObstetricHistoryId;
                        objQL.SP_ObstetricHistoryBaby_Delete();
                    }

                    for (int i = 0; i < dgvBaby.Rows.Count; i++)
                    {
                        Delivery = string.Empty; Baby = string.Empty; Age = 0;

                        if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmDelivery"].Value)))
                            Delivery = Convert.ToString(dgvBaby.Rows[i].Cells["clmDelivery"].Value.ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmBaby"].Value)))
                            Baby = Convert.ToString(dgvBaby.Rows[i].Cells["clmBaby"].Value.ToString());
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvBaby.Rows[i].Cells["clmAge"].Value)))
                            Age = Convert.ToInt32(dgvBaby.Rows[i].Cells["clmAge"].Value.ToString());

                        if (TempFlagSet || OpdId != 0)
                            objQL.TempFlag = 1;
                        else
                            objQL.TempFlag = 0;

                        objQL.OPDId = OpdId;
                        objQL.ObstetricHistoryId = ObstetricHistoryId;
                        objQL.Delivery = Delivery;
                        objQL.Baby = Baby;
                        objQL.Age = Age;
                        objQL.SP_ObstetricHistoryBaby_Insert_Update_Delete();
                    }
                    objRL.ShowMessage(7, 1);
                }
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr = objRL.Delete_Record_Show_Message();
            if (dr == System.Windows.Forms.DialogResult.Yes)
            {
                if (ObstetricHistoryId != 0)
                {
                    objQL.ObstetricHistoryId = ObstetricHistoryId;
                    objQL.SP_ObstetricHistory_ObstetricHistoryBaby_Delete();
                    objRL.ShowMessage(9, 1);
                }
            }
        }
    }
}
