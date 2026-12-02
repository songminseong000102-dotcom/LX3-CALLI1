using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using OpenCvSharp.ML;


namespace VisionInspector
{
    using static MAIN;
    public partial class fmSetting : Form
    {

        Mat SrcImg;
        Mat Draw;
        List<RadioButton> rbCams;
        cTracker tracker;
        string SelectParts = string.Empty;


        public fmSetting()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Application.Idle += Application_Idle;
        }

        public void BringFront()
        {
            cb_AI_PartsType.Items.Clear();
            var dirs = Directory.GetDirectories(TrainPath);
            foreach (string d in dirs)
            {
                // if (d.Contains("BAD")) continue;
                var dd = d.Split('\\');
                cb_AI_PartsType.Items.Add(dd[dd.Length - 1]);
            }
        }

        private void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;

            rbCams = new List<RadioButton>() { rbCam1, rbCam2, rbCam3, rbCam4, rbCam5, rbCam6, rbCam7, rbCam8, rbCam9, rbCam10 };

            for (int i = 0; i < CamCount; i++)
            {
                rbCams[i].Visible = true;
            }

            cbConnectivity.Items.Clear();
            cbConnectivity.Items.AddRange(Enum.GetNames(typeof(PixelConnectivity)));
            cbConnectivity.Text = PixelConnectivity.Connectivity8.ToString();

            cbColorSystem.Items.Clear();
            cbColorSystem.Items.AddRange(Enum.GetNames(typeof(ColorSystem)));
            cbColorSystem.Text = ColorSystem.RGB.ToString();

