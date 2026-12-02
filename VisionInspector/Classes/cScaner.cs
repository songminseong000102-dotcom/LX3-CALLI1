using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace VisionInspector
{
    public class cScaner
    {
        public SerialPort SP;

        public event Action<string> vReceive;
        public bool ISOPEN = false;
        public cScaner(string com, int baudrate)
        {
            SP = new SerialPort(com, baudrate);
            SP.NewLine = $"{Convert.ToChar(0x0d)}{Convert.ToChar(0x0a)}";
            SP.DataReceived += SP_DataReceived;
            SP.ReadTimeout = 1000;
            try
            {
                var s = SerialPort.GetPortNames();
                foreach (var m in s)
                {
                    if (string.Equals(m, com, StringComparison.OrdinalIgnoreCase) && (!SP.IsOpen))
                        SP.Open();
                }
                if (!s.Any(m => string.Equals(m, com, StringComparison.OrdinalIgnoreCase)))
                    Console.WriteLine($"scanner {com} 포트 없음");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"scanner {com} 열기 실패: {ex.Message}");
            }
            ISOPEN = SP.IsOpen;
        }

        private void SP_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string CR = $"{Convert.ToChar(0x0D)}";
            try
            {
                string data = SP.ReadLine();
                Console.WriteLine(data);
                vReceive?.Invoke(data);
            }catch
            {

            }
        }

        public void Close()
        {
            if (SP.IsOpen) SP.Close();
        }
    }
}
