using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPApplication.OPD;
using SPApplication.Master;
using BusinessLayerUtility;

namespace SPApplication.Views
{
    public partial class TransactionView : Form
    {
        ToolTip objToolTip = new ToolTip();
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();

        public TransactionView()
        {
            InitializeComponent();
            btnAppointment.BackgroundImage = BusinessResources.Appointments;
            btnOPD.BackgroundImage = BusinessResources.Opd;
            btnExpenses.BackgroundImage = BusinessResources.Expenses;
            btnPayment.BackgroundImage = BusinessResources.Payment;
            btnExit.BackgroundImage = BusinessResources.Exit;
        }

        //private const int CS_DropShadow = 0x00020000;
        //protected override CreateParams CreateParams
        //{
        //    get
        //    {
        //        CreateParams cp = base.CreateParams;
        //        cp.ClassStyle |= CS_DropShadow;
        //        return cp;
        //    }
        //}

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            Expenses.Expenses objForm = new Expenses.Expenses();
            objForm.ShowDialog(this);
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            Appointment objForm = new Appointment();
            objForm.ShowDialog(this);
        }

        private void btnOPD_Click(object sender, EventArgs e)
        {
            OPD_Registration objPV = new OPD_Registration();
            objPV.ShowDialog(this);
        }

        private void TransactionView_Load(object sender, EventArgs e)
        {

        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            RedundancyLogics.PaymentFlag = false;
            Payment objForm = new Payment();
            objForm.ShowDialog(this);
        }
    }
}