            tracker = new cTracker(pbSetCAM.CreateGraphics(), pbSetCAM.ClientRectangle) { SettingMode = true };
            tracker.vLocationchanged += Tracker_vLocationchanged;
            tracker.vRoiChanged += Tracker_vRoiChanged;
            tracker.vNotExistRoi += Tracker_vNotExistRoi;
            pbSetCAM.Paint += PbSetCAM_Paint;
            pbSetCAM.MouseDown += PbSetCAM_MouseDown;
            pbSetCAM.MouseMove += PbSetCAM_MouseMove;
            pbSetCAM.MouseUp += PbSetCAM_MouseUp;
            txOffset.Text = tboffset.Value.ToString();
            fpreadSet();
        }

        private void Tracker_vNotExistRoi()
        {
            DstPoint = -1;
        }

        cRoi CurrentRoi;
        private void Tracker_vRoiChanged(cRoi roi)
        {
            if (roi == null) return;
            CurrentRoi = roi;
            RoiImageFind(roi.ObjNo);
            var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Where(x => x.ObjNo == roi.ObjNo).FirstOrDefault();
            if(CurrentRoi.Type == Roi_Type.RECT)
            {
                radioButton5.Checked = true;
                radioButton6.Checked = false;
            }else
            {
                radioButton5.Checked = false;
                radioButton6.Checked = true;
            }
            switch (inspect.Algorithm)
            {
                case Algorithms.BlobAnalyze:
                    cTab1.SelectTab(0);
                    //cbConnectivity.Text = inspect.B_Connectivity.ToString();
                    tbFilterMin.Number = inspect.B_BlobfilterMin;
                    tbFilterMax.Number = inspect.B_BlobfilterMax;
                    tbPixelMin.Number = inspect.Min;
                    tbPixelMax.Number = inspect.Max;
                    tbCountMin.Number = inspect.B_MIN;
                    tbCountMax.Number = inspect.B_MAX;
                    ckPixelMin.Checked = inspect.B_TotalPixelMinUse;
                    ckPixelMax.Checked = inspect.B_TotalPixelMaxUse;
                    ckCountMin.Checked = inspect.B_TotalBlobCountMinUse;
                    ckCountMax.Checked = inspect.B_TotalBlobCountMaxUse;
                    //tbB_Threshold.Number = inspect.Threshold;
                    tbB_Open.Number = inspect.B_Open;
                    tbB_Close.Number = inspect.B_Close;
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
                    //tbTh_MIN.Value = inspect.CL_ThesholdL;
                   // tbTh_MAX.Value = inspect.CL_ThesholdH;
                    nb_Bl_BaseLocX.Number = inspect.B_Base_Point.X;
                    nb_Bl_BaseLocY.Number = inspect.B_Base_Point.Y;
                    ckBOutRange.Checked = inspect.CL_OutRange;
                    break;

                case Algorithms.ColorDetect:
                    cTab1.SelectTab(4);
                    cbColorSystem.Text = inspect.ColorMode.ToString();
                    tbExtractR.Number = inspect.CL_ExtractR;
                    tbExtractG.Number = inspect.CL_ExtractG;
                    tbExtractB.Number = inspect.CL_ExtractB;
                    //tbH.Value = inspect.CL_ExtractR;
                   // tbS.Value = inspect.CL_ExtractG;
                    //tbL.Value = inspect.CL_ExtractB;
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

                case Algorithms.AI:
                    cTab1.SelectTab(2);
                    cb_AI_PartsType.Text = inspect.AIPartsType;
                    nb_AI_Score_Min.Number = inspect.Min;
                    nb_AI_Score_Max.Number = inspect.Max;
                    break;

                case Algorithms.Measure:
                    cTab1.SelectTab(3);
                    nb_Ms_Threshold_L.Number = inspect.CL_ThesholdL;
                    ckisReverse.Checked = inspect.BrReverse;
                    nb_Ms_Min_Area.Number = inspect.B_BlobfilterMin;
                    nb_Ms_Max_Area.Number = inspect.B_BlobfilterMax;
                    nbPxResolution.Double = inspect.pxResolution;
                    rb_Ms_LR.Checked = inspect.Direction == 0;
                    rb_Ms_TB.Checked = inspect.Direction == 1;
                    nb_Ms_Length_Min.Double = inspect.Ms_Length_Min;
                    nb_Ms_Length_Max.Double = inspect.Ms_Length_Max;
                    ck_Ms_Length_Min_Use.Checked = inspect.Ms_Length_Min_Use;
                    ck_Ms_Length_Max_Use.Checked = inspect.Ms_Length_Max_Use;
                    break;
            }
        }

        private void Tracker_vLocationchanged()
        {
            if (SrcImg == null) return;
            SelectParts = cbPartsList.Text;
            int objno = 0;// 현재 roi 번호
            if (tracker.SelectedRoi != null) objno = tracker.SelectedRoi.ObjNo;
           
            var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections.AsParallel().Where(x => x.ObjNo == objno).FirstOrDefault();// 선택한 부품의 모델정보와, 선택한 카메라의 ROI중 현재 선택한 roi와 같은 것의 검사정보
            if (inspect == null)
            {
                //cError.Add("선택된 영역의 정보가 없습니다.");
               // cError.Add("No information in the selected area.");// 2020-04-07 이재문 수정
                return;
            }
            string path = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\";
            string filename = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\{inspect.ObjNo}.bmp";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            Rectangle irect = CurrentRoi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
            RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), CurrentRoi.Angle);
            if (File.Exists(filename)) File.Delete(filename);
            Mat roi = new Mat();
            if (CurrentRoi.Type == Roi_Type.RECT)
            {
                if (CurrentRoi.Angle != 0)
                {
                    Mat maskRoi = Mat.Zeros(SrcImg.Size(), SrcImg.Type());
                    var points = rrect.Points();
                    maskRoi.Line(new OpenCvSharp.Point(points[0].X, points[0].Y), new OpenCvSharp.Point(points[1].X, points[1].Y), Scalar.White);
                    maskRoi.Line(new OpenCvSharp.Point(points[1].X, points[1].Y), new OpenCvSharp.Point(points[2].X, points[2].Y), Scalar.White);
                    maskRoi.Line(new OpenCvSharp.Point(points[2].X, points[2].Y), new OpenCvSharp.Point(points[3].X, points[3].Y), Scalar.White);
                    maskRoi.Line(new OpenCvSharp.Point(points[3].X, points[3].Y), new OpenCvSharp.Point(points[0].X, points[0].Y), Scalar.White);
                    var mroi = maskRoi.Clone(new Rect(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height));
                    Cv2.FloodFill(mroi, new OpenCvSharp.Point(mroi.Width / 2, mroi.Height / 2), Scalar.White);
                    mroi = ~mroi;
                    mroi.SaveImage($@"{path}{CurrentRoi.ObjNo}_mask.bmp");
                    irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                    roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                    roi = roi - mroi;
                }
                else
                {
                    roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                }
            }
            else
            {
                Mat maskRoi = Mat.Zeros(new OpenCvSharp.Size(irect.Width,irect.Height), SrcImg.Type());
                RotatedRect mrect = new RotatedRect(new Point2f(maskRoi.Width / 2, maskRoi.Height / 2), new Size2f(maskRoi.Width, maskRoi.Height), 0);
                maskRoi.Ellipse(mrect, Scalar.White, -1);
                maskRoi = ~maskRoi;
                maskRoi.SaveImage($@"{path}{CurrentRoi.ObjNo}_mask.bmp");
                CurrentRoi.RoiMaskPath = $@"{path}{CurrentRoi.ObjNo}_mask.bmp";
                roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                roi = roi - maskRoi;
            }

            roi.SaveImage(filename);
            CurrentRoi.RoiPath = filename;

            SetRoiImages(filename, objno);//원본 이미지에서 ROI영역 안의 이미지만 따로 추출하여 저장
            RefreshRoiImages();
            cModel.Save(SelectParts);
        }

        private void RefreshRoiImages()
        {
            this.UI(() =>
            {
                RoiDp.Controls.Clear();
            });
            try
             {
                var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections;
                if (inspect.Count() > 0)
                {
                    List<cRoi> rois = inspect.Select(x => x.Roi).ToList();

                    foreach (var r in rois)
                    {
                        SetRoiImages(r.RoiPath, r.ObjNo);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"{e.Message} pdSetCAM Refresh Prev");
            }
            this.UI(() =>
            {
                pbSetCAM.Refresh();
            });

        }

        private void SetRoiImages(string file, int objNo)
        {
            //Roi 영상을 입력한다.
            if (!File.Exists(file)) return;
            PictureBox pb = new PictureBox();
            pb.Size = new System.Drawing.Size(60, 60);
            pb.Margin = new Padding(2, 2, 2, 2);
            FileStream stream = new FileStream(file, FileMode.Open);
            try
            {
                this.UI(() =>
                {
                    pb.BackgroundImage = Image.FromStream(stream);
                    pb.BackgroundImageLayout = ImageLayout.Zoom;
                    pb.Name = $"{objNo}";
                    pb.MouseClick += Pb_MouseClick;
                    pb.Paint += Pb_Paint;
                    pb.Tag = new RoiImagedp() { objNo = objNo, isSelect = true };
                    Control[] Cts = RoiDp.Controls.Find(pb.Name, false);
                    if (Cts.Count() > 0) RoiDp.Controls.Remove(Cts[0]);
                    RoiDp.Controls.Add(pb);
                });
            }
            finally
            {
                stream.Close();
            }
        }

        private void Pb_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                PictureBox pb = sender as PictureBox;
                RoiImagedp roi = (RoiImagedp)pb.Tag;
                e.Graphics.DrawString(roi.objNo.ToString(), new Font("맑은고딕", 17, FontStyle.Bold), new SolidBrush(roi.isSelect ? Color.Magenta : Color.Orange), 3, 32);
                //if(Inspections[Camname][BulbNo][StepNo][roi.objNo].Algorithm == Algorithms.BlobAnalyze)
                //{
                //    e.Graphics.DrawString("B", new Font("맑은고딕", 11, FontStyle.Bold), new SolidBrush(roi.isSelect ? Color.Magenta : Color.Orange), 40,40);
                //}
                //else
                //{
                //    e.Graphics.DrawString("C", new Font("맑은고딕", 11, FontStyle.Bold), new SolidBrush(roi.isSelect ? Color.Magenta : Color.Orange), 40, 40);
                //}
                
                if (roi.isSelect)
                    e.Graphics.DrawRectangle(new Pen(new SolidBrush(Color.Magenta), 3), new Rectangle(1, 1, 58, 58));
                else e.Graphics.DrawRectangle(new Pen(new SolidBrush(Color.Orange), 2), new Rectangle(1, 1, 58, 58));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void RoiImageSelectClear()
        {

            Parallel.For(0, RoiDp.Controls.Count, (x) => { ((RoiImagedp)RoiDp.Controls[x].Tag).isSelect = false; });
        }

        private void RoiImageFind(int objNo)
        {
            RoiImageSelectClear();
            Control[] Cts = RoiDp.Controls.Find($"{objNo}", false);
            if (Cts.Count() > 0) ((RoiImagedp)Cts[0].Tag).isSelect = true;
            RoiDp.Refresh();
        }

        private void Pb_MouseClick(object sender, MouseEventArgs e)
        {
            //Roi 이미지 클릭 이벤트
            try
            {

                PictureBox pb = sender as PictureBox;
                RoiImagedp roi = (RoiImagedp)pb.Tag;
                roi.isSelect = true;
                pb.Tag = roi;
                tracker.SelectedRoi = tracker.GetRoi(roi.objNo);
                this.UI(() =>
                {
                    pbSetCAM.Refresh();
                });
                RoiDp.Refresh();
            }
            catch (Exception ex)
            {

            }
        }

        private void PbSetCAM_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                System.Drawing.Point pt = e.Location;
                tracker.eMouseUp(pt);
                this.UI(() =>
                {
                    pbSetCAM.Refresh();
                });
            }
            catch (Exception ex)
            {

            }
        }

        System.Drawing.Point GlobalMousePoint = new System.Drawing.Point();
        private void PbSetCAM_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                System.Drawing.Point pt = e.Location;
                GlobalMousePoint = e.Location;
                tracker.eMouseMove(sender, pt);
                this.UI(() =>
                {
                    pbSetCAM.Refresh();
                });
            }
            catch (Exception ex)
            {

            }
        }

        private void PbSetCAM_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                System.Drawing.Point pt = e.Location;
                tracker.eMouseDown(pt);
            }
            catch (Exception ex)
            {

            }
        }

        private void PbSetCAM_Paint(object sender, PaintEventArgs e)
        {
            //TODO : 세팅폼 화면에 그리기
            try
            {
                using (BufferedGraphics DBGfx = BufferedGraphicsManager.Current.Allocate(e.Graphics, pbSetCAM.ClientRectangle))
                {
                    if (SrcImg != null)
                    {
                        Image img = BitmapConverter.ToBitmap(SrcImg);
                        if (Draw != null)
                        {
                            Image imgd = BitmapConverter.ToBitmap(Draw);
                            var gfx = Graphics.FromImage(img);

                            if (CurrentRoi.Angle != 0)
                            {
                                gfx.DrawImage(imgd, CurrentRoi.Bounds);
                            }
                            else
                            {
                                gfx.DrawImage(imgd, CurrentRoi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size));
                            }
                            Draw.Dispose();
                            Draw = null;
                        }
                        DBGfx.Graphics.DrawImage(img, pbSetCAM.ClientRectangle);
                        System.Drawing.Point pt = GlobalMousePoint.ConvertClientPoint(new System.Drawing.Size(SrcImg.Cols, SrcImg.Rows), new System.Drawing.Size(800, 600));
                        if (SrcImg != null && SrcImg.Cols > pt.X && SrcImg.Rows > pt.Y)
                        {
                            var value = SrcImg.At<Vec3b>(pt.Y, pt.X);
                            tracker.PixelValue = $"{value.Item0},{value.Item1},{value.Item2}";
                        }
                    }

                    tracker.Draw(DBGfx.Graphics);
                    DBGfx.Render();
                    if (tracker.MStart)
                        tracker.MStart = false;
                }
            }
            catch (Exception ex)
            {

            }
        }
        bool Flag = false;
        private void BtGrab_Click(object sender, EventArgs e)
        {
#if !TEST
            cModel.ModelList[SelectParts].CAM[CamNo].Shutter = (int)nuExposureTime.Value;
            cModel.ModelList[SelectParts].CAM[CamNo].CamAngle = (int)nuAngle.Value;
            cModel.Save(SelectParts);


            MAIN.CAM[CamNo].ExposureTime((int)nuExposureTime.Value);
            MAIN.CAM[CamNo].GRAB();
#else
            //if (CAM[0].RunCAM())
            //{

            //    MAIN.CAM[0].ExposureTime((int)nuExposureTime.Value);
            //    MAIN.CAM[0].GRAB();
            //}
            //else
            //{
            //    Mat M = Mat.Zeros(new OpenCvSharp.Size(RRCamHeight, RRCamWidth), MatType.CV_8UC3);

            //    GrabEnd("CAM1", M);
            //}
            Draw = null;
            OpenFileDialog OF = new OpenFileDialog();
            OF.ShowDialog();
            if (OF.FileName != "")
            {
                Mat M = new Mat(OF.FileName);
                GrabEnd("1", M);
            }
#endif

        }

        private void btAddRoi_Click(object sender, EventArgs e)
        {
            List<int> Keys = new List<int>();
            int NowCamCount = cModel.ModelList[SelectParts].CAM.Count;
            if (NowCamCount < MAIN.CamCount)
                for (int i = 0; i < MAIN.CamCount - NowCamCount; i++)
                {
                    cModel.ModelList[SelectParts].CAM.Add(new CamModel());
                }
            List<cInspection> Inspections = cModel.ModelList[SelectParts].CAM[CamNo].Inspections;
            for (int i = 1; i <= Inspections.Count + 1; i++) Keys.Add(i);
            List<int> PrevKeys = Inspections.Select(x => x.ObjNo).ToList();
            int objNo = Keys.Except(PrevKeys).Min();
            Inspections.Add(new cInspection(objNo, new cRoi(), CamNo));
            cModel.Save(SelectParts);
            Tracker_vLocationchanged();
            RefreshRoiData();
            RefreshRoiImages();
        }

        private void btDelRoi_Click(object sender, EventArgs e)
        {
            int objNo = CurrentRoi.ObjNo;
            var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Where(x => x.ObjNo == objNo).FirstOrDefault();
            if (inspect != null)
            {
                string DelPath = $@"{MAIN.ModelFolderPath}\Models\{SelectParts}\{CamNo}\{inspect.ObjNo}.bmp";
                if (File.Exists(DelPath)) File.Delete(DelPath);
                cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Remove(inspect);
                cModel.Save(SelectParts);

                RefreshRoiData();
                RefreshRoiImages();
            }
        }

        public void ModelChanged(string PartNo, string AlC)
        {
            cModel.LoadModel();
            this.UI(() =>
            {
                cbPartsList.Items.Clear();
                DataTable DT = SQL.GETModelParts(PartNo, AlC);
                if (DT == null || DT.Rows.Count == 0) return;
                for (int i = 0; i < DT.Rows.Count; i++)
                {
                    DataRow row = DT.Rows[i];
                    cbPartsList.Items.Add(row[0].ToString());
                }
                if (cbPartsList.Items.Count > 0)
                {
                    cbPartsList.SelectedIndex = 0;
                    SelectParts = cbPartsList.Text;
                }
                if (cModel.ModelList[SelectParts].CAM.Count < 1)
                {
                    cModel.ModelList[SelectParts].CAM.Add(new CamModel());
                }
                var S = cModel.ModelList[SelectParts].CAM[CamNo];
                nuExposureTime.Value = S.Shutter;
                nuAngle.Value = S.CamAngle;
            });
            RefreshRoiData();
            RefreshRoiImages();
        }

        private void NuAngle_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void NuExposureTime_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void RbBulb1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RadioButton rb = sender as RadioButton;
                if (!rb.Checked) return;
                BulbNo = rb.Name.Substring(rb.Name.Length - 1).ToInt();

                RefreshRoiData();
                //RefreshRoiImages();
  
            }
            catch (Exception ex)
            {

            }
        }

        //AutoResetEvent CamGrabWait = new AutoResetEvent(false);
        public void GrabEnd(string cam, Mat src)
        {
            //CamNo = cam.Substring(cam.Length - 1, 1).ToInt();
            //
            this.UI(() =>
            {
                if (NowForm != CurrentForm.Setting) return;
                
                float centerX = src.Width / 2;
                float centerY = src.Height / 2;
                Point2f center = new Point2f(centerX, centerY);
                Mat RotMat = new Mat();
                RotMat = Cv2.GetRotationMatrix2D(center, nuAngle.Value.ToDouble(), 1);
                //Mat RotMat = Cv2.GetRotationMatrix2D(center, CAMs[BulbNo][CamNo][StepNo].Item2, 1);
                Mat RotImg = src.WarpAffine(RotMat, src.Size());
                //SrcImg = src.Flip(FlipMode.X).Clone();
                SrcImg = RotImg.Clone();
                if (isSaveImage)
                    SrcImg.SaveImage($@"{Application.StartupPath}\{DateTime.Now.ToString("yyMMddHHmmss")}.jpg");

                tracker.imageSizeX = SrcImg.Width;
                tracker.imageSizeY = SrcImg.Height;
                tracker.ImageSize = new System.Drawing.Size(SrcImg.Width, SrcImg.Height);
                //CamGrabWait.Set();
                //RefreshRoiData();
                pbSetCAM.Refresh();
            });
        }

        private void BtContinue_Click(object sender, EventArgs e)
        {
            CAM[CamNo].Continue();
            MAIN.Continue = true;
            BtGrab.Enabled = false;
            btContinue.Enabled = false;
        }

        private void BtStop_Click(object sender, EventArgs e)
        {
            MAIN.Continue = false;
            BtGrab.Enabled = true;
            btContinue.Enabled = true;
            CAM[CamNo].Stop();
           
        }

        private void GLabel3_Click(object sender, EventArgs e)
        {
            
        }

        private void COPYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            C_Camname = Camname;
            C_CamNo = CamNo;
            C_BulbNo = BulbNo;
            C_StepNo = StepNo;
            C_objno = CurrentRoi.ObjNo;
        }

        private void PASTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }
      

        private void CbCAM_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (!rb.Checked) return;
            cModel.LoadModel();
            
            BtStop_Click(null, null);
            if (rb.Text == $"CAM{CamNo + 1}")
            {
                RefreshRoiData();
                RefreshRoiImages();
                return;
            }
           
            var CN = rb.Text.Split('M');
            Console.WriteLine(CN[1]);
            CamNo = CN[1].ToInt() - 1;

            if (!cModel.ModelList.ContainsKey(SelectParts))
            {
                cModel.ModelList.Add(SelectParts, new ModelInfo());
            }
            if (cModel.ModelList[SelectParts].CAM.Count <= CamNo) cModel.ModelList[SelectParts].CAM.Add(new CamModel());
            //var S = cModel.ModelList[SelectParts].CAM[CamNo].Step[StepNo];
            //Console.WriteLine($"Parts => {SelectParts} CamNo => {CamNo}");
            //nuExposureTime.Value = S.Shutter;
            //nuAngle.Value = S.CamAngle;
            //Console.WriteLine($"S => {S.Shutter},{S.CamAngle}");

            nuExposureTime.Value = cModel.ModelList[SelectParts].CAM[CamNo].Shutter == 0 ? 1 : cModel.ModelList[SelectParts].CAM[CamNo].Shutter;
            nuAngle.Value = cModel.ModelList[SelectParts].CAM[CamNo].CamAngle;

            RefreshRoiData();
            RefreshRoiImages();
            //if(CamNo != 0)
            //{
            //    Flag = false;
            //    MAIN.CAM[CamNo].StopCAM();
            //}
            BtGrab_Click(null, null);
        }

        string Camname = "";
        private int BulbNo = 1;
        private int StepNo = 0;
        private int DstPoint = -1;
        private int CamNo = 0;
        private int StepNp = 1;

        string C_Camname = "";
        private int C_BulbNo = 1;
        private int C_StepNo = 1;
        private int C_CamNo = 1;
        int C_objno = -1;

        private void CkImageSave_CheckedChanged(object sender, EventArgs e)
        {
            MAIN.isSaveImage = ckImageSave.Checked;
        }

        private void rbRearCam_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void rbLhCam_CheckedChanged(object sender, EventArgs e)
        {
         
        }

        public class RoiImagedp
        {
            public int objNo = 1;
            public bool isSelect = false;
        }

        private void rbStep1_CheckedChanged(object sender, EventArgs e)
        {
            
               
        
        }

        private void RefreshRoiData()
        {
            if (tracker == null) return;
            else tracker.ClearRois();
            if (!cModel.ModelList.ContainsKey(SelectParts))
            {
                cModel.ModelList.Add(SelectParts, new ModelInfo());
            }
            if (cModel.ModelList[SelectParts] == null) cModel.ModelList[SelectParts].CAM.Add(new CamModel());
            if (cModel.ModelList[SelectParts].CAM.Count < 0) cModel.ModelList[SelectParts].CAM.Add(new CamModel());
           
            var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections;
            foreach (var i in inspect)
            {
                i.Roi.Judge = 0;
            }
            if (inspect.Count() > 0)
            {
                tracker.AddRangeRois(inspect.Select(x => x.Roi).ToList());
            }
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SelectParts = cbPartsList.Text;
            if (SrcImg == null) return;
            if (CurrentRoi == null) return;
            int objNo = CurrentRoi.ObjNo;
            if (objNo < 1) return;
            if (cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Where(x => x.ObjNo == objNo).Count() > 0)
            {
                Draw = null;
                var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Where(x => x.ObjNo == objNo).FirstOrDefault();
                inspect.Algorithm = (Algorithms)Enum.Parse(typeof(Algorithms), cTab1.SelectedTab.Tag.ToString());

                switch (inspect.Algorithm)
                {
                    case Algorithms.BlobAnalyze:
                        {
                            //inspect.B_Connectivity = (PixelConnectivity)Enum.Parse(typeof(PixelConnectivity), cbConnectivity.Text);
                            inspect.B_BlobfilterMin = tbFilterMin.Number;
                            inspect.B_BlobfilterMax = tbFilterMax.Number;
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
                            inspect.CL_OutRange = ckBOutRange.Checked;
                            inspect.B_Base_Point = new System.Drawing.Point(nb_Bl_BaseLocX.Number, nb_Bl_BaseLocY.Number);
                            inspect.B_Open = tbB_Open.Number;
                            inspect.B_Close = tbB_Close.Number;
                            Rectangle irect = inspect.Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
                            RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), inspect.Roi.Angle);
                            if (inspect.Roi.Angle != 0)
                            {
                                irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                                inspect.Roi.Bounds = irect;
                            }

                            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                            Mat mask = null;
                            if (inspect.Roi.Angle != 0 || inspect.Roi.Type == Roi_Type.ELLIPSE)
                            {
                                string path = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\";
                                if (!File.Exists($@"{path}{inspect.Roi.ObjNo}_mask.bmp")) return;
                                mask = new Mat($@"{path}{inspect.Roi.ObjNo}_mask.bmp");
                            }
                            var result = roi.BlobAnalyze(inspect, new Result(), roi.Clone(), mask);
                            lbTotalPixel.Text = $"{result.PixelCount}";
                            lbTotalCount.Text = $"{result.Totalblobs}";
                            lb_Bl_LocationPt.Text = $"({result.BlLocation.X},{result.BlLocation.Y})";

                            gpJudge.BeginColor = result.TotalJudge ? Color.Green : Color.Maroon;
                            gpJudge.EndColor = result.TotalJudge ? Color.LimeGreen : Color.Red;
                            gpJudge.TEXT = result.TotalJudge ? "OK" : "NG";
                            Draw = result.DrawResult;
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
                            Rectangle irect = inspect.Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
                            RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), inspect.Roi.Angle);
                            if (inspect.Roi.Angle != 0)
                            {
                                irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                                inspect.Roi.Bounds = irect;
                            }
                            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                            Mat mask = null;
                            if (inspect.Roi.Angle != 0 || inspect.Roi.Type == Roi_Type.ELLIPSE)
                            {
                                string path = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\";
                                if (!File.Exists($@"{path}{inspect.Roi.ObjNo}_mask.bmp")) return;
                                mask = new Mat($@"{path}{inspect.Roi.ObjNo}_mask.bmp");
                            }
                            var result = roi.ColorDetect(inspect, new Result(), roi.Clone(), mask);
                            lbColorValue.BackColor = Color.FromArgb(result.ColorDrRGB.Item1, result.ColorDrRGB.Item2, result.ColorDrRGB.Item3);
                            lbRValue.Text = $"{result.ColorRGB.Item1}";
                            lbGValue.Text = $"{result.ColorRGB.Item2}";
                            lbBValue.Text = $"{result.ColorRGB.Item3}";
                            lbExtractCount.Text = $"{result.ColorExtractCount}";
                            gpJudge.BeginColor = result.TotalJudge ? Color.Green : Color.Maroon;
                            gpJudge.EndColor = result.TotalJudge ? Color.LimeGreen : Color.Red;
                            gpJudge.TEXT = result.TotalJudge ? "OK" : "NG";
                            Draw = result.DrawResult;
                            break;
                        }

                    case Algorithms.PatternMatching:
                        {
                            if (inspect.Roi.Angle != 0) MessageBox.Show("영역 회전이 지원 되지 않습니다. \n This algorithm can't use rotate region");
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

                            //if (inspect.Roi.Width > 1023 || inspect.Roi.Height > 1023) { MessageBox.Show("영역의 크기는 1023픽셀을 초과 할 수 없습니다.\n Please. Set region less then 1023px"); return; }
                            Rectangle irect = inspect.Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
                            RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), inspect.Roi.Angle);
                            if (inspect.Roi.Angle != 0)
                            {
                                irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                                inspect.Roi.Bounds = irect;
                            }
                            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                            Mat mask = null;
                            if (inspect.Roi.Angle != 0 || inspect.Roi.Type == Roi_Type.ELLIPSE)
                            {
                                string path = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\";
                                if (!File.Exists($@"{path}{inspect.Roi.ObjNo}_mask.bmp")) return;
                                mask = new Mat($@"{path}{inspect.Roi.ObjNo}_mask.bmp");
                            }
                            inspect.Path = CurrentRoi.RoiPath;
                            //Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                            var result = roi.PatternMatching(inspect, new Result(), roi.Clone());
                            lbRT_SIZE.Text = $"{result.Length_Ret}";
                            lbPTTotalcount.Text = $"{result.PixelCount}";
                            gpJudge.BeginColor = result.TotalJudge ? Color.Green : Color.Maroon;
                            gpJudge.EndColor = result.TotalJudge ? Color.LimeGreen : Color.Red;
                            gpJudge.TEXT = result.TotalJudge ? "OK" : "NG";
                            Draw = result.DrawResult;
                            ptSubImage.BackgroundImageLayout = ImageLayout.Stretch;
                            if (result.BlStats != null)
                            {
                                ptSubImage.BackgroundImage = result.BlStats.ToBitmap();
                            }
                            break;
                        }

                    case Algorithms.AI:
                        {
                            inspect.AIPartsType = cb_AI_PartsType.Text;
                            inspect.Min = nb_AI_Score_Min.Number;
                            inspect.Max = nb_AI_Score_Max.Number;
                            Rectangle irect = inspect.Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
                            RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), inspect.Roi.Angle);
                            if (inspect.Roi.Angle != 0)
                            {
                                irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                                inspect.Roi.Bounds = irect;
                            }
                            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                            Mat mask = null;
                            if (inspect.Roi.Angle != 0 || inspect.Roi.Type == Roi_Type.ELLIPSE)
                            {
                                string path = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\";
                                if (!File.Exists($@"{path}{inspect.Roi.ObjNo}_mask.bmp")) return;
                                mask = new Mat($@"{path}{inspect.Roi.ObjNo}_mask.bmp");
                            }
                            inspect.Path = CurrentRoi.RoiPath;
                            var result = roi.AI(inspect, new Result());
                            lb_AI_Result_Score.Text = $"{result.Score:0.00}%";
                            gpJudge.BeginColor = result.TotalJudge ? Color.Green : Color.Maroon;
                            gpJudge.EndColor = result.TotalJudge ? Color.LimeGreen : Color.Red;
                            gpJudge.TEXT = result.TotalJudge ? "OK" : "NG";
                        }
                        break;

                    case Algorithms.Measure:
                        {
                            lxBlobs.Items.Clear();
                            inspect.CL_ThesholdL = nb_Ms_Threshold_L.Number;
                            inspect.BrReverse = ckisReverse.Checked;
                            inspect.B_BlobfilterMin = nb_Ms_Min_Area.Number;
                            inspect.B_BlobfilterMax = nb_Ms_Max_Area.Number;
                            inspect.pxResolution = nbPxResolution.Double;
                            inspect.Direction = rb_Ms_LR.Checked ? 0 : 1;
                            inspect.Ms_Length_Min = nb_Ms_Length_Min.Double;
                            inspect.Ms_Length_Max = nb_Ms_Length_Max.Double;
                            inspect.Ms_Length_Min_Use = ck_Ms_Length_Min_Use.Checked;
                            inspect.Ms_Length_Max_Use = ck_Ms_Length_Max_Use.Checked;
                            //inspect.isSequence = ckMasterSave.Checked;
                            Rectangle irect = inspect.Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
                            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                            var result = roi.Measure(inspect, new Result(), roi.Clone());

                            for (int i = 0; i < result.BlobList.Count; i++)
                            {
                                lxBlobs.Items.Add($"[{i + 1}]-{result.BlobList[i]}");
                            }
                            lb_Ms_Length.Text = $"{result.Ms_Length:0.00}";
                            if(ckMasterSave.Checked)
                            {
                                inspect.DetectRange = result.Ms_Length;
                            }
                            ckMasterSave.Checked = false;
                            gpJudge.BeginColor = result.TotalJudge ? Color.Green : Color.Maroon;
                            gpJudge.EndColor = result.TotalJudge ? Color.LimeGreen : Color.Red;
                            gpJudge.TEXT = result.TotalJudge ? "OK" : "NG";
                            Draw = result.DrawResult;
                            break;
                        }
                        
                }
            }
            cModel.Save(SelectParts);
            //btRoiSave_Click(null, null);
            this.UI(() =>
            {
                pbSetCAM.Refresh();
            });
        }

        private void btRoiSave_Click(object sender, EventArgs e)
        {
            //TODO : 검사 저장 버튼 분리 
        
        }

        private void btnCOPY_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button3.Text == "LIGHT ON")
            {
                PLC.M[8010] = true;
                //cMKPLC.SetWriteAdd("M0652", 1);
                button3.Text = "LIGHT OFF";
            }
            else if (button3.Text == "LIGHT OFF")
            {
                PLC.M[8010] = false;
                //cMKPLC.SetWriteAdd("M0652", 0);
                button3.Text = "LIGHT ON";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
         
        }

        List<Result> Results = new List<Result>();
        List<cRoi> MRoi = new List<cRoi>();
        private void btnstart_Click(object sender, EventArgs e)
        {
            if (SrcImg == null) return;
            if (SelectedALC == "") return;
            if (cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Count() < 1) return;

            tracker.MStart = true;
            Results.Clear();
            MRoi.Clear();
            var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections;
            fpSpread1.ActiveSheet.Rows.Count = inspect.Count;
            for (int i = 0; i < inspect.Count; i++)
            {
                Rectangle irect = inspect[i].Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), new System.Drawing.Size(1024, 768));
                RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), inspect[i].Roi.Angle);
                if (inspect[i].Roi.Angle != 0)
                {
                    irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                    inspect[i].Roi.Bounds = irect;
                }

                Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                Mat mask = null;
                if (inspect[i].Roi.Angle != 0 || inspect[i].Roi.Type == Roi_Type.ELLIPSE)
                {
                    string path = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\";
                    if (!File.Exists($@"{path}{inspect[i].Roi.ObjNo}_mask.bmp")) return;
                    mask = new Mat($@"{path}{inspect[i].Roi.ObjNo}_mask.bmp");
                }
                //소스에서 ROI 추출
                

                //알고리듬에 맞춰서 검사.
                Result result = new Result();
                result.ObjecNo = inspect[i].ObjNo;
                switch (inspect[i].Algorithm)
                {
                    case Algorithms.BlobAnalyze:
                        {
                            result = roi.BlobAnalyze(inspect[i], new Result(), roi.Clone(),mask);
                        }
                        break;
                    case Algorithms.ColorDetect:
                        {
                            result = roi.ColorDetect(inspect[i], new Result(), roi.Clone(),mask);
                        }
                        break;
                    case Algorithms.PatternMatching:
                        {
                            result = roi.PatternMatching(inspect[i], new Result(), roi.Clone(), mask);
                        }
                        break;
                    case Algorithms.AI:
                        {
                            result = roi.AI(inspect[i], new Result());
                        }
                        break;
                    case Algorithms.Measure:
                        {
                            result = roi.Measure(inspect[i], new Result(), roi.Clone());
                        }
                        break;
                }
                Results.Add(result);
                inspect[i].Roi.Judge = result.TotalJudge ? 1 : 2;
                MRoi.Add(inspect[i].Roi);
            }

            if (Results.Count > 0)
            {
                //tracker.ClearRois();
                tracker.AddRangeRois(MRoi);

                for (int i = 0; i < Results.Count; i++)
                {
                    fpSpread1.ActiveSheet.Cells[i, 0].Text = $"{inspect[i].ObjNo}";
                    if (Results[i].algorithm == Algorithms.BlobAnalyze)
                    {
                        if (inspect[i].B_TotalPixelMinUse && inspect[i].B_TotalPixelMinUse && inspect[i].B_TotalBlobCountMinUse && inspect[i].B_TotalBlobCountMaxUse)
                        {
                            fpSpread1.ActiveSheet.Cells[i, 1].Text = "BlobAnalyze";
                            fpSpread1.ActiveSheet.Cells[i, 2].Text = $"{inspect[i].Min}/{inspect[i].B_MIN}";
                            fpSpread1.ActiveSheet.Cells[i, 3].Text = $"{Results[i].PixelCount}/{Results[i].Totalblobs}";
                            fpSpread1.ActiveSheet.Cells[i, 4].Text = $"{inspect[i].Max}/{inspect[i].B_MAX}";
                        }
                        else if (inspect[i].B_TotalPixelMinUse && inspect[i].B_TotalPixelMinUse && !inspect[i].B_TotalBlobCountMinUse && !inspect[i].B_TotalBlobCountMaxUse)
                        {
                            fpSpread1.ActiveSheet.Cells[i, 1].Text = "BlobAnalyze/PIXEL";
                            fpSpread1.ActiveSheet.Cells[i, 2].Text = $"{inspect[i].Min}";
                            fpSpread1.ActiveSheet.Cells[i, 3].Text = $"{Results[i].PixelCount}";
                            fpSpread1.ActiveSheet.Cells[i, 4].Text = $"{inspect[i].Max}";
                        }
                        else if (!inspect[i].B_TotalPixelMinUse && !inspect[i].B_TotalPixelMinUse && inspect[i].B_TotalBlobCountMinUse && inspect[i].B_TotalBlobCountMaxUse)
                        {
                            fpSpread1.ActiveSheet.Cells[i, 1].Text = "BlobAnalyze/BLOBS";
                            fpSpread1.ActiveSheet.Cells[i, 2].Text = $"{inspect[i].B_MIN}";
                            fpSpread1.ActiveSheet.Cells[i, 3].Text = $"{Results[i].Totalblobs}";
                            fpSpread1.ActiveSheet.Cells[i, 4].Text = $"{inspect[i].B_MAX}";
                        }
                    }
                    else if (Results[i].algorithm == Algorithms.ColorDetect)
                    {
                        fpSpread1.ActiveSheet.Cells[i, 1].Text = "ColorDetect";
                        fpSpread1.ActiveSheet.Cells[i, 2].Text = $"{inspect[i].cl1Min}/{inspect[i].cl2Min}/{inspect[i].cl3Min}";
                        fpSpread1.ActiveSheet.Cells[i, 3].Text = $"{Results[i].ColorRGB.Item1}/{Results[i].ColorRGB.Item2}/{Results[i].ColorRGB.Item3}";
                        fpSpread1.ActiveSheet.Cells[i, 4].Text = $"{inspect[i].cl1Max}/{inspect[i].cl2Max}/{inspect[i].cl3Max}";
                    }
                    else if (Results[i].algorithm == Algorithms.PatternMatching)
                    {
                        fpSpread1.ActiveSheet.Cells[i, 1].Text = "PatternMaching";
                        fpSpread1.ActiveSheet.Cells[i, 2].Text = $"{inspect[i].Length_MIN}";
                        fpSpread1.ActiveSheet.Cells[i, 3].Text = $"{Results[i].Length_Ret}";
                        fpSpread1.ActiveSheet.Cells[i, 4].Text = $"{inspect[i].Length_MAX}";
                    }
                    else if (Results[i].algorithm == Algorithms.AI)
                    {
                        fpSpread1.ActiveSheet.Cells[i, 1].Text = "AI";
                        fpSpread1.ActiveSheet.Cells[i, 2].Text = $"{inspect[i].Min}";
                        fpSpread1.ActiveSheet.Cells[i, 3].Text = $"{Results[i].Score:0.00}";
                        fpSpread1.ActiveSheet.Cells[i, 4].Text = $"{inspect[i].Max}";
                    }
                    //else if(Results[i].algorithm == Algorithms.LENGTH)
                    //{
                    //    fpSpread1.ActiveSheet.Cells[i, 1].Text = "LENGTH";
                    //    fpSpread1.ActiveSheet.Cells[i, 2].Text = $"{inspect[i].Length_MIN}";
                    //    fpSpread1.ActiveSheet.Cells[i, 3].Text = $"{Results[i].Length_Ret}";
                    //    fpSpread1.ActiveSheet.Cells[i, 4].Text = $"{inspect[i].Length_MAX}";
                    //}
                    fpSpread1.ActiveSheet.Cells[i, 5].Text = $"{(Results[i].TotalJudge ? "OK" : "NG")}";
                    fpSpread1.ActiveSheet.Cells[i, 5].ForeColor = Results[i].TotalJudge ? Color.Blue : Color.Red;
                    fpSpread1.ActiveSheet.Rows[i].BackColor = Results[i].TotalJudge ? Color.White : Color.LightPink;
                }
            }
            this.UI(() =>
            {
                pbSetCAM.Refresh();
            });
        }

        public void fpreadSet()
        {
            fpSpread1.fpSpreadSet(6, new string[] { "ROI_NO", "Algorithm", "MIN", "DATA", "MAX","Judge" });
            fpSpread1.GetPreferredWidth1(6, 25,120);
            fpSpread1.ResumeLayout();
        }

        private void fmSetting_Load(object sender, EventArgs e)
        {

        }

        private void btnOffsetOK_Click(object sender, EventArgs e)
        {
            
        }

        private void tboffset_ValueChanged(object sender, EventArgs e)
        {
            txOffset.Text = tboffset.Value.ToString();
        }

        private void btnOffsetSave_Click(object sender, EventArgs e)
        {
           
        }
        
        //자동 이미지 저장용 사용해야함.....
        private void SetResultImage(Mat ResultImg,int objNo)
        {
         
        }

        private void cbPartsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectParts = cbPartsList.Text;
            StepNo = 0;
            //rbStep1.Checked = true;
            rbCam1.Checked = false;
            rbCam2.Checked = false;
            rbCam3.Checked = false;
            rbCam4.Checked = false;
            rbCam5.Checked = false;
            rbCam6.Checked = false;
            rbCam7.Checked = false;
            rbCam8.Checked = false;
            rbCam9.Checked = false;
            rbCam10.Checked = false;
            rbCam1.Checked = true;
            string path = $@"{MAIN.ModelFolderPath}\Models\{SelectParts}\inspect.xml";
            if (!File.Exists(path))
            {
                cModel.AddModel(SelectParts);
            }
            else
            {
                cModel.LoadModel(SelectParts, true);
            }
            //CamNo = 1;
           
            //CamNo = 1;
            RefreshRoiData();
            RefreshRoiImages();
        }

        private void cbColorSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            lb_txt_Value_R.Text = $"{(cbColorSystem.Text == "RGB" ? "R" : "H")}";
            lb_txt_Value_G.Text = $"{(cbColorSystem.Text == "RGB" ? "G" : "L")}";
            lb_txt_Value_B.Text = $"{(cbColorSystem.Text == "RGB" ? "B" : "S")}";
            lb_Txt_RMin.Text = $"{(cbColorSystem.Text == "RGB" ? "R Min(0~255)" : "H Min(0~360)")}";
            lb_Txt_GMin.Text = $"{(cbColorSystem.Text == "RGB" ? "G Min(0~255)" : "L Min(0~255)")}";
            lb_Txt_BMin.Text = $"{(cbColorSystem.Text == "RGB" ? "B Min(0~255)" : "S Min(0~255)")}";
            lb_Txt_RMax.Text = $"{(cbColorSystem.Text == "RGB" ? "R Max(0~255)" : "H Max(0~360)")}";
            lb_Txt_GMax.Text = $"{(cbColorSystem.Text == "RGB" ? "G Max(0~255)" : "L Max(0~255)")}";
            lb_Txt_BMax.Text = $"{(cbColorSystem.Text == "RGB" ? "B Max(0~255)" : "S Max(0~255)")}";
            lbClRvalue.Text =  $"{(cbColorSystem.Text == "RGB" ? "Extrction R Value(0~255)" : "Extrction H Value(0~360)")}";
            tbExtractR.Max = cbColorSystem.Text == "RGB" ? 255 : 360;
            tbRMin.Max = cbColorSystem.Text == "RGB" ? 255 : 360;
            tbRMin.Min = 0;
            tbRMax.Max = cbColorSystem.Text == "RGB" ? 255 : 360;
            tbRMax.Min = 0;
            pictureBox1.Visible = !(cbColorSystem.Text == "RGB");
            //tbH.Maximum = cbColorSystem.Text == "RGB" ? 255 : 360;
        }

        private void fpSpread1_SelectionChanged(object sender, FarPoint.Win.Spread.SelectionChangedEventArgs e)
        {
            cRoi MRoi = new cRoi();

            int Mobjno = Convert.ToInt32(fpSpread1_Sheet1.GetText(e.Range.Row, 0));
            MRoi = cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Where(x => x.ObjNo == Mobjno).Select(y => y.Roi).FirstOrDefault();
           
            tracker.SelectedRoi = MRoi;
            this.UI(() =>
            {
                pbSetCAM.Refresh();
            });
            //pbSetCAM.Refresh();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (CurrentRoi == null) return;
            RadioButton rb = sender as RadioButton;
            if(rb.Checked)
            {
                if(rb.Text == "Rectangle")
                {
                    CurrentRoi.Type = Roi_Type.RECT;
                    RefreshRoiData();
                }else
                {
                    CurrentRoi.Type = Roi_Type.ELLIPSE;
                    CurrentRoi.Angle = 0;
                    RefreshRoiData();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SelectParts = cbPartsList.Text;
            if (SrcImg == null) return;
            
            int objNo = CurrentRoi.ObjNo;
            if (objNo < 1) return;
            if (cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Where(x => x.ObjNo == objNo).Count() > 0)
            {
                Draw = null;
                var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections.Where(x => x.ObjNo == objNo).FirstOrDefault();
                inspect.Algorithm = (Algorithms)Enum.Parse(typeof(Algorithms), "Location");

                switch (inspect.Algorithm)
                {
                    case Algorithms.LENGTH:
                        {
                           
                            Rectangle irect = inspect.Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
                            RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), inspect.Roi.Angle);
                            if (inspect.Roi.Angle != 0)
                            {
                                irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                                inspect.Roi.Bounds = irect;
                            }

                            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                            Mat mask = null;
                            if (inspect.Roi.Angle != 0 || inspect.Roi.Type == Roi_Type.ELLIPSE)
                            {
                                string path = $@"{Application.StartupPath}\Models\{SelectParts}\{CamNo}\";
                                if (!File.Exists($@"{path}{inspect.Roi.ObjNo}_mask.bmp")) return;
                                mask = new Mat($@"{path}{inspect.Roi.ObjNo}_mask.bmp");
                            }
                            var result = roi.Length(inspect, new Result(), roi.Clone(), mask);
                            lbTotalPixel.Text = $"{result.PixelCount}";
                            lbTotalCount.Text = $"{result.Totalblobs}";
                            lb_Bl_LocationPt.Text = $"({result.BlLocation.X},{result.BlLocation.Y})";

                            gpJudge.BeginColor = result.TotalJudge ? Color.Green : Color.Maroon;
                            gpJudge.EndColor = result.TotalJudge ? Color.LimeGreen : Color.Red;
                            gpJudge.TEXT = result.TotalJudge ? "OK" : "NG";
                            Draw = result.DrawResult;
                            break;
                        }
                }
            }
            cModel.Save(SelectParts);
            //btRoiSave_Click(null, null);
            this.UI(() =>
            {
                pbSetCAM.Refresh();
            });
        }

        //private void ckXorY_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (ckXorY.Checked)
        //        ckXorY.Text = "가로 방향 검출";
        //    else
        //        ckXorY.Text = "세로 방향 검출";
        //}

        private void tbH_Scroll(object sender, EventArgs e)
        {
            //tbExtractR.Text = tbH.Value.ToString();
            //pbSetCAM.Refresh();
            //button5_Click(null, null);
        }
        private void tbS_Scroll(object sender, EventArgs e)
        {
            //tbExtractG.Text = tbS.Value.ToString();
            //pbSetCAM.Refresh();
            //button5_Click(null, null);
        }

        private void tbL_Scroll(object sender, EventArgs e)
        {
            //tbExtractB.Text = tbL.Value.ToString();
            //pbSetCAM.Refresh();
            //button5_Click(null, null);
        }

        private void tbExtractR_TextChanged(object sender, EventArgs e)
        {
            //tbH.Value = tbExtractR.Text.ToInt();
            tbH_Scroll(null, null);
        }

        private void tbExtractG_TextChanged(object sender, EventArgs e)
        {
            //tbS.Value = tbExtractG.Text.ToInt();
            tbS_Scroll(null, null);
        }

        private void tbExtractB_TextChanged(object sender, EventArgs e)
        {
            //tbL.Value = tbExtractB.Text.ToInt();
            tbL_Scroll(null, null);
        }

        private void tbTh_MIN_Scroll(object sender, EventArgs e)
        {
            //tbB_Threshold.Text = tbTh_MIN.Value.ToString();
            //pbSetCAM.Refresh();
            //button5_Click(null, null);
        }

        private void tbTh_MAX_Scroll(object sender, EventArgs e)
        {
            //tbB_ThresholdHigh.Text = tbTh_MAX.Value.ToString();
            //pbSetCAM.Refresh();
            //button5_Click(null, null);
        }

        private void tbB_Threshold_TextChanged(object sender, EventArgs e)
        {
            //tbTh_MIN.Value = tbB_Threshold.Text.ToInt();
            tbTh_MIN_Scroll(null, null);
        }

        private void tbB_ThresholdHigh_TextChanged(object sender, EventArgs e)
        {
            //tbTh_MAX.Value = tbB_ThresholdHigh.Text.ToInt();
            tbTh_MAX_Scroll(null, null);
        }

        //private void tbSmooth_Scroll(object sender, EventArgs e)
        //{
        //    nbPtSmooth.Number = tbSmooth.Value;
        //    //pbSetCAM.Refresh();
        //    //button5_Click(null, null);
        //}

        //private void tbDetectArea_Scroll(object sender, EventArgs e)
        //{
        //    nbPtDetectArea.Number = tbDetectArea.Value;
        //    //pbSetCAM.Refresh();
        //    //button5_Click(null, null);
        //}

        //private void nbPtSmooth_TextChanged(object sender, EventArgs e)
        //{
        //    tbSmooth.Value = nbPtSmooth.Number;
        //    tbSmooth_Scroll(null, null);
        //}

        //private void nbPtDetectArea_TextChanged(object sender, EventArgs e)
        //{
        //    tbDetectArea.Value = nbPtDetectArea.Number;
        //    nbPtSmooth_TextChanged(null, null);
        //}

        private void button5_Click_1(object sender, EventArgs e)
        {
            tbExtractR.Text = lbRValue.Text;
            tbExtractG.Text = lbGValue.Text;
            tbExtractB.Text = lbBValue.Text;
        }

        private void CbStep_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            var CN = rb.Text.Split('P');
            StepNo = CN[1].ToInt() -1;

            if (!cModel.ModelList.ContainsKey(SelectParts)) return;
            if (cModel.ModelList[SelectParts].CAM.Count <= StepNo) cModel.ModelList[SelectParts].CAM.Add(new CamModel());

            var S = cModel.ModelList[SelectParts].CAM[CamNo];
            Console.WriteLine($"Parts => {SelectParts} CamNo => {CamNo}");
            nuExposureTime.Value = S.Shutter;
            nuAngle.Value = S.CamAngle;
            Console.WriteLine($"S => {S.Shutter},{S.CamAngle}");

            StepRefreshRoiData();
            StepRefreshRoiImages();

            pbSetCAM.Refresh();
        }

        private void StepRefreshRoiData()
        {
            if (tracker == null) return;
            else tracker.ClearRois();
            //if (!cModel.ModelList.ContainsKey(SelectParts))
            //{
            //    cModel.ModelList.Add(SelectParts, new ModelInfo());
            //}
            //if (cModel.ModelList[SelectParts] == null) cModel.ModelList[SelectParts].CAM.Add(new CamModel());
            //if (cModel.ModelList[SelectParts].CAM.Count < 0) cModel.ModelList[SelectParts].CAM.Add(new CamModel());
            var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections;
            foreach (var i in inspect)
            {
                i.Roi.Judge = 0;
            }
            if (inspect.Count() > 0)
            {
                tracker.AddRangeRois(inspect.Select(x => x.Roi).ToList());
            }

        }

        private void StepRefreshRoiImages()
        {
            RoiDp.Controls.Clear();
            try
            {
                var inspect = cModel.ModelList[SelectParts].CAM[CamNo].Inspections;
                if (inspect.Count() > 0)
                {
                    List<cRoi> rois = inspect.Select(x => x.Roi).ToList();

                    foreach (var r in rois)
                    {
                        SetRoiImages(r.RoiPath, r.ObjNo);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"STEP Change => {e.Message} pdSetCAM Refresh Prev");
            }
            this.UI(() =>
            {
                pbSetCAM.Refresh();
            });

        }

        private void button9_Click(object sender, EventArgs e)
        {
            string itemfilename = TrainPath + $@"\{cb_AI_PartsType.Text}\{DateTime.Now:yyyyMMddHHmmssfff}.jpg";
            Rectangle irect = CurrentRoi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), pbSetCAM.Size);
            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
            roi.SaveImage(itemfilename);
            RefreshAiImages();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string itemfilename = TrainPath + $@"\{cb_AI_PartsType.Text}\{SelectedTrainImageName}";
            if (File.Exists(itemfilename)) File.Delete(itemfilename);
            RefreshAiImages();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string itempath = TrainPath + $@"\{tbLabel.Text}";

            if (Directory.Exists(itempath)) return;
            Directory.CreateDirectory(itempath);

            cb_AI_PartsType.Items.Clear();
            var dirs = Directory.GetDirectories(TrainPath);
            foreach (string d in dirs)
            {
                // if (d.Contains("BAD")) continue;
                var dd = d.Split('\\');
                cb_AI_PartsType.Items.Add(dd[dd.Length - 1]);
            }
        }

        private void cb_AI_PartsType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAiImages();
        }
        private void RefreshAiImages()
        {
            flpAiImages.Controls.Clear();
            GC.Collect();
            string itempath = TrainPath + $@"\{cb_AI_PartsType.Text}";
            DirectoryInfo dinfo = new DirectoryInfo(itempath);
            foreach (var file in dinfo.GetFiles())
            {
                PictureBox pb = new PictureBox();
                pb.Size = new System.Drawing.Size(60, 60);
                pb.Margin = new Padding(2, 2, 2, 2);
                using (FileStream stream = new FileStream(file.FullName, FileMode.Open))
                {
                    try
                    {
                        pb.BackgroundImage = Image.FromStream(stream);
                        pb.BackgroundImageLayout = ImageLayout.Zoom;
                        pb.Name = $"{file.Name}";
                        pb.MouseClick += Pb_MouseClick1;
                        pb.Paint += Pb_Paint1;
                        pb.Tag = false;
                        flpAiImages.Controls.Add(pb);
                    }
                    catch
                    {

                    }
                }
            }
        }
        string SelectedTrainImageName = "";
        private void Pb_Paint1(object sender, PaintEventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            if (pb.Tag.ToBOOL())
            {
                e.Graphics.DrawRectangle(new Pen(new SolidBrush(Color.Magenta), 3), new Rectangle(1, 1, 58, 58));
            }
            else
            {
                e.Graphics.DrawRectangle(new Pen(new SolidBrush(Color.White), 1), new Rectangle(0, 0, 60, 60));
            }
        }

        private void Pb_MouseClick1(object sender, MouseEventArgs e)
        {
            Parallel.For(0, flpAiImages.Controls.Count, (x) => { flpAiImages.Controls[x].Tag = false; });
            SelectedTrainImageName = ((PictureBox)sender).Name;
            ((PictureBox)sender).Tag = true;
            flpAiImages.Refresh();
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            //FolderBrowserDialog fbd = new FolderBrowserDialog();
            //if(fbd.ShowDialog() == DialogResult.OK)
            //{
            //var trainmodel = context.Model.Load(MLModel1.MLNetModelPath, out modelSchema);
            //LinearRegressionModelParameters originalModelParameters = ((ISingleFeaturePredictionTransformer<object>)trainmodel).Model as LinearRegressionModelParameters;
            var dataview = MLModel1.LoadImageFromFolder(MLModel1.mlContext, TrainPath);
            bool istrain = true;
            Task.Run(() =>
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                while (istrain)
                {
                    Application.DoEvents();
                    Thread.Sleep(1);
                    if (stopwatch.ElapsedMilliseconds > 500)
                    {
                        stopwatch.Restart();
                        this.UI(() =>
                        {
                            lb_Train.BackColor = lb_Train.BackColor == Color.White ? Color.Lime : Color.White;
                            lb_Train.Text = "Learning...";
                            lb_Train.Refresh();
                        });
                    }

                }
                this.UI(() =>
                {
                    lb_Train.BackColor = Color.White;
                    lb_Train.Text = "";
                });
            });
            await Task.Run(() =>
            {
                var model = MLModel1.RetrainModel(MLModel1.mlContext, dataview);
                //DataViewSchema dvs = new DataViewSchema(dataview);
                MLModel1.SaveModel(model, dataview.Schema);
                MLModel1.ReloadModel();

            });
            cb_AI_PartsType.Items.Clear();
            var dirs = Directory.GetFileSystemEntries(TrainPath);
            foreach (string d in dirs)
            {
                //if (d.Contains("BAD")) continue;
                var dd = d.Split('\\');
                cb_AI_PartsType.Items.Add(dd[dd.Length - 1]);
            }
            istrain = false;

            //}

        }

        private void btnM_Save_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(lb_Ms_Length.Text)) return;
            
            //if(CamNo == 0)
            //{
            //    SQL.SetLH_Lens(lb_Ms_Length.Text);
            //}
            //else if(CamNo == 6)
            //{
            //    SQL.SetRH_Lens(lb_Ms_Length.Text);
            //}
        }
    }
}
