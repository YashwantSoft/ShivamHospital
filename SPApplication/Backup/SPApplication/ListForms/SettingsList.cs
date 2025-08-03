using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;
using SPApplication;
using SPApplication.Authentication;
using SPApplication.Settings;
using System.IO;

namespace SPApplication
{
    public partial class MenuSettings : Form
    {
        public MenuSettings()
        {
            InitializeComponent();
            objRL.FillColor_Buttons_PlusMinus(btnExit);
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        ToolTip objTT = new ToolTip();

        private void lbReportList_Click(object sender, EventArgs e)
        {
            Select_Report();
        }

        private void lbReportList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Select_Report();
        }

        private void Select_Report()
        {
            if (lbReportList.Items.Count > 0)
            {
                if (lbReportList.Text == "Change Password")
                {
                    ChangePassword objForm = new ChangePassword();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "Email Credentials")
                {
                    EmailCredentials objForm = new EmailCredentials();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "Backup")
                {
                    DBBackup();
                }
                else
                    MessageBox.Show("Enter Valid selection");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void MenuSettings_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
        }

        protected void DBBackup()
        {
            string DateF = DateTime.Now.Date.ToString("dd-MMM-yyyy");
            string FileName = "ConstructionDB-" + DateF + ".mdb";

            SaveFileDialog sf = new SaveFileDialog();
            // sf.Filter = "Access Database files (*.mdb)";

            sf.Filter = "Access files (*.mdb)|*.mdb|All files (*.*)|*.*";

            // Feed the dummy name to the save dialog
            sf.FileName = FileName;

            if (sf.ShowDialog() == DialogResult.OK)
            {
                string RPath = objBL.conString;
                string savePath = Path.GetDirectoryName(sf.FileName);
                string FilePath = RPath + "ConstructionDB.mdb";

                FileInfo FIDBFile = new FileInfo(FilePath);
                FileName = "" + savePath + "\\" + FileName;

                if (FIDBFile.Exists == true)
                {
                    FileInfo fiNew = new FileInfo(FileName);
                    fiNew.Delete();
                    FIDBFile.CopyTo(FileName);
                }
                else
                    FIDBFile.CopyTo(FileName);

                MessageBox.Show("Database backup successfully");
            }
        }
    }
}
