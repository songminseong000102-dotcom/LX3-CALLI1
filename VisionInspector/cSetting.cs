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

    }
}
