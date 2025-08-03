using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Expenses
{
    public partial class Expenses : Form
    {
        public Expenses()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        bool FlagDelete = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0;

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

        private void Expenses_Load(object sender, EventArgs e)
        {
            ClearAll();
            FillExpensesHead();
            FillGrid();
            cmbExpensesHead.Focus();
        }

        private void FillExpensesHead()
        {
            objBL.Query = "select ID,ExpencesHeadMain from ExpencesHead where CancelTag=0";
            objBL.FillComboBox(cmbExpensesHead, "ExpencesHeadMain", "ID");
        }

        private void btnAddExpensesHead_Click(object sender, EventArgs e)
        {
            ExpencesHead objForm = new ExpencesHead();
            objForm.ShowDialog(this);
            FillExpensesHead();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private bool Validation()
        {
            objEP.Clear();

            if (cmbExpensesHead.SelectedIndex == -1)
            {
                objEP.SetError(cmbExpensesHead, "Select Expenses Head");
                cmbExpensesHead.Focus();
                return true;
            }
            else if (txtExpensesDescription.Text == "")
            {
                objEP.SetError(txtExpensesDescription, "Enter Expenses Description");
                txtExpensesDescription.Focus();
                return true;
            }
            else if (txtAmount.Text == "")
            {
                objEP.SetError(txtAmount, "Enter Expenses Description");
                txtAmount.Focus();
                return true;
            }
            else if (cmbPaymentType.SelectedIndex == -1)
            {
                objEP.SetError(cmbPaymentType, "Select Payment Type");
                cmbPaymentType.Focus();
                return true;
            }
            else if (Validation_CheckNEFT())
            {
                return true;
            }
            else
                return false;
        }

        private bool Validation_CheckNEFT()
        {
            bool ReturnFlag = false;
            objEP.Clear();

            if (cmbPaymentType.Text == "Cheque")
            {
                if (txtChequeNo.Text == "")
                {
                    ReturnFlag = true;
                    objEP.SetError(txtChequeNo, "Enter Cheque Number");
                    txtChequeNo.Focus();
                }
                else if (txtBankNameCheque.Text == "")
                {
                    ReturnFlag = true;
                    objEP.SetError(txtBankNameCheque, "Enter Cheque Bank Name");
                    txtBankNameCheque.Focus();
                }
                else
                    ReturnFlag = false;
            }
            else if (cmbPaymentType.Text == "NEFT")
            {
                if (txtBankNameNEFT.Text == "")
                {
                    ReturnFlag = true;
                    objEP.SetError(txtBankNameNEFT, "Enter NEFT Bank Name");
                    txtBankNameNEFT.Focus();
                }
                else if (txtAccountNoNEFT.Text == "")
                {
                    ReturnFlag = true;
                    objEP.SetError(txtAccountNoNEFT, "Enter Account No NEFT");
                    txtAccountNoNEFT.Focus();
                }
                else
                    ReturnFlag = false;
            }
            else
                ReturnFlag = false;

            return ReturnFlag;
        }

        string ChequeNumber = "", ChequeBank = "", NEFTBank = "", NEFTAccountNumber = "";

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {

                SaveDB();
                FillGrid();
                ClearAll();
                objRL.ShowMessage(7, 1);
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void ClearAll()
        {
            objEP.Clear();
            gbChequeDetails.Visible = false;
            gbNEFTDetails.Visible = false;
            cmbExpensesHead.SelectedIndex = -1;
            cmbPaymentType.SelectedIndex = -1;
            txtExpensesDescription.Text = "";
            txtAmount.Text = "";
            txtBankNameCheque.Text = "";
            txtChequeNo.Text = "";
            txtBankNameNEFT.Text = "";
            txtAccountNoNEFT.Text = "";
            TableID = 0;
            dtpToDate.Value = DateTime.Now.Date;
            dtpFromDate.Value = DateTime.Now.Date;
            dtpDate.Value = DateTime.Now.Date;
            dtpChequeDate.Value = DateTime.Now.Date;
            dtpNEFTDate.Value = DateTime.Now.Date;
            cmbExpensesHead.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void FillGrid()
        {
            dataGridView1.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,EntryDate,ExpensesHeadId,ExpensesHead,ExpensesDescription,Amount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,UserId from Expenses where CancelTag=0 and EntryDate between #" + dtpFromDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "# and #" + dtpToDate.Value.ToString(RedundancyLogics.DateFormatMMDDYYYY) + "#";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[2].Visible = false;
            }
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            FillGrid();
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
                    dtpDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString());
                    cmbExpensesHead.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                    txtExpensesDescription.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                    txtAmount.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                    cmbPaymentType.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();

                    if (cmbPaymentType.Text == "CHEQUE")
                    {
                        gbChequeDetails.Visible = true;
                        dtpChequeDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString());
                        txtBankNameCheque.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                        txtChequeNo.Text = dataGridView1.Rows[e.RowIndex].Cells[9].Value.ToString();
                    }
                    else if (cmbPaymentType.Text == "NEFT")
                    {
                        gbNEFTDetails.Visible = true;
                        dtpNEFTDate.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString());
                        txtBankNameNEFT.Text = dataGridView1.Rows[e.RowIndex].Cells[11].Value.ToString();
                        txtAccountNoNEFT.Text = dataGridView1.Rows[e.RowIndex].Cells[12].Value.ToString();
                    }
                    else
                    {
                        gbChequeDetails.Visible = false;
                        gbNEFTDetails.Visible = false;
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

        protected void SaveDB()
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

            if (TableID != 0)
                if (FlagDelete == true)
                    objBL.Query = "update Expenses set CancelTag=1 where ID=" + TableID + "";
                else
                    objBL.Query = "update Expenses set EntryDate='" + DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat) + "',ExpensesHeadId=" + cmbExpensesHead.SelectedValue + ",ExpensesHead='" + cmbExpensesHead.Text + "',ExpensesDescription='" + txtExpensesDescription.Text + "', Amount='" + txtAmount.Text + "',PaymentType='" + cmbPaymentType.Text + "', ChequeDate='" + dtpChequeDate.Value.ToString("dd/MM/yyyy") + "',ChequeBankName='" + ChequeBank + "',ChequeNumber='" + ChequeNumber + "',NEFTDate='" + dtpNEFTDate.Value.ToString("dd/MM/yyyy") + "',NEFTBankName='" + NEFTBank + "',NEFTAccountNumber='" + NEFTAccountNumber + "',UserId=" + BusinessLayer.UserId_Static + " where CancelTag=0 and ID=" + TableID + "";
            else
                objBL.Query = "insert into Expenses(EntryDate,ExpensesHeadId,ExpensesHead,ExpensesDescription,Amount,PaymentType,ChequeDate,ChequeBankName,ChequeNumber,NEFTDate,NEFTBankName,NEFTAccountNumber,UserId) values('" + DateTime.Now.Date.ToString(RedundancyLogics.SystemDateFormat) + "'," + cmbExpensesHead.SelectedValue + ",'" + cmbExpensesHead.Text + "','" + txtExpensesDescription.Text + "','" + txtAmount.Text + "','" + cmbPaymentType.Text + "','" + dtpChequeDate.Value.ToString("dd/MM/yyyy") + "','" + ChequeBank + "','" + ChequeNumber + "','" + dtpNEFTDate.Value.ToString("dd/MM/yyyy") + "','" + NEFTBank + "','" + NEFTAccountNumber + "'," + BusinessLayer.UserId_Static + ")";

            objBL.Function_ExecuteNonQuery();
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
                    ClearAll();
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }
    }
}
