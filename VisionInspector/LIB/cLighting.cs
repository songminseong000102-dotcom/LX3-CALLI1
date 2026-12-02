using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IngotDia
{
    public static class cLighting
    {
        private static SerialPort SP = null;

        public static void OPEN(string COM, int BaudRate)
        {
            if (SerialPort.GetPortNames().Contains("COM1"))
            {
                SP = new SerialPort(COM, BaudRate);
                SP.Open();
            }
        }
        public static readonly byte[] OnData = new byte[] { 0x32, 0x34, 0x30, 0x31, 0x32, 0x34, 0x30, 0x31 };
        public static void On()
        { 
            //0243
            //323430              A CH 전압-> 215 하면 21.5 V
            //30303030            DELAY 타임
            //303030313030        ON 타임
            //30303030            OFF 타임
            //31                  모드: 31 : ON,  30 : OFF
            //313235              B CH 전압-> 125-> 12.5 V
            //30303030
            //303030313030
            //30303030
            //31                  모드
            //D4                  CRC: HEX를 모두 더해서 하위 바이트

            //04
            //ascii 0 => 30, 1 => 31......
            List<byte> data = new List<byte>() { OnData[0], OnData[1], OnData[2], 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, OnData[3], OnData[4], OnData[5], OnData[6], 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, OnData[7] };
            List<byte> Send = new List<byte>() { 0x02, 0x43 };
            Send.AddRange(data);
            string hex = string.Format("{0:X4}", data.Sum(x => (int)x));
            byte sum = (byte)Convert.ToInt16(hex.Substring(2), 16);
            Send.Add(sum);
            Send.Add(0x04);
            //string data = $"{"323430"}3030303030303031303030303030{"31"}{"323430"}3030303030303031303030303030{"31"}";
            //string Msg = $"0243{data}{GetChkSum(data)}03";
            //MAIN.fMain.SetMsg(Msg);
            
            //SP.Write(Msg);
            if(SP != null && SP.IsOpen)
               SP.Write(Send.ToArray(), 0, Send.Count);
        }

        public static void Off()
        {
            List<byte> data = new List<byte>() { 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 };
            List<byte> Send = new List<byte>() { 0x02, 0x43 };
            Send.AddRange(data);
            string hex = string.Format("{0:X4}", data.Sum(x => (int)x));
            byte sum = (byte)Convert.ToInt16(hex.Substring(2), 16);
            Send.Add(sum);
            Send.Add(0x04);
            //string data = $"{"323430"}3030303030303031303030303030{"30"}{"323430"}3030303030303031303030303030{"30"}";
            //string Msg = $"0243{data}{GetChkSum(data)}03";
             
            SP.Write(Send.ToArray(), 0, Send.Count);
            //SP.Write(Msg);
        }

        public static void Offone()
        {
            List<byte> data = new List<byte>() { 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 };
            List<byte> Send = new List<byte>() { 0x02, 0x43 };
            Send.AddRange(data);
            string hex = string.Format("{0:X4}", data.Sum(x => (int)x));
            byte sum = (byte)Convert.ToInt16(hex.Substring(2), 16);
            Send.Add(sum);
            Send.Add(0x04);
            //string data = $"{"323430"}3030303030303031303030303030{"30"}{"323430"}3030303030303031303030303030{"30"}";
            //string Msg = $"0243{data}{GetChkSum(data)}03";
            if (SP != null && SP.IsOpen)
                SP.Write(Send.ToArray(), 0, Send.Count);
            //SP.Write(Msg);
        }

        public static void CLOSE()
        {
            if (SP != null && SP.IsOpen)
                SP.Close();
        }

        private static string GetChkSum(string msg)
        {
            int sum = 0;
            for (int i = 0; i < msg.Length; i += 2)
            {
                sum += Convert.ToInt16(msg.Substring(i, 2), 16);
            }
            return sum.ToString("X4").Substring(2);
        }
    }
}
