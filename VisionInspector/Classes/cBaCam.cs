using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Basler.Pylon;
using System.Diagnostics;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading.Tasks;
using System.Threading;

namespace VisionInspector
{
    public class cBaCam : cCamera
    {
        private Camera CAM = null;
        private PixelDataConverter converter = new PixelDataConverter();

        public override bool CAMERAINIT(string _CAMENAME, int CAMWIDTH = 1280, int CAMHEIGHT = 1024)
        {
            CAMNAME = _CAMENAME;
            bool returnStatus = false;
            ImageList = new List<byte[]>();
            ImageBitmapList = new List<Bitmap>();
            try
            {
                List<ICameraInfo> my = Basler.Pylon.CameraFinder.Enumerate();
                //CAM = new Camera(my[CAMNUM - 1]);
                foreach (ICameraInfo iCi in my)
                {
                    if (iCi[CameraInfoKey.FriendlyName].Contains(_CAMENAME))
                    {
                        CAM = new Camera(iCi);
                        break;
                    }
                }

                if (CAM != null)
                {
                    CAM.CameraOpened += Configuration.AcquireContinuous;
                    CAM.ConnectionLost += CAM_ConnectionLost;
                    CAM.StreamGrabber.ImageGrabbed += StreamGrabber_ImageGrabbed;
                    CAM.StreamGrabber.GrabStarted += OnGrabStarted;
                    CAM.StreamGrabber.GrabStopped += StreamGrabber_GrabStopped;
                    if (CAM.IsOpen) CAM.Close();
                    CAM.Open();

                   // CAM.Parameters[PLCamera.Width].SetValue((long)CAMWIDTH, IntegerValueCorrection.None);
                    //CAM.Parameters[PLCamera.Height].SetValue((long)CAMHEIGHT, IntegerValueCorrection.None);
                    CAM.Parameters[PLCamera.GammaEnable].SetValue(false);
                    //if (_CAMENAME != "CAM1")
                    //{
                    //CAM.Parameters[PLCamera.LightSourceSelector].SetValue("Off");
                    //CAM.Parameters[PLCamera.BalanceWhiteAuto].SetValue("Off");
                    //CAM.Parameters[PLCamera.BalanceRatioSelector].SetValue("Blue");
                    //CAM.Parameters[PLCamera.BalanceRatioRaw].SetValue(105);
                    //CAM.Parameters[PLCamera.BalanceRatioSelector].SetValue("Red");
                    //CAM.Parameters[PLCamera.BalanceRatioRaw].SetValue(107);
                    //CAM.Parameters[PLCamera.BalanceRatioSelector].SetValue("Green");
                    //CAM.Parameters[PLCamera.BalanceRatioRaw].SetValue(64);

                    //}
                    //else
                    //{
                    CAM.Parameters[PLCamera.PixelFormat].TrySetValue(PLCamera.PixelFormat.BayerRG8);
                    //}
                    returnStatus = true;
                }
            }
            catch (Exception ee)
            {
                CAM.Close();
                returnStatus = false;
            }
            return returnStatus;

        }
        void StreamGrabber_GrabStopped(object sender, GrabStopEventArgs e)
        {
            OnGrabEnd();
        }

        private void OnGrabStarted(object sender, EventArgs e)
        {

        }
        // public Bitmap GrabImg = null;
        //public byte[] GrabIMG = null;
        public List<byte[]> ImageList;
        public List<Bitmap> ImageBitmapList;
        public int DisplayFrame = 0;
        void StreamGrabber_ImageGrabbed(object sender, ImageGrabbedEventArgs e)
        {
            try
            {
                IGrabResult grabResult = e.GrabResult;
                if (grabResult.IsValid)
                {
                    Console.WriteLine($"On Grabbed Event! - {CAMNAME} - {e.GrabResult.Timestamp}");
                    stopWatch.Restart();
                    var s = (byte[])grabResult.PixelData;
                    OneventGetDATA(s, CAMNAME, null);
                }
            }
            catch (Exception ee)
            {
                Console.WriteLine($"{ee.Message} _ Grab event");
            }
            finally
            {
                e.DisposeGrabResultIfClone();
            }
        }

        public override void GRAB()
        {
            try
            {
                // Start the grabbing of images until grabbing is stopped.
                CAM.Parameters[PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.SingleFrame);
                CAM.StreamGrabber.Start(1, GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
            }
            catch(Exception x)
            {
                Console.WriteLine($"{x.Message} _ GRAB");
                // ShowException(exception);
            }
        }
        public bool ContinueFlag = false;
        public override void Continue()
        {
            try
            {
                // Start the grabbing of images until grabbing is stopped.
                CAM.Parameters[PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.Continuous);
                CAM.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
                ContinueFlag = true;
            }
            catch(Exception z)
            {
                Console.WriteLine(z.Message);
                // ShowException(exception);
            }
        }

        public override void Stop()
        {
            try
            {
                // Start the grabbing of images until grabbing is stopped.
                CAM.StreamGrabber.Stop();
                MAIN.Continue = false;
                //ImageList.Clear();
                //ImageBitmapList.Clear();
                
            }
            catch
            {
                // ShowException(exception);
            }
        }


        void CAM_ConnectionLost(object sender, EventArgs e)
        {
        }

        public override void ExposureTime(int time)
        {
            if (CAM != null && CAM.IsConnected)
            {
                try
                {
                    double Shutter = (double)((time + 1) * 100);
                    CAM.Parameters[PLCamera.ExposureTimeAbs].SetValue(Shutter);
                    //CAM.Parameters[PLCamera.GainRaw].SetValue(40);
                }
                catch
                {

                }

            }
        }
        public override void SetColorType()
        {
            try
            {
                CAM.Parameters[PLCamera.PixelFormat].TrySetValue(PLCamera.PixelFormat.BayerGB8);
            }
            catch
            {

            }
        }
        public override void CloseCAM()
        {
            if (CAM != null && CAM.IsConnected)
            {
                try
                {
                    CAM.Close();
                    CAM.Dispose();
                    CAM = null;
                }
                catch(Exception se)
                {
                    Console.WriteLine(se.Message);
                }
            }
        }


    }
}
