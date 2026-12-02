using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public class cMeter
    {
        AutoResetEvent are = new AutoResetEvent(false);
        SerialPort SP = new SerialPort();
        private string METAval;

        public cMeter(string com, int baudrate)
        {
            try
            {
                SP.PortName = $"{com}";
                SP.BaudRate = baudrate;
                //SP.StopBits = StopBits.Two;
                SP.DataReceived += SP_DataReceived;
                SP.Open();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        string Station = "01";
        public string Read(string station)
        {
            byte[] msg = PM1_Send(station);
            Station = station;
            SP.Write(msg, 0, msg.Length);
            are.Reset();
            bool rec = are.WaitOne(1000);
            return rec ? METAval : "0.0";

        }

        private void SP_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Thread.Sleep(10);
            try
            {
                if (SP.BytesToRead > 13)
                {
                    SP.DiscardInBuffer();
                    are.Set();
                    return;
                }

                byte[] Rec = new byte[13];

                for (int i = 0; i < 13; i++)
                {
                    Rec[i] = 0;
                    Rec[i] = (byte)SP.ReadByte();
                }
                string msg = Encoding.Default.GetString(Rec);
                int itemp = Int32.Parse(string.Format("{0:x2}", Rec[3]) + string.Format("{0:x2}", Rec[4], 16), System.Globalization.NumberStyles.HexNumber);
                if (Station == "01")
                    METAval = string.Format("{0:F2}", itemp * 0.1d);
                else
                    METAval = string.Format("{0:F2}", itemp * 0.01d);
                are.Set();
            }
            catch
            {

            }
        }

        public byte[] PM1_Send(string station)
        {
            try
            {
                string tmp = string.Empty;
                string Temp = string.Empty;
                Temp = station + "0400000004";

                Temp = CrcMaker(Temp);

                for (int i = 0; i <= Temp.Length - 1; i++)
                {
                    tmp += Temp.Substring(i, 2) + " ";
                    i++;
                }
                byte[] PM1SendData = null;
                PM1SendData = str2byte(tmp);

                return PM1SendData;
            }
            catch
            {
                return null;
            }
        }
        //01 04 00 00 00 04 F1 C9
        public byte[] str2byte(string strValue)
        {
            try
            {


                string[] strTemp = strValue.Split(' ');
                byte[] byTest = new byte[strTemp.Length];
                byTest[byTest.Length - 1] = 0;
                try
                {
                    for (int i = 0; i < byTest.Length; i++)
                    {
                        byTest[i] = byte.Parse(strTemp[i], System.Globalization.NumberStyles.HexNumber);
                    }
                }
                catch
                {
                    return byTest;
                }
                return byTest;
            }
            catch
            {
                return null;
            }
        }

        public string CrcMaker(string str)
        {
            if (str.Length % 2 == 1 || str.Length == 0)
            {
                //cError.Add("CRC ERR");
                return "";
            }

            uint usCRC = 0xFFFF;
            byte bytTemp;

            try
            {
                for (int i = 0; i < str.Length - 1; i += 2)
                {
                    bytTemp = (byte)Convert.ToUInt32(str.Substring(i, 2), 16);
                    usCRC = Convert.ToUInt32(usCRC ^ bytTemp);

                    for (int j = 1; j < 9; j++)
                    {
                        if ((usCRC & 1) == 1)
                        {
                            usCRC = usCRC >> 1;
                            usCRC = Convert.ToUInt32(usCRC ^ Convert.ToUInt32(0xa001));
                        }
                        else
                        {
                            usCRC = usCRC >> 1;
                        }
                    }
                }

                string tempstr = Convert.ToString(usCRC, 16).ToUpper();

                return str + tempstr.Substring(2, 2) + tempstr.Substring(0, 2);
            }
            catch (Exception)
            {
                //cError.Add("CRC Error!");
                return "";
            }
        }
        public void Close()
        {
            SP.Close();
        }
    }
}
