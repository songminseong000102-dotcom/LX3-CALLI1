using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using System.IO;
using System.Net.Http.Headers;
using System.Media;
using System.Runtime.InteropServices;
using System.Web.UI.WebControls.WebParts;
using FarPoint.Excel;
using VisionInspector.Classes;

namespace VisionInspector
{
    using static MAIN;
    public partial class fmInspect : Form
    {
        public SoundPlayer Play = new SoundPlayer();
        private bool Running = true;
        private Mat SrcImg;
        private Mat DrawImg;
        private string InsParts = string.Empty;
        List<(string Part, Result Result)> Results = new List<(string Part, Result Result)>();
        List<string> PartsList = new List<string>();
        Dictionary<string, Mat> PrevImage = new Dictionary<string, Mat>();
        List<Mat> Disp_Img = new List<Mat>();
        Dictionary<string, Mat> TestImage = new Dictionary<string, Mat>();
        List<string> FilePathList = new List<string>();
        private bool TestStart = false;
        private int TestAngle = 0;
        private int Rework = 0;
        private string StarTime = string.Empty;
        string Serial = string.Empty;
        private bool GrabNG = false;
        bool VisionStart = false;
        bool VisionFinish = false;
        bool Cam_J = true;
        bool Length_Ret = false;

        public string ScanColor = string.Empty;
        public string SaveScanColor = string.Empty;
        public string ScanBody = string.Empty;
        /// <summary>스캔한 피스(바디) 바코드 원본 문자열. CALLI1 라벨 출력에 사용.</summary>
        public string ScanPiece = string.Empty;
        public string ScanModel = string.Empty;
        public bool ScanOk = false;
        public string code = string.Empty;
        bool OkMasterStart = false;
        System.Drawing.Size Disp_S = new System.Drawing.Size(610, 472);
        List<Label> Ck_Bar;
        List<Label> R_Bar;
        List<Label> J_Bar;
        public fmInspect()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Application.Idle += Application_Idle;
        }

