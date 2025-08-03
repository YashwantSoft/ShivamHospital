using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication
{
    public partial class ProvisionalDiagnosisReport : Form
    {
        public ProvisionalDiagnosisReport()
        {
            InitializeComponent();
        }

        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();
       
        private void Report_Load(object sender, EventArgs e)
        {
            objRL.FillColor(lblHeader);
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            Fill_Provisional_Diagnosis();
            ClearAll();
        }

        private bool Validation()
        {
            objEP.Clear();
            if (cmbProvisionalDiagnosis.SelectedIndex == -1)
            {
                objEP.SetError(cmbProvisionalDiagnosis, "Select Provisional Diagnosis");
                return true;
            }
            else if (dtpToDate.Value.Date < dtpFromDate.Value.Date)
            {
                objEP.SetError(dtpToDate, "Select Proper Date");
                return true;
            }
            else
                return false;
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Report();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        
        private void Fill_Provisional_Diagnosis()
        {
            DataSet ds = new DataSet();
            objBL.Query = "select distinct ProvisionalDiagnosis from Examination where CancelTag=0";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                cmbProvisionalDiagnosis.DataSource = ds.Tables[0];
                cmbProvisionalDiagnosis.DisplayMember = "ProvisionalDiagnosis";
            }
        }

        private void ClearAll()
        {
            objEP.Clear();
            dtpFromDate.Value = DateTime.Now.Date;
            dtpToDate.Value = DateTime.Now.Date;
            cmbProvisionalDiagnosis.SelectedIndex = -1;
            dataGridView1.DataSource = null;
            lblCount.Text = "";
            dtpFromDate.Focus();
        }

        private void Report()
        {
            if (!Validation())
            {
                DataSet ds = new DataSet();
                //objBL.Query = "select distinct ProvisionalDiagnosis from Examination where CancelTag=0";

                objBL.Query = "select P.ID,P.HospitalId,P.PatientHospitalNumber,P.PatientRegistrationNumber as [Hospital Reg No],Format([P.EntryDate],'dd/MM/yyyy') as [1st Visit Date],P.Salutation+'.'+P.LastName+' '+ P.FirstName+' '+P.MiddleName as [Name],P.Sex,Format([P.DOB],'dd/MM/yyyy') as [DOB],P.Age,P.Occupation,P.Email,P.MobileNumber from PatientBasicInformation P inner join Examination PLE on PLE.CommanId=P.ID where PLE.ProvisionalDiagnosis='" + cmbProvisionalDiagnosis.Text + "' and PLE.CancelTag=0 and P.CancelTag=0";
                ds = objBL.ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblCount.Text = "Total Count-" + ds.Tables[0].Rows.Count.ToString();
                    dataGridView1.DataSource = ds.Tables[0];
                    dataGridView1.Columns[0].Visible = false;
                    dataGridView1.Columns[1].Visible = false;
                    dataGridView1.Columns[2].Visible = false;

                    dataGridView1.Columns[3].Width = 120;
                    dataGridView1.Columns[4].Width = 120;
                    dataGridView1.Columns[5].Width = 200;
                    dataGridView1.Columns[6].Width = 50;
                    dataGridView1.Columns[7].Width = 100;
                    dataGridView1.Columns[8].Width = 50;
                    dataGridView1.Columns[9].Width = 120;
                    dataGridView1.Columns[10].Width = 150;
                    dataGridView1.Columns[11].Width = 120;
                }
            }
        }
    }
}
