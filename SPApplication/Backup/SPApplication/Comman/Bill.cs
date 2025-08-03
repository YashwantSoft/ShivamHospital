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
using SEApplication;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using SPApplication.OPD.PatientDetails;
using SPApplication.Master;

namespace SPApplication.Comman
{
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();

        int  TableID = 0;
        bool SaveUpdateFlag = false; static int RowIndexStatic;

        private void Bill_Load(object sender, EventArgs e)
        {
            RowIndexStatic = 0;
            objRL.FillColor(lblHeader);
            FillBill();
            txtPatientRegNo.Text = RedundancyLogics.PatientRegistrationNumber;
            txtOPDRegNo.Text = RedundancyLogics.OPD_RegistrationNo;
            txtFullName.Text = RedundancyLogics.PatientFullName;
        }

        protected void ClearAll()
        {
            txtBillNo.Text = "";
            txtFullName.Text = "";
            txtPatientRegNo.Text = "";
            txtOPDRegNo.Text = "";
            ClearBillType();
            txtSearchBillType.Text = "";
            dgvBillDetails.Rows.Clear();
            RowIndexStatic = 0;
            txtAmount.Text = "";
            txtTax.Text = "";
            txtTaxAmount.Text = "";
            txtDiscount.Text = "";
            txtTotalAmount.Text = "";
            cmbPaymentType.SelectedIndex = -1;
            txtBankNameCheque.Text = "";
            txtChequeNo.Text = "";
            txtBankNameNEFT.Text = "";
            txtAccountNoNEFT.Text = "";
            TableID = 0;
        }

        protected void FillBill()
        {
            ClearAll();
            DataSet ds = new DataSet();
            objBL.Query = "select ID,CommanId,SaveType,EntryDate,BillNumber,PatientId,Amount,Tax,TaxAmount,Discount,TotalAmount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,BillStatus,PrintFlag,PrintCount,UserId from Bill where CancelTag=0 and SaveType='" + RedundancyLogics.SaveType + "' and CommanId=" + RedundancyLogics.Comman_ID + "";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                TableID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                txtBillNo.Text = ds.Tables[0].Rows[0]["BillNumber"].ToString();
                txtAmount.Text = ds.Tables[0].Rows[0]["Amount"].ToString();
                txtTax.Text = ds.Tables[0].Rows[0]["Tax"].ToString();
                txtTaxAmount.Text = ds.Tables[0].Rows[0]["TaxAmount"].ToString();
                txtDiscount.Text = ds.Tables[0].Rows[0]["Discount"].ToString();
                txtTaxAmount.Text = ds.Tables[0].Rows[0]["TotalAmount"].ToString();
                cmbPaymentType.Text = ds.Tables[0].Rows[0]["PaymentType"].ToString();

                if (ds.Tables[0].Rows[0]["PaymentType"].ToString() == "CHEQUE")
                {
                    gbChequeDetails.Visible = true;
                    dtpChequeDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["ChequeDate"].ToString());
                    txtBankNameCheque.Text = ds.Tables[0].Rows[0]["ChequeBankName"].ToString();
                    txtChequeNo.Text = ds.Tables[0].Rows[0]["ChequeNumber"].ToString();
                }

