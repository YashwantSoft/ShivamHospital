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

namespace SPApplication.Authentication
{
    public partial class EmailCredentials : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();
        int TableID = 0, Result = 0;

        public EmailCredentials()
        {
            InitializeComponent();
            objDL.SetDesign3Buttons(this, lblHeader, btnSave, btnClear, btnExit, BusinessResources.LBL_HEADER_EMAILCREDENTIALS);
            btnSave.Text = BusinessResources.BTN_SAVE;
        }

        private void EmailCredentials_Load(object sender, EventArgs e)
        {
            ClearAll();
            Fill_Email_Creadentials();
            txtEmailAddress.Focus();
        }

        private bool Validation()
        {
            objEP.Clear();
            if (txtEmailAddress.Text == "")
            {
                objEP.SetError(txtEmailAddress, "Enter Email Id");
                txtEmailAddress.Focus();
                return true;
            }
            else if (txtPassword.Text == "")
            {
                objEP.SetError(txtPassword, "Enter Email Id");
                txtPassword.Focus();
                return true;
            }
            else
                return false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                string EmailEncrypt = BusinessLayer.Encrypt(txtEmailAddress.Text, true);
                string PasswordEncrypt = BusinessLayer.Encrypt(txtPassword.Text, true);
                objQL.TableId = TableID;
                objQL.EmailId = EmailEncrypt;
                objQL.Password = PasswordEncrypt;
                Result = objQL.SP_EmailCredentials_Save();
                if (Result > 0)
                {
                    objRL.ShowMessage(7, 1);
                    ClearAll();
                }
            }
            else
            {
                objRL.ShowMessage(17, 1);
                return;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearAll()
        {
            txtEmailAddress.Text = "";
            txtPassword.Text = "";
            TableID = 0;
        }

        private void Fill_Email_Creadentials()
        {
            ClearAll();
            objBL.Query = "select ID,EmailId,Password from EmailCredentials where CancelTag=0";
            DataSet ds = new DataSet();
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EmailId"].ToString()) && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Password"].ToString()))
                {
                    TableID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"].ToString());
                    string EmailEncrypt = BusinessLayer.Decrypt(ds.Tables[0].Rows[0]["EmailId"].ToString(), true);
                    txtEmailAddress.Text = EmailEncrypt.ToString();
                    txtPassword.Text = ds.Tables[0].Rows[0]["Password"].ToString();
                }
            }
        }

        private void txtEmailAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSave.Focus();
        }
    }
}
