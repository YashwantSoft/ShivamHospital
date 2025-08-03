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
    public partial class ProcedureMaster : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();

        bool FlagDelete = false; bool FlagExist = false; bool SearchFlag = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0, Result = 0;
        string SearchBy = string.Empty;

        public ProcedureMaster()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_PROCEDUREMASTER);

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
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

        protected void ClearAll()
        {
            TableID = 0;
            objEP.Clear();
            FlagDelete = false;
            btnDelete.Enabled = false;
            txtProcedure.Text = "";
            txtSearch.Focus();
        }

        protected void FillGrid()
        {
            lblTotalCount.Text = "";
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,Treatment from TreatmentDC where CancelTag=0";
            //ds = objBL.ReturnDataSet();

            objQL.SearchFlag = SearchFlag;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSearch.Text)))
                objQL.SearchText = txtSearch.Text;

            ds = objQL.SP_ProcedureMaster_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total-" + ds.Tables[0].Rows.Count.ToString();
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 500;
            }
        }

        private void ProcedureMaster_Load(object sender, EventArgs e)
        {
            ClearAll();
            FillGrid();
            txtSearch.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSearch.Text != "")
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
                    txtProcedure.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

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

        protected bool CheckExist()
        {
            DataSet ds = new DataSet();
            objQL.TableId = TableID;
            objQL.ProcedureName = txtProcedure.Text;
            ds = objQL.SP_ProcedureMaster_CheckExist();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        protected bool Validation()
        {
            objEP.Clear();

            if (txtProcedure.Text == "")
            {
                txtProcedure.Focus();
                objEP.SetError(txtProcedure, "Enter Procedure");
                return true;
            }
            else
                return false;
        }

        protected void SaveDB()
        {
            if (!Validation())
            {
                FlagExist = false;
                objQL.TableId = TableID;
                objQL.ProcedureName = txtProcedure.Text;
               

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
                    Result = objQL.SP_ProcedureMaster_Insert_Update_Delete();
                    if (Result > 0)
                    {
                        if (!FlagDelete)
                            objRL.ShowMessage(7, 1);
                        else
                            objRL.ShowMessage(9, 1);

                        if (objRL.DCFlagClick)
                        {
                            objRL.SetStringDoubleClick = txtProcedure.Text;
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
    }
}
