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
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        int TableID = 0, Result = 0;
       
        int RowCount_Grid = 0, CurrentRowIndex = 0;

        public Patient()
        {
            InitializeComponent();
             objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_PATIENTREGISTRATION);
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

        protected bool Validation()
        {
            objEP.Clear();

            if (txtPatientName.Text == "")
            {
                txtPatientName.Focus();
                objEP.SetError(txtPatientName, "Enter Patient Name");
                return true;
            }
            else if (cmbSex.SelectedIndex == -1)
            {
                cmbSex.Focus();
                objEP.SetError(cmbSex, "Select Sex");
                return true;
            }
            else if (txtAge.Text == "")
            {
                txtAge.Focus();
                objEP.SetError(txtAge, "Select Age");
                return true;
            }
            else
                return false;
        }

        bool FlagExist = false;

        protected void SaveDB()
        {
            FlagExist = false;
            objQL.TableId = TableID;
            objQL.EntryDate = dtpDate.Value;
            objQL.CasePaperNo = txtCasePaperNo.Text; 
            objQL.PatientName = txtPatientName.Text;
            objQL.Address = txtAddress.Text;
            objQL.MobileNumber = txtMobileNumber.Text;
            objQL.EmailId = txtEmailId.Text;
            objQL.Sex = cmbSex.Text;
            objQL.DOB = dtpDOB.Value;
            objQL.Age = Convert.ToInt32(txtAge.Text);
           
            Result = objQL.SP_Patient_Insert_Update_Delete();
        
            if (Result > 0)
            {
                if (TableID != 0)
                    objRL.ShowMessage(8, 1);
                else
                    objRL.ShowMessage(7, 1);

                if (TableID == 0)
                    RedundancyLogics.Comman_ID = Convert.ToInt32(lblPatientRegNo.Text);

                if (objRL.DCFlagClick)
                {
                    objRL.PatientId = Convert.ToInt32(lblPatientRegNo.Text);
                    this.Dispose();
                }
                else
                {
                    FillGrid();
                    ClearAll();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                //if (!string.IsNullOrEmpty(Convert.ToString(txtMobileNumber.Text)))
                //{
                //    if (txtMobileNumber.Text.Length < 10)
                //    {
                //        txtMobileNumber.Focus();
                //        objEP.SetError(txtMobileNumber, "Mobile no is not valid");
                //        return;
                //    }
                //}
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

        bool SearchFlag = false; bool IDFlag = false;

        protected void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();

            objQL.IDFlag = IDFlag;
            objQL.SearchFlag = SearchFlag;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSeachMobileNumber.Text)))
                objQL.SearchText = txtSeachMobileNumber.Text;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSeachName.Text)))
                objQL.SearchText = txtSeachName.Text;

            if (!string.IsNullOrEmpty(Convert.ToString(txtSearchID.Text)))
                objQL.PatientId = Convert.ToInt32(txtSearchID.Text);

            ds = objQL.SP_Patient_FillGrid();
      
            if (ds.Tables[0].Rows.Count > 0)
            {
                //0 ID,
                //1 EntryDate as "Date", 
                //2 CasePaperNo as "Case Paper No",
                //3 PatientName as "Patient Name",
                //4 Address, 
                //5 MobileNumber as "Mobile No",
                //6 EmailId as "Email Id",
                //7 Sex, 
                //8 DOB,
                //9 Age 

                lblTotalCount.Text = "Total Patients- " + ds.Tables[0].Rows.Count;
                dataGridView1.DataSource = ds.Tables[0];
                //dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[2].Visible = false;
                dataGridView1.Columns[6].Visible = false;
                dataGridView1.Columns[8].Visible = false;
                dataGridView1.Columns[2].Width = 150;
                dataGridView1.Columns[3].Width = 250;
                dataGridView1.Columns[4].Width = 150;
                dataGridView1.Columns[5].Width = 150;
                dataGridView1.Columns[7].Width = 80;
                dataGridView1.Columns[8].Width = 100;
                dataGridView1.Columns[9].Width = 80;
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchID.Text = "";
            txtSeachName.Text = "";
            txtSeachMobileNumber.Text = "";
            Clear_DataGridValues();
            ClearAll();
            FillGrid();
        }

        public void ClearAll()
        {
            objEP.Clear();
            dtpDate.Value = DateTime.Now.Date;
            txtPatientName.Text = "";
            txtAddress.Text = "";
            cmbSex.SelectedIndex = -1;
            txtAge.Text = "";
            txtMobileNumber.Text = "";
            txtEmailId.Text = "";
            txtCasePaperNo.Text = "";
            Get_Patient_MaxId();
            GetPatientNo();
            txtPatientName.Focus();
        }

        private void txtMobileNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.MobileNumber_KeyPress(sender, e, txtMobileNumber);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (objRL.DCFlagClick)
                {
                    CurrentRowIndex = dataGridView1.CurrentCell.OwningRow.Index;
                    TableID = Convert.ToInt32(dataGridView1.Rows[CurrentRowIndex].Cells[0].Value.ToString());
                    objRL.PatientId = TableID;
                    this.Dispose();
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
            DataSet ds = new DataSet();
            objQL.TableId = TableID;
            ds = objQL.SP_OPD_Patient_Delete_Alert();

            if (ds.Tables[0].Rows.Count == 0)
            {
                DialogResult dr;
                dr = objRL.Delete_Record_Show_Message();

                if (dr == DialogResult.Yes)
                {
                    objQL.TableId = TableID;
                    Result = objQL.SP_Patient_Delete();

                    if (Result > 0)
                    {
                        //objBL.Query = "delete from Patient where CancelTag=0 and ID=" + TableID + "";
                        //objBL.Function_ExecuteNonQuery();
                        FillGrid();
                        ClearAll();
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                objRL.ShowMessage(25, 4);
                return;
            }
        }
        private void GetPatientNo()
        {
            //txtCasePaperNo.Text = "EDC-" + DateTime.Now.Year + "-" + DateTime.Now.Month + "-ID-" + CommanId.ToString();
            txtCasePaperNo.Text = "";
        }

        private void Patient_Load(object sender, EventArgs e)
        {
            ClearAll();
            dtpDate.Value = DateTime.Now.Date;
            dtpDate.CustomFormat = "dd/MM/yyyy";
            SearchFlag = false;
            FillGrid();
            Get_Patient_MaxId();
            GetPatientNo();
            txtPatientName.Focus();
        }

        int CommanId = 0;  

        protected void Get_Patient_MaxId()
        {
            CommanId = objRL.ReturnMaxID("Patient");
            lblPatientRegNo.Text = CommanId.ToString();


            //DataSet ds = new DataSet();
            //objBL.Query = "select MAX(ID) from Patient where CancelTag=0";
            //ds = objBL.ReturnDataSet();

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
            //        CommanId = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString()) + 1;
            //    else
            //        CommanId = 1;
            //}
            //else
            //    CommanId = 1;

            //if (CommanId == 0)
            //    CommanId = 1;

            //lblPatientRegNo.Text = CommanId.ToString();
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
                IDFlag = true;
                FillGrid();
            }
            else
            {
                IDFlag = false;
                SearchFlag = false;
                Clear_DataGridValues();
            }
        }

        private void Clear_DataGridValues()
        {
            lblTotalCount.Text = "";
            dataGridView1.DataSource = null;
        }

        private void txtSeachName_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty; IDFlag = false;

            if (txtSeachName.Text != "")
            {
                SearchFlag = true;
                SearchBy = "Name";
                FillGrid();
            }
            else
            {
                Clear_DataGridValues();
                SearchFlag = false;
            }
        }

        private void txtSeachMobileNumber_TextChanged(object sender, EventArgs e)
        {
            SearchBy = string.Empty; IDFlag = false;
            if (txtSeachMobileNumber.Text != "")
            {
                SearchFlag = true;
                SearchBy = "Mobile";
                FillGrid();
            }
            else
            {
                Clear_DataGridValues();
                SearchFlag = false;
            }
        }

      

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RowCount_Grid = dataGridView1.Rows.Count;
                CurrentRowIndex = dataGridView1.CurrentRow.Index;

                if (RowCount_Grid >= 0 && CurrentRowIndex >= 0)
                {
                    //0 ID,
                    //1 EntryDate as "Date", 
                    //2 CasePaperNo as "Case Paper No",
                    //3 PatientName as "Patient Name",
                    //4 Address, 
                    //5 MobileNumber as "Mobile No",
                    //6 EmailId as "Email Id",
                    //7 Sex, 
                    //8 DOB,
                    //9 Age 
                    ClearAll();
                    btnDelete.Enabled = true;
                    TableID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                    lblPatientRegNo.Text = TableID.ToString();
                    dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
                    txtCasePaperNo.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    txtPatientName.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                    txtAddress.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                    txtMobileNumber.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                    txtEmailId.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                    cmbSex.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();

                    if(!string.IsNullOrEmpty(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString())))
                        dtpDOB.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString());

                    txtAge.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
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

        private void txtSearchID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                dataGridView1.Focus();
        }

        private void txtSeachName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                dataGridView1.Focus();
        }

        private void txtSeachMobileNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                dataGridView1.Focus();
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (objRL.DCFlagClick)
                    {
                        CurrentRowIndex = dataGridView1.CurrentCell.OwningRow.Index;
                        TableID = Convert.ToInt32(dataGridView1.Rows[CurrentRowIndex].Cells[0].Value.ToString());
                        objRL.PatientId = TableID;
                        this.Dispose();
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

        private void dtpDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                txtPatientName.Focus();
        }

        private void txtPatientName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                txtAddress.Focus();
        }

        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                cmbSex.Focus();
        }

        private void txtMobileNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                txtEmailId.Focus();
        }

        private void txtEmailId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }

        private void cmbSex_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                txtAge.Focus();
        }

        private void dtpDOB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                txtMobileNumber.Focus();
        }

        private void txtAge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                txtMobileNumber.Focus();
        }

        private void txtCasePaperNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }

        private void txtEmailId_Leave(object sender, EventArgs e)
        {
            objRL.EmailValidation(txtEmailId);
        }

        private void dtpDOB_ValueChanged(object sender, EventArgs e)
        {
            txtAge.Text = Age(dtpDOB.Value);
        }



        public static string Age(DateTime birthday)
        {
            DateTime now = DateTime.Today;
            int age = now.Year - birthday.Year;
            if (now < birthday.AddYears(age)) age--;
            return age.ToString();
        }

        

    

     
    }
}
