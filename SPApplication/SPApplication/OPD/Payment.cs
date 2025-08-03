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
using SPApplication.Master;

namespace SPApplication.OPD
{
    public partial class Payment : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();
        int PatientId = 0, TableId = 0;

        int Result = 0; bool FlagExist = false;
        bool DeleteFlag = false;

        double PaidAmountGrid = 0;
        double BalanceStore = 0;

        string SearchBy = string.Empty; bool SearchFlag = false, IDFlag = false;

        bool FlagDelete = false;

        string ChequeNumber = "", PartyBankAccountNumber = "", PartyBank = "", AccountNumber = "", BankName = "";
        int BankId = 0;
        DateTime dtTransactionDate;
        string BillType = string.Empty;

        public Payment()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_PAYMENT);
            objDL.SetPlusButtonDesign(btnAddBank);
            objQL.SP_PaymentModeMaster_Select(cmbPaymentMode);
            BillType = objQL.BillType;
        }

        private void SetCurrency()
        {
            lblCDueAmount.Text = objRL.objRegInfo.CurrencySymbol;
            lblCPaidAmount.Text = objRL.objRegInfo.CurrencySymbol;
            
        }

        private void ClearPatient()
        {
            PatientId = 0;
            rtbPatientInfo.Text = "";
        }

        private void Fill_Patient_Details()
        {
            if (PatientId != 0)
            {
                if (objQL.BillType == "Opd")
                    lblOPDNo.Text = "OPD No-" + objQL.OPDId;
                else
                    lblOPDNo.Text = "IPD No-" + objQL.IpdId;

                objQL.Set_Patient_ReachTextBox_ByPatientId(rtbPatientInfo, PatientId);
                gbAmountDetails.Visible = true;
                GetPendingAmount();
            }
        }

        double TotalBillAmount = 0, TotalPendingAmount = 0, TotalPaidAmount = 0;
        private void GetPendingAmount()
        {
            TotalBillAmount = 0; TotalPendingAmount = 0; TotalPaidAmount = 0;
            TotalBillAmount = objQL.SP_Bill_Sum_Amount();
            TotalPaidAmount = objQL.SP_Payment_Sum_Amount();
            TotalPendingAmount = TotalBillAmount - TotalPaidAmount;
            txtDueAmount.Text = TotalPendingAmount.ToString();
        }

        private void TreatmentPayment_Load(object sender, EventArgs e)
        {
            if (objQL.PatientId !=0)
            {
                PatientId = objQL.PatientId;
                Fill_Patient_Details();
                FillGrid();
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
            DialogResult dr;
            dr = objRL.Delete_Record_Show_Message();

            if (dr == DialogResult.Yes)
            {
                FlagDelete = true;
                SaveDB();
            }
            else
            {
                return;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private bool ValidationBank()
        {
            bool ReturnFlag = false;
            objEP.Clear();
            if (cmbPaymentMode.Text != "CASH" && cmbPaymentMode.Text != "CREDIT")
            {
                if (cmbBankName.SelectedIndex == -1)
                {
                    cmbBankName.Focus();
                    objEP.SetError(cmbBankName, "Select Bank Name");
                    ReturnFlag = true;
                }
                else
                    ReturnFlag = false;

                if (!ReturnFlag)
                {
                    if (cmbBankName.Text == "CHEQUE")
                    {
                        if (txtChequeNo.Text == "")
                        {
                            txtChequeNo.Focus();
                            objEP.SetError(txtChequeNo, "Enter Cheque Number");
                            ReturnFlag = true;
                        }
                        else
                            ReturnFlag = false;
                    }
                    else
                        ReturnFlag = false;
                }
                if (!ReturnFlag)
                {
                    if (txtBankParty.Text == "")
                    {
                        txtBankParty.Focus();
                        objEP.SetError(txtBankParty, "Enter Bank Party");
                        ReturnFlag = true;
                    }
                    else
                        ReturnFlag = false;
                }
                if (!ReturnFlag)
                {
                    if (txtAccountNoParty.Text == "")
                    {
                        txtAccountNoParty.Focus();
                        objEP.SetError(txtAccountNoParty, "Enter Account No Party");
                        ReturnFlag = true;
                    }
                    else
                        ReturnFlag = false;
                }
            }
            else
                ReturnFlag = false;

            return ReturnFlag;
        }

        private void Clear_Save()
        {
            TableId = 0;
            txtDueAmount.Text = "";
            txtPaidAmount.Text = "";
            cmbPaymentMode.SelectedIndex = -1;
            txtNaration.Text = "";
            cmbBankName.SelectedIndex = -1;
            txtAccountNo.Text = "";
            dtpTransactionDate.Value = DateTime.Now.Date;
            txtChequeNo.Text = "";
            txtTotal.Text = "";
            FillGrid();
        }

        private bool Validation()
        {
            objEP.Clear();
            if (PatientId == 0)
            {
                objEP.SetError(rtbPatientInfo, "Enter Name");
                rtbPatientInfo.Focus();
                return true;
            }
            else if (txtPaidAmount.Text == "")
            {
                objEP.SetError(txtPaidAmount, "Enter Paid Amount");
                txtPaidAmount.Focus();
                return true;
            }
            else if (txtNaration.Text == "")
            {
                objEP.SetError(txtNaration, "Enter Naration");
                txtNaration.Focus();
                return true;
            }
            else if (cmbPaymentMode.SelectedIndex == -1)
            {
                objEP.SetError(cmbPaymentMode, "Enter Paid Amount");
                cmbPaymentMode.Focus();
                return true;
            }
            else if (ValidationBank())
            {
                return true;
            }
            else
                return false;
        }

        private void Fill_BankDetails()
        {
            if (cmbBankName.SelectedIndex > -1)
            {
                objQL.BankId = Convert.ToInt32(cmbBankName.SelectedValue.ToString());
                objQL.SP_BankDetails_Select_BankId();
                txtAccountNo.Text = objQL.AccountNumber.ToString();
            }
        }

        private void Fill_BankDetails_PaymentMode()
        {
            if (cmbPaymentMode.Text != "CASH" && cmbPaymentMode.Text != "CREDIT")
            {
                if (cmbPaymentMode.Text == "CHEQUE")
                    ChequeNumber = txtChequeNo.Text;

                BankId = Convert.ToInt32(cmbBankName.SelectedValue);
                AccountNumber = txtAccountNo.Text;
                BankName = cmbBankName.Text;

                PartyBankAccountNumber = txtAccountNoParty.Text;
                PartyBank = txtBankParty.Text;
                dtTransactionDate = dtpTransactionDate.Value;
            }
        }

        private void SaveDB()
        {
            Result = 0;
            if (!Validation())
            {
                if (!FlagDelete)
                {
                    BalanceStore = objQL.Balance;
                    Fill_BankDetails_PaymentMode();
                    FlagExist = false;
                    objQL.TableId = TableId;

                    if (TableId != 0)
                    {
                        if (PaidAmountGrid != Convert.ToDouble(txtPaidAmount.Text))
                            BalanceStore = BalanceStore + PaidAmountGrid;

                        BalanceStore = BalanceStore - Convert.ToDouble(txtPaidAmount.Text);
                    }
                    else
                        BalanceStore = BalanceStore - Convert.ToDouble(txtPaidAmount.Text);


                    objQL.PaymentDate = dtpDate.Value;
                    objQL.PatientId = PatientId;
                    objQL.PaidAmount = Convert.ToDouble(txtPaidAmount.Text);
                    objQL.Naration = txtNaration.Text;
                    objQL.PaymentMode = cmbPaymentMode.Text;
                    objQL.BankId = BankId;
                    objQL.BankName = cmbBankName.Text;
                    objQL.AccountNumber = txtAccountNo.Text;
                    objQL.TransactionDate = dtpTransactionDate.Value;
                    objQL.ChequeNumber = txtChequeNo.Text;
                    objQL.PartyBank = txtBankParty.Text;
                    objQL.PartyBankAccountNumber = txtAccountNoParty.Text;
                   
                    Result = objQL.SP_Payment_Save();

                    if (Result > 0)
                    {
                        if (TableId != 0)
                            objRL.ShowMessage(8, 1);
                        else
                            objRL.ShowMessage(7, 1);
                    }
                    else
                    {
                        objRL.ShowMessage(17, 4);
                        return;
                    }
                }
                else
                {
                    BalanceStore = objQL.Balance;


                    BalanceStore = BalanceStore + PaidAmountGrid;

                    objQL.TableId = TableId;
                    Result = objQL.SP_Payment_Delete();
                    objRL.ShowMessage(9, 1);
                }

                if (Result > 0)
                {
                    objQL.Balance = BalanceStore;
                    //Result = objQL.SP_Patient_Update_Balance();
                    FillGrid();
                    ClearAll();
                }

            }
        }

        private void ClearAll()
        {

            TableId = 0;
            objEP.Clear();
            DeleteFlag = false;

            btnDelete.Enabled = false;
            txtDueAmount.Text = "";
            cmbPaymentMode.Text = "";
            txtPaidAmount.Text = "";
            dtpDate.Value = DateTime.Now.Date;
            cmbBankName.Text = "";
            txtAccountNo.Text = "";
            txtChequeNo.Text = "";
            txtNaration.Text = "";
            cmbPaymentMode.SelectedIndex = -1;
            gbAmountDetails.Visible = false;
        }

        private void btnAddBank_Click(object sender, EventArgs e)
        {
            ClinicInfo objForm = new ClinicInfo();
            objForm.ShowDialog(this);
        }

        protected void FillGrid()
        {
            //0 P.ID,
            //1 P.PaymentDate, 
            //2 P.PatientId, 
            //3 Pat.PatientName,
            //4 P.PaidAmount, 
            //5 P.Naration, 
            //6 P.PaymentMode, 
            //7 P.BankId,
            //8 P.BankName,
            //9 P.AccountNumbedr, 
            //10 P.TransactionDate,
            //11 P.ChequeNumber, 
            //12 P.PartyBank, 
            //13 P.PartyBankAccountNumber

            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objQL.PatientId = PatientId;
            ds = objQL.SP_Payment_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTotalCount.Text = "Total Patients- " + ds.Tables[0].Rows.Count;
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[2].Visible = false;
                dataGridView1.Columns[7].Visible = false;
                dataGridView1.Columns[3].Width = 250;
                dataGridView1.Columns[4].Width = 150;
                dataGridView1.Columns[4].Width = 150;
                dataGridView1.Columns[5].Width = 150;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //0 P.ID,
                //1 P.PaymentDate, 
                //2 P.PatientId, 
                //3 Pat.PatientName,
                //4 P.PaidAmount, 
                //5 P.Naration, 
                //6 P.PaymentMode, 
                //7 P.BankId,
                //8 P.BankName,
                //9 P.AccountNumbedr, 
                //10 P.TransactionDate,
                //11 P.ChequeNumber, 
                //12 P.PartyBank, 
                //13 P.PartyBankAccountNumber
                //ClearAll();

                btnDelete.Enabled = true;

                TableId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                dtpDate.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                PatientId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString());
                Fill_Patient_Details();
                txtPaidAmount.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                PaidAmountGrid = Convert.ToDouble(dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString());
                txtNaration.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                cmbPaymentMode.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();

                if (cmbPaymentMode.Text != "CASH" && cmbPaymentMode.Text != "CREDIT")
                {
                    gbChequeDetails.Visible = true;
                    BankId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString());
                    cmbBankName.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                    txtAccountNo.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
                    dtpTransactionDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString());

                    if (cmbPaymentMode.Text == "CHEQUE")
                        txtChequeNo.Text = dataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
                    else
                        txtChequeNo.Text = "";

                    txtBankParty.Text = dataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
                    txtAccountNoParty.Text = dataGridView1.Rows[e.RowIndex].Cells[13].Value.ToString();
                }
                else
                    gbChequeDetails.Visible = false;

                gbAmountDetails.Visible = true;
            }
            catch (Exception ex1) { objRL.ErrorMessge(ex1.ToString()); }
            finally { GC.Collect(); }
        }

        private void cmbPaymentMode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            objRL.Set_PaymentMode_Details(cmbPaymentMode, gbChequeDetails, lblChequeNo, txtChequeNo);
        }
    }
}

