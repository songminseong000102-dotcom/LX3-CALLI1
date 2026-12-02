using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;

namespace VisionInspector
{
    public static class BPrint
    {
        private static SerialPort Sp = null;
        //private static List<ProductInfo> info;
        private static string filename = $@"{Application.StartupPath}\ProductInfo.xml";
        public static bool ISOPEN = false;

        public static void Init(string com, int baudrate)
        {
            Sp = new SerialPort(com, baudrate);
            //Sp.DataBits = 8;
            //Sp.Parity = Parity.None;
            //Sp.StopBits = StopBits.One;
            //Sp.RtsEnable = false;

            try
            {
                var s = SerialPort.GetPortNames();
                foreach (var m in s)
                {
                    if (string.Equals(m, com, StringComparison.OrdinalIgnoreCase) && (!Sp.IsOpen))
                        Sp.Open();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"barcode {com} 열기 실패: {ex.Message}");
            }
            ISOPEN = Sp.IsOpen;
            Console.WriteLine($"barcode {com} "+ISOPEN);
        }

        public static void Write(string script)
        {
            if (Sp.IsOpen)
                Sp.Write(script);
        }

        /// <summary>
        /// 최종 바코드 라벨을 출력한다.
        /// </summary>
        /// <param name="alc">ALC 코드</param>
        /// <param name="ModelName">모델명</param>
        /// <param name="serial">시리얼번호</param>
        /// <param name="partno">파트넘버</param>
        /// <peram name="PrdCount">순번</peram>
        /// <returns>프린터로 보낸 ZPL 문자열 (스캔 테스트 화면 표시용)</returns>
        public static string DoPrint(string alc, string serial, string partno,string spec, string CODE, bool ManualPrint = false, bool isProcBarcode = false, string prd = "01", string Qty = "1")
        {
            var P = partno.Split('-');
            DateTime dateTime = DateTime.Now;
            string script = string.Empty;
            script += $"^XA^LH {cSetting.Set.X},{cSetting.Set.Y}";
            script += $"^FO10,10^BY2,1^BCN,65,N,N,N^FD{alc}^FS";
            script += $"^FO180,25,50^AD50,50^FD{alc}^FS";
            script += $"^FO10,80^AD20,20^FD{spec}^FS";
            script += $"^FO10,100^AD20,20^FD{partno}^FS";
            script += $"^FO200,100^AD20,20^FD{CODE}^FS";
            script += $"^FO10,120^AD10,10^FD{dateTime.ToString("yyyy-MM-dd HH:mm:ss")}^FS";
            script += $"^XZ";




            /*      string script = string.Empty;
                    script = $"^XA^PON^LH{cSetting.Set.X},{cSetting.Set.Y}^FO150,10^BQN,2,4^FDMA,{serial}^FS"; //2
                    script += $"^FO40,40^AD,54,24^FD{alc}^FS"; //3
                    script += $"^FO40,115^AD,15,12^FD{partno}^FS"; //4
                    script += $"^FO40,155^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS"; //5
                    script += $"^FO165,155^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("HH:mm:ss")}^FS"; //6
                    script += $"^FO40,135^AD,15,12^FD{serial}^FS^PQ1^XZ";*/


            //script = $"^XA^PON^LH{cSetting.Set.X},{cSetting.Set.Y}";
            //script += $"^FO10,10^BXN,3,200,0,0,1,~^FH\\^FD[)>\\1E06\\1DVU001\\1DP{partno}\\1DS\\1DE\\1DT{DateTime.Now.ToString("yyMMdd")}MX5AA{serial}\\1DC{alc}\\1D\\1E\\04^FS";
            //script += $"^FO200,10^BY1^B3N,50,70,N,N^FD{alc}^FS";
            //script += $"^FO115,30^A045,45^FDMX5^FS";
            //script += $"^FO10,120^A025,25^FD{partno}^FS";
            //script += $"^FO10,150^A020,20^FD{DateTime.Now.ToString("yyMMdd")}MX5AA{serial}^FS";
            //script += $"^FO200,88^A040,40^FD{alc}^PQ{Qty}^FS";
            //script += $"^XZ";


            if (Sp != null && Sp.IsOpen)
            Sp.Write(script);
            Console.WriteLine(script);
            return script;
        }
        /// <summary>
        /// [CALLI1] 스캔한 피스 바코드 원본을 그대로 출력한다. (Code128 바코드 + 바로 아래 가운데 바코드 텍스트)
        /// </summary>
        /// <param name="piece">스캔한 피스 바코드 원본</param>
        /// <returns>프린터로 보낸 ZPL 문자열 (스캔 테스트 화면 표시용)</returns>
        public static string DoPrintPiece(string piece)
        {
            // ^FH_ : 데이터 안의 ^ ~ _ 문자가 ZPL 명령으로 해석되지 않도록 16진 이스케이프
            string data = piece.Replace("_", "_5F").Replace("^", "_5E").Replace("~", "_7E");
            string script = string.Empty;
            script += $"^XA^LH {cSetting.Set.X},{cSetting.Set.Y}";
            // 1D 바코드(Code128) + 바로 아래 가운데에 바코드 텍스트 (^BC 4번째 값 Y = 프린터가 해석줄을 찍음)
            script += $"^FO10,10^BY2,1^BCN,65,Y,N,N^FH_^FD{data}^FS";
            script += $"^XZ";

            if (Sp != null && Sp.IsOpen)
                Sp.Write(script);
            Console.WriteLine(script);
            return script;
        }

