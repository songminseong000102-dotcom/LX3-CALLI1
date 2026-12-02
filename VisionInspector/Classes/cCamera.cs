
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;

namespace VisionInspector
{
    public class cCamera
    {
        protected Stopwatch stopWatch = new Stopwatch();

        public delegate void eventGRAB(byte[] GrabIMG, string _CAMNAME, Bitmap data);

        public event eventGRAB eventGetDATA;
        public event Action vContinueGrabStop;

        public string CAMNAME = string.Empty;
        public byte[] GrabIMG = null;
        public uint Chanel { get; set; } = 3;
        public virtual void GetCamCount()
        {
        }
        public virtual bool CAMERAINIT(string camname, int width, int height)
        {
            return true;
        }

        public virtual void SetWhiteBalanceColor()
        {
        }

        public virtual void GRAB()
        {
        }
        public virtual void Continue()
        {

        }
        public virtual void Stop()
        {

        }

        public virtual bool RunCAM()
        {
            return true;
        }

        public virtual void StopCAM()
        {

        }

        public virtual void ExposureTime(int time)
        {
        }

        public virtual void SetColorType()
        {
        }

        public virtual void CloseCAM()
        {
        }

        public virtual void DoWhiteBalance()
        {

        }

        public virtual void OneventGetDATA(byte[] GrabIMG, string CAMname, Bitmap data)
        {
            eventGetDATA?.Invoke(GrabIMG, CAMname, data);
        }

        public virtual void OnGrabEnd()
        {
            vContinueGrabStop?.Invoke();
        }
    }
}