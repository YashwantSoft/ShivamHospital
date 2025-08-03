using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayerUtility;
using SPApplication.Master;

namespace SPApplication.OPD
{
    public partial class XRay : Form
    {
        BusinessLayer objBL = new BusinessLayer();
        ErrorProvider objEP = new ErrorProvider();
        RedundancyLogics objRL = new RedundancyLogics();
        DesignLayer objDL = new DesignLayer();
        QueryLayer objQL = new QueryLayer();

        string FileName = string.Empty;
        string FilePath = string.Empty;
        string DirectoryPath = string.Empty;
        string ServerPath = string.Empty;
        static int RowIndexStatic;
        bool GridFlag = false;
        int TeethNumber = 0;
        Button btnSet;

        public string TT_FontFamily { get; set; }
        public float TT_FontSize { get; set; }

        public XRay()
        {
            InitializeComponent();
            objDL.SetDesignMaster(this, lblHeader, btnSave, btnClear, btnDelete, btnExit, BusinessResources.LBL_HEADER_EXAMINATIONREPORTS);
            objDL.SetPlusButtonDesign(btnAddClinicalDiagnosis);
            objDL.SetPlusButtonDesign(btnProcedureMinus);
            btnProcedureMinus.Text = BusinessResources.BTN_MINUS;
            objDL.SetPlusButtonDesign(btnReportTypeMin);
            btnReportTypeMin.Text = BusinessResources.BTN_MINUS;
            objDL.SetButtonDesign_SmallSize(btnDeleteGrid, BusinessResources.BTN_DELETE);
            objDL.SetButtonDesign_SmallSize(btnAddGrid, BusinessResources.BTN_ADD);
            objDL.SetButtonDesign_SmallSize(btnClearGrid, BusinessResources.BTN_CLEAR);
            objDL.SetButtonDesign_SmallSize(btnBrowse, BusinessResources.BTN_BROWSE);
           
            TT_FontFamily = "Calibri";
            TT_FontSize = 20;
            ToolTip_Message.OwnerDraw = true;
            ToolTip_Message.Draw += new DrawToolTipEventHandler(TT_Draw);
            ToolTip_Message.Popup += new PopupEventHandler(TT_Popup);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearAll()
        {
            AddFlag = false;
            dgvMedicine.Rows.Clear();
            RowIndexStatic = 0;
            btnDelete.Enabled = false;
            SaveUpdateFlag = false;
            ClearAddEntry();
            cmbExamination.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr;
            dr = objRL.Delete_Record_Show_Message(); //MessageBox.Show("Do yo want to delete this opd record", "Delete Record", MessageBoxButtons.YesNo);

            if (dr == DialogResult.Yes)
            {
                if (dgvMedicine.Rows.Count > 0)
                {
                    Result = objQL.SP_OPDFiles_Delete();
                    ClearAll();
                    objRL.ShowMessage(9, 1);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            Fill_Grid();
        }

        String[] allowedExtensions = { ".gif", ".png", ".jpeg", ".jpg", ".webp", ".tiff", ".psd", ".raw", ".bmp", ".heif", ".indd", ".svg", ".ai", ".eps", ".pdf", ".docx", ".doc" };
        String[] allowedExtensionsImage = { ".gif", ".png", ".jpeg", ".jpg", ".webp", ".tiff", ".psd", ".raw", ".bmp", ".heif", ".indd", ".svg", ".ai", ".eps" };

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex > -1)
            {
                OpenFileDialog objOFD = new OpenFileDialog();
                //objOFD.Filter = "PDF files|*.pdf|All files|*.*;";

                objOFD.Filter = "All files (*.*)|*.*";

                if (objOFD.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(objOFD.FileName))
                    {
                        FileName = objOFD.FileName;
                        FileName = Path.GetFileName(FileName);

                        String fileExtension = System.IO.Path.GetExtension(FileName).ToLower();
                        //JPG
                        //PNG
                        //GIF
                        //WEBP
                        //TIFF
                        //PSD
                        //RAW
                        //BMP
                        //HEIF
                        //INDD
                        //JPEG 2000
                        //Common Vector Image File Formats
                        //SVG
                        //AI
                        //EPS
                        //PDF
                        try
                        {
                            for (int i = 0; i < allowedExtensions.Length; i++)
                            {
                                if (fileExtension == allowedExtensions[i])
                                {
                                    FilePath = string.Empty;
                                    DirectoryPath = string.Empty;
                                    ServerPath = ConfigurationManager.AppSettings["ServerPath"];
                                    DirectoryPath = ServerPath + "Data\\" + "PatientNo-" + objRL.PatientId + "\\" + "OPDNo-" + +objQL.OPDId;

                                    // If the directory doesn't exist, create it.
                                    if (!Directory.Exists(DirectoryPath))
                                    {
                                        Directory.CreateDirectory(DirectoryPath);
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(FileName)))
                                    {
                                        FilePath = DirectoryPath + "\\" + FileName;

                                        //File.Copy(objOFD.FileName, FilePath);

                                        if (File.Exists(FilePath))
                                        {
                                            objRL.ShowMessage(32, 4);
                                            return;
                                            //DialogResult drReplace = objRL.File_Replace_Show_Message();
                                            //if (drReplace == DialogResult.Yes)
                                            //{
                                            //    File.Delete(FilePath);
                                            //    File.Copy(objOFD.FileName, FilePath);
                                            //}
                                            //else
                                            //    return;
                                        }
                                        else
                                            File.Copy(objOFD.FileName, FilePath);

                                        for (int j = 0; j < allowedExtensionsImage.Length; j++)
                                        {
                                            if (fileExtension == allowedExtensionsImage[j])
                                            {
                                                pictureBox1.Image = new Bitmap(FilePath);
                                                txtFilePath.Text = FilePath;
                                            }
                                        }
                                        txtFilePath.Text = FilePath;
                                    }
                                }
                            }
                        }
                        catch (Exception)
                        {
                            // Fail silently
                        }
                    }
                }
            }
            else
            {
                objRL.ShowMessage(31, 4);
                return;
            }
        }

