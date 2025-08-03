using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusinessLayerUtility;

namespace SPApplication.Report
{
    public partial class OPDIPDBillsReport1 : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();
 

        public OPDIPDBillsReport1()
        {
            InitializeComponent();
            objDL.SetLabelDesign(lblHeader, BusinessResources.LBL_HEADER_FEEPENDINGREPORT);
            objDL.SetButtonDesign(btnClear,BusinessResources.BTN_CLEAR);
            objDL.SetButtonDesign(btnExit, BusinessResources.BTN_EXIT);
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

        private void ClearAll()
        {
            txtPatientSearch.Text = "";
            txtSearchID.Text = "";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            FillData();
        }

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtPatientSearch.Text != "")
            {
                FillData();
            }
            else
                FillData();
        }

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchID.Text != "")
            {
                FillData();
            }
            else
                FillData();

        }

        string ConcatQuery = string.Empty;
        string MainQuery = string.Empty;

        private void FillData()
        {
            lblTotalFee.Text = "";
            lblTotalCount.Text = "";
            ConcatQuery = string.Empty;
            DataSet ds = new DataSet();
            //MainQuery = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,Balance,UserId from Patient where CancelTag=0 and Val(Balance) >0 ";

            //if (txtPatientSearch.Text != "")
            //    ConcatQuery = " and PatientName like '%" + txtPatientSearch.Text + "%' order by PatientName desc";

            //if (txtSearchID.Text != "")
            //    ConcatQuery = " and ID=" + txtSearchID.Text + "";

            //DataSet ds = new DataSet();
            //objBL.Query = MainQuery + ConcatQuery; // = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,Balance,UserId from Patient where CancelTag=0 and ID=" + PatientId + "";
            //ds = objBL.ReturnDataSet();

            //MainQuery = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,Balance,UserId from Patient where CancelTag=0 and Val(Balance) >0 ";
            
            objQL.SearchFlag=false;
             if (txtPatientSearch.Text != "")
             {
                 objQL.SearchFlag=true;
                 objQL.SearchText = txtPatientSearch.Text;
             }
                 

            if (txtSearchID.Text != "")
            {
                 objQL.SearchFlag=true;
                objQL.SearchText = "";
                objQL.PatientId = Convert.ToInt32(txtSearchID.Text);
            }

            ds = objQL.SP_Fee_Pending_Report();

            //DataSet ds = new DataSet();
            //objBL.Query = MainQuery + ConcatQuery; // = "select ID,EntryDate,PatientName,Address,MobileNumber,SexAge,Balance,UserId from Patient where CancelTag=0 and ID=" + PatientId + "";
            //ds = objBL.ReturnDataSet();

            //0 ID,
            //1 EntryDate,
            //2 PatientName,
            //3 Address,
            //4 MobileNumber,
            //5 SexAge,
            //6 Balance,
            //7 UserId

            if (ds.Tables[0].Rows.Count > 0)
            {
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.Columns[7].Visible = false;
                dataGridView1.Columns[1].Visible = false;
                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[2].Width = 200;
                dataGridView1.Columns[3].Width = 200;
                dataGridView1.Columns[4].Width = 100;
                dataGridView1.Columns[5].Width = 100;
                dataGridView1.Columns[6].Width = 100;

                double Balance = 0;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if(!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[i]["Balance"])))
                        Balance += Convert.ToDouble(ds.Tables[0].Rows[i]["Balance"].ToString());
                }

                lblTotalFee.Text = "Total Balance=" + Balance.ToString();
                lblTotalCount.Text = "Total Count=" + ds.Tables[0].Rows.Count.ToString();
            }
        }

        private void FeePendingReport_Load(object sender, EventArgs e)
        {
            ClearAll();
            FillData();
        }
    }
}
