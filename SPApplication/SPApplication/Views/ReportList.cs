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
            lbReportList.ForeColor = objDL.GetBackgroundColor();
            objDL.SetButtonDesign(btnExit, BusinessResources.BTN_EXIT);
            objDL.SetLabelDesign(lblHeader, BusinessResources.LBL_HEADER_REPORTLIST);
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

        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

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
                //OPD Collection Report
                //IPD Collection Report
                //OPD Patient Report
                //Patient Register Report
                //OPD Bills Report 
                //IPD Bills Report 
                //OPD Patient Bills and Payment Report
                //IPD Patient Bills and Payment Report
                //Expenses Report
                //Profit and Loss Account Report

                if (lbReportList.Text == "OPD Patient Report")
                {
                    OPDPatientReport objForm = new OPDPatientReport();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "Patient Register Report")
                {
                    PatientRegisterReport objForm = new PatientRegisterReport();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "OPD Collection Report")
                {
                    objQL.BillType = "Opd";
                    OPDIPDBillsReport objForm = new OPDIPDBillsReport();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "IPD Collection Report")
                {
                    objQL.BillType = "Ipd";
                    OPDIPDBillsReport objForm = new OPDIPDBillsReport();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "OPD Patient Bills and Payment Report")
                {
                    objQL.BillType = "Opd";
                    OPDIPDPatientBillsAndPaymentReport objForm = new OPDIPDPatientBillsAndPaymentReport();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "IPD Patient Bills and Payment Report")
                {
                    objQL.BillType = "Ipd";
                    Report.OPDIPDPatientBillsAndPaymentReport objForm = new Report.OPDIPDPatientBillsAndPaymentReport();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "Expenses Report")
                {
                    Report.ExpensesReport objForm = new Report.ExpensesReport();
                    objForm.ShowDialog(this);
                }
                else if (lbReportList.Text == "Profit and Loss Account Report")
                {
                    ProfitLossReport objForm = new ProfitLossReport();
                    objForm.ShowDialog(this);
                }
                else
                {
                    MessageBox.Show("Enter Valid selection");
                    return;
                }
            }
        }
        private void lbReportList_Click(object sender, EventArgs e)
        {
            Select_Report();
        }

        private void lbReportList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Select_Report();
        }

        private void ReportList_Load(object sender, EventArgs e)
        {

        }
    }
}
