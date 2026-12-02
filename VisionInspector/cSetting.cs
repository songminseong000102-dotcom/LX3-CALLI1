using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public static class cSetting
    {
        public static cProgramSet Set = new cProgramSet();

        public static bool Load()
        {
            string file = $@"{Application.StartupPath}\ProgramSet.xml";
            if (File.Exists(file))
            {
                Set = Set.DeSerialize(file);
                // 예전 ProgramSet.xml에는 COM 포트 항목이 없으므로, 없으면 기본값으로 한 번 추가해 저장한다.
                if (!File.ReadAllText(file).Contains("<Scan_COM>"))
                {
                    Console.WriteLine($"ProgramSet.xml에 COM 포트 항목 추가 (Scan_COM={Set.Scan_COM}, Print_COM={Set.Print_COM})");
                    Save();
                }
                return true;
            }
            else return false;
        }
        public static void Save()
        {
            string file = $@"{Application.StartupPath}\ProgramSet.xml";
            if (File.Exists(file))
            {
                File.Copy(file, $@"{Application.StartupPath}\ProgramSet.bak", true); // Copy
                File.Delete(file);
            }
            Set.Serialize(file);
        }
    }

    [Serializable]
    public class cProgramSet
    {
        public string NGTime = "0700";
        public string EndNGTime = string.Empty;
        public bool NGUse = false;
        public int PrintCount = 1;
        public double BurnMin = 0;
        public double BurnMax = 0;
        public string X = string.Empty;
        public string Y = string.Empty;
        public string PrintQty = "1";
        public int CamCount = 5;
        public string PLC_IP = "192.168.0.50";
        public int PLC_Port = 5000;
        public bool LensUse = false;
        public bool Scanuse = false;
        /// <summary>바코드 스캐너 COM 포트 (설비별로 ProgramSet.xml에서 지정)</summary>
        public string Scan_COM = "COM3";
        public int Scan_Baud = 9600;
        /// <summary>바코드 프린터 COM 포트 (설비별로 ProgramSet.xml에서 지정)</summary>
        public string Print_COM = "COM2";
        public int Print_Baud = 9600;

    }
}