                if (ds.Tables[0].Rows[0]["PaymentType"].ToString() == "NEFT")
                {
                    gbNEFTDetails.Visible = true;
                    dtpNEFTDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["NEFTDate"].ToString());
                    txtBankNameNEFT.Text = ds.Tables[0].Rows[0]["NEFTBankName"].ToString();
                    txtAccountNoNEFT.Text = ds.Tables[0].Rows[0]["NEFTAccountNumber"].ToString();
                }
                SaveUpdateFlag = true;

                DataSet dsBillParticulars = new DataSet();
                objBL.Query = "select ID,BillId,BillType,Rate,Qty,Amount from BillTransaction where CancelTag=0 and BillId=" + TableID + "";
                dsBillParticulars = objBL.ReturnDataSet();
                if (dsBillParticulars.Tables[0].Rows.Count > 0)
                {
                    RowIndexStatic = 0;
                    for (int i = 0; i < dsBillParticulars.Tables[0].Rows.Count; i++)
                    {
                        dgvBillDetails.Rows.Add();
                        dgvBillDetails.Rows[RowIndexStatic].Cells["clmBillType"].Value = dsBillParticulars.Tables[0].Rows[i]["BillType"].ToString();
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
                txtBillNo.Text = objRL.ReturnMaxID("Bill").ToString();
                TableID = 0;
                SaveUpdateFlag = false;
            }
            txtBillStatus.Text = "Original";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnAddParticulars_Click(object sender, EventArgs e)
        {
            BillParticulars objForm = new BillParticulars();
            objForm.ShowDialog(this);
        }

        protected void SearchParticulars()
        {
            lbSearchParticulars.Visible = false;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,BillType from BillParticulars where BillType like '%" + txtSearchBillType.Text + "%' and CancelTag=0";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbSearchParticulars.Visible = true;
                lbSearchParticulars.DataSource = ds.Tables[0];
                lbSearchParticulars.ValueMember = "ID";
                lbSearchParticulars.DisplayMember = "BillType";
            }
        }

        private void txtSearchParticulars_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtSearchBillType.Text != "")
                if (e.KeyCode == Keys.Enter && e.KeyCode == Keys.Down)
                    lbSearchParticulars.Focus();
        }

        private void lbSearchParticulars_Click(object sender, EventArgs e)
        {
            Fill_Medicine();
        }

        protected void Fill_Medicine()
        {
            if (lbSearchParticulars.Items.Count > 0)
            {
                txtBillType.Text = lbSearchParticulars.Text;
                lbSearchParticulars.Visible = false;
                DataSet ds = new DataSet();
                objBL.Query = "select ID,BillType,Rate from BillParticulars where ID=" + lbSearchParticulars.SelectedValue + " and CancelTag=0";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtBillType.Text = ds.Tables[0].Rows[0]["BillType"].ToString();
                    txtRateGrid.Text = ds.Tables[0].Rows[0]["Rate"].ToString();
                }
            }
        }

        protected void ClearBillType()
        {
            RateGrid = 0; QtyGrid = 0; AmountGrid = 0;
            //txtSearchBillType.Text = "";
            txtBillType.Text = "";
            txtRateGrid.Text = "";
            txtQtyGrid.Text = "";
            txtTotalAmountGrid.Text = "";
            txtQtyGrid.Focus();
        }

        double RateGrid = 0, QtyGrid = 0, AmountGrid = 0;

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

        private void txtSearchBillType_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchBillType.Text != "")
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

        private void btnAddToGrid_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                //RowIndexStatic = 0;
                dgvBillDetails.Rows.Add();
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmBillType"].Value = txtBillType.Text;
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmRate"].Value = txtRateGrid.Text;
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmDays"].Value = txtQtyGrid.Text;
                dgvBillDetails.Rows[RowIndexStatic].Cells["clmAmount"].Value = txtTotalAmountGrid.Text;
                RowIndexStatic++;
                SrNo_Medicine();
                ClearMedicineSave();
                FillAmount();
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
            if (txtBillType.Text == "")
            {
                objEP.SetError(txtBillType, "Enter Bill Type");
                txtBillType.Focus();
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
            txtSearchBillType.Text = "";
            txtSearchBillType.Focus();
        }

        protected void SrNo_Medicine()
        {
            if (dgvBillDetails.Rows.Count > 0)
            {
                int SrNo = 1;

                for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                {
                    if (dgvBillDetails.Rows[i].Cells["clmBillType"].Value != null && dgvBillDetails.Rows[i].Cells["clmRate"].Value != null && dgvBillDetails.Rows[i].Cells["clmDays"].Value != null && dgvBillDetails.Rows[i].Cells["clmAmount"].Value != null)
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

        private void btnGridDelete_Click(object sender, EventArgs e)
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
        }

        private void btnAddClear_Click(object sender, EventArgs e)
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
            if (cmbPaymentType.SelectedIndex > -1)
            {
                gbNEFTDetails.Visible = false;
                gbChequeDetails.Visible = false;

                if (cmbPaymentType.Text == "NEFT")
                {
                    gbNEFTDetails.Visible = true;
                    gbChequeDetails.Visible = false;
                }
                if (cmbPaymentType.Text == "CHEQUE")
                {
                    gbNEFTDetails.Visible = false;
                    gbChequeDetails.Visible = true;
                }
            }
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
            txtBillStatus.Text = "New Bill";
            if (txtBillNo.Text == "")
            {
                txtBillNo.Focus();
                objEP.SetError(txtBillNo, "Enter Bill Number");
                return true;
            }
            else if (txtFullName.Text == "")
            {
                txtFullName.Focus();
                objEP.SetError(txtFullName, "Enter Full Name");
                return true;
            }
            else if (txtPatientRegNo.Text == "")
            {
                txtPatientRegNo.Focus();
                objEP.SetError(txtPatientRegNo, "Enter Patient RegNo");
                return true;
            }
            else if (txtOPDRegNo.Text == "")
            {
                txtOPDRegNo.Focus();
                objEP.SetError(txtOPDRegNo, "Enter OPD RegNo");
                return true;
            }
            else if (txtBillStatus.Text == "")
            {
                txtBillStatus.Focus();
                objEP.SetError(txtBillStatus, "Enter Bill Status");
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
            else if (cmbPaymentType.SelectedIndex == -1)
            {
                cmbPaymentType.Focus();
                objEP.SetError(cmbPaymentType, "Select Payment Type");
                return true;
            }
            else if (dgvBillDetails.Rows.Count == 0)
            {
                dgvBillDetails.Focus();
                objEP.SetError(dgvBillDetails, "Enter Particulars");
                return true;
            }
            else if (ValidationChequeAndNEFT())
            {
                return true;
            }
            else
                return false;
        }

        protected bool ValidationChequeAndNEFT()
        {
            bool ReturnValue = false;

            if (cmbPaymentType.SelectedIndex > -1)
            {
                if (cmbPaymentType.Text == "CHEQUE")
                {
                    if (txtBankNameCheque.Text == "")
                    {
                        txtBankNameCheque.Focus();
                        objEP.SetError(txtBankNameCheque, "Enter BankName Cheque");
                        ReturnValue = true;
                    }
                    else
                        ReturnValue = false;

                    if (ReturnValue == false)
                    {
                        if (txtChequeNo.Text == "")
                        {
                            txtChequeNo.Focus();
                            objEP.SetError(txtChequeNo, "Enter Cheque No");
                            ReturnValue = true;
                        }
                        else
                            ReturnValue = false;
                    }

                }
                else if (cmbPaymentType.Text == "NEFT")
                {
                    if (txtBankNameNEFT.Text == "")
                    {
                        txtBankNameNEFT.Focus();
                        objEP.SetError(txtBankNameNEFT, "Enter Bank Name NEFT");
                        ReturnValue = true;
                    }
                    else
                        ReturnValue = false;

                    if (ReturnValue == false)
                    {
                        if (txtAccountNoNEFT.Text == "")
                        {
                            txtAccountNoNEFT.Focus();
                            objEP.SetError(txtAccountNoNEFT, "Enter AccountNo NEFT");
                            ReturnValue = true;
                        }
                        else
                            ReturnValue = false;
                    }
                }
                else
                    ReturnValue = false;
            }
            return ReturnValue;
        }

        string ChequeNumber = "", ChequeBank = "", NEFTBank = "", NEFTAccountNumber = "";
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidationBill())
            {
                ChequeNumber = ""; ChequeBank = ""; NEFTBank = ""; NEFTAccountNumber = "";
                if (cmbPaymentType.Text == "CHEQUE")
                {
                    ChequeNumber = txtChequeNo.Text;
                    ChequeBank = txtBankNameCheque.Text;
                }
                if (cmbPaymentType.Text == "NEFT")
                {
                    NEFTBank = txtBankNameNEFT.Text;
                    NEFTAccountNumber = txtAccountNoNEFT.Text;
                }

                if (SaveUpdateFlag == false)
                    objBL.Query = "insert into Bill(CommanId,SaveType,EntryDate,BillNumber,PatientId,Amount,Tax,TaxAmount,Discount,TotalAmount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,BillStatus,PrintFlag,PrintCount,UserId) values(" + RedundancyLogics.Comman_ID + ", '" + RedundancyLogics.SaveType + "', '" + DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat) + "','" + txtBillNo.Text + "'," + RedundancyLogics.Patient_ID + ",'" + txtAmount.Text + "','" + txtTax.Text + "','" + txtTaxAmount.Text + "','" + txtDiscount.Text + "','" + txtTotalAmount.Text + "','" + cmbPaymentType.Text + "','" + dtpChequeDate.Value.ToString("dd/MM/yyyy") + "','" + ChequeBank + "','" + ChequeNumber + "','" + dtpNEFTDate.Value.ToString("dd/MM/yyyy") + "','" + NEFTBank + "','" + NEFTAccountNumber + "','" + txtBillStatus.Text + "',0,0," + BusinessLayer.UserId_Static + ")";
                else
                    objBL.Query = "update Bill set CommanId=" + RedundancyLogics.Comman_ID + ",SaveType='" + RedundancyLogics.SaveType + "',EntryDate='" + DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat) + "',BillNumber='" + txtBillNo.Text + "',PatientId=" + RedundancyLogics.Patient_ID + ",Amount='" + txtAmount.Text + "',Tax='" + txtTax.Text + "',TaxAmount='" + txtTaxAmount.Text + "',Discount='" + txtDiscount.Text + "',TotalAmount='" + txtTotalAmount.Text + "',PaymentType='" + cmbPaymentType.Text + "', ChequeDate='" + dtpChequeDate.Value.ToString("dd/MM/yyyy") + "',ChequeBankName='" + ChequeBank + "',ChequeNumber='" + ChequeNumber + "',NEFTDate='" + dtpNEFTDate.Value.ToString("dd/MM/yyyy") + "',NEFTBankName='" + NEFTBank + "',NEFTAccountNumber='" + NEFTAccountNumber + "',BillStatus='" + txtBillStatus.Text + "',PrintFlag=0,PrintCount=0,UserId=" + BusinessLayer.UserId_Static + " where CancelTag=0 and ID=" + TableID + " and SaveType='" + RedundancyLogics.SaveType + "'";

                Result = objBL.Function_ExecuteNonQuery();

                if (Result > 0)
                {
                    if (SaveUpdateFlag == false)
                        TableID = objRL.ReturnMaxID_Fix("Bill");
                }

                if (SaveUpdateFlag == true)
                {
                    objBL.Query = "delete from BillTransaction where BillId=" + TableID + "";
                    objBL.Function_ExecuteNonQuery();
                }

                if (dgvBillDetails.Rows.Count > 0)
                {
                    DateTime SaveDate;
                    if (SaveUpdateFlag == true)
                        SaveDate = RedundancyLogics.AdmitDate;
                    else
                        SaveDate = DateTime.Now.Date;

                    for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                    {
                        if (dgvBillDetails.Rows[i].Cells["clmBillType"].Value != null && dgvBillDetails.Rows[i].Cells["clmRate"].Value != null && dgvBillDetails.Rows[i].Cells["clmDays"].Value != null && dgvBillDetails.Rows[i].Cells["clmAmount"].Value != null)
                        {
                            objBL.Query = "insert into BillTransaction(BillId,BillType,Rate,Qty,Amount,UserId) values(" + TableID + ",'" + dgvBillDetails.Rows[i].Cells["clmBillType"].Value + "'," + dgvBillDetails.Rows[i].Cells["clmRate"].Value.ToString() + "," + dgvBillDetails.Rows[i].Cells["clmDays"].Value.ToString() + "," + dgvBillDetails.Rows[i].Cells["clmAmount"].Value.ToString() + ", " + BusinessLayer.UserId_Static + ")";
                            objBL.Function_ExecuteNonQuery();
                        }
                    }
                    objRL.ShowMessage(7, 1);
                }
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        int RowCount = 18;
        bool MH_Value = false;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvBillDetails.Rows.Count > 0)
            {
                FlagBill = false;
                RowCount = 13;

                object misValue = System.Reflection.Missing.Value;
                myExcelApp = new Excel.Application();
                myExcelWorkbooks = myExcelApp.Workbooks;

                objRL.ClearExcelPath();
                objRL.isPDF = true;
                objRL.Form_ExcelFileName = "Bill.xlsx";
                objRL.Form_ReportFileName = RedundancyLogics.OPD_RegistrationNo + "-BillNo-" + txtBillNo.Text + "-";
                objRL.Form_DestinationReportFilePath = "\\Bill\\" + RedundancyLogics.OPD_RegistrationNo + "\\";
                objRL.Path_Comman();
                
                myExcelWorkbook = myExcelWorkbooks.Open(objRL.RL_DestinationPath, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue, misValue);
                Excel.Worksheet myExcelWorksheet = (Excel.Worksheet)myExcelWorkbook.ActiveSheet;

                myExcelWorksheet.get_Range("C8", misValue).Formula = txtBillNo.Text;
                myExcelWorksheet.get_Range("C9", misValue).Formula =  txtFullName.Text;
                myExcelWorksheet.get_Range("C10", misValue).Formula =  RedundancyLogics.PatientAddress;
                myExcelWorksheet.get_Range("C12", misValue).Formula = RedundancyLogics.PatientMobileNumber;
                myExcelWorksheet.get_Range("C13", misValue).Formula = RedundancyLogics.DateOfBirth;


                myExcelWorksheet.get_Range("I8", misValue).Formula = DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat);
                myExcelWorksheet.get_Range("I9", misValue).Formula = RedundancyLogics.OPD_RegistrationNo;
                myExcelWorksheet.get_Range("I10", misValue).Formula = RedundancyLogics.PatientRegistrationNumber;
                myExcelWorksheet.get_Range("I11", misValue).Formula =  RedundancyLogics.OPD_InchargeCosultant;
                myExcelWorksheet.get_Range("I12", misValue).Formula = txtBillStatus.Text;
                
                myExcelWorksheet.get_Range("H13", misValue).Formula = RedundancyLogics.PatientAge;
                myExcelWorksheet.get_Range("J13", misValue).Formula = RedundancyLogics.Sex_Static;
                

                RowCount = 15;
                Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, "Sr.No.");
                Fill_Merge_Cell("B", "G", misValue, myExcelWorksheet, "Particulars");
                Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, "Rate");
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Qty/Days");
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, "Amount");
                RowCount++;
                int SRNO = 1;

                for (int i = 0; i < dgvBillDetails.Rows.Count; i++)
                {
                    FlagBill = false;
                    Fill_Merge_Cell("A", "A", misValue, myExcelWorksheet, SRNO.ToString());
                    Fill_Merge_Cell("B", "G", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmBillType"].Value.ToString());
                    FlagBill = true;
                    Fill_Merge_Cell("H", "H", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmRate"].Value.ToString());
                    Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmDays"].Value.ToString());
                    Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, dgvBillDetails.Rows[i].Cells["clmAmount"].Value.ToString());
                    RowCount++;
                    SRNO++;
                }

                FlagBill = false;
                int StoreCount = 0;
                StoreCount = RowCount;

                FlagBill = false;
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Amount");
                FlagBill = true;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, txtAmount.Text);
                RowCount++;

                FlagBill = false;
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Tax");
                FlagBill = true;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, txtTax.Text);
                RowCount++;

                FlagBill = false;
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Tax Amount");
                FlagBill = true;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, txtTaxAmount.Text);
                RowCount++;

                FlagBill = false;
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Discount");
                FlagBill = true;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, txtDiscount.Text);
                RowCount++;

                FlagBill = false;
                Fill_Merge_Cell("I", "I", misValue, myExcelWorksheet, "Total Amount");
                FlagBill = true;
                Fill_Merge_Cell("J", "J", misValue, myExcelWorksheet, txtTotalAmount.Text);
                RowCount++;

                FlagBill = false;
                RowCount = StoreCount;
               
                Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Payment Type: ");
                Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, cmbPaymentType.Text);
                RowCount++;

                if (cmbPaymentType.Text == "CHEQUE")
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Cheque Date: "); 
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, dtpChequeDate.Value.ToString("dd/MM/yyyy"));
                    RowCount++;

                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Bank Name: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtBankNameCheque.Text);
                    RowCount++;

                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Cheque Number: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtChequeNo.Text);
                    RowCount++;
                }
                if (cmbPaymentType.Text == "NEFT")
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Date: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, dtpNEFTDate.Value.ToString("dd/MM/yyyy"));
                    RowCount++;

                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Bank Name: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtBankNameNEFT.Text);
                    RowCount++;

                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "NEFT Account No.: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, txtAccountNoNEFT.Text);
                    RowCount++;
                }

                if (txtTotalAmount.Text != "")
                {
                    Fill_Merge_Cell("A", "B", misValue, myExcelWorksheet, "Amount in Words.: ");
                    Fill_Merge_Cell("C", "H", misValue, myExcelWorksheet, words(Convert.ToInt32(txtTotalAmount.Text)));
                }

                myExcelWorkbook.Save();

                string PDFReport = objRL.RL_DestinationPath.Replace(".xlsx", ".pdf");
                const int xlQualityStandard = 0;
                myExcelWorkbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, PDFReport, xlQualityStandard, true, false,Type.Missing, Type.Missing, false, Type.Missing);
                myExcelWorkbook.Close(true, misValue, misValue);
                myExcelApp.Quit();

                objRL.ShowMessage(22, 1);
                
                DialogResult dr;
                dr = MessageBox.Show("Do you want to view this report", "Report View", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                    System.Diagnostics.Process.Start(PDFReport);
                objRL.DeleteExcelFile();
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

        bool FlagBill = false;
        protected void Fill_Merge_Cell(string Cell1, string Cell2, object val1, Excel.Worksheet myExcelWorksheet, string SetValue)
        {
            Cell1 = Cell1 + RowCount;
            Cell2 = Cell2 + RowCount;
            Excel.Range AlingRange1 = myExcelWorksheet.get_Range(Cell1, Cell2);
            AlingRange1.Merge(val1);
            myExcelWorksheet.get_Range(Cell1, Cell2).Formula = SetValue;

            Excel.Range AlingRange2 = myExcelWorksheet.get_Range(Cell1, Cell2);

            if(FlagBill == false)
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
            else
                AlingRange2.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

            DrawBorder(AlingRange2);

            if (MH_Value == true)
                AlingRange2.RowHeight = 60;
        }
    }
}