        private Thread thWorking;
        Stopwatch ThrScanTime = new Stopwatch();
        private void Application_Idle(object sender, EventArgs e)
        {
            cSetting.Load();
            Application.Idle -= Application_Idle;
            Ck_Bar = new List<Label>() { lb_Ck1, lb_Ck2, lb_Ck3, lb_Ck4, lb_Ck5 };
            R_Bar = new List<Label>() { lb_R1, lb_R2, lb_R3, lb_R4, lb_R5 };
            J_Bar = new List<Label>() { lb_J1, lb_J2, lb_J3, lb_J4, lb_J5 };
            //프로그램 시작시 OK마스터 신호 초기화
          
            Console.WriteLine($"시작 OK마스터 완료 신호:{PLC.M[8005]}");
            fpreadSet();
            Play = new SoundPlayer(Properties.Resources.딩동댕);       
#if !TEST
            SCAN.vReceive += SCAN_vReceive;
#endif
            // InitControls();
            //TODO : 검사폼 -  THREAD
            thWorking = new Thread(() =>
            {
                if (OKM.Okbypass)
                {
                   PLC.M[8005] = true;//OK마스터 신호
                  Console.WriteLine($"시작 OK마스터 완료 신호:_1{PLC.M[8005]}");
                }
                else
                {
                    PLC.M[8005] = false;//OK마스터 신호                
                    OKM.okmOK = false;
                }
                if (PLC.M[8002])
                {
                    PLC.M[8002] = false;
                }
                Console.WriteLine($"OKMASTER PLC 신호{PLC.M[8005]}");
                ThrScanTime.Start();
                bool ReadStart = false;
                while (Running)
                {
                    Application.DoEvents();
                    Thread.Sleep(10);
                    if (!OKM.Okbypass)
                    {
                        var now = DateTime.Now.ToString("HHmm");
                        if (!OkMasterStart 
                         && OKM.okmOK
                         && OKM.LastDate != DateTime.Now.ToString("yyyyMMdd")
                         && now.Substring(0, 2).ToInt() >= OKM.Ngtime.Substring(0, 2).ToInt()
                         && now.Substring(2, 2).ToInt() >= OKM.Ngtime.Substring(2, 2).ToInt())
                        {
                            OKM.okmOK = OKM.Okbypass;
                        }
                        if (!OKM.okmOK && !OkMasterStart)
                        {
                            if (NowForm == CurrentForm.Inspect)
                            {
                                /*OkMasterStart = true;                                  
                                OnModelChanged("OK_MASTER", "OKM");
                                SelectedALC = "OKM";
                                SelectedPartNo = "OK_MASTER";*/
                                ScanOk = true;
                                this.UI(() =>
                                {
                                    fOkpop.Show();
                                });   
                            }
                        }
                    }
                    else
                    {
                        OkMasterStart = false;
                        this.UI(() =>
                        {
                            fOkpop.Hide();
                            
                        });
                    }
                    if (NowForm != CurrentForm.Inspect)
                    {
                        OkMasterStart = false;
                        this.UI(() =>
                        {
                            fOkpop.Hide();
                           
                        });
                    }
                    if (PLC.M.Count < 1) continue;                  
                  
                    //스캐너 미사용시
                    if (PLC.M[8000] && !cSetting.Set.Scanuse && !OkMasterStart)
                    {
                        ScanOk = true;
                        Console.WriteLine($"스캐너 미사용시 ScanOk : {ScanOk}"); 
                    }
                    #region 비전검사
                    if (PLC.M[8000] && !VisionStart && !VisionFinish && ScanOk)
                    {
                        Thread.Sleep(100);
                        Length_Ret = false;
                        fOkpop.Hide();
                        //Finish = false;
                        StarTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                        //비전 검사 시작
                        PLC.M[8010] = true;


                        VisionStart = true;
                        TestStart = false;
                        SetSts($"Vision Start", Color.White);
                        PartsList.Clear();

                        Cam_J = true;
                        PrevImage.Clear();
                        PrevImage = new Dictionary<string, Mat>();

                        Disp_Img.Clear();
                        Disp_Img = new List<Mat>();

                        if (isSaveImage)
                        {
                            TestImage.Clear();
                            TestImage = new Dictionary<string, Mat>();
                        }
                        Results.Clear();
                        this.UI(() =>
                        {
                            pn_MAIN.Controls.Clear();
                            for (int i = 0; i < CamCount; i++)
                            {
                                PictureBox pb = new PictureBox();
                                pb.Name = $"CAM{i + 1}";
                                pb.Size = Disp_S;
                                pb.Padding = new Padding(2, 2, 2, 2);
                                pb.BackgroundImageLayout = ImageLayout.Stretch;
                                pb.DoubleClick += Pb_DoubleClick;
                                pn_MAIN.Controls.Add(pb);
                            }
                            fpSpread1_Sheet1.RowCount = 0;
                            //fpreadSet();
                            // Serial = $"{lbALC.Text}{DateTime.Now.ToString("yyMMdd")}{string.Format("{0:D4}", SQL.GetLotNo())}";
                            Serial = $"{DateTime.Now.ToString("yyMMdd")}{string.Format("{0:D4}", SQL.GetLotNo())}";
                            lbLotNo.Text = Serial;

                            lbTotalResult.Text = "-";
                            lbTotalResult.BackColor = Color.Silver;

                            lbLens_Val.Text = "";
                            lbLens_Val.BackColor = Color.White;
                        });
                        DataTable Parts = SQL.GETModelParts(MAIN.SelectedPartNo, MAIN.SelectedALC);
                        if (Parts.Rows.Count > 0)
                        {
                            cModel.LoadModel();
                            for (int i = 0; i < Parts.Rows.Count; i++)
                            {
                                DataRow DRow = Parts.Rows[i];
                                PartsList.Add(DRow["pPartNo"].ToString());
                            }
                            foreach (var P in PartsList)
                            {
                                for (int k = 0; k < CamCount; k++)
                                {
                                    if (!cModel.ModelList.ContainsKey(P)) continue;
                                    if (cModel.ModelList[P].CAM == null) continue;
                                    if (cModel.ModelList[P].CAM.Count <= k) continue;
                                    if (cModel.ModelList[P].CAM[k].Inspections.Count < 1) continue;

                                    CamGrabWait.Reset();
                                    TestAngle = cModel.ModelList[P].CAM[k].CamAngle;
                                    CAM[k].ExposureTime(cModel.ModelList[P].CAM[k].Shutter);
                                    CAM[k].GRAB();

                                    if (CamGrabWait.WaitOne(1000))
                                    {
                                        var Inspect = cModel.ModelList[P].CAM[k].Inspections;
                                        for (int w = 0; w < Inspect.Count; w++)
                                        {
                                            Rectangle irect = Inspect[w].Roi.RegionRect.ConvertImageRect(new System.Drawing.Size(SrcImg.Width, SrcImg.Height), new System.Drawing.Size(1024, 768));
                                            RotatedRect rrect = new RotatedRect(new Point2f(irect.X + irect.Width / 2, irect.Y + irect.Height / 2), new Size2f(irect.Width, irect.Height), Inspect[w].Roi.Angle);
                                            if (Inspect[w].Roi.Angle != 0)
                                            {
                                                irect = new Rectangle(rrect.BoundingRect().X, rrect.BoundingRect().Y, rrect.BoundingRect().Width, rrect.BoundingRect().Height);
                                                Inspect[w].Roi.Bounds = irect;
                                            }

                                            Mat roi = SrcImg.Clone(new Rect(irect.X, irect.Y, irect.Width, irect.Height));
                                            Mat mask = null;
                                            if (Inspect[w].Roi.Angle != 0)
                                            {
                                                string path = $@"{Application.StartupPath}\Models\{P}\{k}\";
                                                if (!File.Exists($@"{path}{Inspect[w].Roi.ObjNo}_mask.bmp")) return;
                                                mask = new Mat($@"{path}{Inspect[w].Roi.ObjNo}_mask.bmp");
                                            }
                                            //소스에서 ROI 추출

                                            //알고리듬에 맞춰서 검사.
                                            Result result = new Result();
                                            //result.CamNo = k + 1;
                                            switch (Inspect[w].Algorithm)
                                            {
                                                case Algorithms.BlobAnalyze:
                                                    {
                                                        result = roi.BlobAnalyze(Inspect[w], new Result(), roi.Clone(), mask);
                                                    }
                                                    break;
                                                case Algorithms.ColorDetect:
                                                    {
                                                        result = roi.ColorDetect(Inspect[w], new Result(), roi.Clone(), mask);
                                                    }
                                                    break;
                                                case Algorithms.PatternMatching:
                                                    {
                                                        result = roi.PatternMatching(Inspect[w], new Result(), roi.Clone());
                                                    }
                                                    break;
                                                case Algorithms.AI:
                                                    {
                                                        result = roi.AI(Inspect[w], new Result());
                                                    }
                                                    break;
                                                case Algorithms.Measure:
                                                    {
                                                        result = roi.Measure(Inspect[w], new Result(), roi.Clone());
                                                    }
                                                    break;
                                            }

                                            result.CamNo = k;
                                            result.ObjecNo = Inspect[w].Roi.ObjNo;
                                            Results.Add((P, result));
                                            if (isSaveImage)
                                            {
                                                Mat Timg = DrawImg.Clone();
                                                if (!TestImage.ContainsKey($"CAM{k + 1}_{DateTime.Now.ToString("HHmmssfff")}"))
                                                    TestImage.Add($"CAM{k + 1}_{DateTime.Now.ToString("HHmmssfff")}", Timg);
                                            }

                                            if (Inspect[w].Roi.Type == Roi_Type.ELLIPSE)
                                            {
                                                DrawImg.Ellipse(rrect, result.TotalJudge ? Scalar.Lime : Scalar.Red, (CamWidth / 1000) * 3);//new Rect(irect.X, irect.Y, irect.Width, irect.Height), result.TotalJudge ? Scalar.Lime : Scalar.Red, 7);
                                            }
                                            else
                                            {
                                                DrawImg.Rectangle(new Rect(irect.X, irect.Y, irect.Width, irect.Height), result.TotalJudge ? Scalar.Lime : Scalar.Red, (CamWidth / 1000) * 3);
                                            }
                                            DrawImg.PutText($"{Inspect[w].Roi.ObjNo}", new OpenCvSharp.Point(irect.X, irect.Y - 5), HersheyFonts.HersheyComplexSmall, ((double)CamWidth / 1000), result.TotalJudge ? Scalar.Magenta : Scalar.Red, (CamWidth / 1000) * 5);

                                            Console.WriteLine($"CAM{k + 1}_{P}");
                                            if (!PrevImage.ContainsKey($"CAM{k + 1}_{P}"))
                                            {
                                                PrevImage.Add($"CAM{k + 1}_{P}", DrawImg);
                                                Disp_Img.Add(DrawImg);
                                            }


                                            try
                                            {
                                                using (BufferedGraphics DBGfx = BufferedGraphicsManager.Current.Allocate(pn_MAIN.Controls[k].CreateGraphics(), pn_MAIN.Controls[k].ClientRectangle))
                                                {
                                                    if (pn_MAIN.Controls.Count > k)
                                                    {
                                                        if (DrawImg != null)
                                                        {
                                                            if (DrawImg != null && DrawImg.Rows > 0 && DrawImg.Cols > 0)
                                                            {
                                                                Image img = BitmapConverter.ToBitmap(DrawImg);
                                                                DBGfx.Graphics.DrawImage(img, pn_MAIN.Controls[k].ClientRectangle);

                                                            }
                                                        }
                                                        DBGfx.Render();
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"DRAW => {ex.Message}");
                                            }

                                        }
                                    }
                                    else
                                    {
                                        GrabNG = true;
                                    }
                                }
                            }

                            foreach (var item in PrevImage)
                            {
                                item.Value.PutText(item.Key, new OpenCvSharp.Point(10, 70), HersheyFonts.HersheyComplex, 3, Scalar.LimeGreen, 3);
                                string SavePath = $@"{ReImgPath}\{DateTime.Now.ToString("yyyy")}\{DateTime.Now.ToString("MM")}\{DateTime.Now.ToString("dd")}\{lbLotNo.Text}\";
                                if (!Directory.Exists(SavePath)) Directory.CreateDirectory(SavePath);
                                //SrcImg.SaveImage(경로랑이미지파일이름)   파일이름 -> 캠번호  CAM{k + 1}
                                string filename = $@"{SavePath}{item.Key}.jpg";
                                item.Value.SaveImage(filename);
                                FilePathList.Add(filename);
                                Console.WriteLine($"{filename}");
                            }

                            Setfpspread(Results);

                            if (Results.All(x => x.Result.TotalJudge) && !GrabNG && !Length_Ret)
                            {
                                this.UI(() =>
                                {
                                    lbTotalResult.Font = new Font("맑은고딕", 80);
                                    lbTotalResult.Text = "OK";
                                    lbTotalResult.BackColor = Color.DarkGreen;
                                    //@SERIAL, @PartNo, @ALC, @StartDateTime, @EndDateTime, @Judge
                                    string[] Data = { lbLotNo.Text, lbPartNo.Text, lbALC.Text, StarTime, DateTime.Now.ToString("yyyyMMddHHmmss"), "OK", "" };    
                                    string[] Data2 = { lbLotNo.Text, "0", SaveScanColor, lbALC.Text };
                                    string[] Data3 = { lbLotNo.Text, "1", ScanBody, lbALC.Text };
                                    SaveProduct(Data);
                                    SQL.SaveBarcod(Data2);
                                    SQL.SaveBarcod(Data3);
                                    //Setfpspread(Results);
                                    for (int i = 0; i < cSetting.Set.PrintQty.ToInt(); i++)
                                    {
                                        //BPrint.DoPrint(lbALC.Text, lbLotNo.Text, lbPartNo.Text);
                                    }                                  
                                });
                                if (!OkMasterStart)
                                {
                                    //OK마스터 미사용시
                                    PLC.M[8002] = true;
#if CALLI1
                                    // CALLI1 : 스캔한 피스 바코드를 그대로 라벨 출력
                                    if (!string.IsNullOrEmpty(ScanPiece))
                                    {
                                        BPrint.DoPrintPiece(ScanPiece);
                                    }
                                    else
                                    {
                                        Console.WriteLine("CALLI1 : 피스 바코드 없음 - 라벨 미출력");
                                        SetSts("피스 바코드 없음 - 라벨 미출력", Color.Red);
                                    }
#else
                                    BPrint.DoPrint(lbALC.Text, lbLotNo.Text, lbPartNo.Text, lbSpec.Text, code);
#endif
                                    Thread.Sleep(3000);
                                    PLC.M[8002] = false;
                                }
                                if (OkMasterStart)
                                {
                                    PLC.M[8005] = true;
                                    Console.WriteLine($"OK마스터 신호 : {PLC.M[8005]}");
                                    OkMasterStart = false;
                                    OKM.okmOK = true;
                                    OKM.LastDate = DateTime.Now.ToString("yyyyMMdd");
                                    OKM.Serialize($@"{Application.StartupPath}\OkMaster.xml");
                                }
                                ScanOk = false;
                                ScanBody = "";
                                ScanPiece = "";
                                ScanColor = "";
                                SaveScanColor = "";
                            }
                            else
                            {
                                //Thread.Sleep(500);
                                this.UI(() =>
                                {
                                    lbTotalResult.Font = new Font("맑은고딕", 80);
                                    lbTotalResult.Text = "NG";
                                    lbTotalResult.BackColor = Color.Red;
                                    string[] Data = { lbLotNo.Text, lbPartNo.Text, lbALC.Text, StarTime, DateTime.Now.ToString("yyyyMMddHHmmss"), "NG", "" };
                                    SaveProduct(Data);
                                    string[] Data2 = { lbLotNo.Text, "0", SaveScanColor, lbALC.Text };
                                    string[] Data3 = { lbLotNo.Text, "1", ScanBody, lbALC.Text };
                                    SQL.SaveBarcod(Data2);
                                    SQL.SaveBarcod(Data3);
                                    //Setfpspread(Results);
                                    GrabNG = false;
                                    ScanBody = "";
                                    ScanPiece = "";
                                    ScanColor = "";
                                    SaveScanColor = "";
                                });
                                //cMKPLC.SetWriteAdd("M0002", 1);
                                PLC.M[8004] = true;
                                Thread.Sleep(3000);
                                PLC.M[8004] = false;
                                ScanOk = false;
                                if (OkMasterStart)
                                {
                                    OkMasterStart = false;
                                    OKM.okmOK = false;
                                }
                            }
                            ScreenCapture(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height, new System.Drawing.Point(0, 0));
                            Console.WriteLine("DataSave FINISH");
                            //Setfpspread(Results);
                            // MAIN.Light.Off();
                            PLC.M[8010] = false;
                            SetSts($"Vision END", Color.White);
                            VisionFinish = true;
                        }
                    }
                    else if (!PLC.M[8000] && VisionStart && VisionFinish)
                    {
                        Console.WriteLine($"End Inspect => {VisionStart}");
                        SetSts($"Reset Vision", Color.White);
                        //MAIN.CAM[0].StopCAM();
                        VisionFinish = false;
                        VisionStart = false;
                    }
                    else if (PLC.M[8000] && !VisionStart && !VisionFinish && !ScanOk)
                    {
                        lbTotalResult.Font = new Font("맑은고딕", 80);
                        lbTotalResult.Text = "NOT SCAN OK";
                        lbTotalResult.BackColor = Color.Red;
                        PLC.M[8004] = true;
                        Thread.Sleep(3000);
                        PLC.M[8004] = false;
                    }
                    #endregion
                    Debug.WriteLine($"Thr ScanTime : {ThrScanTime.ElapsedMilliseconds}");
                    ThrScanTime.Restart();
                }
            });
            thWorking.Start();
        }

        private void Pb_DoubleClick(object sender, EventArgs e)
        {
            PictureBox Sel_pb = sender as PictureBox;
            if (Sel_pb.Dock == DockStyle.Fill)
                Sel_pb.Dock = DockStyle.Fill;
            else
                Sel_pb.Dock = DockStyle.None;

        }
        bool Scan_Model_Change = true;
        private void SCAN_vReceive(string obj)
        {
            if (ScanTestMode)                  // 스캔 테스트 화면이 열려 있으면 검사 화면은 스캔을 받지 않음
            {
                Console.WriteLine("스캔 테스트 모드 - 검사 화면 스캔 무시");
                return;
            }
            if(OkMasterStart)
            {
                Console.WriteLine("OK마스터 미완료");
                return;
            }
            if (!cSetting.Set.Scanuse)
            {
                Console.WriteLine("스캐너 미사용");
                return;
            }
            if (ScanOk)
            {                
                Console.WriteLine("스캔이 완료되어있습니다");
                return;
            }
            try
            {
                // 바코드 판별 규칙은 Classes\cScanRule.cs 에 있음 (스캔 테스트 화면과 공용)
                ScanParseResult r = cScanRule.Parse(obj);
                if (r.Kind == ScanKind.Piece)          // 피스 (2번 리딩)
                {
                    ScanBody = r.Body;                 // 모델 키 (예 : 87731-P9CA0)
                    ScanPiece = r.Raw;                 // 찍은 원본 (CALLI1 라벨 출력용)
                }
                else if (r.Kind == ScanKind.Color)     // 컬러 (1번 리딩)
                {
                    SaveScanColor = r.Raw;             // 찍은 원본 (이력 저장용)
                    ScanColor = r.Color;               // 컬러코드 (예 : YBM, A2B-2)
                }
                if (ScanBody != "" && ScanColor != "")
                {
                    this.UI(()=>
                    {
                        lbSts.Text = "SCAN OK";
                        ScanModel = ScanBody + ScanColor;
                        DataTable DT = SQL.GetModelInfo(ScanModel);
                        if (DT.Rows[0] != null)
                        {
                            DataRow row = DT.Rows[0];
                          //ModelChanged(row["PartNo"].ToString(), row["ALC"].ToString()); //테스트용
                            OnModelChanged(row["PartNo"].ToString(), row["ALC"].ToString());
                            ScanOk = true;
                            Console.WriteLine("모델변경 완료");
                        }
                        else
                        {                           
                            ScanOk = false;
                            ScanBody = "";
                            ScanPiece = "";
                            ScanColor = "";
                            Console.WriteLine("사양이 없습니다");
                        }
                    });
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        public void ModelChanged(string PartNo,string ALC)
        {
            cModel.LoadModel();
            cSetting.Load();
            if(!OkMasterStart && cSetting.Set.Scanuse)
            {
                ScanOk = false;
            }
            DataTable DT = SQL.GetModelInfo(PartNo);
            this.UI(() =>
            {
                if (DT.Rows.Count > 0)
                {
                    //ModelNo, PartNo, ALC, POSITION, Mission, DOM, CarType, LineInfo
                    DataRow row = DT.Rows[0];
                    lbModelNo.Text = row["ModelNo"].ToString();
                    lbALC.Text = row["ALC"].ToString();
                    lbPartNo.Text = row["PartNo"].ToString();
                    lbSpec.Text = row["DOM"].ToString();
                    code = row["POSITION"].ToString();
                    MAIN.SelectedCode = row["POSITION"].ToString();
                    MAIN.SelectedPartNo = row["PartNo"].ToString();
                    MAIN.SelectedALC = row["ALC"].ToString();
                    MAIN.SelectedSpec = row["DOM"].ToString();
                    if (row["LineInfo"].ToString() != "")
                    {
                        pictureBox1.Image = Image.FromFile(row["LineInfo"].ToString());
                    }
                    else
                    {
                        if (pictureBox1.Image != null)
                        {
                            pictureBox1.Image = null;
                        }
                    }
                    lbTotalResult.Text = "-";
                    lbTotalResult.BackColor = Color.Silver;
                    for (int i = 0; i < Ck_Bar.Count; i++)
                    {
                        Ck_Bar[i].Text = "";
                        R_Bar[i].Text = "";
                        J_Bar[i].Text = "";
                        J_Bar[i].BackColor = Color.White;
                    }
                    DataTable Bar_DT = SQL.GetBarcode(lbPartNo.Text);
                    if (Bar_DT != null && Bar_DT.Rows.Count > 0)
                    {
                        //cMKPLC.SetWriteAdd("M0660", 0);
                        int idx = 0;
                        for (int i = 0; i < Bar_DT.Rows.Count; i++)
                        {
                            DataRow Bar = Bar_DT.Rows[i];
                            if (!string.IsNullOrEmpty(Bar["Barcode"].ToString()) && Bar["Barcode"].ToString() != "")
                            {
                                Ck_Bar[idx].Text = Bar["Barcode"].ToString();
                                idx++;
                            }
                        }
                    }
                    if (Ck_Bar.Where(x => string.IsNullOrEmpty(x.Text)).Count() == 6)
                    {
                        //  cMKPLC.SetWriteAdd("M0660", 1);
                    }

                    DataTable LDT = SQL.GetLen();
                    if (LDT != null && LDT.Rows.Count > 0)
                    {
                        foreach (DataRow V in LDT.Rows)
                        {
                            lbLens_MIN.Text = V["MIN"].ToString();
                            lbLens_MAX.Text = V["MAX"].ToString();
                        }
                    }
                    
                }
            });
        }
       
        
        public void ScreenCapture(int w, int h, System.Drawing.Point pt)
        {
            Bitmap bitmap = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.CopyFromScreen(pt, new System.Drawing.Point(0, 0), new System.Drawing.Size(w, h));
            }

            //저장 경로
         
            string path = $@"{ReImgPath}\{DateTime.Now.ToString("yyyy")}\{DateTime.Now.ToString("MM")}\{DateTime.Now.ToString("dd")}\{lbLotNo.Text}\";

            //파일 이름
            path += "\\" + DateTime.Now.ToString("yyMMdd") + "MAIN.png";
            bitmap.Save(path);
        }
        



                AutoResetEvent CamGrabWait = new AutoResetEvent(false);
        public void GrabEnd(string cam, Mat src)
        {
            if (NowForm != CurrentForm.Inspect) return;

            float centerX = src.Width / 2;
            float centerY = src.Height / 2;
            Point2f center = new Point2f(centerX, centerY);
            Mat RotMat = Cv2.GetRotationMatrix2D(center, TestAngle, 1);
            
            Mat RotImg = src.WarpAffine(RotMat, src.Size());
            SrcImg = RotImg.Clone();
            DrawImg = RotImg.Clone();
            CamGrabWait.Set();
        }

        public void SetSts(string msg, Color forecolor)
        {
            this.UI(() =>
            {
                lbSts.Text = msg;
                lbSts.ForeColor = forecolor;
            });
        }
       
        public void SetEnd()
        {
            Running = false;
        }

        public bool GetEnd()
        {
            return thWorking.IsAlive;
        }

        private void label2_DoubleClick(object sender, EventArgs e)
        {
        }

        private void label3_DoubleClick(object sender, EventArgs e)
        {
        }

        private void lbModel_Click(object sender, EventArgs e)
        {
            if (!OkMasterStart)
            {
                fmModelSel fmModel = new fmModelSel();
                fmModel.TopMost = true;
                fmModel.Show();
            }
        }

        private void lbModel_MouseDown(object sender, MouseEventArgs e)
        {
            lbModel.BackColor = Color.DarkGray;
        }

        private void lbModel_MouseUp(object sender, MouseEventArgs e)
        {
            lbModel.BackColor = Color.Black;
        }

        private void fpSpread1_CellDoubleClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            
            //cam step ROI
            if (fpSpread1_Sheet1.Rows.Count > 0)
            {
                int Cam = fpSpread1_Sheet1.GetText(e.Row, 1).ToInt();
                int Step = fpSpread1_Sheet1.GetText(e.Row, 2).ToInt() - 1;
                string P = fpSpread1_Sheet1.GetText(e.Row, 0);
                int Roi = fpSpread1_Sheet1.GetText(e.Row, 3).ToInt();
                //string SelPartsNo = 
                fmResult FR = new fmResult();
                FR.GetResult(Cam, Roi, P, Step);
                FR.ShowDialog();
            }
        }

        public void fpreadSet()
        {
            fpSpread1.SuspendLayout();
            fpSpread1.fpSpreadSet(9, new string[] { "PartsNo", "CAMNO", "STEPNO", "ROINO", "ARGORITHM", "MIN", "VALUE", "MAX", "RESULT" });
            fpSpread1.ActiveSheet.RowHeaderVisible = false;
            fpSpread1.GetPreferredWidth1(9, 25, 120);
            fpSpread1.ResumeLayout();
            fpSpread1_Sheet1.RowCount = 0;
        }

        double Ret_R = 0;
        double Ret_L = 0;
        public void Setfpspread(List<(string Part, Result Result)> Ret = null)
        {
            Rework = SQL.GetRework(lbLotNo.Text).ToInt() + 1;
            Ret_L = 0;
            Ret_R = 0;
            bool LReverse = false;
            bool RReverse = false;
            double LHMaster = 0;
            double RHMaster = 0;
            if (Ret.Count > 0)
            {
                fpSpread1_Sheet1.RowCount = Ret.Count();

                int idx = 0;
                foreach (var R in Ret)
                {
                    var inspect = cModel.ModelList[R.Part].CAM[R.Result.CamNo].Inspections.Where(x => x.ObjNo == R.Result.ObjecNo).FirstOrDefault();

                    fpSpread1.ActiveSheet.Cells[idx, 0].Text = $"{R.Part}";
                    fpSpread1.ActiveSheet.Cells[idx, 1].Text = $"{R.Result.CamNo + 1}";
                    fpSpread1.ActiveSheet.Cells[idx, 2].Text = $"{R.Result.StepNo + 1}";
                    fpSpread1.ActiveSheet.Cells[idx, 3].Text = $"{R.Result.ObjecNo}";
                    if (inspect.Algorithm == Algorithms.BlobAnalyze)
                    {
                       
                        if (inspect.B_TotalPixelMaxUse && inspect.B_TotalPixelMinUse && inspect.B_TotalBlobCountMinUse && inspect.B_TotalBlobCountMaxUse)
                        {
                            fpSpread1.ActiveSheet.Cells[idx, 4].Text = "BlobAnalyze";
                            fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.Min}/{inspect.B_MIN}";
                            fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.PixelCount}/{R.Result.Totalblobs}";
                            fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.Max}/{inspect.B_MAX}";
                        }
                        else if (inspect.B_TotalPixelMaxUse && inspect.B_TotalPixelMinUse && !inspect.B_TotalBlobCountMinUse && !inspect.B_TotalBlobCountMaxUse)
                        {
                            fpSpread1.ActiveSheet.Cells[idx, 4].Text = "BlobAnalyze/PIXEL";
                            fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.Min}";
                            fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.PixelCount}";
                            fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.Max}";
                        }
                        else if (!inspect.B_TotalPixelMaxUse && !inspect.B_TotalPixelMinUse && inspect.B_TotalBlobCountMinUse && inspect.B_TotalBlobCountMaxUse)
                        {
                            fpSpread1.ActiveSheet.Cells[idx, 4].Text = "BlobAnalyze/BLOBS";
                            fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.B_MIN}";
                            fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.Totalblobs}";
                            fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.B_MAX}";
                        }
                        else if (inspect.B_TotalPixelMaxUse && inspect.B_TotalPixelMinUse && (inspect.B_LocXMinUse || inspect.B_LocXMaxUse || inspect.B_LocYMinUse || inspect.B_LocYMaxUse))
                        {
                            fpSpread1.ActiveSheet.Cells[idx, 4].Text = "BlobAnalyze/LOC";
                            fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.Min}/{inspect.locXMin}/{inspect.locYMin}";
                            fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.PixelCount}/{R.Result.LocationX}/{R.Result.LocationY}";
                            fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.Max}/{inspect.locXMax}/{inspect.locYMax}";
                        }
                        else if (!inspect.B_TotalPixelMaxUse && !inspect.B_TotalPixelMinUse && (inspect.B_LocXMinUse || inspect.B_LocXMaxUse || inspect.B_LocYMinUse || inspect.B_LocYMaxUse))
                        {
                            fpSpread1.ActiveSheet.Cells[idx, 4].Text = "BlobAnalyze/LOC";
                            fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.locXMin}/{inspect.locYMin}";
                            fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.LocationX}/{R.Result.LocationY}";
                            fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.locXMax}/{inspect.locYMax}";
                        }
                    }
                    else if (R.Result.algorithm == Algorithms.ColorDetect)
                    {
                        fpSpread1.ActiveSheet.Cells[idx, 4].Text = "ColorDetect";
                        fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{R.Result.saveMin}";//$"{inspect.cl1Min}/{inspect.cl2Min}/{inspect.cl3Min}";
                        fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.saveResult}";//$"{R.Result.ColorRGB.Item1}/{R.Result.ColorRGB.Item2}/{R.Result.ColorRGB.Item3}";
                        fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{R.Result.saveMax}";//$"{inspect.cl1Max}/{inspect.cl2Max}/{inspect.cl3Max}";
                    }
                    else if (R.Result.algorithm == Algorithms.PatternMatching)
                    {
                        if (inspect.B_TotalPixelMaxUse && inspect.B_TotalPixelMinUse)
                        {
                            fpSpread1.ActiveSheet.Cells[idx, 4].Text = "PatternMaching";
                            fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.Length_MIN}/{inspect.Min}";
                            fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.Length_Ret}/{R.Result.PixelCount}";
                            fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.Length_MAX}/{inspect.Max}";
                        }
                        else
                        {
                            fpSpread1.ActiveSheet.Cells[idx, 4].Text = "PatternMaching";
                            fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.Length_MIN}";
                            fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.Length_Ret}";
                            fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.Length_MAX}";
                        }
                    }
                    else if (R.Result.algorithm == Algorithms.AI)
                    {
                        fpSpread1.ActiveSheet.Cells[idx, 4].Text = "AI";
                        fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.Min}";
                        fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.Score}";
                        fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.Max}";
                    }
                    else if(R.Result.algorithm == Algorithms.Measure)
                    {
                        fpSpread1.ActiveSheet.Cells[idx, 4].Text = "Measure";
                        fpSpread1.ActiveSheet.Cells[idx, 5].Text = $"{inspect.Ms_Length_Min}";
                        fpSpread1.ActiveSheet.Cells[idx, 6].Text = $"{R.Result.Ms_Length}";
                        fpSpread1.ActiveSheet.Cells[idx, 7].Text = $"{inspect.Ms_Length_Max}";
                        

                        //if (fpSpread1.ActiveSheet.Cells[idx, 1].Text == "1")
                        if(Ret_L == 0)
                        {
                            LHMaster = inspect.DetectRange;
                            LReverse = inspect.BrReverse;
                            Ret_L = R.Result.Ms_Length;
                        }
                        else //if(fpSpread1.ActiveSheet.Cells[idx, 1].Text == "7")
                        {
                            RHMaster = inspect.DetectRange;
                            RReverse = inspect.BrReverse;
                            Ret_R = R.Result.Ms_Length;
                        }
                    }
                    fpSpread1.ActiveSheet.Cells[idx, 8].Text = $"{(R.Result.TotalJudge ? "OK" : "NG")}";
                    fpSpread1.ActiveSheet.Cells[idx, 8].ForeColor = R.Result.TotalJudge ? Color.Blue : Color.Red;
                    fpSpread1.ActiveSheet.Rows[idx].BackColor = R.Result.TotalJudge ? Color.White : Color.LightPink;


                    //                     @Serial,                   @Preset,                             @vCamNo, @vStepNo, @vObjNo, @vPointJude, @vAlgorithm, @vSpec, @vResultValue                   
                    string[] Data = { lbLotNo.Text
                                      , fpSpread1.ActiveSheet.Cells[idx, 0].Text
                                      , fpSpread1.ActiveSheet.Cells[idx, 1].Text
                                      , fpSpread1.ActiveSheet.Cells[idx, 2].Text
                                      , fpSpread1.ActiveSheet.Cells[idx, 3].Text
                                      , fpSpread1.ActiveSheet.Cells[idx, 8].Text
                                      , fpSpread1.ActiveSheet.Cells[idx, 4].Text
                                      , $"{fpSpread1.ActiveSheet.Cells[idx, 5].Text} : {fpSpread1.ActiveSheet.Cells[idx, 7].Text}"
                                      , fpSpread1.ActiveSheet.Cells[idx, 6].Text };
                    SQL.SaveVision(Data);
                    idx++;
                    Thread.Sleep(10);
                }

                if (cSetting.Set.LensUse)
                {
                    DataTable DT = SQL.GetLen();
                    if (DT != null && DT.Rows.Count > 0)
                    {
                        
                        double Length = 0;
                        foreach (DataRow V in DT.Rows)
                        {
                            Length = V["Length"].ToDouble();
                            //LHMaster = V["LHLength"].ToDouble();
                            //RHMaster = V["RHLength"].ToDouble();
                        }

                        double LH = LHMaster - Ret_L;
                        double RH = RHMaster - Ret_R;
                        if (LReverse) LH *= -1;
                        if (RReverse) RH *= -1;
                        double ScanLenS = Length + (LH + RH);

                        this.UI(() =>
                        {
                            if (lbLens_MIN.Text.ToDouble() <= ScanLenS && lbLens_MAX.Text.ToDouble() >= ScanLenS)
                            {
                                lbLens_Val.Text = $"{ScanLenS:0.00}";
                                lbLens_Val.BackColor = Color.Lime;
                            }
                            else
                            {
                                lbLens_Val.Text = $"{ScanLenS:0.00}";
                                lbLens_Val.BackColor = Color.Red;
                                Length_Ret = true;
                            }
                        });
                    }
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void label61_Click(object sender, EventArgs e)
        {

        }

        private void SaveProduct(string[] Data)
        {
            SQL.SaveProduct(Data);
        }

        private void txtSave(string LotNo, string Judge)
        {
            string Path = @"C:\RESULT";
            if (!Directory.Exists(Path)) Directory.CreateDirectory(Path);
            Path = $@"{Path}\{LotNo}_{Judge}_{DateTime.Now.ToString("yyMMddHHmmss")}.txt";
            Console.WriteLine($"Save Path_{Path}");
            File.WriteAllText(Path, "", Encoding.Default);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lbLens_MIN_Click(object sender, EventArgs e)
        {

        }

        private void pn_MAIN_Paint(object sender, PaintEventArgs e)
        {

            Console.WriteLine(pn_MAIN.Controls.Count);
            for (int i = 0; i < pn_MAIN.Controls.Count; i++)
            {
                if (Disp_Img != null && Disp_Img.Count > i && Disp_Img[i] != null && !Disp_Img[i].IsDisposed)
                {
                    pn_MAIN.Controls[i].BackgroundImage = Disp_Img[i].ToBitmap();
                }
            }
        }
    }
}
