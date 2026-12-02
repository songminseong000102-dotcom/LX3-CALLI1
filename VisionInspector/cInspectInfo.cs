using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;

namespace VisionInspector
{
    public enum ProcessKind { Convert, Adjust, Filtering, Binarization, Histogram, EdgeDetect, None }
    public enum ColorSystem { RGB, HLS,/*LAB,*/ Extraction }
    public enum FilterKind { Sharpen, Embossing, Mean, Gaussian, Bilateral, Median }
    public enum Algorithms { Brightness, ColorDetect, PatternMatching, BlobAnalyze, LENGTH, AI, Measure/*, Sequential, Light_Distribution, None */}
    public enum ConvertType { GrayScale, R, G, B };
    public enum Edgetype { Sobel, Canny, Laplacian };
    public enum ThrType { Otsu, Ratio, Variation };
    public enum Positions { LHD, RHD };
    public enum RearCamType { None, NTSC, LVDS, LVDSPoc };
    public enum ParkingLine { None, Move, NonMove };

    /// <summary>
    /// Caminf[벌브번호][카메라번호][스텝번호] 순 인덱싱 Item1 => ExposureTime, Item2 => Angle
    /// </summary>
    [Serializable]
    public class Caminfo : Dictionary<int, Dictionary<int, Dictionary<int, (int, int)>>>
    {
        public Caminfo()
        {

        }
        public void Update(int BulbNo, int CamNo, int StepNo, (int, int) camset)
        {
            if (!ContainsKey(BulbNo))
            {
                this.Add(BulbNo, new Dictionary<int, Dictionary<int, (int, int)>>());
                this[BulbNo].Add(CamNo, new Dictionary<int, (int, int)>());
                this[BulbNo][CamNo].Add(StepNo, camset);
            } else if (ContainsKey(BulbNo) && !this[BulbNo].ContainsKey(CamNo))
            {
                this[BulbNo].Add(CamNo, new Dictionary<int, (int, int)>());
                this[BulbNo][CamNo].Add(StepNo, camset);
            } else if (ContainsKey(BulbNo) && this[BulbNo].ContainsKey(CamNo) && !this[BulbNo][CamNo].ContainsKey(StepNo))
            {
                this[BulbNo][CamNo].Add(StepNo, camset);
            } else if (ContainsKey(BulbNo) && this[BulbNo].ContainsKey(CamNo) && this[BulbNo][CamNo].ContainsKey(StepNo))
            {
                this[BulbNo][CamNo][StepNo] = camset;
            }
        }
    }
    /// <summary>
    /// cInspections[카메라이름(예>CAM1)][벌브번호][스텝번호][오브젝트번호] 순 인덱싱
    /// </summary>
    [Serializable]
    public class cInspections : Dictionary<string,Dictionary<int, Dictionary<int, Dictionary<int, InspectParam>>>>
    {
        public cInspections()
        {
            this.Add("CAM1", new Dictionary<int, Dictionary<int, Dictionary<int, InspectParam>>>());
            this["CAM1"].Add(1, new Dictionary<int, Dictionary<int, InspectParam>>());
            this["CAM1"][1].Add(1, new Dictionary<int, InspectParam>());
        }

        public void Update(string Camname, int bulbno, int stepno, int objectno, InspectParam param)
        {
            if (!ContainsKey(Camname))
            {
                this.Add(Camname, new Dictionary<int, Dictionary<int, Dictionary<int, InspectParam>>>());
                this[Camname].Add(bulbno, new Dictionary<int, Dictionary<int, InspectParam>>());
                this[Camname][bulbno].Add(stepno, new Dictionary<int, InspectParam>());
                this[Camname][bulbno][stepno].Add(objectno, param);
            }
            else
            if (ContainsKey(Camname) && !this[Camname].ContainsKey(bulbno))
            {
                this[Camname].Add(bulbno, new Dictionary<int, Dictionary<int, InspectParam>>());
                this[Camname][bulbno].Add(stepno, new Dictionary<int, InspectParam>());
                this[Camname][bulbno][stepno].Add(objectno, param);
            }
            else
            if (ContainsKey(Camname) && this[Camname].ContainsKey(bulbno) && !this[Camname][bulbno].ContainsKey(stepno))
            {
                this[Camname][bulbno].Add(stepno, new Dictionary<int, InspectParam>());
                this[Camname][bulbno][stepno].Add(objectno, param);
            }else 
            if(ContainsKey(Camname) && this[Camname].ContainsKey(bulbno) && this[Camname][bulbno].ContainsKey(stepno))
            {  
                if (this[Camname][bulbno][stepno].ContainsKey(objectno))
                {
                    this[Camname][bulbno][stepno][objectno] = param;
                }
                else
                {
                    this[Camname][bulbno][stepno].Add(objectno, param);
                }
            }
        }

    }

