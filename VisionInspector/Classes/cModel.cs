using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public enum colorMode { HLS, RGB, Extraction }
    public enum Camera_Type { RVM, SVM }
    public static class cModel
    {
        private static Dictionary<string, ModelInfo> Models = new Dictionary<string, ModelInfo>();
        /// <summary>
        /// key = "{pALC}_{ProcNo}", value = ModelInfo[카메라(셔터스피드, 각도)와 통전이름 정보]
        /// </summary>
        public static Dictionary<string, ModelInfo> ModelList { get { return Models; } }
        public static void AddModel(string ALC)
        {
            if (!Models.Keys.Contains(ALC))
            {
                Models.Add(ALC, new ModelInfo());
                for (int i = 0; i < MAIN.CamCount; i++) Models[ALC].CAM.Add(new CamModel());
            }
            //Db.SetModel(ALC, PartNo, ModelName, Position, DriveType, Cartype);
        }
        public static void DelModel(string ALC)
        {
            if (Models.Keys.Contains(ALC))
            {
                string path = $@"{MAIN.ModelFolderPath}\Models\{ALC}\";
                if (Directory.Exists(path)) Directory.Delete(path, true);
               // Db.DelModel(ALC);
                Models.Remove(ALC);
            }
        }
        public static void LoadModel()
        {
            string path = $@"{MAIN.ModelFolderPath}\Models\";
            Models.Clear();
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            foreach (var D in Directory.GetDirectories(path))
            {
                string[] str = D.Split('\\');
                string ALC = str[str.Length - 1];
                string FilePATH = $@"{D}\inspect.xml";
                ModelInfo mdif = new ModelInfo();
                if (File.Exists(FilePATH)) mdif = mdif.DeSerialize(FilePATH);
                else mdif.Serialize(FilePATH);
                Models.Add(ALC, mdif);
            }
        }
        /// <summary>
        /// \Models\{ALC}\inspect.xml의 정보를 Models(ModelList)에 담는 메소드
        /// </summary>
        /// <param name="ALC"></param>
        /// <param name="Clear"></param>
        public static void LoadModel(string ALC, bool Clear = false)
        {
            string path = $@"{MAIN.ModelFolderPath}\Models\";
            if(Clear) Models.Clear();
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            path = $@"{path}{ALC}\";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            string FilePATH = $@"{path}inspect.xml";
            ModelInfo mdif = new ModelInfo();
            if (File.Exists(FilePATH)) mdif = mdif.DeSerialize(FilePATH);
            else mdif.Serialize(FilePATH);
            Models.Add(ALC, mdif);
        }

        public static void SaveModel()
        {
            string folder = $@"{MAIN.ModelFolderPath}\Models\";
            foreach (var m in Models)
            {
                if (!Directory.Exists($@"{folder}{m.Key}"))
                    Directory.CreateDirectory($@"{folder}{m.Key}");
                string file = $@"{folder}{m.Key}\inspect.xml";
                if (File.Exists(file))
                {
                    //File.Copy(file, $@"{folder}{m.Key}\inspect_BackUp.xml"); // Copy
                    File.Delete(file);
                }
                m.Value.Serialize(file);
                //File.Delete($@"{folder}{m.Key}\inspect_BackUp.xml"); // Copy
            }
        }
        /// <summary>
        /// \Models\{ALC}\inspect.xml에 해당 정보를 저장. 있던 xml은 지우고 새로 생성.
        /// </summary>
        /// <param name="ALC"></param>
        public static void Save(string ALC)
        {
            string path = $@"{MAIN.ModelFolderPath}\Models\";
            string file = $@"\inspect.xml";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            path = $@"{path}{ALC}";
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            file = path + file;
            if (File.Exists(file))
            {
                //File.Copy(file, $@"{path}{ALC}\inspect_BackUp.xml"); // Copy
                File.Delete(file);
            }
            Models[ALC].Serialize(file);
            //File.Delete($@"{path}{ALC}\inspect_BackUp.xml"); // Copy
        }
    }
    /// <summary>
    /// 카메라(셔터스피드, 각도)와 통전이름 정보
    /// </summary>
    [Serializable]
    public class ModelInfo
    {
        /// <summary>
        /// 카메라(셔터 스피드, 각도) 리스트
        /// </summary>
        public List<CamModel> CAM = new List<CamModel>();
        /// <summary>
        /// 통전 이름 리스트
        /// </summary>
        public List<string> CurrentList = new List<string>();
    }
   
    /// <summary>
    /// 카메라 정보 구조체(셔터스피드, 각도)
    /// </summary>
    [Serializable]
    public class CamModel : ICloneable
    {
        public CamModel(int shutter, int camangle)
        {
            Shutter = shutter;
            CamAngle = camangle;
        }
        public CamModel()
        {

        }
        /// <summary>
        /// 검사정보 변수
        /// </summary>
        public List<cInspection> Inspections = new List<cInspection>();
        public cRoi ROI = new cRoi();
        //public List<StepVal> Step = new List<StepVal>();
        public int Shutter = 1;
        public int CamAngle = 0;

        public object Clone()
        {
            CamModel clone = new CamModel();
            clone.Shutter = Shutter;
            clone.CamAngle = CamAngle;
            // clone.Step = (List<StepVal>)Step.Clone();
            clone.Inspections = (List<cInspection>)Inspections.Clone();
            clone.ROI = (cRoi)ROI.Clone();
            return clone;
        }
    }
    [Serializable]
    public class StepVal : ICloneable
    {
        public StepVal(int shutter, int camangle)
        {
            Shutter = shutter;
            CamAngle = camangle;
        }
        public StepVal()
        {

        }
        public int Shutter = 1;
        public int CamAngle = 0;
        public List<cInspection> Inspections = new List<cInspection>();
        public cRoi ROI = new cRoi();
        public object Clone()
        {
            StepVal clone = new StepVal();
            clone.Shutter = Shutter;
            clone.CamAngle = CamAngle;
            clone.Inspections = (List<cInspection>)Inspections.Clone();
            return clone;
        }
    }

    /// <summary>
    /// 검사정보 클래스
    /// </summary>
    [Serializable]
    public class cInspection : ICloneable
    {
        public cRoi Roi;
        public cInspection(int objNo, cRoi roi, int Camno)
        {
            Roi = roi;
            Roi.ObjNo = objNo;
            ObjNo = objNo;
            CamNo = Camno;
            //StepNo = Stepno;
        }

        //public cInspection(int objNo, int Camno)
        //{
        //    ObjNo = objNo;
        //    CamNo = Camno;
        //}

        public cInspection()
        {

        }

        /// <summary>
        /// 카메라 번호
        /// </summary>
        public int CamNo = 0;
        /// <summary>
        /// ROI 번호
        /// </summary>
        public int ObjNo = 1;
        /// <summary>
        /// 알고리즘
        /// </summary>
        public Algorithms Algorithm = Algorithms.BlobAnalyze;

        //public int StepNo = 0;
        /// <summary>
        /// 임계값 기본값[=100]
        /// </summary>
        public int Threshold = 100;
        /// <summary>
        /// 밝기, 패턴, 블랍, 위치 min 기본값[=100]
        /// </summary>
        public int Min = 100;
        /// <summary>
        /// 밝기, 패턴, 위치 max 기본값[=200]
        /// </summary>
        public int Max = 200;
        /// <summary>
        /// 색상모드[기본=RGB]
        /// </summary>
        public bool B_TotalPixelMinUse = true;
        public bool B_TotalPixelMaxUse = true;
        public bool B_TotalBlobCountMinUse = false;
        public bool B_TotalBlobCountMaxUse = false;
        public bool B_LocXMinUse = false;
        public bool B_LocXMaxUse = false;
        public bool B_LocYMinUse = false;
        public bool B_LocYMaxUse = false;
        public Point B_Base_Point = new System.Drawing.Point();
        public int B_Open = 0;
        public int B_Close = 0;
        public int B_BlobfilterMin = 0;
        public int B_BlobfilterMax = 0;
        public int B_MIN = 0;
        public int B_MAX = 0;
        public int B_Loc_X_Min = 0;
        public int B_Loc_X_Max = 0;
        public int B_Loc_Y_Min = 0;
        public int B_Loc_Y_Max = 0;
        public colorMode ColorMode = colorMode.RGB;
        public bool isReverse = false;
        /// <summary>
        /// 패턴, 위치 smoothness
        /// </summary>
        public int Smooth = 0;
        /// <summary>
        /// R min
        /// </summary>
        public double cl1Min = 0;
        /// <summary>
        /// R max
        /// </summary>
        public double cl1Max = 0;
        /// <summary>
        /// G min
        /// </summary>
        public double cl2Min = 0;
        /// <summary>
        /// G max
        /// </summary>
        public double cl2Max = 0;
        /// <summary>
        /// B min
        /// </summary>
        public double cl3Min = 0;
        /// <summary>
        /// B max
        /// </summary>
        public double cl3Max = 0;

        public bool CL_RMinUse = true;
        public bool CL_RMaxUse = true;
        public bool CL_GMinUse = true;
        public bool CL_GMaxUse = true;
        public bool CL_BMinUse = true;
        public bool CL_BMaxUse = true;
        public bool CL_ExtractMinUse = true;
        public bool CL_ExtractMaxUse = true;
        public int CL_ExtractCount = 0;
        public int CL_ExtractR = 0;
        public int CL_ExtractG = 0;
        public int CL_ExtractB = 0;
        public int CL_ExtractMin = 0;
        public int CL_ExtractMax = 0;
        public int CL_ThesholdL = 100;
        public int CL_ThesholdH = 255;
        public bool CL_OutRange = false;

        public bool isSequence = false;
        public int Group = 1;
        public string Name = string.Empty;
        public string PointNo = string.Empty;
        public int Seq = 1;
        public bool UseOffset = false;
        /// <summary>
        /// Blob검사 최소 개수
        /// </summary>
        public int MinRadius = 1;
        /// <summary>
        /// 위치 x MIN
        /// </summary>
        public int locXMin = 0;
        /// <summary>
        /// 위치 y MIN
        /// </summary>
        public int locYMin = 0;
        /// <summary>
        /// 위치 x MAX
        /// </summary>
        public int locXMax = 0;
        /// <summary>
        /// 위치 y MAX
        /// </summary>
        public int locYMax = 0;
        /// <summary>
        /// 위치 x 오프셋
        /// </summary>
        public int locOffsetX = 0;
        /// <summary>
        /// 위치 y 오프셋
        /// </summary>
        public int locOffsetY = 0;
        /// <summary>
        /// 패턴, 위치 검출범위 각도(negative)
        /// </summary>
        public double DetectAngleB = 0;
        /// <summary>
        /// 패턴, 위치 검출범위 각도(positive)
        /// </summary>
        public double DetectAngleE = 0;
        /// <summary>
        /// 패턴, 위치 검출영역 크기
        /// </summary>
        public double DetectRange = 0;

        public double PtAngleSpec = 10;
        public bool PtUseScoreMin = true;
        public bool PtUseScoreMax = true;
        public bool PtUseLocXMin = true;
        public bool PtUseLocXMax = true;
        public bool PtUseLocYMin = true;
        public bool PtUseLocYMax = true;
        public bool PtUseAngle = true;

        public bool isNgMaster = false;// NG마스터
        public bool isCurrent = false; // 통전
        public string CurName = "";// 통전 이름
        public bool TypeA = true;
        /// <summary>
        /// 밝기 반전
        /// </summary>
        public bool BrReverse = false;
        /// <summary>
        /// 최대 임계값
        /// </summary>
        public int ThresholdMAX = 255;
        /// <summary>
        /// 패턴 반전
        /// </summary>
        public bool PtReverse = false;
        public double PtTimeOut = 1000;
        public string Path = string.Empty;

        public double pxResolution = 1;
        public int Direction = 0;

        public double Ms_Length_Min = 0;
        public double Ms_Length_Max = 100;
        public bool Ms_Length_Min_Use = true;
        public bool Ms_Length_Max_Use = true;
        public bool B_DelOutLine;


        public int Loc_Th_MIN = 100;
        public int Loc_Th_MAX = 255;
        public int Loc_Pixel_MIN = 100;
        public int Loc_Pixel_MAX = 1000;
        public int Length_MIN = 0;
        public int Length_MAX = 0;
        public bool LenSYorX = false;
        public bool EdgeMINUse = false;
        public bool EdgeMAXUse = false;
        public string AIPartsType;

        public object Clone()
        {
            cInspection clone = new cInspection();
            //clone.Roi = (cRoi)Roi.Clone();
            clone.CamNo = CamNo;
            clone.ObjNo = ObjNo;
            //clone.StepNo = StepNo;
            clone.Algorithm = Algorithm;
            clone.Threshold = Threshold;
            clone.Min = Min;
            clone.Max = Max;
            clone.ColorMode = ColorMode;
            clone.isReverse = isReverse;
            clone.Smooth = Smooth;
            clone.cl1Min = cl1Min;
            clone.cl1Max = cl1Max;
            clone.cl2Min = cl2Min;
            clone.cl2Max = cl2Max;
            clone.cl3Min = cl3Min;
            clone.cl3Max = cl3Max;
            clone.isSequence = isSequence;
            clone.Group = Group;
            clone.Seq = Seq;
            clone.UseOffset = UseOffset;
            clone.MinRadius = MinRadius;
            clone.locXMin = locXMin;
            clone.locYMin = locYMin;
            clone.locXMax = locXMax;
            clone.locYMax = locYMax;
            clone.locOffsetX = locOffsetX;
            clone.locOffsetY = locOffsetY;
            clone.PointNo = PointNo;
            clone.Name = Name;
            clone.DetectAngleB = DetectAngleB;
            clone.DetectAngleE = DetectAngleE;
            clone.DetectRange = DetectRange;
            clone.isNgMaster = isNgMaster;//NG마스터
            clone.TypeA = TypeA;
            clone.BrReverse = BrReverse;
            clone.ThresholdMAX = ThresholdMAX;
            clone.PtReverse = PtReverse;
            clone.PtTimeOut = PtTimeOut;
            clone.Loc_Th_MIN = Loc_Th_MIN;
            clone.Loc_Th_MAX = Loc_Th_MAX;
            clone.Loc_Pixel_MIN = Loc_Pixel_MIN;
            clone.Loc_Pixel_MAX = Loc_Pixel_MAX;
            clone.LenSYorX = LenSYorX;
            clone.EdgeMINUse = EdgeMINUse;
            clone.EdgeMAXUse = EdgeMAXUse;
            return clone;
        }
    }
}
