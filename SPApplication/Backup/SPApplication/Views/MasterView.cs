using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPApplication.Comman;
using SPApplication.Master;

namespace SPApplication.Views
{
    public partial class MasterView : Form
    {
        public MasterView()
        {
            InitializeComponent();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            Patient objForm = new Patient();
            objForm.ShowDialog(this);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            StaffMaster objForm = new StaffMaster();
            objForm.ShowDialog(this);
        }

        

        private void btnAddExpensesHead_Click(object sender, EventArgs e)
        {
            ExpencesHead objForm = new ExpencesHead();
            objForm.ShowDialog(this);
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            Medicine objForm = new Medicine();
            objForm.ShowDialog(this);
        }

         

       

     

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void MasterView_Load(object sender, EventArgs e)
        {

        }

        private void btnTreatment_Click(object sender, EventArgs e)
        {
            Treatment objForm = new Treatment();
            objForm.ShowDialog(this);
        }

  
    }
}
