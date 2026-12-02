using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace VisionInspector
{
    class cCizen_POC : cCamera
    {
        private static GrabberApi Grabber = new GrabberApi();
        private static string CamName = string.Empty;

        public override bool CAMERAINIT(string camname, int width, int height)
        {
            CamName = camname;
            //Grabber = new GrabberApi();
            Grabber.ImgUpdate += Grabber_ImgUpdate;
            return true;
        }

        private void Grabber_ImgUpdate(object sender, EventArgs e)
        {

            OneventGetDATA(null, CamName, (Bitmap)Grabber.img_bmp);
        }

        public override bool RunCAM()
        {
           return Grabber.BringUp() == 0;
        }

        public override void StopCAM()
        {
           Grabber.BringOff();
        }


        public override void GRAB()
        {
            Grabber.CaptureSingle();
        }

        public override void Continue()
        {
             Grabber.CaptureContinues();
        }

        public override void CloseCAM()
        {
            Grabber.Close();
        }

        public override void Stop()
        {
            Grabber.Close();
        }
    }
}