    [Serializable]
    public class InspectParam
    {
        public InspectParam()
        {

        }
        public Algorithms Algorithm = Algorithms.BlobAnalyze;
        public int ObjectNo = -1;
        public cRoi ROI = new cRoi();
        public string Roifile = "";
        //ImageConvert
        public ConvertType CT_Converttype = ConvertType.GrayScale;


        //Edge
        public Edgetype E_Edge = Edgetype.Canny;
        public int E_EdgeTH_Min = 0;
        public int E_EdgeTH_Max = 0;

        //Threshold
        public ThresholdTypes T_ThresholdType = ThresholdTypes.Binary;
        public AdaptiveThresholdTypes T_AdaptiveType = AdaptiveThresholdTypes.MeanC;
        public bool T_isAdaptive = false;
        public int T_TH_Min = 0;
        public int T_DstMax = 0;
        public int T_OpenCount = 0;
        public int T_CloseCount = 0;

        //Adjust
        public int A_BrightValue = 0;
        public double A_ContrastValue = 1.0;
        public double A_GammaValue = 1.0;

        //히스토그램
        public bool H_HIstogramEq = false;
        public bool H_HistgramStretch = false;

        //필터링
        public FilterKind F_Filter = FilterKind.Sharpen;
        public int F_FilterValue = 3;
        public float F_SharpenValue = 0;

        //검사 SPEC
        //블랍
        public PixelConnectivity B_Connectivity = PixelConnectivity.Connectivity8;
        public int B_BlobfilterMin = 0;
        public int B_BlobfilterMax = 0;
        public int B_TotalPixelMin = 0;
        public int B_TotalPixelMax = 500;
        public int B_TotalBlobCountMin = 0;
        public int B_TotalBlobCountMax = 0;
        public bool B_TotalPixelMinUse = true;
        public bool B_TotalPixelMaxUse = true;
        public bool B_TotalBlobCountMinUse = true;
        public bool B_TotalBlobCountMaxUse = true;
        public int B_Threshold = 100;
        public int B_Open = 0;
        public int B_Close = 0;


        //배광 검사
        public System.Drawing.Point L_CO_Master = new System.Drawing.Point(0, 0);//1 컷옵 마스터
        public System.Drawing.Point L_HZ_Master = new System.Drawing.Point(0, 0);//2 핫존 마스터
        public int L_StartPtX = 0; //핫존을 기준으로 한 시작 포인트 3 
        public int L_EndPtX = 0; //핫존을 기준으로 한 종료 포인트 4
        public double L_HZ_Ratio = 1; //최대 밝기를 기준으로 한 핫존 비율5
        public double L_CO_Ratio = 0.1;//최대 밝기를 기준으로 한 컷옵 비율
        public int L_TryCount = 0;//7 반복 횟수
        public bool L_UseLightcurve = false;//8  등조도 사용 유무
        public bool L_UseLuminance = false;//9  광도 사용 유무
        public double L_PixelResolution = 0.0081;//10 픽셀당 각도
        public bool L_isGValueUse = false;//11 G값 사용 유무
        public int L_HZ_LR = 30;//12  핫존 좌우 스펙
        public int L_HZ_UD = 30;//13 핫존 상하 스펙
        public int L_CO_LR = 10;//14  컷옵 좌우 스펙
        public int L_CO_UD = 10;//15 컷옵 상하 스펙
        public double L_CdConstant = 100;//16 광도 비례 상수 
        public int L_MaxCdSpecMin = 0;//17 최대 광도 스펙 최소값
        public int L_MaxCdSpecMax = 1000000;//18 최대 광도 스펙 최대값
        public bool L_UseCutOff = true;//19 컷옵 사용유무
        public bool L_UseOtsu = true;//20 자동 Threshold 사용 유무 옷수 스레스 홀드 사용.
        public bool L_Use_HZ_LR = true;//21 핫존 좌우 스펙 사용 유무
        public bool L_Use_HZ_UD = true;//22 핫존 상하 스펙 사용 유무
        public bool L_Use_CO_LR = true;//23 컷옵 좌우 스펙 사용 유무
        public bool L_Use_CO_UD = true;//24 컷옵 상하 스펙 사용 유무
        public bool L_Use_AIM = false; //에이밍 사용 유무
        public bool L_FLAG_AIM = false; //에이밍 모드 그리기 작업 하지 않음.
        public int L_LD_SPEC = 10; //LD 스펙 LD는 상하만 있음.
        public System.Drawing.Point L_LD_Master = new System.Drawing.Point(); //LD 마스터 
        public bool L_Use_LD = false; //LD 사용 유무
        public bool L_Use_LD_UD = true; //LD 스펙 사용 유무
        public bool L_Motor_Reverse_LR = false; //모터 좌우 역방향
        public bool L_Motor_Reverse_UD = false; //모터 상하 역방향
        public double L_Max_Cd_M = 10000;
        public double L_Min_Cd_M = 50;
        public double L_Cd_M = 20.46;
        public int L_Aim_TimeOut = 30; //에이밍 시간

