using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.Collections.Concurrent;
using System.IO;
using System.IO.Ports;
using static VisionInspector.MLModel1;
using VisionInspector.Classes;

/*
 *      TODO : - 에코플라스틱 표준 비전 프로그램 -
 *      ------------------ 수정 이력 관리 --------------------
 */

namespace VisionInspector
{
    public enum CurrentForm { Inspect = 0,  Model = 1, Setting = 2, InQuiry = 3 ,Result = 4}
    static class MAIN
    {
        public static int CamCount = 8;
        public static int ModelNo = -1;
        public static string ModelFolderPath = Application.StartupPath;
        public static event Action<string, string> vModelChanged;
        public static event Action<string, Mat> vCamGrabEnd;
        public static readonly string ModelPath = $@"C:\Running\MODEL"; //디버그 모드일때 경로변경되어 박음...
        public static readonly string TrainPath = $@"{Application.StartupPath}\TRAIN";
        //public static readonly string ModelPath = $@"{Application.StartupPath}\MODEL";
        public static readonly string IMAGEPath = $@"{Application.StartupPath}\GRABIMAGE";
        public static readonly string ReImgPath = $@"D:\RESULT"; //디버그 모드일때 경로변경되어 박음...
        public static string ResultPATH = string.Empty;
        //public static readonly string ReImgPath = $@"{Application.StartupPath}\RESULT";
        public static CurrentForm NowForm = CurrentForm.Inspect;
        public static fmMain fMain;
        public static fmInspect fInspect;
        public static fmSetting fSetting;
        public static fmModel fModel;
        public static fmInQuiry fInQuiry;
        public static cInspections Inspections = new cInspections();
        public static Caminfo CAMs = new Caminfo();
        public static List<cCamera> CAM;
        public static List<Mat> CamSrc;
        public static List<Mat> CamProc;
        public static int CamWidth = 1600;
        public static int CamHeight = 1200;
        public static bool isSaveImage = false;
        public static bool Continue = false;
        public static string SelectedALC = string.Empty;
        public static string SelectedPartNo = string.Empty;
        public static string SelectedSpec = string.Empty;
        public static string SelectedCode = string.Empty;
        public static cScaner SCAN;
        public static List<bool> M = new List<bool>();
        public static bool PLCSTS = false;
        public static double LHLen = 0;
        public static double RHLen = 0;
        public static int PLTCount = 1;
        public static Plc PLC;
        public static bool RunPlcCom = true;
        public static FmOkMaster fOkm;
        public static cOkMasterSetting OKM;
        public static fmOKPopUp fOkpop;
        /// <summary>스캔 테스트 화면(fmScanTest)이 열려 있는 동안 true → 검사 화면은 스캔을 받지 않는다.</summary>
        public static bool ScanTestMode = false;

        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            fMain = new fmMain();
            fInspect = new fmInspect() { TopLevel = false };
            fSetting = new fmSetting() { TopLevel = false };
            fModel = new fmModel() { TopLevel = false };
            fInQuiry = new fmInQuiry() { TopLevel = false };
            fOkm = new FmOkMaster() { TopMost = true };
            fOkpop = new fmOKPopUp() { TopMost = true };
            OKM = new cOkMasterSetting();

            string filename = $@"{Application.StartupPath}\OkMaster.xml";
            if (!File.Exists(filename))
            {
                OKM.Serialize(filename);

            }
            OKM = OKM.DeSerialize(filename);
            vCamGrabEnd += fInspect.GrabEnd;
            vCamGrabEnd += fSetting.GrabEnd;
            vModelChanged += fInspect.ModelChanged;
            vModelChanged += fSetting.ModelChanged;
            CAM = new List<cCamera>();
            CamSrc = new List<Mat>();
            CamProc = new List<Mat>();
            CamCount = cSetting.Set.CamCount;

            for (int i = 0; i < CamCount; i++)
            {
                CamSrc.Add(new Mat(CamHeight, CamWidth, MatType.CV_8UC1));
                CamProc.Add(new Mat());

            }
            for (int i = 0; i < CamCount; i++)
            {
                CAM.Add(new cBaCam());
                CAM[i].CAMERAINIT($"CAM{i + 1}", CamWidth, CamHeight);
                CAM[i].eventGetDATA += MAIN_eventGetDATA;
            }
#if !TEST
#if LS
            cMKPLC.InitPlcCom("COM1", 19200);
            cMKPLC.SetReadAdd(0, new string[] { "M0" });
            cMKPLC.vRECEIVE += CMKPLC_vRECEIVE;
            cMKPLC.ReadStart();

#elif !LS