        public static void DoManualPrint(string alc, string serial, string partno, string spec, string CODE, string Qty)
        {
            DateTime dateTime = DateTime.Now;
            string script = string.Empty;
            script += $"^XA^LH {cSetting.Set.X},{cSetting.Set.Y}";
            script += $"^FO10,10^BY2,1^BCN,65,N,N,N^FD{alc}^FS";
            script += $"^FO180,25,50^AD50,50^FD{alc}^FS";
            script += $"^FO10,80^AD20,20^FD{spec}^FS";
            script += $"^FO10,100^AD20,20^FD{partno}^FS";
            script += $"^FO2000,100^AD20,20^FD{CODE}^FS";
            script += $"^FO10,120^AD10,10^FD{dateTime.ToString("yyyy-MM-dd HH:mm:ss")}^FS";
            script += $"^PQ{Qty}^XZ";
            if (Sp.IsOpen)
                Sp.Write(script);
        }
        //internal static void DoManualPrintMat(string alc, string serial, string partno, string a, string b)
        //{
        //    string script = string.Empty;
        //    script = $"^XA^PON^LH260,10^FO50,10^BQN,2,4^FDMM,A{alc}_VISION^FS"; //2
        //    script += $"^FO150,20^AD,54,24^FD{alc}^FS"; //3
        //    script += $"^FO140,90^AD,15,12^FD{partno}^FS"; //4
        //    script += $"^FO40,145^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS"; //5
        //    script += $"^FO165,145^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("HH:mm:ss")}^FS"; //6
        //    script += $"^FO40,115^AD,15,12^FD{alc}{DateTime.Now.ToString("yyyyMMdd")}M^FS^PQ1^XZ";

        //    if (Sp.IsOpen)
        //        Sp.Write(script);
        //    cnt++;
        //}

