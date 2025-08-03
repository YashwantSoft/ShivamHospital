using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Master
{
    public partial class ChiefComplaint : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        bool FlagDelete = false; bool FlagExist = false; bool SearchFlag = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0, Result = 0;
        string SearchBy = string.Empty;

        public ChiefComplaint()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_CHIEFCOMPLAINTS);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Validation())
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

        protected void SaveDB()
        {
            if (!Validation())
            {
                FlagExist = false;
                objQL.TableId = TableID;
                objQL.ChiefComplaint = txtChiefComplaint.Text;
               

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
                    Result = objQL.SP_ChiefComplaintMaster_Insert_Update_Delete();
                    if (Result > 0)
                    {
                        if (!FlagDelete)
                            objRL.ShowMessage(7, 1);
                        else
                            objRL.ShowMessage(9, 1);

                        if (objRL.DCFlagClick)
                        {
                            objRL.SetStringDoubleClick = txtChiefComplaint.Text;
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

        protected bool Validation()
        {
            objEP.Clear();

            if (txtChiefComplaint.Text == "")
            {
                txtChiefComplaint.Focus();
                objEP.SetError(txtChiefComplaint, "Enter Chief Complaint");
                return true;
            }
            else
                return false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            FlagDelete = false;
            SaveDB();
        }

        protected void ClearAll()
        {
            TableID = 0;
            objEP.Clear();
            FlagDelete = false;
            btnDelete.Enabled = false;
            txtChiefComplaint.Text = "";
            txtChiefComplaint.Focus();
        }

        protected void FillGrid()
        {
            lblTotalCount.Text = "";
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,Treatment from TreatmentDC where CancelTag=0";
            //ds = objBL.ReturnDataSet();

            objQL.SearchFlag = SearchFlag;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSearchChiefComplaint.Text)))
                objQL.SearchText = txtSearchChiefComplaint.Text;

            ds = objQL.SP_ChiefComplaintMaster_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total-" + ds.Tables[0].Rows.Count.ToString();
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 500;
            }
        }

        protected bool CheckExist()
        {
            DataSet ds = new DataSet();
            objQL.TableId = TableID;
            objQL.ChiefComplaint = txtChiefComplaint.Text;
            ds = objQL.SP_ChiefComplaintMaster_CheckExist();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        private void TxtSearchChiefComplaint_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSearchChiefComplaint.Text != "")
                SearchFlag = true;
            else
                SearchFlag = false;

            FillGrid();
        }

        private void ChiefComplaint_Load(object sender, EventArgs e)
        {
            
            ClearAll();
            FillGrid();
            txtSearchChiefComplaint.Focus();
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
                    txtChiefComplaint.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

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

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CurrentRowIndex = 0;
                if (objRL.DCFlagClick)
                {
                    if (dataGridView1.CurrentCell != null)
                    {
                        CurrentRowIndex = dataGridView1.CurrentCell.OwningRow.Index;
                        objRL.SetStringDoubleClick = dataGridView1.Rows[CurrentRowIndex].Cells[1].Value.ToString();
                        this.Dispose();
                    }
                }
            }

            if (e.KeyCode == Keys.Tab)
            {
                SelectNextControl(dataGridView1, true, true, true, true);
                // or Parent.SelectNextControl() if the grid is an only child, etc.
                e.Handled = true;
            }
        }

        private void txtChiefComplaint_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                btnSave.Focus();
        }

        private void txtSearchChiefComplaint_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                dataGridView1.Focus();
        }

        private void ChiefComplaint_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();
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
    }
}
