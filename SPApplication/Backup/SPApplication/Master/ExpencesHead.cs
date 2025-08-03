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
    public partial class ExpencesHead : Form
    {
        public ExpencesHead()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();


        int TableId = 0; bool DeleteFlag = false;

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        protected void ClearAll()
        {
            TableId = 0;
            objEP.Clear();
            DeleteFlag = false;
            txtExpencesHead.Text = "";
            txtExpencesHead.Select();
        }

        protected bool Validation()
        {
            if (txtExpencesHead.Text == "")
            {
                objEP.SetError(txtExpencesHead, "Insert Expences Head");
                return true;
            }
            else
                return false;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Validation() == false)
            {
                SaveDB();
                objRL.ShowMessage(7, 1);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (Validation() == false)
            {
                DeleteFlag = true;
                SaveDB();
                objRL.ShowMessage(9, 1);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        protected void SaveDB()
        {
            objBL.Query = "";

            if (DeleteFlag == false)
            {
                if (TableId != 0)
                    objBL.Query = "update ExpencesHead set ExpencesHeadMain='" + txtExpencesHead.Text + "' where ID=" + TableId + "";
                else
                    objBL.Query = "insert into ExpencesHead(ExpencesHeadMain) values ('" + txtExpencesHead.Text + "')";
            }
            else
                objBL.Query = "delete from ExpencesHead where ID= " + TableId + "";

            objBL.Function_ExecuteNonQuery();
            FillGrid();
            ClearAll();
        }

        protected void FillGrid()
        {
            objBL.Query = "";
            objBL.Query = "select ID,ExpencesHeadMain from ExpencesHead where CancelTag=0";

            DataSet ds = new DataSet();
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 400;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                ClearAll();
                TableId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                txtExpencesHead.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
            catch (Exception ex1)
            {
                objRL.ErrorMessge(ex1.ToString());
            }
        }

        private void ExpencesHead_Load(object sender, EventArgs e)
        {
            FillGrid();
        }
    }
}
