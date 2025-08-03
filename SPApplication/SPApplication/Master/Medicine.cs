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
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        bool FlagDelete = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0;

        public Medicine()
        {
            InitializeComponent();
             objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_MEDICINE);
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

        private void Medicine_Load(object sender, EventArgs e)
        {
            ClearAll();
            FillGrid();
            txtSearchMedicine.Focus();
        }

        protected void FillGrid()
        {
            lblTotalCount.Text = "";
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objQL.MedicineName = txtSearchMedicine.Text;

            if (!SearchMedicine)
                objQL.SearchMedicine = false;
            else
                objQL.SearchMedicine = true;

            ds = objQL.SP_MedicineMaster_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total-" + ds.Tables[0].Rows.Count;
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].Width = 110;
                dataGridView1.Columns[2].Width = 230;
                dataGridView1.Columns[3].Width = 230;
                dataGridView1.Columns[4].Width = 80;
            }

            //dataGridView1.DataSource = null;
            //DataSet ds = new DataSet();
            //if (SearchMedicine == false)
            //    objBL.Query = "select ID,MedicineType,MedicineName,Dose,Qty,Meal,Schedule from Medicine where CancelTag=0";
            //else
            //    objBL.Query = "select ID,MedicineType,MedicineName,Dose,Qty,Meal,Schedule from Medicine where CancelTag=0 and MedicineName like '%" + txtSearchMedicine.Text + "%'";

            //ds = objBL.ReturnDataSet();

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    dataGridView1.DataSource = ds.Tables[0];
            //    dataGridView1.Columns[0].Visible = false;
            //    dataGridView1.Columns[1].Visible = false;
            //    dataGridView1.Columns[3].Visible = false;
            //    dataGridView1.Columns[2].Width = 250;
            //    dataGridView1.Columns[4].Width = 150;
            //    dataGridView1.Columns[5].Width = 120;
            //    dataGridView1.Columns[6].Width = 120;
            //}
        }

        protected bool CheckExist()
        {
            DataSet ds = new DataSet();
            //objBL.Query = "select ID from Medicine where CancelTag=0 and MedicineType='" + cmbMedicineType.Text + "' and MedicineName='" + txtMedicineName.Text + "'  and Dose='"+ txtDose.Text+"' and ID <> " + TableID + "";
            //ds = objBL.ReturnDataSet();

             objQL.MedicineType = cmbMedicineType.Text;
            objQL.MedicineName = txtMedicineName.Text;
            objQL.Compositions = txtCompositions.Text;
            ds = objQL.SP_MedicineMaster_CheckExist();

            if (ds.Tables[0].Rows.Count > 0)
                return true;
            else
                return false;
        }

        bool FlagExist = false;

        //protected void SaveDB()
        //{
        //    if (!Validation())
        //    {
        //        FlagExist = false;

        //        objQL.TableId = TableID;
        //        objQL.MedicineType = cmbMedicineType.Text;
        //        objQL.MedicineName = txtMedicineName.Text;
        //        objQL.Dose = txtDose.Text;
        //        objQL.DrugSchedule = cmbDrugSchedule.Text;
        //        objQL.Duration = cmbDuration.Text;
        //        objQL.Remark = cmbRemark.Text;
        //       
        //        objQL.ModifiedUserId = BusinessLayer.UserId_Static;

        //        if (FlagDelete)
        //        {
        //            FlagExist = false;
        //            objQL.DeleteFlag = 1;
        //        }
        //        else
        //        {
        //            if (CheckExist())
        //            {
        //                FlagExist = true;
        //                objQL.DeleteFlag = 0;
        //            }
        //        }

        //        if (FlagExist)
        //        {
        //            objRL.ShowMessage(12, 4);
        //            return;
        //        }
        //        else
        //        {
        //            Result = objQL.SP_Medicine_Insert_Update_Delete();
        //            if (Result > 0)
        //            {
        //                if (!FlagDelete)
        //                    objRL.ShowMessage(7, 1);
        //                else
        //                    objRL.ShowMessage(9, 1);
        //            }
        //        }
        //        FillGrid();
        //        ClearAll();
        //    }
        //    else
        //    {
        //        objRL.ShowMessage(17, 4);
        //        return;
        //    }

        //    //if (TableID != 0)
        //    //    if (FlagDelete == true)
        //    //        objBL.Query = "update Medicine set CancelTag=1 where ID=" + TableID + "";
        //    //    else
        //    //        objBL.Query = "update Medicine set MedicineType='" + cmbMedicineType.Text + "',MedicineName='" + txtMedicineName.Text + "', Dose='" + txtDose.Text + "',DrugSchedule='" + cmbDrugSchedule.Text + "',Duration='" + cmbDuration.Text + "',Remark='" + cmbRemark.Text + "',UserId=" + BusinessLayer.UserId_Static + " where ID=" + TableID + "";
        //    //else
        //    //    objBL.Query = "insert into Medicine(MedicineType,MedicineName,Dose,DrugSchedule,Duration,Remark,UserId) values('" + cmbMedicineType.Text + "','" + txtMedicineName.Text + "', '" + txtDose.Text + "','" + cmbDrugSchedule.Text + "','" + cmbDuration.Text + "','" + cmbRemark.Text + "'," + BusinessLayer.UserId_Static + ")";

        //    //objBL.Function_ExecuteNonQuery();
        //}

        private void btnSave_Click(object sender, EventArgs e)
        {
            FlagDelete = false;
            SaveDB();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lblTotalCount.Text = "";
            ClearAll();
            txtSearchMedicine.Text = "";
            SearchMedicine = false;
            FillGrid();
            cmbMedicineType.Focus();
        }

        string Meal = string.Empty;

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

        int Result =0;

        protected void SaveDB()
        {
            if (!Validation())
            {
                FlagExist = false;

                objQL.TableId = TableID;
                objQL.MedicineType = cmbMedicineType.Text;
                objQL.MedicineName = txtMedicineName.Text;
                objQL.Compositions = txtCompositions.Text;
                objQL.Dose = txtDose.Text;
               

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
                    Result = objQL.SP_MedicineMaster_Insert_Update_Delete();
                    if (Result > 0)
                    {
                        if (!FlagDelete)
                            objRL.ShowMessage(7, 1);
                        else
                            objRL.ShowMessage(9, 1);

                        if (objRL.DCFlagClick)
                        {
                            objRL.SetStringDoubleClick = txtMedicineName.Text;
                            objQL.MedicineId = objRL.ReturnMaxID_Fix("medicinemaster");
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

            if(cmbMedicineType.Text =="")
            {
                cmbMedicineType.Focus();
                objEP.SetError(cmbMedicineType, "Enter Medicine Type");
                return true;
            }
            else if (txtMedicineName.Text == "")
            {
                txtMedicineName.Focus();
                objEP.SetError(txtMedicineName, "Enter Medicine Name");
                return true;
            }
            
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
            txtCompositions.Text = "";
            txtDose.Text = "";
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
                    
                    if (objRL.DCFlagClick)
                    {
                        objRL.SetStringDoubleClick = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                        objQL.MedicineId = TableID;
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

        private void cmbMedicineType_Leave(object sender, EventArgs e)
        {
            Save_MedicalHistoryComboList(cmbMedicineType.Text);
        }
        private void Save_MedicalHistoryComboList(string SaveComboValue)
        {
            if (SaveComboValue != "")
            {
                objQL.MedicineTypeEntry = SaveComboValue;
               
                objQL.SP_MedicineType_Save_With_CheckExist();
            }
        }

        private void txtDose_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                btnSave.Focus();
        }

        private void txtSearchMedicine_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                dataGridView1.Focus();
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CurrentRowIndex = 0;
                if (objRL.DCFlagClick)
                {
                    CurrentRowIndex = dataGridView1.CurrentCell.OwningRow.Index;
                    objRL.SetStringDoubleClick = dataGridView1.Rows[CurrentRowIndex].Cells[2].Value.ToString();
                    objQL.MedicineId =Convert.ToInt32(dataGridView1.Rows[CurrentRowIndex].Cells[0].Value.ToString());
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

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void txtCompositions_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtDose.Focus();
        }
    }
}
