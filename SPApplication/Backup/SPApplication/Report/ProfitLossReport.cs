using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Report
{
    public partial class ProfitLossReport : Form
    {
        public ProfitLossReport()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();

     
        bool FlagToday = false;

        private void ClearAll()
        {
            objEP.Clear();
            cbToday.Checked = true;
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
            dgvIncome.DataSource = null;
            lblCount.Text = "";
            dgvExpenses.Rows.Clear();
            dgvIncome.Rows.Clear();
            ExpesesTotal = 0; IncomeTotal = 0; NetProfit = 0;
            SrNo = 1;
            dtpFromDate.Focus();
        }
        private void cbToday_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToday.Checked == true)
            {
                FlagToday = true;
                dtpFromDate.Value = DateTime.Now.Date;
                dtpToDate.Value = DateTime.Now.Date;
                dtpFromDate.Enabled = false;
                dtpToDate.Enabled = false;
            }
            else
            {
                FlagToday = false;
                dtpFromDate.Value = DateTime.Now.Date;
                dtpToDate.Value = DateTime.Now.Date;
                dtpFromDate.Enabled = true;
                dtpToDate.Enabled = true;
            }
        }

        private void ProfitLossReport_Load(object sender, EventArgs e)
        {
            ClearAll();
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            cbToday.Checked = true;
            objRL.FillColor(lblHeader);
        }
        
        private void btnReport_Click(object sender, EventArgs e)
        {
            ExpesesTotal = 0; IncomeTotal = 0; NetProfit = 0;
            IncomeView();
            ExpensesView();
            NetProfit = IncomeTotal- ExpesesTotal;
            txtNetProfit.Text = NetProfit.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        int SrNo = 1;
        private void ExpensesView()
        {
            dgvExpenses.Rows.Clear();
            DataSet ds = new DataSet();
            objBL.Query = "select ID,EntryDate,ExpensesHeadId,ExpensesHead,ExpensesDescription,Amount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,UserId from Expenses where CancelTag=0 and EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                SrNo = 1; ExpesesTotal = 0;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvExpenses.Rows.Add();
                    dgvExpenses.Rows[i].Cells["clmSrNoExpeses"].Value = SrNo.ToString();
                    dgvExpenses.Rows[i].Cells["clmDateExpenses"].Value = ds.Tables[0].Rows[i]["EntryDate"].ToString();
                    dgvExpenses.Rows[i].Cells["clmExpenses"].Value = ds.Tables[0].Rows[i]["ExpensesHead"].ToString();
                    dgvExpenses.Rows[i].Cells["clmPaymentType"].Value = ds.Tables[0].Rows[i]["PaymentType"].ToString();
                    dgvExpenses.Rows[i].Cells["clmExpensesAmount"].Value = ds.Tables[0].Rows[i]["Amount"].ToString();
                    ExpesesTotal += Convert.ToDouble(ds.Tables[0].Rows[i]["Amount"].ToString());
                    SrNo++;
                }
                txtExpensesTotal.Text = ExpesesTotal.ToString();
            }
        }

        double ExpesesTotal = 0, IncomeTotal = 0, NetProfit = 0;
        private void IncomeView()
        {
            dgvIncome.Rows.Clear();
            DataSet ds = new DataSet();
            //objBL.Query = "select ID,EntryDate,ExpensesHeadId,ExpensesHead,ExpensesDescription,Amount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,UserId from Expenses where CancelTag=0 and EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
            objBL.Query = "select ID,CommanId,SaveType,EntryDate,BillNumber,PatientId,Amount,Tax,TaxAmount,Discount,TotalAmount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,BillStatus,PrintFlag,PrintCount,UserId from Bill where CancelTag=0 and EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
            ds = objBL.ReturnDataSet();

            if (ds.Tables[0].Rows.Count > 0)
            {
                SrNo = 1; IncomeTotal = 0;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvIncome.Rows.Add();
                    dgvIncome.Rows[i].Cells["clmSrNoIncome"].Value = SrNo.ToString();
                    dgvIncome.Rows[i].Cells["clmDateIncome"].Value = ds.Tables[0].Rows[i]["EntryDate"].ToString();
                    dgvIncome.Rows[i].Cells["clmIncome"].Value = ds.Tables[0].Rows[i]["BillNumber"].ToString();
                    dgvIncome.Rows[i].Cells["clmPaymentTypeIncome"].Value = ds.Tables[0].Rows[i]["PaymentType"].ToString();
                    dgvIncome.Rows[i].Cells["clmAmountIncome"].Value = ds.Tables[0].Rows[i]["TotalAmount"].ToString();
                    IncomeTotal += Convert.ToDouble(ds.Tables[0].Rows[i]["TotalAmount"].ToString());
                    SrNo++;
                }
                txtIncomeTotal.Text = IncomeTotal.ToString();
            }
        }
    }
}
