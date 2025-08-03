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

namespace SPApplication.IPD
{
    public partial class IPD_Admission : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();
        private int IpdId = 0;

        public IPD_Admission()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_IPD_REGISTRATION);
            IpdId = 0;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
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

        private void ClearAll()
        {
            dtpAdmitDateAndTime.Value = DateTime.Now.Date;
            txtReasonOfAdmit.Text = "";
            cmbDoctor.SelectedIndex = -1;
            cmbReferenceBy.SelectedIndex = -1;
            cmbWardName.SelectedIndex = -1;
            txtBedNo.Text = "";
            txtRoomNo.Text = "";
            dtpAdmitDateAndTime.Focus();
        }

        protected bool Validation()
        {
            bool ReturnFlag = false;

            if (txtReasonOfAdmit.Text == "")
            {
                objEP.SetError(txtReasonOfAdmit, "Enter reason of admit.");
                txtReasonOfAdmit.Focus();
                ReturnFlag = true;
            }
            else if (cmbDoctor.SelectedIndex == -1)
            {
                objEP.SetError(cmbDoctor, "Select Doctor Name");
                cmbDoctor.Focus();
                ReturnFlag = true;
            }
            else if (cmbWardName.SelectedIndex == -1)
            {
                objEP.SetError(cmbWardName, "Select Doctor Name");
                cmbWardName.Focus();
                ReturnFlag = true;
            }
            else if (txtRoomNo.Text == "")
            {
                objEP.SetError(txtRoomNo, "Enter Room Number");
                txtRoomNo.Focus();
                ReturnFlag = true;
            }
            else if (txtBedNo.Text == "")
            {
                objEP.SetError(txtBedNo, "Enter Bed Number.");
                txtBedNo.Focus();
                ReturnFlag = true;
            }
            else
                ReturnFlag = false;

            return ReturnFlag;
        }

        private void SaveDB()
        {
            if (!Validation())
            {

            }
            else
            {

            }
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {

        }

        private void btnAddReferenceBy_Click(object sender, EventArgs e)
        {

        }

        private void btnAddWard_Click(object sender, EventArgs e)
        {

        }

        private void IPD_Admission_Load(object sender, EventArgs e)
        {

        }
    }
}