            //M8000 스타트
            //M8002 OK
            //M8004 NG
            //M8010 램프
            Console.WriteLine($"PLC 연결 시도 {cSetting.Set.PLC_IP}:{cSetting.Set.PLC_Port}");
            PLC = new Plc(cSetting.Set.PLC_IP, cSetting.Set.PLC_Port);
            PLC.connect();
            new Thread(async () => {
                Thread.Sleep(3000);
                bool firstRead = false;
                //Stopwatch cycle = Stopwatch.StartNew();
                while (RunPlcCom)
                {
                    // Console.WriteLine(cycle.ElapsedMilliseconds);
                    // cycle.Restart();
                    Thread.Sleep(20);
                    try
                    {
                        PLCSTS = PLC.M.Read(8000, 48);
                        //PLCSTS &= PLC.D.Read(4100, 60);
                        //Console.WriteLine($"PLCSTS => {PLCSTS}");
                        if (PLCSTS && !firstRead)
                        {
                            firstRead = true;
                        }
                    }
                    catch
                    {

                    }

                }
                PLC.Disconnect();
            }).Start();
            
            Thread.Sleep(200);
#endif
            // COM 포트는 ProgramSet.xml(Scan_COM / Print_COM)에서 읽는다.
            Console.WriteLine($"사용 가능 COM 포트: {string.Join(", ", SerialPort.GetPortNames())}");
            SCAN = new cScaner(cSetting.Set.Scan_COM, cSetting.Set.Scan_Baud);
            Console.WriteLine($"scanner {cSetting.Set.Scan_COM} {SCAN.ISOPEN}");
            BPrint.Init(cSetting.Set.Print_COM, cSetting.Set.Print_Baud);

            //SCAN = new cScaner("COM8", 9600);
            //BPrint.Init("COM10", 9600); 261202
#else
            //CAM.Add(new cPOC());
            //CAM[0].CAMERAINIT($"CAM4", RRCamWidth, RRCamHeight);
            //CAM[0].eventGetDATA += MAIN_eventGetDATA;
#endif
            Mat M = Mat.Zeros(new OpenCvSharp.Size(100, 100), MatType.CV_8UC3);
            ModelInput sampleData = new ModelInput()
            {
                ImageSource = M.ToBytes(),
            };

            // Make a single prediction on the sample data and print results
            var result = Predict(sampleData);
            try
            {
                Application.Run(fMain);
                RunPlcCom = false;
            }
            finally
            {
#if !TEST
                
                //cMKPLC.Close();
                for (int i = 0; i < CamCount; i++)
                {
                    CAM[i].CloseCAM();
                }
#endif
            }
        }

        private static void CMKPLC_vRECEIVE(int arg1, int[] arg2)
        {
            PLCSTS = true;
            if (arg1 == 0)
            {
                M = arg2[0].InttoBit(16);
            }
        }

        private static void MAIN_eventGetDATA(byte[] GrabIMG, string _CAMNAME, Bitmap data)
        {
            var CN = _CAMNAME.Split('M');
            var camidx = CN[1].ToInt() - 1;

            Console.WriteLine($"camidx : {camidx}");
            try
            {

                CamSrc[camidx] = new Mat(CamHeight, CamWidth, MatType.CV_8UC1);
                CamProc[camidx] = new Mat(CamHeight, CamWidth, MatType.CV_8UC3);


                Marshal.Copy(GrabIMG, 0, CamSrc[camidx].DataStart, GrabIMG.Length);
                Cv2.CvtColor(CamSrc[camidx], CamProc[camidx], ColorConversionCodes.BayerRG2RGB);
                vCamGrabEnd?.Invoke(_CAMNAME, CamProc[camidx].Clone());
            }
            finally
            {
                CamSrc[camidx].Dispose();
                CamProc[camidx].Dispose();
            }
        }

        public static void TestGrabEnd(string camname, string filename)
        {
            Mat img = new Mat(filename);
            vCamGrabEnd?.Invoke(camname, img.Clone());
            img.Dispose();
        
        }

        public static void OnModelChanged(string PartNo , string ALC)
        {
            //vModelChanged?.Invoke(PartNo, ALC);
            vModelChanged?.Invoke(PartNo, ALC);
        }

        public static int OtsuThr(this int[,] Pxls, int Range = 256)
        {
            float[] Vec = new float[Range];
            int[] hist = new int[Range];
            Vec.Initialize();
            hist.Initialize();
            for (int y = 0; y < Pxls.GetLength(1); y++)
            {
                for (int x = 0; x < Pxls.GetLength(0); x++) hist[Pxls[x, y]]++;
            }
            float p1, p2, p12;
            for (int k = 1; k < Range; k++)
            {
                p1 = Valley(0, k, hist);
                p2 = Valley(k + 1, Range - 1, hist);
                p12 = p1 * p2;

                if (p12 == 0) p12 = 1;

                float diff = (Hill(0, k, hist) * p2) - (Hill(k + 1, Range - 1, hist) * p1);
                Vec[k] = (float)diff * diff / p12;
            }
            return Vec.ToList().IndexOf(Vec.Max());
        }

        static float Valley(int init, int end, int[] hist)
        {
            float sum = 0;
            for (int i = init; i <= end; i++) sum += hist[i];
            return sum;
        }

        static float Hill(int init, int end, int[] hist)
        {
            float sum = 0;
            for (int i = init; i <= end; i++) sum += i * hist[i];
            return sum;
        }

    }
}
