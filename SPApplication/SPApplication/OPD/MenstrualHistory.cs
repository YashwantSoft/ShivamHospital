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
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using SPApplication.Master;
using SPApplication.Comman;
using System.Data.OleDb;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using SPApplication.Authentication;

namespace SPApplication.OPD
{
    public partial class MenstrualHistory : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        public MenstrualHistory()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_MENSTRUALHISTORY);
        }

        private void btnAddMenstrualHistoryMaster_Click(object sender, EventArgs e)
        {
            MenstrualHistoryMaster objForm = new MenstrualHistoryMaster();
            objForm.ShowDialog(this);
        }

        private void MenstrualHistory_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void dtpLMP_ValueChanged(object sender, EventArgs e)
        {
            dtpEDD.Value = dtpLMP.Value.AddDays(270);
        }
    }
}
