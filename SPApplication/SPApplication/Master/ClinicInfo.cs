using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Master
{
    public partial class ClinicInfo : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        int TableId = 0, Result = 0;
        string SearchBy = string.Empty;
        int PrePrintedFormat = 0;

        public ClinicInfo()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_CLINICINFO);
            objDL.SetButtonDesign_SmallSize(btnDeleteGrid, BusinessResources.BTN_DELETE);
            objDL.SetButtonDesign_SmallSize(btnAddGrid, BusinessResources.BTN_ADD);
            objDL.SetButtonDesign_SmallSize(btnClearGrid, BusinessResources.BTN_CLEAR);
            dgvBankDetails.DefaultCellStyle.SelectionBackColor = objDL.GetBackgroundColor();
        }

        private void Fill_Clinic_Information()
        {
            DataSet ds = new DataSet();
            ds = objQL.SP_ClinicInformation_Select();

            if (ds.Tables[0].Rows.Count > 0)
            {
                TableId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtClinicName.Text = ds.Tables[0].Rows[0]["ClinicName"].ToString();
                txtClinicAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                txtContactNumber.Text = ds.Tables[0].Rows[0]["ContactNumber"].ToString();
                txtEmailId.Text = ds.Tables[0].Rows[0]["EmailId"].ToString();
                txtSignatureName.Text = ds.Tables[0].Rows[0]["SignatureName"].ToString();
                PrePrintedFormat = Convert.ToInt32(ds.Tables[0].Rows[0]["PrePrintedFormat"].ToString());
                if (PrePrintedFormat == 1)
                    cbPrePrintedFormat.Checked = true;
                else
                    cbPrePrintedFormat.Checked = false;

                Fill_Bank_List();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearAll()
        {
            TableId = 0;
            txtClinicName.Text = "";
            txtClinicAddress.Text = "";
            txtContactNumber.Text = "";
            txtEmailId.Text = "";
            txtSignatureName.Text = "";
            PrePrintedFormat = 0;
            cbPrePrintedFormat.Checked = false;
            txtClinicName.Focus();
        }

        protected bool Validation()
        {
            objEP.Clear();

            if (txtClinicName.Text == "")
            {
                txtClinicName.Focus();
                objEP.SetError(txtClinicName, "Enter Clinic Name");
                return true;
            }
            else if (txtClinicAddress.Text == "")
            {
                txtClinicAddress.Focus();
                objEP.SetError(txtClinicAddress, "Enter Clinic Address");
                return true;
            }
            else if (txtContactNumber.Text == "")
            {
                txtContactNumber.Focus();
                objEP.SetError(txtContactNumber, "Enter Contact Number");
                return true;
            }
            else if (txtEmailId.Text == "")
            {
                txtEmailId.Focus();
                objEP.SetError(txtEmailId, "Enter Email Id");
                return true;
            }
            else if (txtSignatureName.Text == "")
            {
                txtEmailId.Focus();
                objEP.SetError(txtSignatureName, "Enter Email Id");
                return true;
            }
            else
                return false;
        }

        bool FlagFillData = false;
        string PrimaryInsert = "", BankName = "", BankAddress = "", AccountNumber = "", AccountType = "", AccountHolderName = "", IFSCCode = "";

        protected void SaveDB()
        {
            if (!Validation())
            {
                objQL.TableId = TableId;
                objQL.ClinicName = txtClinicName.Text;
                objQL.ClinicAddress = txtClinicAddress.Text;
                objQL.ClinicContactNumber = txtContactNumber.Text;
                objQL.ClinicEmailId = txtEmailId.Text;
                objQL.ClinicSignatureName = txtSignatureName.Text;
                objQL.PrePrintedFormat = PrePrintedFormat;
               
                Result = objQL.SP_ClinicInformation_Save();
                if (Result > 0)
                {
                    //if (FlagFillData)
                    //{

                    //    //objBL.Query = "delete from BankDetails where CancelTag=0";
                    //    //objBL.Function_ExecuteNonQuery();
                    //}

                    if (dgvBankDetails.Rows.Count > 0)
                    {
                        objQL.TableId = TableId;
                        Result = objQL.SP_BankDetails_Delete();

                        for (int i = 0; i < dgvBankDetails.Rows.Count; i++)
                        {
                            ClearAll_Bank_Variables();
                            PrimaryInsert = !string.IsNullOrEmpty(Convert.ToString(dgvBankDetails.Rows[i].Cells["clmPrimary"].Value)) ? dgvBankDetails.Rows[i].Cells["clmPrimary"].Value.ToString() : "No";
                            BankName = !string.IsNullOrEmpty(Convert.ToString(dgvBankDetails.Rows[i].Cells["clmBankName"].Value)) ? dgvBankDetails.Rows[i].Cells["clmBankName"].Value.ToString() : "-";
                            BankAddress = !string.IsNullOrEmpty(Convert.ToString(dgvBankDetails.Rows[i].Cells["clmBankAddress"].Value)) ? dgvBankDetails.Rows[i].Cells["clmBankAddress"].Value.ToString() : "-";
                            AccountNumber = !string.IsNullOrEmpty(Convert.ToString(dgvBankDetails.Rows[i].Cells["clmAccountNumber"].Value)) ? dgvBankDetails.Rows[i].Cells["clmAccountNumber"].Value.ToString() : "-";
                            AccountType = !string.IsNullOrEmpty(Convert.ToString(dgvBankDetails.Rows[i].Cells["clmAccountType"].Value)) ? dgvBankDetails.Rows[i].Cells["clmAccountType"].Value.ToString() : "-";
                            AccountHolderName = !string.IsNullOrEmpty(Convert.ToString(dgvBankDetails.Rows[i].Cells["clmAccountHolderName"].Value)) ? dgvBankDetails.Rows[i].Cells["clmAccountHolderName"].Value.ToString() : "-";
                            IFSCCode = !string.IsNullOrEmpty(Convert.ToString(dgvBankDetails.Rows[i].Cells["clmIFSCCode"].Value)) ? dgvBankDetails.Rows[i].Cells["clmIFSCCode"].Value.ToString() : "-";

                            objQL.PrimaryAccount = PrimaryInsert.ToString();
                            objQL.BankName = BankName.ToString();
                            objQL.BankAddress = BankAddress.ToString();
                            objQL.AccountNumber = AccountNumber.ToString();
                            objQL.AccountType = AccountType.ToString();
                            objQL.AccountHolderName = AccountHolderName.ToString();
                            objQL.IFSCCode = IFSCCode.ToString();
                            int R = objQL.SP_BankDetails_Save();
                            if (R > 0)
                            { }
                            //objBL.Query = "insert into BankDetails(PrimaryAccount,BankName,BankAddress,AccountNumber,AccountType,AccountHolderName,IFSCCode,UserId) values('" + PrimaryInsert + "','" + BankName + "','" + BankAddress + "','" + AccountNumber + "','" + AccountType + "','" + AccountHolderName + "','" + IFSCCode + "'," + BusinessLayer.UserId_Static + ")";
                            //objBL.Function_ExecuteNonQuery();
                        }
                    }
                    objRL.ShowMessage(7, 1);
                    ClearAll();
                }
            }
        }

        int dgvItemRow = 0; bool GridFlag = false;

        private void ClearAll_Bank_Variables()
        {
            PrimaryInsert = ""; BankName = ""; BankAddress = ""; AccountNumber = ""; AccountType = ""; AccountHolderName = "";
        }

        private void ClearBankDetails()
        {
            GridFlag = false;
            txtBankName.Text = "";
            txtBankAddress.Text = "";
            txtAccountNumber.Text = "";
            cmbAccountType.SelectedIndex = -1;
            txtAccountHolderName.Text = "";
            txtBankName.Focus();
        }

        private void SrNo_Add()
        {
            if (dgvBankDetails.Rows.Count > 0)
            {
                int SrNo = 1;
                for (int i = 0; i < dgvBankDetails.Rows.Count; i++)
                {
                    dgvBankDetails.Rows[i].Cells["clmSrNo"].Value = SrNo.ToString();
                    SrNo++;
                }
            }
        }

        private void Fill_Bank_List()
        {
            if (TableId != 0)
            {
                ClearAll_Bank_Variables();
                ClearBankDetails();
                dgvBankDetails.Rows.Clear();
                DataSet ds = new DataSet();
                //objBL.Query = "select ID,PrimaryAccount,BankName,BankAddress,AccountNumber,AccountType,AccountHolderName,IFSCCode from BankDetails where CancelTag=0 and CompanyId=" + TableId + "";

                ds = objQL.SP_BankDetails_Select();
                //ds = objBL.ReturnDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    dgvItemRow = 0;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        dgvBankDetails.Rows.Add();
                        dgvBankDetails.Rows[dgvItemRow].Cells["clmPrimary"].Value = Convert.ToString(ds.Tables[0].Rows[i]["PrimaryAccount"]);
                        dgvBankDetails.Rows[dgvItemRow].Cells["clmBankName"].Value = !string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["BankName"])) ? ds.Tables[0].Rows[i]["BankName"] : "-";
                        dgvBankDetails.Rows[dgvItemRow].Cells["clmBankAddress"].Value = !string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["BankAddress"])) ? ds.Tables[0].Rows[i]["BankAddress"] : "-";
                        dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountNumber"].Value = !string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["AccountNumber"])) ? ds.Tables[0].Rows[i]["AccountNumber"] : "-";
                        dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountType"].Value = !string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["AccountType"])) ? ds.Tables[0].Rows[i]["AccountType"] : "-";
                        dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountHolderName"].Value = !string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["AccountHolderName"])) ? ds.Tables[0].Rows[i]["AccountHolderName"] : "-";
                        dgvBankDetails.Rows[dgvItemRow].Cells["clmIFSCCode"].Value = !string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["IFSCCode"])) ? ds.Tables[0].Rows[i]["IFSCCode"] : "-";
                        dgvItemRow++;
                    }
                    SrNo_Add();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveDB();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void ClinicInfo_Load(object sender, EventArgs e)
        {
            ClearAll();
            Fill_Clinic_Information();
        }

        private void cbPrePrintedFormat_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPrePrintedFormat.Checked)
                PrePrintedFormat = 1;
            else
                PrePrintedFormat = 0;
        }


        string PrimaryValue = "No";

        int TempRowIndex = 0;

        private bool Validation_Bank()
        {
            objEP.Clear();

            if (txtBankName.Text == "")
            {
                txtBankName.Focus();
                objEP.SetError(txtBankName, "Enter Bank Name");
                return true;
            }
            else if (txtAccountNumber.Text == "")
            {
                txtAccountNumber.Focus();
                objEP.SetError(txtAccountNumber, "Enter Account Number");
                return true;
            }
            else if (cmbAccountType.SelectedIndex == -1)
            {
                cmbAccountType.Focus();
                objEP.SetError(cmbAccountType, "Enter Account Type");
                return true;
            }
            else if (txtAccountHolderName.Text == "")
            {
                txtAccountHolderName.Focus();
                objEP.SetError(txtAccountHolderName, "Enter Account Holder Name");
                return true;
            }
            else
                return false;

        }

        private void btnAddGrid_Click(object sender, EventArgs e)
        {
            if (!Validation_Bank())
            {
                if (!GridFlag)
                    dgvBankDetails.Rows.Add();

                if (cbPrimary.Checked == true)
                    PrimaryValue = "Yes";
                else
                    PrimaryValue = "No";

                dgvBankDetails.Rows[dgvItemRow].Cells["clmPrimary"].Value = PrimaryValue;
                dgvBankDetails.Rows[dgvItemRow].Cells["clmBankName"].Value = txtBankName.Text;
                dgvBankDetails.Rows[dgvItemRow].Cells["clmBankAddress"].Value = txtBankAddress.Text;
                dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountNumber"].Value = txtAccountNumber.Text;
                dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountType"].Value = cmbAccountType.Text;
                dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountHolderName"].Value = txtAccountHolderName.Text;
                dgvBankDetails.Rows[dgvItemRow].Cells["clmIFSCCode"].Value = txtIFSCCode.Text;

                SrNo_Add();

                if (GridFlag == true)
                    dgvItemRow = TempRowIndex;
                else
                    dgvItemRow++;

                ClearBankDetails();
            }
        }

        private void btnClearGrid_Click(object sender, EventArgs e)
        {
            ClearBankDetails();
        }

        private void btnDeleteGrid_Click(object sender, EventArgs e)
        {
            if (!Validation_Bank())
            {
                DialogResult dr;
                dr = MessageBox.Show("Do you want to delete this bank details.?", "Delete", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    dgvBankDetails.Rows.RemoveAt(dgvItemRow);
                    ClearBankDetails();
                    if (dgvBankDetails.Rows.Count > 0)
                        dgvItemRow = dgvBankDetails.Rows.Count;
                    else
                        dgvItemRow = 0;
                    SrNo_Add();
                }
            }
        }

        private void cbPrimary_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPrimary.Checked)
            {
                if (objRL.CheckPrimaryAccount())
                {
                    cbPrimary.Checked = false;
                    objRL.ShowMessage(34, 4);
                    return;
                }
                else
                    PrimaryValue = "Yes";
            }
            else
                PrimaryValue = "No";
        }

        private void dgvBankDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            TempRowIndex = dgvItemRow;
            dgvItemRow = e.RowIndex;
            GridFlag = true;
            btnDeleteGrid.Enabled = true;

            if (!string.IsNullOrEmpty(dgvBankDetails.Rows[dgvItemRow].Cells["clmPrimary"].Value.ToString()))
            {
                if (dgvBankDetails.Rows[dgvItemRow].Cells["clmPrimary"].Value.ToString() == "Yes")
                    cbPrimary.Checked = true;
                else
                    cbPrimary.Checked = false;
            }
            txtBankName.Text = dgvBankDetails.Rows[dgvItemRow].Cells["clmBankName"].Value.ToString();
            txtBankAddress.Text = dgvBankDetails.Rows[dgvItemRow].Cells["clmBankAddress"].Value.ToString();
            txtAccountNumber.Text = dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountNumber"].Value.ToString();
            cmbAccountType.Text = dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountType"].Value.ToString();
            txtAccountHolderName.Text = dgvBankDetails.Rows[dgvItemRow].Cells["clmAccountHolderName"].Value.ToString();
            txtIFSCCode.Text = dgvBankDetails.Rows[dgvItemRow].Cells["clmIFSCCode"].Value.ToString();
        }

        private bool Validation_Primary_Account()
        {
            bool RValue = false;
            if (dgvBankDetails.Rows.Count > 0)
            {
                for (int i = 0; i < dgvBankDetails.Rows.Count; i++)
                {
                    if (!string.IsNullOrEmpty(dgvBankDetails.Rows[i].Cells["clmPrimary"].Value.ToString()))
                    {
                        if (dgvBankDetails.Rows[i].Cells["clmPrimary"].Value.ToString() == "Yes")
                        {
                            RValue = true;
                            break;
                        }
                        else
                            RValue = false;
                    }
                }
            }
            return RValue;
        }
    }
}
