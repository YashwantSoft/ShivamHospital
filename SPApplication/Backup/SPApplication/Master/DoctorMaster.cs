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
using Microsoft.Office.Interop.Excel;
using Excel = Microsoft.Office.Interop.Excel;
using System.Text.RegularExpressions;

namespace SPApplication.Master
{
    public partial class DoctorMaster : Form
    {
        public DoctorMaster()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        bool FlagDelete = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0;
        string DoctorName = "", Gender="";
        string Address = "";

        protected void FillGrid()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID,DoctorName,Address,MobileNumber,Gender,RegistrationNumber,Qualification,Specialists from Doctor where CancelTag=0";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[4].Visible = false;

                dataGridView1.Columns[1].Width = 200;
                dataGridView1.Columns[2].Width = 250;
                dataGridView1.Columns[3].Width = 100;
            }
        }

        protected bool Validation()
        {
            objEP.Clear();

            if (txtDoctorName.Text == "")
            {
                objEP.SetError(txtDoctorName, "Enter Supplier Name");
                return true;
            }
            else if (txtAddress.Text == "")
            {
                objEP.SetError(txtAddress, "Enter Address");
                return true;
            }
            else if (mtbMobileNumber.Text == "")
            {
                objEP.SetError(mtbMobileNumber, "Enter Mobile Number");
                return true;
            }
            else
                return false;
        }

        protected void SaveDB()
        {
            if (TableID != 0)
                if (FlagDelete == true)
                    objBL.Query = "update Doctor set CancelTag=1 where ID=" + TableID + "";
                else
                    objBL.Query = "update Doctor set DoctorName='" + txtDoctorName.Text + "',Address='" + txtAddress.Text + "',MobileNumber='" + mtbMobileNumber.Text + "',Gender='" + Gender + "',RegistrationNumber='" + txtRegistrationNumber.Text + "',Qualification='" + txtQualification.Text + "',Specialists='" + cmbTypesofSpecialists.Text + "',UserId=" + BusinessLayer.UserId_Static+ " where ID=" + TableID + " and CancelTag=0";
            else
                objBL.Query = "insert into Doctor(DoctorName,Address,MobileNumber,Gender,RegistrationNumber,Qualification,Specialists,UserId) values('" + txtDoctorName.Text + "','" + txtAddress.Text + "','" + mtbMobileNumber.Text + "','" + Gender + "','" + txtRegistrationNumber.Text + "','" + txtQualification.Text + "','" + cmbTypesofSpecialists.Text + "'," + BusinessLayer.UserId_Static + ")";

            objBL.Function_ExecuteNonQuery();
        }

        protected void ClearAll()
        {
            objEP.Clear();
            FlagDelete = false;
            btnDelete.Enabled = false;
            TableID = 0;
            txtDoctorName.Text = "";
            txtAddress.Text = "";
            mtbMobileNumber.Text = "";
            txtRegistrationNumber.Text = "";
            txtQualification.Text = "";
            cmbTypesofSpecialists.SelectedIndex = -1;
            rbMale.Checked = false;
            rbFemale.Checked = false;
            txtDoctorName.Focus();
        }

        protected bool CheckExist()
        {
            DoctorName = txtDoctorName.Text;
            Address = txtAddress.Text;
            DataSet ds = new DataSet();
            objBL.Query = "select ID from Doctor where CancelTag=0 and DoctorName='" + DoctorName + "' and Address='" + Address + "' and ID <> " + TableID + "";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                if (!CheckExist())
                {
                    SaveDB();
                    FillGrid();
                    ClearAll();
                    objRL.ShowMessage(7, 1);
                }
                else
                {
                    objRL.ShowMessage(12, 4);
                    return;
                }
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
                {
                    ClearAll();
                    return;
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void DoctorMaster_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
            FillGrid();
            objBL.Query = "select ID,Speciallists from SpectialistsMaster";
            objBL.FillComboBox(cmbTypesofSpecialists, "Speciallists", "ID");
            txtDoctorName.Focus();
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
                    txtDoctorName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                    txtAddress.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    mtbMobileNumber.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();

                    Gender = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

                    if (Gender == "Male")
                        rbMale.Checked = true;

                    if (Gender == "Female")
                        rbFemale.Checked = true;

                    txtRegistrationNumber.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                    txtQualification.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                    cmbTypesofSpecialists.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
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
    }
}