        public static int cnt = 1;
       /* public static void DoManualPrint(string alc, string serial, string partno, bool ManualPrint = false)
        {
            string script = string.Empty;

            // 2020.10.01 VISION OK로 변경
            //script = $"^XA^PON^LH260,10^FO40,10^BQN,2,4^FDMM,A{alc}^FS"; //2
            // script += $"^FO135,45^AC,30,10^FD{alc}^FS"; //3
            // script += $"^FO40,125^AD,15,12^FD{partno}^FS"; //4
            // script += $"^FO40,165^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS"; //5
            // script += $"^FO165,165^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("HH:mm:ss")}^FS"; //6
            // script += $"^FO40,145^AD,15,12^FD{serial}M^FS^PQ1^XZ";


            //script = $"^XA^PON^LH260,10^FO40,10^BQN,2,4^FDMM,A{alc}^FS"; //2
            // script += $"^FO135,45^AC,30,10^FD{alc}^FS"; //3
            // script += $"^FO40,125^AD,15,12^FD{partno}^FS"; //4
            // script += $"^FO40,165^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS"; //5
            // script += $"^FO165,165^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("HH:mm:ss")}^FS"; //6
            // script += $"^FO40,145^AD,15,12^FD{serial}M^FS^PQ1^XZ";

            script = $"^XA^LH260,10^FO40,50 ^AD,54,24 ^FDVISION OK^FS";
            script += $"^FO40,145^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS"; //5
            script += $"^FO40,165^AD,10,10^CI13^FR^FD{DateTime.Now.ToString("HH: mm: ss")}^FS^XZ";

            if (Sp.IsOpen)
                Sp.Write(script);
        }*/
        /// <summary>
        /// 최종 용기 바코드 라벨을 출력한다.
        /// </summary>
        /// <param name="Groupcode">품번</param>
        /// <param name="Seq">순번</param>
        /// <param name="alc">모델명</param>
        /// <param name="pltqty">적입수량</param>
        public static string work;
        //public static void DoPalPrint(string Groupcode, string Seq, string alc, string pltqty, string Line = "LF")
        //{
        //    string script = null;
        //    var NAME = cINI.INIREAD2("ECO", "NAME");
        //    if (string.IsNullOrEmpty(NAME))
        //    {
        //        cINI.INIWRITE2("ECO", "NAME", "ECO");
        //    }
        //    work = NAME;
        //    if (Line == "LF")
        //    {
        //        script = $"^XA^PON ^LH{MAIN.X},{MAIN.Y}^FO20,10 ^BXN,3,200 ^FD{work}A{Groupcode.PadLeft(18)}{DateTime.Now.ToString("yyyyMMdd")}{Seq}FDS  {alc.PadRight(8)}{pltqty.PadLeft(8, ' ')}^FS";
        //        script += $"^FO105,15 ^A0,25,25 ^FD{Groupcode} ^FS";
        //        script += $"^FO112,40 ^A2,15,10 ^FD{DateTime.Now.ToString("yyyyMMdd")}^FS";
        //        script += $"^FO90,60 ^A2,15,15^FD {Seq} {pltqty}^FS";
        //        script += $"^FO112,80 ^A2,35,20 ^FDA ^FS";
        //        script += $"^FO142,85 ^A2,10,10 ^FDFDS ^FS^XZ";
        //    }
        //    else
        //    {
        //        script = $"^XA^PON ^LH 220,15 ^FO10,5 ^BXN,4,200 ^FD{work}A{Groupcode.PadLeft(18)}{DateTime.Now.ToString("yyyyMMdd")}{Seq}FDS  {alc.PadRight(8)}{pltqty.PadLeft(8, ' ')}^FS";
        //        script += $"^FO145,15 ^AF,15,15 ^FD{Groupcode} ^FS";
        //        script += $"^FO145,40 ^A2,15,10 ^FD{DateTime.Now.ToString("yyyyMMdd")}^FS";
        //        script += $"^FO130,60 ^A2,15,15^FD {Seq} {pltqty}^FS";
        //        script += $"^FO145,80 ^A2,35,20 ^FDA ^FS";
        //        script += $"^FO175,85 ^A2,10,10 ^FDFDS ^FS^XZ";
        //    }
        //    if (Sp.IsOpen)
        //        Sp.Write(script);
        //}

        //internal static void DoPrintEmpty(string PartNo)
        //{
        //    string script = $"^XA^PON^LH{MAIN.X},{MAIN.Y}^FO20,20^BQN,2,5^FDMM,A{PartNo}^FS";
        //    script += $"^FO130,70^A0,15,15^FD{PartNo}^FS^XZ";


        //    Sp.Write(script);
        //}

        public static void Close()
        {
            if (Sp != null && Sp.IsOpen)
                Sp.Close();
        }

