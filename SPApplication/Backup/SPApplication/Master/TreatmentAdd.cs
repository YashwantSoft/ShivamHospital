using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Master
{
    public partial class TreatmentAdd : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();

        bool FlagDelete = false;
        int RowCount_Grid = 0, CurrentRowIndex = 0, TableID = 0;

        public TreatmentAdd()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
 

        private void txtBP_TextChanged(object sender, EventArgs e)
        {
            Add_Treatment();
        }

        private void txtPulse_TextChanged(object sender, EventArgs e)
        {
            Add_Treatment();
        }

        private void txtRS_TextChanged(object sender, EventArgs e)
        {
            Add_Treatment();
        }

        private void txtCSV_TextChanged(object sender, EventArgs e)
        {
            Add_Treatment();
        }

        private void txtAdvice_TextChanged(object sender, EventArgs e)
        {
            Add_Treatment();
        }

        private void txtAllergies_TextChanged(object sender, EventArgs e)
        {
            Add_Treatment();
        }

        private void btnAddTreatment_Click(object sender, EventArgs e)
        {
            Treatment objForm = new Treatment();
            objForm.ShowDialog(this);
        }

        private void Add_Treatment()
        {
            txtTreatmentAll.Text="";

            if (rtbTreatment.Text != "")
                txtTreatmentAll.Text += "Treatment-" + rtbTreatment.Text + ", ";

            if (txtBP.Text != "")
                txtTreatmentAll.Text += "BP-" + txtBP.Text + System.Environment.NewLine;

            if (txtPulse.Text != "")
                txtTreatmentAll.Text += "Pulse-" + txtPulse.Text + System.Environment.NewLine;

             if (txtRS.Text != "")
                 txtTreatmentAll.Text += "RS-" + txtRS.Text + System.Environment.NewLine;

             if (txtCSV.Text != "")
                 txtTreatmentAll.Text += "CSV-" + txtCSV.Text + System.Environment.NewLine;

             if (txtAdvice.Text != "")
                 txtTreatmentAll.Text += "Advice-" + txtAdvice.Text + System.Environment.NewLine;

             if (txtAllergies.Text != "")
                 txtTreatmentAll.Text += "Allergies-" + txtAllergies.Text + System.Environment.NewLine;
        }

        private void txtTreatmentSearch_TextChanged(object sender, EventArgs e)
        {
            ClearTreatment();

            if (txtTreatmentSearch.Text != "")
                Fill_Treatment_ListBox();
            else
                lbTreatment.Visible = false;
        }

        private void ClearTreatment()
        {
            //rtbTreatment.Text = "";
            lbTreatment.Visible = false;
        }

        private void Fill_Treatment_ListBox()
        {
            lbTreatment.DataSource = null;
            DataSet ds = new DataSet();
            objBL.Query = "select ID,Treatment from TreatmentMaster where CancelTag=0 and Treatment like '%" + txtTreatmentSearch.Text + "%' order by Treatment desc";
            ds = objBL.ReturnDataSet();
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbTreatment.Visible = true;
                lbTreatment.DataSource = ds.Tables[0];
                lbTreatment.DisplayMember = "Treatment";
                lbTreatment.ValueMember = "ID";
            }
        }

        private void lbTreatment_Click(object sender, EventArgs e)
        {
            Call_Treatment_Details();
        }

        int TreatmentId = 0;

        private void Call_Treatment_Details()
        {
            if (lbTreatment.Items.Count > 0)
            {
                TreatmentId = Convert.ToInt32(lbTreatment.SelectedValue);
                Fill_Treatment_Details();
            }
        }

        private void Fill_Treatment_Details()
        {
            if (TreatmentId != 0)
            {
                DataSet ds = new DataSet();
                objBL.Query = "select ID,Treatment from TreatmentMaster where CancelTag=0 and ID=" + TreatmentId + "";
                ds = objBL.ReturnDataSet();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (rtbTreatment.Text != "")
                        rtbTreatment.Text += ", " + System.Environment.NewLine + ds.Tables[0].Rows[0]["Treatment"].ToString();
                    else
                        rtbTreatment.Text = ds.Tables[0].Rows[0]["Treatment"].ToString();

                    lbTreatment.Visible = false;
                }
            }
        }

        private void rtbTreatment_TextChanged(object sender, EventArgs e)
        {
            Add_Treatment();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            objRL.Treatment_Add = txtTreatmentAll.Text;
            this.Dispose();
        }
    }
}
