using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using SPApplication.Master;

namespace SPApplication.Comman
{
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        int TableID = 0, Result = 0;
        int CurrentYear_Age = 0, CalculateYear_Age = 0, DOB_Year = 0;

        int RowCount_Grid = 0, CurrentRowIndex = 0;

        protected bool Validation()
        {
            objEP.Clear();

            if (txtPatientName.Text == "")
            {
                txtPatientName.Focus();
                objEP.SetError(txtPatientName, "Enter Patient Name");
                return true;
            }
            else if (txtAddress.Text == "")
            {
                txtAddress.Focus();
                objEP.SetError(txtAddress, "Enter Address");
                return true;
            }
            else if (txtPatientName.Text == "")
            {
                txtPatientName.Focus();
                objEP.SetError(txtPatientName, "Enter Last Name");
                return true;
            }
            else if (txtMobileNumber.Text == "")
            {
                txtMobileNumber.Focus();
                objEP.SetError(txtMobileNumber, "Enter Mobile Number");
                return true;
            }
            else if (txtPatientName.Text == "")
            {
                txtPatientName.Focus();
                objEP.SetError(txtPatientName, "Enter Last Name");
                return true;
            }
            else if (txtGenderAge.Text == "")
            {
                txtGenderAge.Focus();
                objEP.SetError(txtGenderAge, "Enter Gender Age");
                return true;
            }
            else
                return false;
        }

        protected void SaveDB()
        {
            if (TableID != 0)
                objBL.Query = "update Patient set EntryDate='" + dtpDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "',PatientName='" + txtPatientName.Text + "',Address='" + txtAddress.Text + "',MobileNumber='"+txtMobileNumber.Text+"',SexAge='" + txtGenderAge.Text + "',UserId=" + BusinessLayer.UserId_Static + " where ID=" + TableID + "";
            else
                objBL.Query = "insert into Patient(EntryDate,PatientName,Address,MobileNumber,SexAge,UserId) values('" + dtpDate.Value.ToString(RedundancyLogics.SystemDateFormat) + "','" + txtPatientName.Text + "','" + txtAddress.Text + "','" + txtMobileNumber.Text + "','" + txtGenderAge.Text + "'," + BusinessLayer.UserId_Static + " )";

            Result = objBL.Function_ExecuteNonQuery();

            if (Result > 0)
            {
                if (TableID != 0)
                    objRL.ShowMessage(8, 1);
                else
                    objRL.ShowMessage(7, 1);

                if (TableID == 0)
                    RedundancyLogics.Comman_ID = Convert.ToInt32(txtID.Text);

                if (objRL.DCFlagClick)
                {
                    //objRL.PatientId = Convert.ToInt32(txtPatientRegNo.Text);
                    this.Dispose();
                }
                FillGrid();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                SaveDB();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        bool SearchFlag = false;
        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();

            if (SearchFlag)
            {
                if(SearchBy == "ID")
                    objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,UserId from Patient where CancelTag=0 and ID=" + txtSearchID.Text + "";
                else if(SearchBy == "Name")
                    objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,UserId from Patient where CancelTag=0 and PatientName like '%" + txtSeachName.Text + "%'";
                else if(SearchBy == "Mobile")
                    objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,UserId from Patient where CancelTag=0 and MobileNumber like '%" + txtSeachMobileNumber.Text + "%' ";
            }
            else
                objBL.Query = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,UserId from Patient where CancelTag=0";
    
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                //dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Visible = false;
                dataGridView1.Columns[6].Visible = false;
                dataGridView1.Columns[2].Width = 250;
                dataGridView1.Columns[3].Width = 250;
                dataGridView1.Columns[4].Width = 150;
                dataGridView1.Columns[5].Width = 150;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        public void ClearAll()
        {
            objEP.Clear();
            dtpDate.Value = DateTime.Now.Date;
            txtPatientName.Text = "";
            txtAddress.Text = "";
            txtGenderAge.Text = "";
            txtMobileNumber.Text = "";
        }

       

      

      
     
        
      
        private void txtMobileNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.MobileNumber_KeyPress(sender, e, txtMobileNumber);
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
                    TableID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                    dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
                    txtPatientName.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    txtAddress.Text =  dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                    txtMobileNumber.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                    txtGenderAge.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                    
                    //if (objRL.DCFlagClick)
                    //{
                    //    objRL.PatientId  = TableID;
                    //    this.Dispose();
                    //}
                }
            }
            catch (Exception ex1)
            {
                MessageBox.Show(ex1.ToString());
                return;
            }
            finally
            {
                GC.Collect();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = MessageBox.Show("Do you want to delete this patient record?", "Report View", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                objBL.Query = "delete from Patient where CancelTag=0 and ID=" + TableID + "";
                objBL.Function_ExecuteNonQuery();
                FillGrid();
                ClearAll();
            }
            else
            {
                return;
            }
        }

        private void Patient_Load(object sender, EventArgs e)
        {
            ClearAll();
            dtpDate.Value = DateTime.Now.Date;
            dtpDate.CustomFormat = "dd/MM/yyyy";
            objRL.FillColor(lblHeader);
            SearchFlag = false;
            FillGrid();
            Get_Patient_MaxId();
            txtPatientName.Focus();
        }

        int CommanId = 0; string RegNumber = "", YearSet="";

        protected void Get_Patient_MaxId()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select MAX(ID) from Patient where CancelTag=0";
            ds = objBL.ReturnDataSet();
            
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                    CommanId = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()) + 1;
                else
                    CommanId = 1;
            }
            else
                CommanId = 1;

            if (CommanId == 0)
                CommanId = 1;

            txtID.Text = CommanId.ToString();
        }

        private void txtSeachMobileNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtSeachMobileNumber);
        }

        private void txtSearchID_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtSeachMobileNumber);
        }

        string SearchBy = string.Empty;
        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSearchID.Text != "")
            {
                SearchFlag = true;
                SearchBy = "ID";
            }
            else
                SearchFlag = false;

            FillGrid();
        }

        private void txtSeachName_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSeachName.Text != "")
            {
                SearchFlag = true;
                SearchBy = "Name";
            }
            else
                SearchFlag = false;

            FillGrid();
        }

        private void txtSeachMobileNumber_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty;
            if (txtSeachMobileNumber.Text != "")
            {
                SearchFlag = true;
                SearchBy = "Mobile";
            }
            else
                SearchFlag = false;

            FillGrid();
        }
    }
}
