using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public partial class fmResult : Form
    {
        int Camnumber = 0;
        int RoiNo = 0;
        string Parts = string.Empty;
        int StepNo = 0;
        
        public fmResult()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Application.Idle += Application_Idle;
        }
        public string LotNo { get; set; } = "";
        private void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;
            cbColorSystem.Items.Clear();
            cbColorSystem.Items.AddRange(Enum.GetNames(typeof(ColorSystem)));
            cbColorSystem.Text = ColorSystem.RGB.ToString();
        }

        private void Label2_MouseDown(object sender, MouseEventArgs e)
        {
            cHelp.ReleaseCapture();
            cHelp.SendMessage(this.Handle, cHelp.WM_NLBUTTONDOWN, cHelp.HT_CAPTION, 0);
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            SetResult();
            MAIN.NowForm = CurrentForm.Inspect;
            this.Close();
        }

        public void GetResult(int CamNUM,int objNo,string SelParts,int Step)
        {
            Camnumber = CamNUM - 1;
            RoiNo = objNo;
            Parts = SelParts;
            StepNo = Step;
            Console.WriteLine($"CAM : {CamNUM} ROI : {objNo} Parts : {SelParts} StepNo : {Step}");
            //cModel.LoadModel(Parts, true);

            var inspect = cModel.ModelList[SelParts].CAM[Camnumber].Inspections.Where(x => x.ObjNo == objNo).FirstOrDefault();

            switch (inspect.Algorithm)
            {
                case Algorithms.BlobAnalyze:
                    cTab1.SelectTab(0);
                    //cbConnectivity.Text = inspect.B_Connectivity.ToString();
 
                    tbPixelMin.Number = inspect.Min;
                    tbPixelMax.Number = inspect.Max;
                    tbCountMin.Number = inspect.B_MIN;
                    tbCountMax.Number = inspect.B_MAX;
                    ckPixelMin.Checked = inspect.B_TotalPixelMinUse;
                    ckPixelMax.Checked = inspect.B_TotalPixelMaxUse;
                    ckCountMin.Checked = inspect.B_TotalBlobCountMinUse;
                    ckCountMax.Checked = inspect.B_TotalBlobCountMaxUse;
                    ck_LocXMin.Checked = inspect.B_LocXMinUse;
                    ck_LocXMax.Checked = inspect.B_LocXMaxUse;
                    ck_LocYMin.Checked = inspect.B_LocYMinUse;
                    ck_LocYMax.Checked = inspect.B_LocYMaxUse;
                    nb_Bl_LocX_Min.Number = inspect.B_Loc_X_Min;
                    nb_Bl_LocX_Max.Number = inspect.B_Loc_X_Max;
                    nb_Bl_LocY_Min.Number = inspect.B_Loc_Y_Min;
                    nb_Bl_LocY_Max.Number = inspect.B_Loc_Y_Max;
                    tbB_Threshold.Number = inspect.CL_ThesholdL;
                    tbB_ThresholdHigh.Number = inspect.CL_ThesholdH;
                    nb_Bl_BaseLocX.Number = inspect.B_Base_Point.X;
                    nb_Bl_BaseLocY.Number = inspect.B_Base_Point.Y;

                    break;

                case Algorithms.ColorDetect:
                    cTab1.SelectTab(1);
                    cbColorSystem.Text = inspect.ColorMode.ToString();
                    tbExtractR.Number = inspect.CL_ExtractR;
                    tbExtractG.Number = inspect.CL_ExtractG;
                    tbExtractB.Number = inspect.CL_ExtractB;
                    tbCL_Threshold.Number = inspect.CL_ThesholdL;
                    tbCL_ThresholdHigh.Number = inspect.CL_ThesholdH;
                    tbExtractMin.Number = inspect.CL_ExtractMin;
                    tbExtractMax.Number = inspect.CL_ExtractMax;
                    tbRMin.Double = inspect.cl1Min;
                    tbRMax.Double = inspect.cl1Max;
                    tbGMin.Double = inspect.cl2Min;
                    tbGMax.Double = inspect.cl2Max;
                    tbBMin.Double = inspect.cl3Min;
                    tbBMax.Double = inspect.cl3Max;
                    ckUseRMin.Checked = inspect.CL_RMinUse;
                    ckUseRMax.Checked = inspect.CL_RMaxUse;
                    ckUseGMin.Checked = inspect.CL_GMinUse;
                    ckUseGMax.Checked = inspect.CL_GMaxUse;
                    ckUseBMin.Checked = inspect.CL_BMinUse;
                    ckUseBMax.Checked = inspect.CL_BMaxUse;
                    ckUseExtractMin.Checked = inspect.CL_ExtractMinUse;
                    ckUseExtractMax.Checked = inspect.CL_ExtractMaxUse;
                    ckClOutRange.Checked = inspect.CL_OutRange;
                    break;

                case Algorithms.PatternMatching:
                    cTab1.SelectTab(2);
                    nbThreadHold_L.Number = inspect.Loc_Th_MIN;
                    nbThreadHold_H.Number = inspect.Loc_Th_MAX;
                    nbFilterMIN.Number = inspect.B_BlobfilterMin;
                    nbFilterMAX.Number = inspect.B_BlobfilterMax;
                    nbSIZE_MIN.Number = inspect.Length_MIN;
                    nbSIZE_MAX.Number = inspect.Length_MAX;
                    ckUsePtScoreMin.Checked = inspect.EdgeMINUse;
                    ckUsePtScoreMax.Checked = inspect.EdgeMAXUse;
                    nbCannyMin.Number = inspect.Threshold;
                    nbCannyMax.Number = inspect.ThresholdMAX;
                    nbPixelMIN.Number = inspect.Min;
                    nbPixelMAX.Number = inspect.Max;
                    ckPixelMINUse.Checked = inspect.B_TotalPixelMinUse;
                    ckPixelMAXUse.Checked = inspect.B_TotalPixelMaxUse;
                    break;
            }
        }

        public void SetResult()
        {
            if (cModel.ModelList[Parts].CAM[Camnumber].Inspections.Where(x => x.ObjNo == RoiNo).Count() > 0)
            {
                var inspect = cModel.ModelList[Parts].CAM[Camnumber].Inspections.Where(x => x.ObjNo == RoiNo).FirstOrDefault();
                inspect.Algorithm = (Algorithms)Enum.Parse(typeof(Algorithms), cTab1.SelectedTab.Tag.ToString());

                switch (inspect.Algorithm)
                {
                    case Algorithms.BlobAnalyze:
                        {
                            //inspect.B_Connectivity = (PixelConnectivity)Enum.Parse(typeof(PixelConnectivity), cbConnectivity.Text);
                      
                            inspect.Min = tbPixelMin.Number;
                            inspect.Max = tbPixelMax.Number;
                            inspect.B_MIN = tbCountMin.Number;
                            inspect.B_MAX = tbCountMax.Number;
                            inspect.B_TotalPixelMinUse = ckPixelMin.Checked;
                            inspect.B_TotalPixelMaxUse = ckPixelMax.Checked;
                            inspect.B_TotalBlobCountMinUse = ckCountMin.Checked;
                            inspect.B_TotalBlobCountMaxUse = ckCountMax.Checked;
                            inspect.B_LocXMinUse = ck_LocXMin.Checked;
                            inspect.B_LocXMaxUse = ck_LocXMax.Checked;
                            inspect.B_LocYMinUse = ck_LocYMin.Checked;
                            inspect.B_LocYMaxUse = ck_LocYMax.Checked;
                            inspect.B_Loc_X_Min = nb_Bl_LocX_Min.Number;
                            inspect.B_Loc_X_Max = nb_Bl_LocX_Max.Number;
                            inspect.B_Loc_Y_Min = nb_Bl_LocY_Min.Number;
                            inspect.B_Loc_Y_Max = nb_Bl_LocY_Max.Number;
                            inspect.CL_ThesholdL = tbB_Threshold.Number;
                            inspect.CL_ThesholdH = tbB_ThresholdHigh.Number;
                            inspect.B_Base_Point = new System.Drawing.Point(nb_Bl_BaseLocX.Number, nb_Bl_BaseLocY.Number);
                           
                            break;
                        }
                    case Algorithms.ColorDetect:
                        {
                            inspect.ColorMode = (colorMode)Enum.Parse(typeof(colorMode), cbColorSystem.Text);
                            inspect.CL_ExtractR = tbExtractR.Number;
                            inspect.CL_ExtractG = tbExtractG.Number;
                            inspect.CL_ExtractB = tbExtractB.Number;
                            inspect.CL_ExtractMin = tbExtractMin.Number;
                            inspect.CL_ExtractMax = tbExtractMax.Number;
                            inspect.cl1Min = tbRMin.Double;
                            inspect.cl1Max = tbRMax.Double;
                            inspect.cl2Min = tbGMin.Double;
                            inspect.cl2Max = tbGMax.Double;
                            inspect.cl3Min = tbBMin.Double;
                            inspect.cl3Max = tbBMax.Double;
                            inspect.CL_ThesholdL = tbCL_Threshold.Number;
                            inspect.CL_ThesholdH = tbCL_ThresholdHigh.Number;
                            inspect.CL_RMinUse = ckUseRMin.Checked;
                            inspect.CL_RMaxUse = ckUseRMax.Checked;
                            inspect.CL_GMinUse = ckUseGMin.Checked;
                            inspect.CL_GMaxUse = ckUseGMax.Checked;
                            inspect.CL_BMinUse = ckUseBMin.Checked;
                            inspect.CL_BMaxUse = ckUseBMax.Checked;
                            inspect.CL_ExtractMinUse = ckUseExtractMin.Checked;
                            inspect.CL_ExtractMaxUse = ckUseExtractMax.Checked;
                            inspect.CL_OutRange = ckClOutRange.Checked;
                            break;
                        }
                    case Algorithms.PatternMatching:
                        {
                            inspect.Loc_Th_MIN = nbThreadHold_L.Number;
                            inspect.Loc_Th_MAX = nbThreadHold_H.Number;
                            inspect.B_BlobfilterMin = nbFilterMIN.Number;
                            inspect.B_BlobfilterMax = nbFilterMAX.Number;
                            inspect.Length_MIN = nbSIZE_MIN.Number;
                            inspect.Length_MAX = nbSIZE_MAX.Number;
                            inspect.EdgeMINUse = ckUsePtScoreMin.Checked;
                            inspect.EdgeMAXUse = ckUsePtScoreMax.Checked;
                            inspect.Threshold = nbCannyMin.Number;
                            inspect.ThresholdMAX = nbCannyMax.Number;
                            inspect.Min = nbPixelMIN.Number;
                            inspect.Max = nbPixelMAX.Number;
                            inspect.B_TotalPixelMinUse = ckPixelMINUse.Checked;
                            inspect.B_TotalPixelMaxUse = ckPixelMAXUse.Checked;
                            break;
                        }
                }
            }
            cModel.Save(Parts);
        }
    }
}
