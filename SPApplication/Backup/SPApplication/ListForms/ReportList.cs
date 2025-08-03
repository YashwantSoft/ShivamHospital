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
using System.Text.RegularExpressions;
using SPApplication;
using SPApplication.OPD;
using SPApplication.Report;

namespace SPApplication
{
    public partial class ReportList : Form
    {
        public ReportList()
        {
            InitializeComponent();
            objRL.FillColor_Buttons_PlusMinus(btnExit);
        }

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        ToolTip objTT = new ToolTip();

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void PrintAppointmentReport()
        {

        }

        private void Select_Report()
        {
            if (lbReportList.Items.Count > 0)
            {
                if (lbReportList.Text == "Appointment Report")
                {
                    Appointment objForm = new Appointment();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "Fee Pending Report")
                {
                    FeePendingReport objForm = new FeePendingReport();
                    objForm.ShowDialog(this);
                }
                //else if (lbReportList.Text == "Birthday and Aniversary Report")
                //{
                //    BirthdayAndAniversaryReport objForm = new BirthdayAndAniversaryReport();
                //    objForm.ShowDialog(this);
                //}
                //else if (lbReportList.Text == "Profit and Loss Account Report")
                //{
                //    Report.ProfitLossReport objForm = new Report.ProfitLossReport();
                //    objForm.ShowDialog(this);
                //}
                else if (lbReportList.Text == "Bill Collection Report")
                {
                    Report.FeeCollectionReport objForm = new Report.FeeCollectionReport();
                    objForm.ShowDialog(this);
                }
                //else if (lbReportList.Text == "Expenses Report")
                //{
                //    Report.ExpensesReport objForm = new Report.ExpensesReport();
                //    objForm.ShowDialog(this);
                //}
                else
                    MessageBox.Show("Enter Valid selection");

            }
        }
        private void lbReportList_Click(object sender, EventArgs e)
        {
            Select_Report();
        }

        private void ReportList_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
        }

        private void lbReportList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Select_Report();
        }

        private void lbReportList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