        //public static void LastPrint(string alc, string partno)
        //{
        //    string script = $"^XA^LH{MAIN.X},{MAIN.Y}^FO20,20^AD15,15^FD{partno}^FS ";
        //    script += $"^FO20,40^BY3^BCN,70,N,N,N^FD{alc}^FS";
        //    script += $"^FO20,115^AD35,35^FD{alc}^FS";
        //    script += $"^FO125,115^AD10,10^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS";
        //    script += $"^FO125,135^AD10,10^FD{DateTime.Now.ToString("HH:mm:ss")}^XZ";

        //    Sp.Write(script);
        //}
        
        // jhlee 20210211  SBW 부품바코드 3개 적용 하도록 수정.
        /// <summary>
        /// HMC바코드
        /// </summary>
        /// <param name="Serial"></param>
        /// <param name="PartNo"></param>
        /// <param name="ALC"></param>
        /// <param name="Manual"></param>
        /// <returns></returns>
        static public bool HMCBarcode(string Serial, string PartNo, string ALC, List<string> RBar = null, bool Manual = false)
        {
            if(RBar != null)
              Console.WriteLine($"Read BarCode Count = {RBar.Count}");

            var S = PartNo.Split('-');
            string script = string.Empty;
            if (RBar.Count == 1)
            {
                Console.WriteLine($"RBar Count 1 실행");
                var R1 = RBar[0].Split((Convert.ToChar(0x1D)));

                script = $"^XA^LH260,10";
                script += $"^FO10,30^BXN,3,200,0,0,1,~^FH\\^FD[)>\\1E06\\1DVAIY1\\1DP{PartNo.Replace("-","")}\\1DSQ019{ALC}\\1DEHS2L0314\\1DT{DateTime.Now.ToString("yyMMdd")}M1APA{Serial}\\1D\\1E\\04";
                //script += $"#[)>\\1E06\\1D{R1[1]}\\1D{R1[2]}\\1D{R1[3]}\\1D{R1[4]}\\1D\\1E\\04^FS";
                script += $"#[)>\\1E06\\1D{R1[1]}\\1D{R1[2]}\\1D{R1[3]}\\1D\\1E\\04^FS";
                script += $"^FWN^FO10,170^AD30,30^FD{ALC}^FS";
                script += $"^FWB^FO150,30^AP10,10^FD{PartNo.Replace("-", "")}^FS";
                script += $"^FWB^FO170,30^AP5,5^FD{Serial}^FS";
                script += $"^FWB^FO190,30^AB10,10^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS";
                if (Manual) script += $"^FWB^FO210,60^AB10,10^FD#^FS";
                script += $"^FWB^FO210,30^AB10,10^FD{DateTime.Now.ToString("HH:mm:ss")}^FS^XZ";
                
            }
            else if (RBar.Count == 2)
            {
                var R1 = RBar[0].Split((Convert.ToChar(0x1D)));
                var R2 = RBar[1].Split((Convert.ToChar(0x1D)));

                script = $"^XA^LH260,10";
                script += $"^FO10,30^BXN,2,200,0,0,1,~^FH\\^FD[)>\\1E06\\1DVAIY1\\1DP{PartNo.Replace("-", "")}\\1DSQ019{ALC}\\1DEHS2L0314\\1DT{DateTime.Now.ToString("yyMMdd")}M1APA{Serial}\\1D\\1E\\04";
                script += $"#[)>\\1E06\\1D{R1[1]}\\1D{R1[2]}\\1D{R1[3]}\\1D\\1E\\04";
                script += $"#[)>\\1E06\\1D{R2[1]}\\1D{R2[2]}\\1D{R2[3]}\\1D\\1E\\04^FS";
                script += $"^FWN^FO10,165^AD30,30^FD{ALC}^FS";
                script += $"^FWB^FO150,30^AP10,10^FD{PartNo.Replace("-", "")}^FS";
                script += $"^FWB^FO170,30^AP5,5^FD{Serial}^FS";
                script += $"^FWB^FO190,30^AB10,10^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS";
                if (Manual) script += $"^FWB^FO210,60^AB10,10^FD#^FS";
                script += $"^FWB^FO210,30^AB10,10^FD{DateTime.Now.ToString("HH:mm:ss")}^FS^XZ";
            }
            //PSW 2021.02.11 바코드 3개 출력으로 수정
            else if (RBar.Count == 3)
            {
                Console.WriteLine($"RBar Count 3 실행");
                var R1 = RBar[0].Split((Convert.ToChar(0x1D)));
                var R2 = RBar[1].Split((Convert.ToChar(0x1D)));
                var R3 = RBar[2].Split((Convert.ToChar(0x1D)));
                Console.WriteLine($"R1 - {R1[1]} , {R1[2]} , {R1[3]} , {R1[4]}");
                Console.WriteLine($"R2 - {R2[1]} , {R2[2]} , {R2[3]} , {R2[4]}");
                Console.WriteLine($"R3 - {R3[1]} , {R3[2]} , {R3[3]} , {R3[4]}");
                script = $"^XA^LH260,10";
                script += $"^FO20,30^BXN,3,200,0,0,1,~^FH\\^FD[)>\\1E06\\1DVAIY1\\1DP{PartNo.Replace("-", "")}\\1DSQ019{ALC}\\1DEHS2L0314\\1DT{DateTime.Now.ToString("yyMMdd")}M1APA{Serial}\\1D\\1E\\04";
                script += $"#[)>\\1E06\\1D{R1[1]}\\1D{R1[2]}\\1D{R1[3]}\\1D\\1E\\04";
                script += $"#[)>\\1E06\\1D{R2[1]}\\1D{R2[2]}\\1D{R2[3]}\\1D\\1E\\04";
                script += $"#[)>\\1E06\\1D{R3[1]}\\1D{R3[2]}\\1D{R3[3]}\\1D\\1E\\04^FS";
                script += $"^FWN^FO180,145^AD30,30^FD{ALC}^FS";
                script += $"^FWB^FO180,30^AP10,10^FD{PartNo.Replace("-", "")}^FS";
                script += $"^FWB^FO200,30^AP5,5^FD{Serial}^FS";
                script += $"^FWB^FO220,30^AB10,10^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS";
                if (Manual) script += $"^FWB^FO240,60^AB10,10^FD#^FS";
                script += $"^FWB^FO240,30^AB10,10^FD{DateTime.Now.ToString("HH:mm:ss")}^FS^XZ";
                Console.WriteLine(script);

            }

            // var R3 = RBar[2].Split((Convert.ToChar(0x1D)));
            //var R4 = RBar[3].Split((Convert.ToChar(0x1D)));


            //string script = $"^XA^LH{X},{Y}^FO20,20^AD20,20^FD{serial}^FS";
            //script += $"^FO20,40^BY3^BCN,70,N,N,N^FD{alc}^FS";
            //script += $"^FO20,115^AD55,55^FD{alc}^FS";
            //script += $"^FO135,115^AD20,20^FD{DateTime.Now.ToString("yyyy-MM-dd")}^FS";
            //script += $"^FO135,135^AD20,20^FD{DateTime.Now.ToString("HH:mm:ss")}^FS";
            //script += $"^XZ";
            //GS 1D    RS 1E
            //[)>06VEJJ7P467W0S1100SPPJT200907ABB1A0020   sbw
            //[)>06VKM54P97250S2JA0 PPJSQ051SJAJT200910CS21A2009105336    heater 


            //[)>06VAIY1P84604 - S2480XHHSG48HEHS2L0314T201011M1APAG48H2010110001#[)>06VKM54P97250S2JA0 PPJSQ051SJAJT200910CS21A2009105343#[)>06VEJJ7P467W0S1100SPPJT200907ABB1A0018

            try
            {
                //print.Write($"^XA^LH{INI.Read("Print", "LH_X")},{INI.Read("Print", "LH_Y")}^FO100,100^BQN,2,3^FDQA,{Serial}^FS^XZ");
                Sp.Write(script);
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
    }

    [Serializable]
    public class ProductInfo
    {
        public string ALC = string.Empty;
        public int PrdCount = 0;
    }
}