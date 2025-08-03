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
using SPApplication.IPD;


namespace SPApplication.OPD
{
    public partial class PrescriptionComman : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        int PatientId = 0, RowCount_Grid = 0, CurrentRowIndex = 0, TableId = 0, MedicineId = 0;
        Excel.Application myExcelApp;
        Excel.Workbooks myExcelWorkbooks;
        Excel.Workbook myExcelWorkbook;

        static int RowIndexStatic;
        int Result = 0;
        int IpdId = 0;

        public PrescriptionComman()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_IPD_REGISTRATION);
            objDL.SetButtonDesign(btnPrescription, BusinessResources.BTN_RX);
            Fill_PatientInformation();
            objDL.SetButtonDesign_SmallSize(btnAddGrid, BusinessResources.BTN_ADD);
            objDL.SetButtonDesign_SmallSize(btnClearGrid, BusinessResources.BTN_CLEAR);
            objDL.SetPlusButtonDesign(btnAddMedicine);
            IpdId = objQL.IpdId;
        }

        private void Fill_PatientInformation()
        {
            if (objQL.PatientId != 0)
            {
                objQL.Search = "Id";
                objQL.Get_Patient_Records_By_Id(PatientId);
                objQL.Set_Patient_ReachTextBox(rtbPatient);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {

        }

        private void PrescriptionComman_Load(object sender, EventArgs e)
        {

        }
    }
}