        //칼라검출
        public ColorSystem CL_colorSystem = ColorSystem.RGB;
        public bool CL_RMinUse = true;
        public bool CL_RMaxUse = true;
        public bool CL_GMinUse = true;
        public bool CL_GMaxUse = true;
        public bool CL_BMinUse = true;
        public bool CL_BMaxUse = true;
        public bool CL_ExtractMinUse = true;
        public bool CL_ExtractMaxUse = true;
        public double CL_RMin = 0;
        public double CL_RMax = 0;
        public double CL_GMin = 0;
        public double CL_GMax = 0;
        public double CL_BMin = 0;
        public double CL_BMax = 0;
        public int CL_ExtractCount = 0;
        public int CL_ExtractR = 0;
        public int CL_ExtractG = 0;
        public int CL_ExtractB = 0;
        public int CL_ExtractMin = 0;
        public int CL_ExtractMax = 0;
        public int CL_Theshold = 100;
    }
    public class Result
    {
        public Result()
        {

        }
        public int CamNo = 0;
        public int ObjecNo = 0;
        public int StepNo = 0;
        public Algorithms algorithm = Algorithms.BlobAnalyze;
        public System.Drawing.Point LTPoint = new System.Drawing.Point();
        public System.Drawing.Point CTPoint = new System.Drawing.Point();
        public System.Drawing.Rectangle DetectRect = new System.Drawing.Rectangle();

        public string saveResult = "";
        public string saveMin = "";
        public string saveMax = "";

        //패턴 결과
        public double Score = 0;
        public double Angle = 0;
        public double LocationX = 0;
        public double LocationY = 0;
        public double Scale = 0;
        

        //블랍 결과
        public int PixelCount = 0;
        public int Totalblobs = 0;
        public Mat BlLabels, BlStats, BlCentroids;
        public Mat DrawResult;
        public bool BlobJudge = false;
        public System.Drawing.Point BlLocation = new System.Drawing.Point();


        public bool PatternJudge = false;
        public bool MeasureJedge = false;

        public double Length_Ret = 0;

        public bool TotalJudge = true;

        public List<int> BlobList = new List<int>();

        //배광 결과
        public System.Drawing.Point CutoffPt = new System.Drawing.Point();
        public System.Drawing.Point HotZonePt = new System.Drawing.Point();


        //색상검출
        public ColorSystem colorSystem = ColorSystem.RGB;
        public Tuple<int, int, int> ColorRGB = new Tuple<int, int, int>(0, 0, 0); //RGB 순서입
        public Tuple<int, int, int> ColorDrRGB = new Tuple<int, int, int>(0, 0, 0);
        public Tuple<float, float, float> ColorLAB = new Tuple<float, float, float>(0, 0, 0); //LAB 순서입
        public int ColorExtractCount = 0;
        public bool ColorJudge = false;
        public double Ms_Length = 0;

        //BlStats 배열에 바운딩  사각 영역이 있음. BlCentroids에 무게 중심 좌표가 있음.
    }
}
