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
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using SPApplication.Master;

namespace SPApplication.Comman
{
    public partial class Bill : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        QueryLayer objQL = new QueryLayer();
        DesignLayer objDL = new DesignLayer();
        int TableID = 0, PatientId = 0, BillParticularsId = 0;
        double RateGrid = 0, QtyGrid = 0, AmountGrid = 0;
        bool SaveUpdateFlag = false; static int RowIndexStatic;

        int RowCount = 18;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        string BillType = string.Empty;

        public Bill()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_BILL);
            objDL.SetButtonDesign(btnReport, BusinessResources.BTN_REPORT);
            objDL.SetButtonDesign_SmallSize(btnDeleteGrid, BusinessResources.BTN_DELETE);
            objDL.SetButtonDesign_SmallSize(btnAddGrid, BusinessResources.BTN_ADD);
            objDL.SetButtonDesign_SmallSize(btnClearGrid, BusinessResources.BTN_CLEAR);
            objDL.SetPlusButtonDesign(btnAddParticulars);
            objQL.SP_PaymentModeMaster_Select(cmbPaymentMode);
            objRL.GetBank(cmbBankName);
        }

        private void GetPatientInfor_function()
        {
            string GetPatientInfo = string.Empty;
            PatientId = objQL.PatientId;
            string SetType = string.Empty;
            if (objQL.BillType == "Opd")
                lblOPDNo.Text = "OPD No-" + objQL.OPDId;
            else
                lblOPDNo.Text = "IPD No-" + objQL.IpdId;

            objQL.Set_Patient_ReachTextBox_ByPatientId(rtbPatientInfo, PatientId);

            //GetPatientInfo =  SetType + "\n Patient Reg. No. : " + objQL.PatientId + "\n Patient Name      : " + objQL.PatientName.ToString() + "\n Address                : " + objQL.Address.ToString() + "\n Mobile No.          : " + objQL.MobileNo.ToString();
            //rtbPatientInfo.Text = GetPatientInfo.ToString();
            //lblBalance.Text = objQL.Balance.ToString();
        }

        private void Bill_Load(object sender, EventArgs e)
        {
            GetPatientInfor_function();
            RowIndexStatic = 0;
            lblBillNo.Text = Convert.ToString(objRL.ReturnMaxID("Bill"));
            cmbPaymentMode.Text = "Cash";
            FillBill();
            OpdId = objQL.OPDId;
            PatientId = objRL.PatientId;
            lblBalance.Text = objQL.Balance.ToString();
            BillType =  objQL.BillType;
            txtSearchBillParticulars.Focus();
        }

        protected void ClearAll()
        {
            lblBillStatus.Text = "";
            lblBillNo.Text = "";
            rtbPatientInfo.Text = "";
            ClearBillType();
            txtSearchBillParticulars.Text = "";
            dgvBillDetails.Rows.Clear();
            RowIndexStatic = 0;
            txtAmount.Text = "";
            txtTax.Text = "";
            txtTaxAmount.Text = "";
            txtDiscount.Text = "";
            txtTotalAmount.Text = "";
            cmbPaymentMode.SelectedIndex = -1;
            txtChequeNo.Text = "";
            cmbPaymentMode.Text = "";
            dtpDate.Value = DateTime.Now.Date;
            cmbBankName.Text = "";
            txtAccountNo.Text = "";
            txtChequeNo.Text = "";
            cmbPaymentMode.SelectedIndex = -1;
            TableID = 0;
        }

        int PrintFlag = 0;
        private void BillStatus_Function()
        {
            lblBillStatus.Text = "";
            if (PrintFlag == 0)
                lblBillStatus.Text = "Original";
            else
                lblBillStatus.Text = "Duplicate";
        }

        protected void FillBill()
        {
            DataSet ds = new DataSet();
            //objQL.Opdid = TableID;
            //objQL.PatientId = PatientId;
            ds = objQL.SP_Bill_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                btnReport.Enabled = true;
                TableID = Convert.ToInt32(ds.Tables[0].Rows[0]["Bill ID"].ToString());

                lblBillNo.Text = TableID.ToString();
                txtAmount.Text = ds.Tables[0].Rows[0]["Amount"].ToString();
                txtTax.Text = ds.Tables[0].Rows[0]["Tax"].ToString();
                txtTaxAmount.Text = ds.Tables[0].Rows[0]["TaxAmount"].ToString();
                txtTotalAmount.Text = ds.Tables[0].Rows[0]["TotalAmount"].ToString();
                cmbPaymentMode.Text = ds.Tables[0].Rows[0]["PaymentMode"].ToString();
                PrintFlag = Convert.ToInt32(ds.Tables[0].Rows[0]["PrintFlag"].ToString());

                if (cmbPaymentMode.Text != "CASH" && cmbPaymentMode.Text != "CREDIT")
                {
                    gbChequeDetails.Visible = true;
                    BankId = Convert.ToInt32(ds.Tables[0].Rows[0]["BankId"].ToString());
                    cmbBankName.Text = ds.Tables[0].Rows[0]["BankName"].ToString();
                    txtAccountNo.Text = ds.Tables[0].Rows[0]["AccountNumber"].ToString();
                    dtpTransactionDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["TransactionDate"].ToString());

                    if (cmbPaymentMode.Text == "CHEQUE")
                        txtChequeNo.Text = ds.Tables[0].Rows[0]["ChequeNumber"].ToString();
                    else
                        txtChequeNo.Text = "";

                    txtBankParty.Text = ds.Tables[0].Rows[0]["PartyBank"].ToString();
                    txtAccountNoParty.Text = ds.Tables[0].Rows[0]["PartyBankAccountNumber"].ToString();
                }
                else
                    gbChequeDetails.Visible = false;

                SaveUpdateFlag = true;
                DataSet dsBillParticulars = new DataSet();
                objQL.BillId = TableID;
                dsBillParticulars = objQL.SP_BillTransaction_FillGrid_By_BillID();
                if (dsBillParticulars.Tables[0].Rows.Count > 0)
                {
                    RowIndexStatic = 0;
                    for (int i = 0; i < dsBillParticulars.Tables[0].Rows.Count; i++)
                    {
                        dgvBillDetails.Rows.Add();
                        dgvBillDetails.Rows[RowIndexStatic].Cells["clmParticularsId"].Value = dsBillParticulars.Tables[0].Rows[i]["BillParticularsMasterId"].ToString();
                        dgvBillDetails.Rows[RowIndexStatic].Cells["clmParticulars"].Value = dsBillParticulars.Tables[0].Rows[i]["BillParticulars"].ToString();
                        dgvBillDetails.Rows[RowIndexStatic].Cells["clmRate"].Value = dsBillParticulars.Tables[0].Rows[i]["Rate"].ToString();
                        dgvBillDetails.Rows[RowIndexStatic].Cells["clmDays"].Value = dsBillParticulars.Tables[0].Rows[i]["Qty"].ToString();
                        dgvBillDetails.Rows[RowIndexStatic].Cells["clmAmount"].Value = dsBillParticulars.Tables[0].Rows[i]["Amount"].ToString();
                        RowIndexStatic++;
                        SrNo_Medicine();
                    }
                }
            }
            else
            {
                lblBillNo.Text = objRL.ReturnMaxID("Bill").ToString();
                TableID = 0;
                SaveUpdateFlag = false;
            }
            //ClearAll();
            PatientId = objRL.PatientId;
            objQL.PatientId = PatientId;
            BillStatus_Function();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnAddParticulars_Click(object sender, EventArgs e)
        {
            objRL.SetStringDoubleClick = string.Empty;
            objRL.DCFlagClick = true;
            BillParticulars objForm = new BillParticulars();
            objForm.ShowDialog(this);
            objRL.DCFlagClick = false;
            if (objQL.BillParticularsId != 0)
            {
                BillParticularsId = objQL.BillParticularsId;
                Fill_Bill_Particulars_ByID();
            }
        }

        protected void SearchParticulars()
        {
            lbSearchParticulars.Visible = false;
            DataSet ds = new DataSet();
            objQL.SearchFlag = true;
            if (!string.IsNullOrEmpty(Convert.ToString(txtSearchBillParticulars.Text)))
                objQL.SearchText = txtSearchBillParticulars.Text;

            ds = objQL.SP_BillParticularsMaster_FillGrid();

            if (ds.Tables[0].Rows.Count > 0)
            {
                lbSearchParticulars.Visible = true;
                lbSearchParticulars.DataSource = ds.Tables[0];
                lbSearchParticulars.ValueMember = "ID";
                lbSearchParticulars.DisplayMember = "BillParticulars";
                lbSearchParticulars.SelectedIndex = -1;
            }
        }

        private void txtSearchParticulars_KeyDown(object sender, KeyEventArgs e)
        {
            if (lbSearchParticulars.Items.Count > 0)
            {
                if (e.KeyCode == Keys.Down)
                {
                    lbSearchParticulars.SelectedIndex = 0;
                    lbSearchParticulars.Focus();
                }
            }

            if (e.KeyCode == Keys.Enter)
            {
                if (txtSearchBillParticulars.Text == "")
                    txtTax.Focus();
            }

        }

        private void lbSearchParticulars_Click(object sender, EventArgs e)
        {
            Fill_Bill_Particulars();
        }

        protected void Fill_Bill_Particulars()
        {
            txtParticulars.Text = ""; txtRateGrid.Text = ""; txtQtyGrid.Text = "";

            if (lbSearchParticulars.Items.Count > 0)
            {
                lbSearchParticulars.Visible = false;
                DataSet ds = new DataSet();
                objQL.TableId = Convert.ToInt32(lbSearchParticulars.SelectedValue);
                ds = objQL.SP_BillParticularsMaster_By_ID();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    BillParticularsId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    txtParticulars.Text = ds.Tables[0].Rows[0]["BillParticulars"].ToString();
                    txtRateGrid.Text = ds.Tables[0].Rows[0]["Rate"].ToString();
                    txtQtyGrid.Text = "1";
                    txtQtyGrid.Focus();
                }
            }
        }

        protected void Fill_Bill_Particulars_ByID()
        {
            txtParticulars.Text = ""; txtRateGrid.Text = ""; txtQtyGrid.Text = "";

            if (BillParticularsId != 0)
            {
                lbSearchParticulars.Visible = false;
                DataSet ds = new DataSet();
                objQL.TableId = Convert.ToInt32(BillParticularsId);
                ds = objQL.SP_BillParticularsMaster_By_ID();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    BillParticularsId = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    txtParticulars.Text = ds.Tables[0].Rows[0]["BillParticulars"].ToString();
                    txtRateGrid.Text = ds.Tables[0].Rows[0]["Rate"].ToString();
                    txtQtyGrid.Text = "1";
                    txtQtyGrid.Focus();
                }
            }
        }

        protected void ClearBillType()
        {
            RateGrid = 0; QtyGrid = 0; AmountGrid = 0; BillParticularsId = 0;
            //txtSearchBillType.Text = "";
            txtParticulars.Text = "";
            txtRateGrid.Text = "";
            txtQtyGrid.Text = "";
            txtTotalAmountGrid.Text = "";
            txtSearchBillParticulars.Focus();
        }

        protected void CalculateGridAmount()
        {
            RateGrid = 0; QtyGrid = 0; AmountGrid = 0;

            if (txtRateGrid.Text != "")
                RateGrid = Convert.ToDouble(txtRateGrid.Text);

            if (txtQtyGrid.Text != "")
                QtyGrid = Convert.ToDouble(txtQtyGrid.Text);

            AmountGrid = QtyGrid * RateGrid;
            txtTotalAmountGrid.Text = AmountGrid.ToString();
        }

        private void txtRateGrid_TextChanged(object sender, EventArgs e)
        {
            CalculateGridAmount();
        }

        private void txtQtyGrid_TextChanged(object sender, EventArgs e)
        {
            CalculateGridAmount();
        }

        private void txtSearchBillParticulars_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchBillParticulars.Text != "")
            {
                SearchParticulars();
            }
            else
            {
                lbSearchParticulars.Visible = false;
                ClearBillType();
            }
        }

        private void txtRateGrid_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtRateGrid);
        }

        private void txtQtyGrid_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtRateGrid);
        }



        private void btnAddGrid_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                //RowIndexStatic = 0;
                dgvBillDetails.Rows.Add();
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmParticularsId"].Value = BillParticularsId.ToString();
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmParticulars"].Value = txtParticulars.Text;
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmRate"].Value = txtRateGrid.Text;
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmDays"].Value = txtQtyGrid.Text;
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmAmount"].Value = txtTotalAmountGrid.Text;
                RowIndexStatic++;
                SrNo_Medicine();
                ClearMedicineSave();
                FillAmount();
                txtSearchBillParticulars.Focus();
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
            if (txtParticulars.Text == "")
            {
                objEP.SetError(txtParticulars, "Enter Bill Type");
                txtParticulars.Focus();
                return true;
            }
            else if (txtRateGrid.Text == "")
            {
                objEP.SetError(txtRateGrid, "Enter Rate");
                txtRateGrid.Focus();
                return true;
            }
            else if (txtQtyGrid.Text == "")
            {
                objEP.SetError(txtQtyGrid, "Enter Qty");
                txtQtyGrid.Focus();
                return true;
            }
            else if (txtTotalAmountGrid.Text == "")
            {
                objEP.SetError(txtTotalAmountGrid, "Enter Total Amount");
                return true;
            }
            else if (txtQtyGrid.Text == "")
            {
                objEP.SetError(txtQtyGrid, "Enter Qty");
                txtQtyGrid.Focus();
                return true;
            }
            else if (Convert.ToDouble(txtQtyGrid.Text) <= 0)
            {
                objEP.SetError(txtQtyGrid, "Enter Qty");
                txtQtyGrid.Focus();
                return true;
            }
            else if (Convert.ToDouble(txtTotalAmountGrid.Text) <= 0)
            {
                objEP.SetError(txtTotalAmountGrid, "Enter Total Amount");
                txtQtyGrid.Focus();
                return true;
            }
            else
                return false;
        }


        protected void ClearMedicineSave()
        {
            ClearBillType();
            txtSearchBillParticulars.Text = "";
            txtSearchBillParticulars.Focus();
        }

        protected void SrNo_Medicine()
        {
            if (dgvBillDetails.Rows.Count > 0)
            {
                int SrNo = 1;

                for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                {
                    if (dgvBillDetails.Rows[i].Cells["clmParticulars"].Value != null && dgvBillDetails.Rows[i].Cells["clmRate"].Value != null && dgvBillDetails.Rows[i].Cells["clmDays"].Value != null && dgvBillDetails.Rows[i].Cells["clmAmount"].Value != null)
                    {
                        dgvBillDetails.Rows[i].Cells["clmSrNo"].Value = SrNo.ToString();
                        SrNo++;
                    }
                }
            }
        }

        private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (dgvBillDetails.Rows.Count > 0)
            {
                for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                {
                    if (cbSelectAll.Checked == true)
                        dgvBillDetails.Rows[i].Cells[0].Value = true;
                    else
                        dgvBillDetails.Rows[i].Cells[0].Value = false;
                }
            }
        }

        private void btnDeleteGrid_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> selectedRows = (from row in dgvBillDetails.Rows.Cast<DataGridViewRow>()
                                                  where Convert.ToBoolean(row.Cells["clmSelect"].Value) == true
                                                  select row).ToList();
            if (MessageBox.Show(string.Format("Do you want to delete {0} rows?", selectedRows.Count), "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
                for (int i = dgvBillDetails.Rows.Count - 1; i >= 0; i--)
                {
                    if ((bool)dgvBillDetails.Rows[i].Cells[0].FormattedValue)
                    {
                        dgvBillDetails.Rows.RemoveAt(i);
                        RowIndexStatic--;

                        if (RowIndexStatic < 0)
                            RowIndexStatic = 0;
                    }
                }
            FillAmount();
            txtSearchBillParticulars.Focus();
        }

        private void btnClearGrid_Click(object sender, EventArgs e)
        {
            ClearBillType();
        }

        protected void FillAmount()
        {
            if (dgvBillDetails.Rows.Count > 0)
            {
                Amount = 0;
                for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                {
                    Amount += Convert.ToDouble(dgvBillDetails.Rows[i].Cells["clmAmount"].Value.ToString());
                }
                txtAmount.Text = Amount.ToString();
            }
            else
            {
                txtAmount.Text = "";
                txtTax.Text = "";
                txtTaxAmount.Text = "";
                txtDiscount.Text = "";
                txtTotalAmount.Text = "";
            }
        }

        double Tax = 0, TaxAmount = 0, Discount = 0, Amount = 0, TotalAmount = 0;
        protected void CalculateAmount()
        {
            Tax = 0; TaxAmount = 0; Discount = 0; Amount = 0; TotalAmount = 0;

            if (txtAmount.Text != "")
                Amount = Convert.ToDouble(txtAmount.Text);

            if (txtTax.Text != "")
                Tax = Convert.ToDouble(txtTax.Text);

            if (txtDiscount.Text != "")
                Discount = Convert.ToDouble(txtDiscount.Text);

            TaxAmount = Amount * Tax / 100;
            txtTaxAmount.Text = TaxAmount.ToString();
            TotalAmount = Amount + TaxAmount - Discount;

            txtTotalAmount.Text = TotalAmount.ToString();
        }

        private void txtTax_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void cmbPaymentType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            objRL.Set_PaymentMode_Details(cmbPaymentMode, gbChequeDetails, lblChequeNo, txtChequeNo);
        }

        private void txtTax_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtTax);
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            objRL.FloatValue(sender, e, txtDiscount);
        }

        int Result = 0;

        protected bool ValidationBill()
        {
            if (lblBillNo.Text == "")
            {
                lblBillNo.Focus();
                objEP.SetError(lblBillNo, "Enter Bill Number");
                return true;
            }
            else if (PatientId == 0)
            {
                rtbPatientInfo.Focus();
                objEP.SetError(rtbPatientInfo, "Select Patient");
                return true;
            }
            else if (objQL.OPDId == 0 && objQL.IpdId == 0)
            {
                rtbPatientInfo.Focus();
                objEP.SetError(rtbPatientInfo, "Enter OPD Id");
                return true;
            }
            else if (lblBillStatus.Text == "")
            {
                lblBillStatus.Focus();
                objEP.SetError(lblBillStatus, "Enter Bill Status");
                return true;
            }
            else if (txtAmount.Text == "")
            {
                txtAmount.Focus();
                objEP.SetError(txtAmount, "Enter Amount");
                return true;
            }
            else if (txtTotalAmount.Text == "")
            {
                txtTotalAmount.Focus();
                objEP.SetError(txtTotalAmount, "Enter Total Amount");
                return true;
            }
            else if (cmbPaymentMode.SelectedIndex == -1)
            {
                cmbPaymentMode.Focus();
                objEP.SetError(cmbPaymentMode, "Select Payment Type");
                return true;
            }
            else if (dgvBillDetails.Rows.Count == 0)
            {
                dgvBillDetails.Focus();
                objEP.SetError(dgvBillDetails, "Enter Particulars");
                return true;
            }
            else if (ValidationBank())
            {
                return true;
            }
            else
                return false;
        }

     

        private bool ValidationBank()
        {
            bool ReturnFlag = false;
            objEP.Clear();
            if (cmbPaymentMode.Text != "CASH" && cmbPaymentMode.Text != "CREDIT" && cmbPaymentMode.Text != "ONLINE")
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
        string ChequeNumber = "", ChequeBank = "", NEFTBank = "", NEFTAccountNumber = "";
        int OpdId = 0, BankId = 0;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidationBill())
            {
                double.TryParse(txtAmount.Text, out Amount);
                double.TryParse(txtTax.Text, out Tax);
                double.TryParse(txtTaxAmount.Text, out Tax);
                double.TryParse(txtTotalAmount.Text, out TotalAmount);

                objQL.TableId = TableID;
                objQL.BillDate = dtpDate.Value;

                if (objQL.BillType == "Opd")
                    objQL.OPDId = OpdId;
                else
                    objQL.OPDId = objQL.IpdId;
                
                objQL.PatientId = objRL.PatientId;
                objQL.Amount = Amount;
                objQL.Tax = Tax;
                objQL.TaxAmount = TaxAmount;
                objQL.Discount = Discount;
                objQL.TotalAmount = TotalAmount;

                //objQL.PaymentType = cmbPaymentMode.Text;
                //objQL.ChequeDate = dtpChequeDate.Value;
                //objQL.ChequeBankName = ChequeBank;
                //objQL.ChequeNumber = ChequeNumber;
                //objQL.NEFTDate = dtpNEFTDate.Value;
                //objQL.NEFTBankName = NEFTBank;
                //objQL.NEFTAccountNumber = NEFTAccountNumber;

                objQL.PaymentMode = cmbPaymentMode.Text;
                objQL.BankId = BankId;
                objQL.BankName = cmbBankName.Text;
                objQL.AccountNumber = txtAccountNo.Text;
                objQL.TransactionDate = dtpTransactionDate.Value;
                objQL.ChequeNumber = txtChequeNo.Text;
                objQL.PartyBank = txtBankParty.Text;
                objQL.PartyBankAccountNumber = txtAccountNoParty.Text;

                objQL.PrintFlag = "0";
                objQL.PrintCount = "0";
               
                //objQL.BillType = "Opd";
                Result = objQL.SP_Bill_Insert_Update();

                if (Result > 0)
                {
                    if (TableID == 0)
                        TableID = objRL.ReturnMaxID_Fix("Bill");
                    else
                    {
                        objQL.BillId = TableID;
                        Result = objQL.SP_BillTransaction_Delete();
                    }

                    if (TableID != 0)
                    {
                        if (dgvBillDetails.Rows.Count > 0)
                        {
                            btnReport.Enabled = true;
                            DateTime SaveDate;

                            if (SaveUpdateFlag)
                                SaveDate = dtpDate.Value;
                            else
                                SaveDate = DateTime.Now.Date;

                            for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                            {
                                if (dgvBillDetails.Rows[i].Cells["clmParticulars"].Value != null && dgvBillDetails.Rows[i].Cells["clmRate"].Value != null && dgvBillDetails.Rows[i].Cells["clmDays"].Value != null && dgvBillDetails.Rows[i].Cells["clmAmount"].Value != null)
                                {
                                    objQL.EntryDate = DateTime.Now.Date;
                                    objQL.BillId = TableID;

                                    if (!string.IsNullOrEmpty(Convert.ToString(dgvBillDetails.Rows[i].Cells["clmParticularsId"].Value)))
                                        objQL.BillParticularsId = Convert.ToInt32(dgvBillDetails.Rows[i].Cells["clmParticularsId"].Value.ToString());

                                    if (!string.IsNullOrEmpty(Convert.ToString(dgvBillDetails.Rows[i].Cells["clmParticulars"].Value)))
                                        objQL.BillParticulars = dgvBillDetails.Rows[i].Cells["clmParticulars"].Value.ToString();

                                    if (!string.IsNullOrEmpty(Convert.ToString(dgvBillDetails.Rows[i].Cells["clmRate"].Value)))
                                        objQL.Rate = Convert.ToDouble(dgvBillDetails.Rows[i].Cells["clmRate"].Value.ToString());

                                    if (!string.IsNullOrEmpty(Convert.ToString(dgvBillDetails.Rows[i].Cells["clmDays"].Value)))
                                        objQL.Qty = dgvBillDetails.Rows[i].Cells["clmDays"].Value.ToString();

                                    if (!string.IsNullOrEmpty(Convert.ToString(dgvBillDetails.Rows[i].Cells["clmAmount"].Value)))
                                        objQL.Amount = Convert.ToDouble(dgvBillDetails.Rows[i].Cells["clmAmount"].Value.ToString());

                                    Result = objQL.SP_BillTransaction_Insert();
                                }
                            }

                            if (objQL.PaymentType == "CREDIT")
                            {
                                objQL.Balance = objQL.Balance + Convert.ToDouble(txtTotalAmount.Text.ToString());
                               // Result = objQL.SP_Patient_Update_Balance();
                            }
                            objRL.ShowMessage(7, 1);
                            //gbBillDetails.Enabled = false;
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

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (dgvBillDetails.Rows.Count > 0)
            {
                Bill_Excel();

                //FlagBill = false;
                //RowCount = 13;

                //object misValue = System.Reflection.Missing.Value;
                //myExcelApp = new Excel.Application();
                //myExcelWorkbooks = myExcelApp.Workbooks;

                //objRL.ClearExcelPath();
                //objRL.isPDF = true;
                //objRL.Form_ExcelFileName = "Bill.xlsx";
                //objRL.Form_ReportFileName = RedundancyLogics.OPD_RegistrationNo + "-BillNo-" + lblBillNo.Text + "-";
                //objRL.Form_DestinationReportFilePath = "\\Bill\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                //objRL.Path_Comman();

                //myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                //Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                //myExcelWorksheet.get_Range("C8", misValue).Formula = lblBillNo.Text;
                //myExcelWorksheet.get_Range("C9", misValue).Formula = objQL.PatientName;
                //myExcelWorksheet.get_Range("C10", misValue).Formula = RedundancyLogics.PatientAddress;
                //myExcelWorksheet.get_Range("C12", misValue).Formula = RedundancyLogics.PatientMobileNumber;
                //myExcelWorksheet.get_Range("C13", misValue).Formula = RedundancyLogics.DateOfBirth;


                //myExcelWorksheet.get_Range("I8", misValue).Formula = DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat);
                //myExcelWorksheet.get_Range("I9", misValue).Formula = RedundancyLogics.OPD_RegistrationNo;
                //myExcelWorksheet.get_Range("I10", misValue).Formula = RedundancyLogics.PatientRegistrationNumber;
                //myExcelWorksheet.get_Range("I11", misValue).Formula = RedundancyLogics.OPD_InchargeCosultant;
                //myExcelWorksheet.get_Range("I12", misValue).Formula = lblBillStatus.Text;

                //myExcelWorksheet.get_Range("H13", misValue).Formula = RedundancyLogics.PatientAge;
                //myExcelWorksheet.get_Range("J13", misValue).Formula = RedundancyLogics.Sex_Static;


                //RowCount = 15;
                //Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                //Fill_Merge_Cell("B", "G", misValue, myExcelWorksheet, "Particulars");
                //Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, "Rate");
                //Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Qty/Days");
                //Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "Amount");
                //RowCount++;
                //int SRNO = 1;

                //for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                //{
                //    FlagBill = false;
                //    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                //    Fill_Merge_Cell("B", "G", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmBillType"].Value.ToString());
                //    FlagBill = true;
                //    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmRate"].Value.ToString());
                //    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmDays"].Value.ToString());
                //    Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmAmount"].Value.ToString());
                //    RowCount++;
                //    SRNO++;
                //}

                //FlagBill = false;
                //int StoreCount = 0;
                //StoreCount = RowCount;

                //FlagBill = false;
                //Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Amount");
                //FlagBill = true;
                //Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, txtAmount.Text);
                //RowCount++;

                //FlagBill = false;
                //Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Tax");
                //FlagBill = true;
                //Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, txtTax.Text);
                //RowCount++;

                //FlagBill = false;
                //Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Tax Amount");
                //FlagBill = true;
                //Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, txtTaxAmount.Text);
                //RowCount++;

                //FlagBill = false;
                //Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Discount");
                //FlagBill = true;
                //Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, txtDiscount.Text);
                //RowCount++;

                //FlagBill = false;
                //Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Total Amount");
                //FlagBill = true;
                //Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, txtTotalAmount.Text);
                //RowCount++;

                //FlagBill = false;
                //Fill_Merge_Cell("A", "J", misValue, myExcelWorksheet, "Payment Type");
                //FlagBill = true;
                //Fill_Merge_Cell("K", "K", misValue, myExcelWorksheet, cmbPaymentType.Text);
                //RowCount++;


                //if (cmbPaymentType.Text == "CHEQUE")
                //{
                //    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Cheque Date: ");
                //    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, dtpChequeDate.Value.ToString("dd/MM/yyyy"));
                //    RowCount++;

                //    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Bank Name: ");
                //    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtBankNameCheque.Text);
                //    RowCount++;

                //    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Cheque Number: ");
                //    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtChequeNo.Text);
                //    RowCount++;
                //}
                //if (cmbPaymentType.Text == "NEFT")
                //{
                //    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Date: ");
                //    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, dtpNEFTDate.Value.ToString("dd/MM/yyyy"));
                //    RowCount++;

                //    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Bank Name: ");
                //    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtBankNameNEFT.Text);
                //    RowCount++;

                //    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Account No.: ");
                //    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtAccountNoNEFT.Text);
                //    RowCount++;
                //}

                //if (txtTotalAmount.Text != "")
                //{
                //    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Amount in Words.: ");
                //    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, words(Convert.ToInt32(txtTotalAmount.Text)));
                //}

                //myExcelWorkbook.Save();

                //string PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                //const int xlQualityStandard = 0;
                //myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                //myExcelWorkbook.Close(true, misValue, misValue);
                //myExcelApp.Quit();

                //objRL.ShowMessage(22, 1);

                //DialogResult dr;
                //dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                //if (dr == DialogResult.Yes)
                //    System.Diagnostics.Process.Start(PDFReport);
                //objRL.DeleteExcelFile();
            }
        }

        public string words(int numbers)
        {
            int number = numbers;
            if (number == 0) return "Zero Only";
            if (number == -2147483648) return "Minus Two Hundred and Fourteen Crore Seventy Four Lakh Eighty Three Thousand Six Hundred and Forty Eight";
            int[] num = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (number < 0)
            {
                sb.Append("Minus ");
                number = -number;
            }
            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
"Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
"Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
"Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };
            num[0] = number % 1000; // units
            num[1] = number / 1000;
            num[2] = number / 100000;
            num[1] = num[1] - 100 * num[2]; // thousands
            num[3] = number / 10000000; // crores
            num[2] = num[2] - 100 * num[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (num[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (num[i] == 0) continue;
                u = num[i] % 10; // ones
                t = num[i] / 10;
                h = num[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    //if (h > 0 || i == 0) sb.Append("and ");
                    if (h > 0 || i == 0) sb.Append("and ");
                    if (t == 0)
                        sb.Append(words0[u]);
                    else if (t == 1)
                        sb.Append(words1[u]);
                    else
                        sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd() + " Only";
        }

        protected void DrawBorder(Excel.Range Functionrange)
        {
            Excel.Borders borders = Functionrange.Borders;
            //borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            borders[Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeTop].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeBottom].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders[Excel.XlBordersIndex.xlEdgeRight].LineStyle = Excel.XlBorderWeight.xlHairline;
            borders.Weight = 1D;
        }

        bool FlagBill = false; bool AlignFlag = false; bool boldflag = false;
        protected void Fill_Merge_Cell(string Cell1, string Cell2, object val1, Excel.Worksheet myExcelWorksheet, string SetValue)
        {
            //CellFlag = false;
            if (!CellFlag)
            {
                Cell1 = Cell1 + RowCount;
                Cell2 = Cell2 + RowCount;
            }

            Microsoft.Office.Interop.Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            AlingRange1.Merge(val1);

            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            if (boldflag)
                AlingRange1.EntireRow.Font.Bold = true;


            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            Microsoft.Office.Interop.Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);

            if (AFlag == 0)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            if (AFlag == 1)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            if (AFlag == 2)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            if (BorderFlag)
                DrawBorder(AlingRange2);

            if (MH_Value)
            {
                AlingRange2.RowHeight = 60;
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                AlingRange2.WrapText = true;
            }

            if (AlignFlag)
            {
                AlingRange1.VerticalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignTop;
                //AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlVAlign.xlVAlignTop;
            }

            //Cell1 = Cell1 + RowCount;
            //Cell2 = Cell2 + RowCount;
            //Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            //AlingRange1.Merge(val1);
            //myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            //Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);

            //if (FlagBill == false)
            //    AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            //else
            //    AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            //DrawBorder(AlingRange2);

            //if (MH_Value == true)
            //    AlingRange2.RowHeight = 60;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            BillStatus_Function();
        }

        private void lbSearchParticulars_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
                Fill_Bill_Particulars();

            if (e.KeyCode == Keys.Escape)
            {
                lbSearchParticulars.Visible = false;
                txtSearchBillParticulars.Text = "";
                txtSearchBillParticulars.Focus();
            }
        }

        private void txtRateGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtQtyGrid.Focus();
        }

        private void txtQtyGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnAddGrid.Focus();
        }

        private void txtTax_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtDiscount.Focus();
        }

        private void txtDiscount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                cmbPaymentMode.Focus();
        }

        private void ClearCheque()
        {
            BankId = 0;
            cmbBankName.SelectedIndex = -1;
            txtAccountNo.Text = "";
            dtpTransactionDate.Value = DateTime.Now.Date;
            txtChequeNo.Text = "";
            txtBankParty.Text = "";
            txtAccountNoParty.Text = "";
            gbChequeDetails.Visible = false;
        }

        private void cmbPaymentMode_KeyDown(object sender, KeyEventArgs e)
        {
            if (cmbPaymentMode.SelectedIndex > -1)
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                {
                    if (cmbPaymentMode.Text != "CASH" && cmbPaymentMode.Text != "CHARITY" && cmbPaymentMode.Text != "CREDIT")
                    {
                        gbChequeDetails.Visible = true;
                        cmbBankName.Focus();
                    }
                    else
                    {
                        ClearCheque();
                        gbChequeDetails.Visible = false;
                        btnSave.Focus();
                    }
                }
            }
        }

      
        private void txtBankNameCheque_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtChequeNo.Focus();
        }

        private void txtChequeNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }

       
        private void txtAccountNoNEFT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();

        }

        bool BorderFlag = false; bool CellFlag = false;
        string PDFReport = string.Empty;
        int AFlag = 0; int SrNo = 1;

        public void Bill_Excel()
        {
            using (new CursorWait())
            {
                BorderFlag = true;
                RedundancyLogics.AdmitDate = DateTime.Now.Date;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "Bill.xlsx";
                objRL.Form_ReportFileName = "Bill-" + RedundancyLogics.OPD_RegistrationNo + "-";
                objRL.Form_DestinationReportFilePath = "\\Bill\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                objRL.Path_Comman();

                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                objRL.Get_User_Details();
                //string RegNo = string.Empty;
                //string DoctorName = string.Empty;
                //string Qualification = string.Empty;

                //DataSet dsLogin = new DataSet();
                //objQL.TableId = BusinessLayer.UserId_Static;
                //dsLogin = objQL.SP_Login_By_Id();

                //if (dsLogin.Tables[0].Rows.Count > 0)
                //{
                //    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["FullName"].ToString()))
                //        DoctorName = dsLogin.Tables[0].Rows[0]["FullName"].ToString();

                //    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["RegNo"].ToString()))
                //        RegNo = dsLogin.Tables[0].Rows[0]["RegNo"].ToString();

                //    if (!string.IsNullOrEmpty(dsLogin.Tables[0].Rows[0]["Qualification"].ToString()))
                //        Qualification = dsLogin.Tables[0].Rows[0]["Qualification"].ToString();
                //}

                objQL.SP_ClinicInformation_Select_Report();

                string ReportType = "Bill cum Receipt Report";

                if (!string.IsNullOrEmpty(Convert.ToString(ReportType)))
                    myExcelWorksheet.get_Range("A2", misValue).Formula = ReportType;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.PatientName)))
                    myExcelWorksheet.get_Range("B3", misValue).Formula = objQL.PatientName;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.Address)))
                    myExcelWorksheet.get_Range("B4", misValue).Formula = objQL.Address;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.MobileNo)))
                    myExcelWorksheet.get_Range("B5", misValue).Formula = objQL.MobileNo;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.Sex)))
                    myExcelWorksheet.get_Range("C5", misValue).Formula = "Sex: " + objQL.Sex;
                if (!string.IsNullOrEmpty(Convert.ToString(objQL.Age)))
                    myExcelWorksheet.get_Range("D5", misValue).Formula = "Age: " + objQL.Age;

                //if (!string.IsNullOrEmpty(Convert.ToString(objQL.DOB)))
                //    myExcelWorksheet.get_Range("E5", misValue).Formula = "DOB: " + objQL.DOB.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                myExcelWorksheet.get_Range("B6", misValue).Formula = objRL.DoctorName_RL.ToString();

                myExcelWorksheet.get_Range("H3", misValue).Formula = dtpDate.Value.ToString("dd/MMM/yyyy");

                if (!string.IsNullOrEmpty(Convert.ToString(objQL.BillType)))
                {
                    if (objQL.BillType == "Opd")
                    {
                        myExcelWorksheet.get_Range("G4", misValue).Formula = "OPD No.";
                        myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.OPDId;
                    }
                    else
                    {
                        myExcelWorksheet.get_Range("G4", misValue).Formula = "IPD No.";
                        myExcelWorksheet.get_Range("H4", misValue).Formula = objQL.IpdId;
                    }
                }
                
                myExcelWorksheet.get_Range("H5", misValue).Formula = objQL.PatientId;
               // myExcelWorksheet.get_Range("H6", misValue).Formula = objRL.RegNo_RL;
                myExcelWorksheet.get_Range("H6", misValue).Formula = lblBillNo.Text;

                //myExcelWorksheet.get_Range("A7", misValue).Formula = "Follow up Date: " + objQL.FollowupDate.ToString(BusinessResources.DATEFORMAT_DDMMYYYY);

                myExcelWorksheet.get_Range("A7", misValue).Formula = "Date of Admit: " + objQL.DateOfAdmission.ToString();
                myExcelWorksheet.get_Range("E7", misValue).Formula = "Date of Discharge: " + objQL.DateOfDischarge.ToString();

                //myExcelWorksheet.get_Range("A1", misValue).Formula = objQL.ClinicName.ToString();
                //myExcelWorksheet.get_Range("A2", misValue).Formula = objQL.ClinicAddress.ToString() + "- " + objQL.ClinicContactNumber.ToString();

                //myExcelWorksheet.get_Range("C4", misValue).Formula = ": " + objQL.PatientName;
                //myExcelWorksheet.get_Range("C5", misValue).Formula = ": " + objQL.Sex;

                //myExcelWorksheet.get_Range("C6", misValue).Formula = ": " + objQL.Address + objQL.MobileNo;
                //myExcelWorksheet.get_Range("C8", misValue).Formula = ": " + objQL.MobileNo;

                //myExcelWorksheet.get_Range("I4", misValue).Formula = ": " + dtpDate.Value.ToString("dd/MMM/yyyy");
                //myExcelWorksheet.get_Range("I5", misValue).Formula = ": " + PatientId;
                //myExcelWorksheet.get_Range("I6", misValue).Formula = ": " + OpdId;
                //myExcelWorksheet.get_Range("I7", misValue).Formula = ": " + DoctorName.ToString();

                //myExcelWorksheet.get_Range("I8", misValue).Formula = ": " + RegNo.ToString();

                RowCount = 9;
                CellFlag = false;
                BorderFlag = true;
                AFlag = 1;

                if (dgvBillDetails.Rows.Count > 0)
                {
                    SrNo = 1;
                    for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                    {
                        if (dgvBillDetails.Rows[i].Cells["clmParticulars"].Value != null && dgvBillDetails.Rows[i].Cells["clmRate"].Value != null && dgvBillDetails.Rows[i].Cells["clmDays"].Value != null && dgvBillDetails.Rows[i].Cells["clmAmount"].Value != null)
                        {
                            AFlag = 1;
                            Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SrNo.ToString());
                            AFlag = 0;
                            Fill_Merge_Cell("B", "E", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmParticulars"].Value.ToString());
                            AFlag = 2;
                            Fill_Merge_Cell("F", "F", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmRate"].Value.ToString());
                            Fill_Merge_Cell("G", "G", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmDays"].Value.ToString());
                            Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmAmount"].Value.ToString());
                            SrNo++; RowCount++;
                        }
                    }
                }

                CellFlag = false;
              //  RowCount++;
                AFlag = 0;
                Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Amount");
                AFlag = 2;
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, txtAmount.Text);

                RowCount++;
                AFlag = 0;
                Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Tax");
                AFlag = 2;
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, txtTax.Text);

                RowCount++;
                AFlag = 0;
                Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Tax Amount");
                AFlag = 2;
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, txtTaxAmount.Text);

                RowCount++;
                AFlag = 0;
                Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Discount");
                AFlag = 2;
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, txtDiscount.Text);

                RowCount++;
                AFlag = 0;
                Fill_Merge_Cell("A", "G", misValue, myExcelWorksheet, "Total Amount");
                AFlag = 2;
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, txtTotalAmount.Text);

                RowCount++;
                if (txtTotalAmount.Text != "")
                {
                    AFlag = 0;
                    Fill_Merge_Cell("A", "H", misValue, myExcelWorksheet, "In Words : " + words(Convert.ToInt32(txtTotalAmount.Text)));
                }

                RowCount++;
                AFlag = 0;
                Fill_Merge_Cell("A", "H", misValue, myExcelWorksheet, "Payment Mode: " + cmbPaymentMode.Text);
                //AFlag = 2;
                //Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, cmbPaymentMode.Text);

                //RowCount++;
                //Fill_Merge_Cell("A", "H", misValue, myExcelWorksheet, cmbPaymentMode.Text);

                RowCount++; RowCount++; RowCount++;

                AFlag = 1; CellFlag = false; BorderFlag = false;
                Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, "Authorised Signatory"); RowCount++;
                Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, objQL.ClinicSignatureName); RowCount++;
                Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, objRL.DoctorName_RL); RowCount++;
                Fill_Merge_Cell("F", "H", misValue, myExcelWorksheet, objRL.RegNo_RL); RowCount++;
                //Fill_Merge_Cell("F", "K", misValue, myExcelWorksheet, Qualification.ToString()); RowCount++;

                myExcelWorkbook.Save();
                PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");

                try
                {
                    const int xlQualityStandard = 0;
                    myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false, Type.Missing, Type.Missing, false, Type.Missing);
                    myExcelWorkbook.Close(true, misValue, misValue);
                    myExcelApp.Quit();

                    //objRL.ShowMessage(22, 1);

                    //DialogResult dr;
                    //dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                    //if (dr == DialogResult.Yes)
                    //    System.Diagnostics.Process.Start(objRL.RL_DestinationPath);

                    System.Diagnostics.Process.Start(PDFReport);
                    //objRL.DeleteExcelFile();

                    objQL.BillId = TableID;
                    Result = objQL.SP_Bill_Update();
                }
                catch (Exception ex1)
                {
                    objRL.ShowMessage(27, 4);
                    return;
                }
            }
        }

        public class CursorWait : IDisposable
        {
            public CursorWait(bool appStarting = false, bool applicationCursor = false)
            {
                // Wait
                Cursor.Current = appStarting ? Cursors.AppStarting : Cursors.WaitCursor;
                if (applicationCursor) System.Windows.Forms.Application.UseWaitCursor = true;
            }

            public void Dispose()
            {
                // Reset
                Cursor.Current = Cursors.Default;
                System.Windows.Forms.Application.UseWaitCursor = false;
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

        private void DeleteRecord()
        {
            objQL.TableId = TableID;
            Result = objQL.SP_Bill_Delete();

            if (Result > 0)
            {
                objQL.BillId = TableID;
                Result = objQL.SP_BillTransaction_Delete();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBillDetails.Rows.Count > 0)
            {
                DialogResult dr;
                dr = objRL.Delete_Record_Show_Message(); //MessageBox.Show("Do yo want to delete this opd record", "Delete Record", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    DeleteRecord();
                    ClearAll();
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

        private void cmbBankName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Fill_BankDetails();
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
    }
}
