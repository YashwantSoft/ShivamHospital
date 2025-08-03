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
    public partial class Medicine : Form
    {
        public Medicine()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        bool FlagDelete = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0;

        private void Medicine_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
            ClearAll();
            FillGrid();
            cmbMedicineType.Focus();
        }

        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            if (SearchMedicine == false)
                objBL.Query = "select ID,MedicineType,MedicineName,Dose,Qty,Meal,Schedule from Medicine where CancelTag=0";
            else
                objBL.Query = "select ID,MedicineType,MedicineName,Dose,Qty,Meal,Schedule from Medicine where CancelTag=0 and MedicineName like '%" + txtSearchMedicine.Text + "%'";

            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Visible = false;
                dataGridView1.Columns[3].Visible = false;
                dataGridView1.Columns[2].Width = 250;
                dataGridView1.Columns[4].Width = 150;
                dataGridView1.Columns[5].Width = 120;
                dataGridView1.Columns[6].Width = 120;
            }
        }

        protected bool CheckExist()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select ID from Medicine where CancelTag=0 and MedicineType='" + cmbMedicineType.Text + "' and MedicineName='" + txtMedicineName.Text + "'  and Dose='"+ txtDose.Text+"' and ID <> " + TableID + "";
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
                    objRL.ShowMessage(12, 9);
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

        string Meal = string.Empty;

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

        protected void SaveDB()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(txtQty.Text)))
                Qty = txtQty.Text.ToString();

            if (cbMorning.Checked)
                ScheduleM = "M";
            else
                ScheduleM = "";

            if (cbAfternoon.Checked)
                ScheduleA = "A";
            else
                ScheduleA = "";

            if (cbNight.Checked)
                ScheduleN = "N";
            else
                ScheduleN = "";

            if (rbAfterMeal.Checked)
                Meal = "AM";
            else
                Meal = "BM";

            if (rbAfterMeal.Checked)
                Meal = "BM";
            else
                Meal = "AM";

            Schedule = ScheduleM + ScheduleA + ScheduleN;

            if (TableID != 0)
                if (FlagDelete == true)
                    objBL.Query = "update Medicine set CancelTag=1 where ID=" + TableID + "";
                else
                    objBL.Query = "update Medicine set MedicineType='" + cmbMedicineType.Text + "',MedicineName='" + txtMedicineName.Text + "', Dose='" + txtDose.Text + "',Qty='" + txtQty.Text + "',Meal='" + Meal + "',Schedule='" + Schedule + "',UserId=" + BusinessLayer.UserId_Static + " where ID=" + TableID + "";
            else
                objBL.Query = "insert into Medicine(MedicineType,MedicineName,Dose,Qty,Meal,Schedule,UserId) values('" + cmbMedicineType.Text + "','" + txtMedicineName.Text + "', '" + txtDose.Text + "','" + txtQty.Text + "', '" + Meal + "','" + Schedule + "'," + BusinessLayer.UserId_Static + ")";

            objBL.Function_ExecuteNonQuery();
        }


        protected bool Validation()
        {
            objEP.Clear();

            if (cmbMedicineType.Text == "")
            {
                cmbMedicineType.Focus();
                objEP.SetError(cmbMedicineType, "Select Medicine Type");
                return true;
            }
            else if (txtMedicineName.Text == "")
            {
                txtMedicineName.Focus();
                objEP.SetError(txtMedicineName, "Enter Medicine Name");
                return true;
            }
            //else if (txtDose.Text == "")
            //{
            //    txtDose.Focus();
            //    objEP.SetError(txtDose, "Enter Dose");
            //    return true;
            //}
            else
                return false;
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        protected void ClearAll()
        {
            TableID = 0;
            objEP.Clear();
            FlagDelete = false;
            btnDelete.Enabled = false;
            SearchMedicine = false;
            cmbMedicineType.SelectedIndex = -1;
            txtMedicineName.Text = "";
            txtDose.Text = "";
            cbMorning.Checked = false;
            cbAfternoon.Checked = false;
            cbNight.Checked = false;
            rbAfterMeal.Checked = false;
            rbBeforeMeal.Checked = false;
            cmbMedicineType.Focus();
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
                    cmbMedicineType.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                    txtMedicineName.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    txtDose.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                     


                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[4].Value)))
                        Qty = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[4].Value);

                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[5].Value)))
                        Meal = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[5].Value);

                    if (!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[6].Value)))
                        Schedule = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[6].Value);

                    txtQty.Text = Qty;

                    if (Meal == "BM")
                        rbBeforeMeal.Checked = true;
                    else
                        rbAfterMeal.Checked = true;

                    if (Schedule.Length == 3)
                    {
                        cbMorning.Checked = true;
                        cbAfternoon.Checked = true;
                        cbNight.Checked = true;
                    }
                    else if (Schedule.Length < 3)
                    {
                        if (Schedule.Contains("M"))
                            cbMorning.Checked = true;
                        if (Schedule.Contains("A"))
                            cbAfternoon.Checked = true;
                        if (Schedule.Contains("N"))
                            cbNight.Checked = true;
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

        bool SearchMedicine = false;
        private void txtSearchMedicine_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchMedicine.Text != "")
                SearchMedicine = true;
            else
                SearchMedicine = false;

            FillGrid();
        }

        private void cmbMedicineType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtMedicineName.Focus();
        }

        private void txtMedicineName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtDose.Focus();
        }

        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }

        private void cmbMedicineType_Leave(object sender, EventArgs e)
        {
            Save_MedicalHistoryComboList(cmbMedicineType.Text);
        }

        private void Fill_OnebyOne_ComboBox(ComboBox cmb)
        {
            cmb.Items.Clear();
            DataSet ds = new DataSet();
            objBL.Query = "select ID,MedicineTypeEntry from MedicineType where CancelTag=0";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    cmb.Items.Add(ds.Tables[0].Rows[i][1].ToString());
                }
        }

        private void Save_MedicalHistoryComboList(string SaveComboValue)
        {
            if (SaveComboValue != "")
            {
                objBL.Query = "select ID from MedicineType where CancelTag=0 and MedicineTypeEntry='" + SaveComboValue + "'";
                DataSet ds = new DataSet();
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    objBL.Query = "insert into MedicineType(MedicineTypeEntry,UserId) values('" + SaveComboValue + "'," + BusinessLayer.UserId_Static + ")";
                    objBL.Function_ExecuteNonQuery();
                }
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.NumericValue(sender, e, txtQty);
        }

        private void cbMorning_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMorning.Checked)
                ScheduleM = "M";
            else
                ScheduleM = "";
        }

        private void cbAfternoon_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMorning.Checked)
                ScheduleA = "A";
            else
                ScheduleA = "";
        }

        private void cbNight_CheckedChanged(object sender, EventArgs e)
        {
            if (cbNight.Checked)
                ScheduleN = "N";
            else
                ScheduleN = "";
        }

        private void rbBeforeMeal_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBeforeMeal.Checked)
                Timmings = "BM";
        }

        string Schedule = string.Empty;
        string Timmings =string.Empty;

        string ScheduleM = string.Empty;
        string ScheduleA = string.Empty;
        string ScheduleN = string.Empty;
        string Qty = string.Empty;

        private void rbAfterMeal_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAfterMeal.Checked)
                Timmings = "AM";
        }
    }
}
