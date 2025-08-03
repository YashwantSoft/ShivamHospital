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

namespace SPApplication.Views
{
    public partial class TransactionView : Form
    {
        public TransactionView()
        {
            InitializeComponent();
        }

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
            DoctorDashboard objPV = new DoctorDashboard();
            objPV.ShowDialog(this);
        }
    }
}
