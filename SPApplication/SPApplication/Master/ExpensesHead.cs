using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication
{
    public partial class ExpensesHead : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        int TableId = 0; bool DeleteFlag = false; bool FlagDelete = false;
        bool SearchExpenses = false;

        public ExpensesHead()
        {
            InitializeComponent();
             objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_EXPENSESHEAD);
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        protected void ClearAll()
        {
            TableId = 0;
            objEP.Clear();
            DeleteFlag = false;
            btnDelete.Enabled = false;
            txtExpensesHead.Text = "";
            txtExpensesHead.Select();
        }

        protected bool Validation()
        {
            if (txtExpensesHead.Text == "")
            {
                objEP.SetError(txtExpensesHead, "Insert Expences Head");
                return true;
            }
            else
                return false;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                FlagDelete = false;
                SaveDB();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                DialogResult dr;
                dr = objRL.Delete_Record_Show_Message(); // MessageBox.Show("Do yo want to delete this record", "Delete Record", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    FlagDelete = true;
                    SaveDB();
                }
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        bool FlagExist = false;

        private bool CheckExist()
        {
            DataSet ds = new DataSet();
            objQL.TableId = TableId;
            objQL.ExpensesHead = txtExpensesHead.Text;
            ds = objQL.SP_ExpensesHead_CheckExist();
            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        int Result = 0;

        protected void SaveDB()
        {
            FlagExist = false;
            objQL.TableId = TableId;
            objQL.ExpensesHead = txtExpensesHead.Text;
           
            objQL.ModifiedUserId = BusinessLayer.UserId_Static;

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
                Result = objQL.SP_ExpensesHead_Insert_Update_Delete();
                if (Result > 0)
                {
                    if (!FlagDelete)
                        objRL.ShowMessage(7, 1);
                    else
                        objRL.ShowMessage(9, 1);

                    if (objRL.DCFlagClick)
                    {
                        objRL.SetStringDoubleClick = txtExpensesHead.Text;
                        this.Dispose();
                    }
                    else
                    {
                        FillGrid();
                        ClearAll();
                    }
                }
            }

            //objBL.Query = "";

            //if (DeleteFlag == false)
            //{
            //    if (TableId != 0)
            //        objBL.Query = "update ExpencesHead set ExpencesHeadMain='" + txtExpencesHead.Text + "' where ID=" + TableId + "";
            //    else
            //        objBL.Query = "insert into ExpencesHead(ExpencesHeadMain) values ('" + txtExpencesHead.Text + "')";
            //}
            //else
            //    objBL.Query = "delete from ExpencesHead where ID= " + TableId + "";

            //objBL.Function_ExecuteNonQuery();
            

            //objBL.Query = "";

            //if (DeleteFlag == false)
            //{
            //    if (TableId != 0)
            //        objBL.Query = "update ExpensesHead set ExpensesHeadMain='" + txtExpensesHead.Text + "' where ID=" + TableId + "";
            //    else
            //        objBL.Query = "insert into ExpensesHead(ExpensesHeadMain) values ('" + txtExpensesHead.Text + "')";
            //}
            //else
            //    objBL.Query = "delete from ExpensesHead where ID= " + TableId + "";

            //objBL.Function_ExecuteNonQuery();
            //FillGrid();
            //ClearAll();
        }

        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            lblTotalCount.Text = "";
            //objBL.Query = "";
            //objBL.Query = "select ID,ExpensesHeadMain from ExpensesHead where CancelTag=0";

            //DataSet ds = new DataSet();
            //ds = objBL.ReturnDataSet();

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    dataGridView1.DataSource = ds.Tables[0];
            //    dataGridView1.Columns[0].Visible = false;
            //    dataGridView1.Columns[1].Width = 400;
            //}

            DataSet ds = new DataSet();
            //ds = objBL.ReturnDataSet();

            if (!SearchExpenses)
                objQL.SearchFlag = false;
            else
            {
                objQL.SearchFlag = true;
                objQL.ExpensesHead = txtSearchExpensesHead.Text;
            }

            ds = objQL.SP_ExpencesHead_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total Count-" + ds.Tables[0].Rows.Count;
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 400;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            lblTotalCount.Text = "";
            txtSearchExpensesHead.Text = "";
            dataGridView1.DataSource = null;
            FillGrid();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                ClearAll();
                btnDelete.Enabled = true;
                TableId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                txtExpensesHead.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

                if (objRL.DCFlagClick)
                {
                    objRL.SetStringDoubleClick = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                    this.Dispose();
                }
            }
            catch (Exception ex1)
            {
                objRL.ErrorMessge(ex1.ToString());
            }
        }

        private void ExpensesHead_Load(object sender, EventArgs e)
        {
            FillGrid();
        }

        

        private void txtSearchExpensesHead_TextChanged(object sender, EventArgs e)
        {
            SearchExpenses = false;
            if (txtSearchExpensesHead.Text != "")
                SearchExpenses = true;
            else
                SearchExpenses = false;

            FillGrid();
        }

        int CurrentRowIndex = 0;
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CurrentRowIndex = 0;
                if (objRL.DCFlagClick)
                {
                    CurrentRowIndex = dataGridView1.CurrentCell.OwningRow.Index;
                    objRL.SetStringDoubleClick = dataGridView1.Rows[CurrentRowIndex].Cells[1].Value.ToString();
                    this.Dispose();
                }
            }

            if (e.KeyCode == Keys.Tab)
            {
                SelectNextControl(dataGridView1, true, true, true, true);
                // or Parent.SelectNextControl() if the grid is an only child, etc.
                e.Handled = true;
            }
        }

        private void txtExpensesHead_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }

        private void txtSearchExpensesHead_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                dataGridView1.Focus();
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
