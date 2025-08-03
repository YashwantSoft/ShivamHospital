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
    public partial class ClinicalDiagnosis : Form
    {
        public ClinicalDiagnosis()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        bool FlagDelete = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0;

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {

                SaveDB();
                FillGrid();
                ClearAll();
                objRL.ShowMessage(7, 1);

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
            if (TableID != 0)
                if (FlagDelete == true)
                    objBL.Query = "update ClinicalDiagnosisMaster set CancelTag=1 where ID=" + TableID + "";
                else
                    objBL.Query = "update ClinicalDiagnosisMaster set ClinicalDiagnosis='" + txtClinicalDiagnosis.Text + "',UserId=" + BusinessLayer.UserId_Static + " where ID=" + TableID + "";
            else
                objBL.Query = "insert into ClinicalDiagnosisMaster(ClinicalDiagnosis,UserId) values('" + txtClinicalDiagnosis.Text + "'," + BusinessLayer.UserId_Static + ")";

            objBL.Function_ExecuteNonQuery();
        }


        protected bool Validation()
        {
            objEP.Clear();

            if (txtClinicalDiagnosis.Text == "")
            {
                txtClinicalDiagnosis.Focus();
                objEP.SetError(txtClinicalDiagnosis, "Enter Investigation");
                return true;
            }
            else
                return false;
        }

        protected void ClearAll()
        {
            TableID = 0;
            objEP.Clear();
            FlagDelete = false;
            btnDelete.Enabled = false;
            txtClinicalDiagnosis.Text = "";
            txtClinicalDiagnosis.Focus();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                DialogResult dr;
                dr = MessageBox.Show("Do yo want to delete this record", "Delete Record", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    FlagDelete = true;

                    SaveDB();
                    ClearAll();
                    FillGrid();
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

        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,ClinicalDiagnosis from ClinicalDiagnosisMaster where CancelTag=0";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 500;
            }
        }

        protected bool CheckExist()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID from ClinicalDiagnosisMaster where CancelTag=0 and ClinicalDiagnosis='" + txtClinicalDiagnosis.Text + "' and  ID <> " + TableID + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        private void InvestigationMaster_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
            ClearAll();
            FillGrid();
            txtClinicalDiagnosis.Focus();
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
                    txtClinicalDiagnosis.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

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