        private void ClearAddEntry()
        {
            TeethNumber = 0;
            TeethNumberHover = 0;
            dtpDate.Value = DateTime.Now.Date;
            cmbExamination.SelectedIndex = -1;
            cmbProcedure.SelectedIndex = -1;
            txtTreatment.Text = "";
            cmbReportType.SelectedIndex = -1;
            txtDescription.Text = "";
            txtFilePath.Text = "";
            FileName = string.Empty;
            FilePath = string.Empty;
            DirectoryPath = string.Empty;
            ServerPath = string.Empty;
            GridFlag = false;
            RowIndexStatic = dgvMedicine.Rows.Count;
            pictureBox1.Image = null;
            lblTeethNoLabel.Visible = false;
            lblTeethNo.Visible = false;
            Clear_Button_Background();
            pictureBox1.Image = BusinessResources.SampleImage;
            cmbExamination.Focus();
        }

        private void btnClearGrid_Click(object sender, EventArgs e)
        {
            ClearAddEntry();
        }

        private bool ValidationGrid()
        {
            if (cmbExamination.SelectedIndex == -1)
            {
                objEP.SetError(cmbExamination, "Enter Description");
                return true;
            }

            else
                return false;
        }


        private void Set_Button_Text()
        {

        }

        private void btnAddGrid_Click(object sender, EventArgs e)
        {
            if (!ValidationGrid())
            {
                //RowIndexStatic = 0;
                if (!GridFlag)
                {
                    if (dgvMedicine.Rows.Count > 0)
                        RowIndexStatic = dgvMedicine.Rows.Count;

                    dgvMedicine.Rows.Add();
                }

                this.dgvMedicine.DefaultCellStyle.Font = new System.Drawing.Font("Calibri", 10);
                dgvMedicine.Rows[RowIndexStatic].Cells["clmTeethNumber"].Value = TeethNumber.ToString();
                dgvMedicine.Rows[RowIndexStatic].Cells["clmExamination"].Value = cmbExamination.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmProcedure"].Value = cmbProcedure.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmTreatment"].Value = txtTreatment.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmReportType"].Value = cmbReportType.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmDate"].Value = dtpDate.Value.ToString("dd/MMM/yyyy");
                dgvMedicine.Rows[RowIndexStatic].Cells["clmReportType"].Value = cmbReportType.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmDescription"].Value = txtDescription.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmFilePath"].Value = txtFilePath.Text;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmFileName"].Value = FileName;
                dgvMedicine.Rows[RowIndexStatic].Cells["clmView"].Value = "View";

                if (!GridFlag)
                    RowIndexStatic++;
                else
                    RowIndexStatic = dgvMedicine.Rows.Count;

                Get_Medicine_Count_Grid();
                SrNo_Medicine();
                ClearAddEntry();
                AddFlag = true;
                Fill_Grid_Temp();
                GridFlag = false;
            }
        }

        private void Get_Medicine_Count_Grid()
        {
            lblMedicineCount.Visible = false;
            lblMedicineCount.Text = "";
            if (dgvMedicine.Rows.Count > 0)
            {
                lblMedicineCount.Visible = true;
                lblMedicineCount.Text = "Count-" + Convert.ToString(dgvMedicine.Rows.Count);
            }
        }

        private void btnDeleteGrid_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> selectedRows = (from row in dgvMedicine.Rows.Cast<DataGridViewRow>()
                                                  where Convert.ToBoolean(row.Cells["clmCheckBox"].Value) == true
                                                  select row).ToList();
            DialogResult dr;
            dr = objRL.Delete_Record_Show_Message();
            if (dr == DialogResult.Yes)
                for (int i = dgvMedicine.Rows.Count - 1; i >= 0; i--)
                {
                    if ((bool)dgvMedicine.Rows[i].Cells[0].FormattedValue)
                    {
                        dgvMedicine.Rows.RemoveAt(i);
                        RowIndexStatic--;

                        if (RowIndexStatic < 0)
                            RowIndexStatic = 0;
                    }
                }
            Get_Medicine_Count_Grid();
            cbSelectAll.Checked = false;
            ClearAddEntry();
            txtDescription.Focus();
        }

        protected void SrNo_Medicine()
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                int SrNo = 1;

                for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                {
                    if (dgvMedicine.Rows[i].Cells[2].Value != null && dgvMedicine.Rows[i].Cells[3].Value != null)
                    {
                        dgvMedicine.Rows[i].Cells[1].Value = SrNo.ToString();
                        SrNo++;
                    }
                }
            }
        }

        int OPDId = 0, Result = 0;

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                if (SaveUpdateFlag)
                {
                    Result = objQL.SP_OPDFiles_Delete();
                }

                for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                {
                    if (dgvMedicine.Rows[i].Cells[2].Value != null && dgvMedicine.Rows[i].Cells[3].Value != null && dgvMedicine.Rows[i].Cells[5].Value != null && dgvMedicine.Rows[i].Cells[4].Value != null)
                    {
                        //objQL.OPDId = OPDId;
                        DateTime RDate = Convert.ToDateTime(dgvMedicine.Rows[i].Cells["clmDate"].Value);
                        objQL.EntryDate = RDate;
                        objQL.TeethNumber = Convert.ToInt32(objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmTeethNumber"].Value)));
                        objQL.Examination = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmExamination"].Value));
                        objQL.Procedures = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmProcedure"].Value));
                        objQL.Treatment = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmTreatment"].Value));
                        objQL.ReportType = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmReportType"].Value));
                        objQL.Description = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmDescription"].Value));
                        objQL.FilePath = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmFilePath"].Value));
                        objQL.FileName = objRL.CheckNullReturnString(Convert.ToString(dgvMedicine.Rows[i].Cells["clmFileName"].Value));
                        Result = objQL.SP_OPDFiles_Save();
                    }
                }
                SaveUpdateFlag = false;
                ClearAll();
                objRL.ShowMessage(7, 1);
                this.Dispose();
            }
        }

        private void dgvMedicine_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ClearAddEntry();

            GridFlag = true;
            RowIndexStatic = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                lblTeethNoLabel.Visible = true;
                lblTeethNo.Visible = true;
                TeethNumber = Convert.ToInt32(dgvMedicine.Rows[e.RowIndex].Cells["clmTeethNumber"].Value);
                lblTeethNo.Text = TeethNumber.ToString();
                cmbExamination.Text = dgvMedicine.Rows[e.RowIndex].Cells["clmExamination"].Value.ToString();

                string BName = "btn" + dgvMedicine.Rows[e.RowIndex].Cells["clmTeethNumber"].Value.ToString();
                Button tbx = this.Controls.Find(BName, true).FirstOrDefault() as Button;
                objButton = tbx;
                ExaminationSet = cmbExamination.Text;
                ButtonBackgroundColour_Examination();
                cmbProcedure.Text = dgvMedicine.Rows[e.RowIndex].Cells["clmProcedure"].Value.ToString();
                txtTreatment.Text = dgvMedicine.Rows[e.RowIndex].Cells["clmTreatment"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(dgvMedicine.Rows[e.RowIndex].Cells["clmDate"].Value);
                cmbReportType.Text = dgvMedicine.Rows[e.RowIndex].Cells["clmReportType"].Value.ToString();
                txtDescription.Text = dgvMedicine.Rows[e.RowIndex].Cells["clmDescription"].Value.ToString();
                txtFilePath.Text = dgvMedicine.Rows[e.RowIndex].Cells["clmFilePath"].Value.ToString();
                FileName = dgvMedicine.Rows[e.RowIndex].Cells["clmFileName"].Value.ToString();

                if (File.Exists(txtFilePath.Text))
                {
                    String fileExtension1 = System.IO.Path.GetExtension(FileName).ToLower();
                    for (int j = 0; j < allowedExtensionsImage.Length; j++)
                    {
                        if (fileExtension1 == allowedExtensionsImage[j])
                            pictureBox1.Image = new Bitmap(txtFilePath.Text);
                    }
                }
                var senderGrid = (DataGridView)sender;
                if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                {
                    if (File.Exists(txtFilePath.Text))
                        System.Diagnostics.Process.Start(txtFilePath.Text);
                }
            }
        }

        private void XRay_Load(object sender, EventArgs e)
        {
            //Decayed
            //Missing
            //Filled Restore
            //Rootstumps
            //Mobile Featured

            GridFlag = false;
            SaveUpdateFlag = false;
            this.Text += " - " + objQL.PatientName;
            Clear_Button_Background();
            objQL.Fill_ComboBox_ClinicalDiagnosis(cmbProcedure);
            AddFlag = false;
            Fill_Grid();
            cmbExamination.Focus();
        }

        bool SaveUpdateFlag = false;
        Button objButton = new Button();
        bool AddFlag = false;

        private void Fill_Grid()
        {
            dgvMedicine.Rows.Clear(); RowIndexStatic = 0;
            DataSet ds = new DataSet();
            ds = objQL.SP_OPDFiles_Select();

            if (ds.Tables[0].Rows.Count > 0)
            {
                SaveUpdateFlag = true;
                RowIndexStatic = 0;
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    dgvMedicine.Rows.Add();
                    DateTime RDate = Convert.ToDateTime(ds.Tables[0].Rows[i]["ReportDate"]);
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmTeethNumber"].Value = ds.Tables[0].Rows[i]["TeethNumber"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmExamination"].Value = ds.Tables[0].Rows[i]["Examination"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmProcedure"].Value = ds.Tables[0].Rows[i]["Procedures"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmTreatment"].Value = ds.Tables[0].Rows[i]["Treatment"].ToString();
                    cmbExamination.Text = ds.Tables[0].Rows[i]["Examination"].ToString();
                    string BName = "btn" + ds.Tables[0].Rows[i]["TeethNumber"].ToString();
                    //objButton = new Button();
                    //objButton.Name = "btn" + ds.Tables[0].Rows[i]["TeethNumber"].ToString();
                    //objButton.Click += new EventHandler(Button_Click_Event);
                    ////ButtonBackgroundColour_Examination();

                    Button tbx = this.Controls.Find(BName, true).FirstOrDefault() as Button;
                    //tbx.Text = "found!";
                    objButton = tbx;

                    ExaminationSet = cmbExamination.Text;
                    ButtonBackgroundColour_Examination();

                    dgvMedicine.Rows[RowIndexStatic].Cells["clmDate"].Value = RDate.ToString("dd/MMM/yyyy");
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmReportType"].Value = ds.Tables[0].Rows[i]["ReportType"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmDescription"].Value = ds.Tables[0].Rows[i]["Description"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmFileName"].Value = ds.Tables[0].Rows[i]["FileName"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmFilePath"].Value = ds.Tables[0].Rows[i]["FilePath"].ToString();
                    dgvMedicine.Rows[RowIndexStatic].Cells["clmView"].Value = "View";
                    RowIndexStatic++;
                }
                Get_Medicine_Count_Grid();
                SrNo_Medicine();
                btnDelete.Enabled = true;
                cmbExamination.SelectedIndex = -1;
                objButton = null;
            }
            else
                SaveUpdateFlag = false;
        }


        private void Fill_Grid_Temp()
        {

            for (int i = 0; i < dgvMedicine.Rows.Count; i++)
            {
                string BName = "btn" + dgvMedicine.Rows[i].Cells["clmTeethNumber"].Value.ToString();// = ds.Tables[0].Rows[i]["TeethNumber"].ToString();
                Button tbx = this.Controls.Find(BName, true).FirstOrDefault() as Button;
                objButton = tbx;
                ExaminationSet = dgvMedicine.Rows[i].Cells["clmExamination"].Value.ToString();
                ButtonBackgroundColour_Examination();
            }
        }

        private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (dgvMedicine.Rows.Count > 0)
            {
                for (int i = 0; i < dgvMedicine.Rows.Count; i++)
                {
                    if (cbSelectAll.Checked == true)
                        dgvMedicine.Rows[i].Cells[0].Value = true;
                    else
                        dgvMedicine.Rows[i].Cells[0].Value = false;
                }
            }
        }

        private void Button_Click_Event(object sender, EventArgs e)
        {
            //
            ClearAddEntry();
            Clear_Button_Background();
            //Fill_Grid();
            cmbExamination.SelectedIndex = -1;

            string ButtonNameString = string.Empty;
            var btn = (Button)sender;
            objButton = (Button)sender;
            ButtonNameString = btn.Name;
            ButtonNameString = ButtonNameString.Replace("btn", "");
            TeethNumber = Convert.ToInt32(ButtonNameString);

            objButton.BackColor = objDL.GetBackgroundColor();
            objButton.ForeColor = objDL.GetForeColor();

            ButtonBackgroundColour_Examination();
            lblTeethNo.Text = TeethNumber.ToString();
            lblTeethNoLabel.Visible = true;
            lblTeethNo.Visible = true;
            cmbExamination.Focus();
        }

        private void Change_Colour(Button btnFun, Label lblFun, Color cl)
        {
            btnFun.BackColor = cl;
            btnFun.ForeColor = System.Drawing.Color.Black;

            lblTeethNo.BackColor = cl;
            lblTeethNo.ForeColor = System.Drawing.Color.Black;
        }

        Color clColor;

        string ExaminationSet = string.Empty;

        private void ButtonBackgroundColour_Examination()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(ExaminationSet)))
            {

                //Caries
                //Fracture
                //Mobility
                //Root Stump
                //Missing Tooth
                //Impacted
                //Supra Erupted
                //Periapical Abscess

                if (ExaminationSet == "Caries")
                {
                    clColor = System.Drawing.Color.MistyRose;
                    objButton.Text = "C";

                }
                else if (ExaminationSet == "Fracture")
                {
                    clColor = System.Drawing.Color.Coral;
                    objButton.Text = "F";

                }
                else if (ExaminationSet == "Mobility")
                {
                    clColor = System.Drawing.Color.Khaki;
                    objButton.Text = "M";

                }
                else if (ExaminationSet == "Root Stump")
                {
                    clColor = System.Drawing.Color.Yellow;
                    objButton.Text = "RS";
                }
                else if (ExaminationSet == "Missing Tooth")
                {
                    clColor = System.Drawing.Color.Red;
                    objButton.Text = "MT";
                }
                else if (ExaminationSet == "Rootstumps")
                {
                    clColor = System.Drawing.Color.Yellow;
                    objButton.Text = "RS";
                }
                else if (ExaminationSet == "Impacted")
                {
                    clColor = System.Drawing.Color.Chartreuse;
                    objButton.Text = "I";
                }
                else if (ExaminationSet == "Supra Erupted")
                {
                    clColor = System.Drawing.Color.RoyalBlue;
                    objButton.Text = "SE";
                }
                else if (ExaminationSet == "Periapical Abscess")
                {
                    clColor = System.Drawing.Color.Magenta;
                    objButton.Text = "PA";
                }
                else
                {
                    lblTeethNo.BackColor = objDL.GetBackgroundColor();
                    lblTeethNo.ForeColor = objDL.GetForeColor();

                    objButton.BackColor = objDL.GetBackgroundColor();
                    objButton.ForeColor = objDL.GetForeColor();
                }
                Change_Colour(objButton, lblTeethNo, clColor);
            }
            else
            {
                lblTeethNo.BackColor = objDL.GetBackgroundColor();
                lblTeethNo.ForeColor = objDL.GetForeColor();

                objButton.BackColor = objDL.GetBackgroundColor();
                objButton.ForeColor = objDL.GetForeColor();
            }
        }

        private void cmbExamination_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbExamination.SelectedIndex > -1)
            {
                ExaminationSet = cmbExamination.Text;
                ButtonBackgroundColour_Examination();
            }
        }

        private void Set_Button_Text(Button btn)
        {
            string BtnName = btn.Name.ToString();
            BtnName = BtnName.Replace("btn", "");
            int n;
            bool isNumeric = int.TryParse(BtnName, out n);
            if (isNumeric)
            {
                TeethNumber = Convert.ToInt32(BtnName);
                btn.Text = TeethNumber.ToString();
            }
        }

        private void Clear_Button_Background()
        {
            try
            {
                foreach (Control control in this.Controls)
                {
                    if (control.GetType() == typeof(Button))
                    {
                        control.BackColor = System.Drawing.Color.White;
                        control.ForeColor = System.Drawing.Color.Black;
                        Button b1 = new Button();
                        b1 = (Button)control;
                        Set_Button_Text(b1);
                    }
                    //AddToList((Panel)control); //this function pass the panel object so further processing can be done 
                }

                objDL.SetPlusButtonDesign(btnBrowse);
                objDL.SetPlusButtonDesign(btnSave);
                objDL.SetPlusButtonDesign(btnClear);
                objDL.SetPlusButtonDesign(btnDelete);
                objDL.SetPlusButtonDesign(btnExit);
                objDL.SetPlusButtonDesign(btnAddGrid);
                objDL.SetPlusButtonDesign(btnClearGrid);
                objDL.SetPlusButtonDesign(btnDeleteGrid);

                objDL.SetPlusButtonDesign(btnProcedureMinus);
                objDL.SetPlusButtonDesign(btnAddClinicalDiagnosis);
                objDL.SetPlusButtonDesign(btnReportTypeMin);

                lblTeethNo.BackColor = objDL.GetBackgroundColor();
                lblTeethNo.ForeColor = objDL.GetForeColor();

                lblSelected.BackColor = objDL.GetBackgroundColor();
                lblSelected.ForeColor = objDL.GetForeColor();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        Button objButtonMouseHover = new Button();
        int TeethNumberHover = 0;
        // ToolTip toolTip1 = new ToolTip();
        private void Button_Mouse_Over_Event(object sender, EventArgs e)
        {
            string ButtonNameString = string.Empty;
            var objButtonMouseHoverVar = (Button)sender;
            objButtonMouseHover = (Button)sender;
            ButtonNameString = objButtonMouseHoverVar.Name;
            ButtonNameString = ButtonNameString.Replace("btn", "");
            TeethNumberHover = Convert.ToInt32(ButtonNameString);
            Fill_ToolTip();
        }

        string TootlTipString = string.Empty;

        private void TT_Popup(object sender, PopupEventArgs e)
        {
            using (Font f = new Font(TT_FontFamily, TT_FontSize))
            {
                e.ToolTipSize = TextRenderer.MeasureText(ToolTip_Message.GetToolTip(e.AssociatedControl), f);
            }
        }
        private void TT_Draw(System.Object sender, System.Windows.Forms.DrawToolTipEventArgs e)
        {
            e.DrawBackground();
            e.DrawBorder();
            using (StringFormat sf = new StringFormat())
            {
                //sf.Alignment = StringAlignment.Center;
                //sf.LineAlignment = StringAlignment.Far;

                using (Font f = new Font(TT_FontFamily, TT_FontSize))
                {
                    e.Graphics.DrawString(e.ToolTipText, f, SystemBrushes.ActiveCaptionText, e.Bounds, sf);
                }
            }
        }

        private void Fill_ToolTip()
        {
            DataSet ds = new DataSet();
            objQL.TeethNumber = TeethNumberHover;

            ds = objQL.SP_OPDFiles_Select_By_TeethNumber();
            if (ds.Tables[0].Rows.Count > 0)
            {
                TootlTipString = string.Empty;
                TootlTipString = "Teeth No.-" + ds.Tables[0].Rows[0]["TeethNumber"].ToString() + System.Environment.NewLine;

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Examination"])))
                    TootlTipString += "Examination.-" + ds.Tables[0].Rows[0]["Examination"].ToString() + System.Environment.NewLine;

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Procedures"])))
                    TootlTipString += "Procedure.-" + ds.Tables[0].Rows[0]["Procedures"].ToString() + System.Environment.NewLine;

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Treatment"])))
                    TootlTipString += "Treatment.-" + ds.Tables[0].Rows[0]["Treatment"].ToString() + System.Environment.NewLine;

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["ReportType"])))
                    TootlTipString += "ReportType.-" + ds.Tables[0].Rows[0]["ReportType"].ToString() + System.Environment.NewLine;

                if (!string.IsNullOrEmpty(Convert.ToString(ds.Tables[0].Rows[0]["Description"])))
                    TootlTipString += "Description.-" + ds.Tables[0].Rows[0]["Description"].ToString() + System.Environment.NewLine;

                ToolTip_Message.SetToolTip(objButtonMouseHover, TootlTipString);

            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (Form.ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void btnViewMain_Click(object sender, EventArgs e)
        {

        }

        private void btnAddClinicalDiagnosis_Click(object sender, EventArgs e)
        {
            ClinicalDiagnosis objForm = new ClinicalDiagnosis();
            objForm.ShowDialog(this);
            objQL.Fill_ComboBox_ClinicalDiagnosis(cmbProcedure);
        }

        private void btnReportTypeMin_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
        }

        private void btnProcedureMinus_Click(object sender, EventArgs e)
        {
            cmbProcedure.SelectedIndex = -1;
        }
    }
}
