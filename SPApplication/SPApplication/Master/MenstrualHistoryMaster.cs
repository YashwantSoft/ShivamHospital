using BusinessLayerUtility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SPApplication.Master
{
    public partial class MenstrualHistoryMaster : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();

        bool FlagDelete = false; bool FlagExist = false; bool SearchFlag = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0, Result = 0;
        string SearchBy = string.Empty;

        public MenstrualHistoryMaster()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_MENSTRUALHISTORYMASTER);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void MenstrualHistoryMaster_Load(object sender, EventArgs e)
        {
            ClearAll();
            FillGrid();
            txtSearchMenstrualHistory.Focus();
        }

        protected bool Validation()
        {
            objEP.Clear();

            if (txtMenstrualHistory.Text == "")
            {
                txtMenstrualHistory.Focus();
                objEP.SetError(txtMenstrualHistory, "Enter Menstrual History");
                return true;
            }
            else
                return false;
        }

        protected bool CheckExist()
        {
            DataSet ds = new DataSet();
            objQL.TableId = TableID;
            objQL.MenstrualHistory = txtMenstrualHistory.Text;
            ds = objQL.SP_MenstrualHistoryMaster_CheckExist();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        protected void SaveDB()
        {
            if (!Validation())
            {
                FlagExist = false;
                objQL.TableId = TableID;
                objQL.MenstrualHistory = txtMenstrualHistory.Text;
               

                if (FlagDelete)
                {
                    FlagExist = false;
                    objQL.DeleteFlag = 1;
                }
                else
                {
                    if (CheckExist())
                    {
                        FlagExist = true;
                        objQL.DeleteFlag = 0;
                    }
                }

                if (FlagExist)
                {
                    objRL.ShowMessage(12, 4);
                    return;
                }
                else
                {
                    Result = objQL.SP_MenstrualHistoryMaster_Insert_Update_Delete();
                    if (Result > 0)
                    {
                        if (!FlagDelete)
                            objRL.ShowMessage(7, 1);
                        else
                            objRL.ShowMessage(9, 1);

                        if (objRL.DCFlagClick)
                        {
                            objRL.SetStringDoubleClick = txtMenstrualHistory.Text;
                            this.Dispose();
                        }
                        else
                        {
                            FillGrid();
                            ClearAll();
                        }
                    }
                }
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        protected void FillGrid()
        {
            lblTotalCount.Text = "";
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,Treatment from TreatmentDC where CancelTag=0";
            //ds = objBL.ReturnDataSet();

            objQL.SearchFlag = SearchFlag;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSearchMenstrualHistory.Text)))
                objQL.SearchText = txtSearchMenstrualHistory.Text;

            ds = objQL.SP_MenstrualHistoryMaster_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total-" + ds.Tables[0].Rows.Count.ToString();
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 500;
            }
        }
        protected void ClearAll()
        {
            TableID = 0;
            objEP.Clear();
            FlagDelete = false;
            btnDelete.Enabled = false;
            txtMenstrualHistory.Text = "";
            txtMenstrualHistory.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            FlagDelete = false;
            SaveDB();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = objRL.Delete_Record_Show_Message();

            if (dr == DialogResult.Yes)
            {
                FlagDelete = true;
                SaveDB();
                objRL.ShowMessage(9, 1);
            }
            else
                ClearAll();
        }

        private void txtSearchMenstrualHistory_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSearchMenstrualHistory.Text != "")
                SearchFlag = true;
            else
                SearchFlag = false;

            FillGrid();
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
                    TableID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    txtMenstrualHistory.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

                    if (objRL.DCFlagClick)
                    {
                        objRL.SetStringDoubleClick = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                        this.Dispose();
                    }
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
    }
}
