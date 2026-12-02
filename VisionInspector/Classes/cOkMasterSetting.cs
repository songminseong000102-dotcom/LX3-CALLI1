using OpenCvSharp.Dnn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace VisionInspector.Classes
{
    [Serializable]
    public class cOkMasterSetting
    {
        public string Ngtime = "";
        public bool Okbypass = false;
        public bool okmOK = false;
        public string LastDate = "";
    }
}
