using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisionInspector
{
    public class cILL
    {
        SerialPort SP = null;
        public bool IsOn = false;
        public bool Isuse = false;
        public cILL(string COM, int BaudRate)
        {
            SP = new SerialPort(COM, BaudRate);
            try
            {
                SP.Open();
            }
            catch(Exception ee)
            {
                if (COM != "COM20") 
                {
                    //cError.Add($"{ee.Message} - {COM} ILL 연결 실패");
                    //cError.Add($"{ee.Message} - {COM} ILL connection failure");// 2020-04-07 이재문 수정
                    Isuse = true;
                }
            }
        }
        public bool IsOpen()
        {
            if (SP == null) return false;
            return SP.IsOpen;
        }
        public void On()
        {
            List<byte> data = new List<byte>() { 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31 };
            List<byte> Send = new List<byte>() { 0x02, 0x43 };
            Send.AddRange(data);
            string hex = string.Format("{0:X4}", data.Sum(x => (int)x));
            byte sum = (byte)Convert.ToInt16(hex.Substring(2), 16);
            Send.Add(sum);
            Send.Add(0x04);
            if (SP != null && SP.IsOpen)
            {
                SP.Write(Send.ToArray(), 0, Send.Count);
                IsOn = true;
            }
            else if(Isuse)
            {
                //cError.Add("ILL 연결 실패");
                //cError.Add("ILL connection failure");// 2020-04-07 이재문 수정
            }
        }
        public void Off()
        {
            List<byte> data = new List<byte>() { 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x32, 0x34, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 };
            List<byte> Send = new List<byte>() { 0x02, 0x43 };
            Send.AddRange(data);
            string hex = string.Format("{0:X4}", data.Sum(x => (int)x));
            byte sum = (byte)Convert.ToInt16(hex.Substring(2), 16);
            Send.Add(sum);
            Send.Add(0x04);
            if (SP != null && SP.IsOpen)
            {
                SP.Write(Send.ToArray(), 0, Send.Count);
                IsOn = false;
            }
            else if (Isuse)
            {
                //cError.Add("ILL 연결 실패");
                //cError.Add("ILL connection failure");// 2020-04-07 이재문 수정
            }
        }

        public void Close()
        {
            if (SP != null && SP.IsOpen)
                SP.Close();
        }

        private string GetChkSum(string msg)
        {
            int sum = 0;
            for(int i = 0; i < msg.Length; i+=2)
            {
                sum += Convert.ToInt16(msg.Substring(i, 2), 16);
            }
            return sum.ToString("X4").Substring(2);
        }
    }
}
