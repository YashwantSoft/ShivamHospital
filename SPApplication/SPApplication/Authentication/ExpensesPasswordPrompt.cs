using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Authentication
{
    public partial class ExpensesPasswordPrompt : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();
        QueryLayer objQL = new QueryLayer();

        public ExpensesPasswordPrompt()
        {
            InitializeComponent();

            btnOpen.BackColor = objRL.GetBackgroundColor();
            btnOpen.ForeColor = objRL.GetForeColor();

            btnExit.BackColor = objRL.GetBackgroundColor();
            btnExit.ForeColor = objRL.GetForeColor();
             
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void GetAuth()
        {
            if (txtPassword.Text != "")
            {
                if (Success_Current_Password())
                {
                    if (RedundancyLogics.ExpensesFlag)
                    {
                        this.Close();
                        Expenses.Expenses objForm = new Expenses.Expenses();
                        objForm.ShowDialog(this);
                    }
                    else
                    {
                        this.Close();
                        ExpensesHead objForm = new ExpensesHead();
                        objForm.ShowDialog(this);
                    }
                }
                else
                {
                    txtPassword.Text = "";
                    txtPassword.Focus();
                    objRL.ShowMessage(32, 4);
                    return;
                }
            }
            else
            {
                objRL.ShowMessage(17, 4);
                return;
            }
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            GetAuth();
        }


        string PasswordEncripted = "";

        private bool Success_Current_Password()
        {
            bool FlagReutrn = false;

            if (txtPassword.Text != "")
            {
                DataSet ds = new DataSet();
                PasswordEncripted = BusinessLayer.Encrypt(txtPassword.Text, true);

                objQL.UserId = BusinessLayer.UserId_Static;
                objQL.ExpensesPassword = PasswordEncripted;

                //objBL.Query = "select ID,UserName,Password from Login where CancelTag=0 and UserName='" + txtUserName.Text + "' and Password='" + PasswordEncripted + "'";
                //ds = objBL.ReturnDataSet();

                ds = objQL.SP_Select_ExpensesCredentials();

                if (ds.Tables[0].Rows.Count > 0)
                    FlagReutrn = true;
                else
                    FlagReutrn = false;
            }
            else
                FlagReutrn = false;

            return FlagReutrn;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearAll()
        {
            txtPassword.Text = "";
            txtPassword.Focus();
        }

        private void ExpensesPasswordPrompt_Load(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetAuth();
            }
        }
    }
}
