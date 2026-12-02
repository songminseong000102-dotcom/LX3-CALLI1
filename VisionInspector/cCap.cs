using QCAP.NET.X64;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    class cCap : cCamera
    {
        public ulong m_hCapDev;                     // STREAM CAPTURE DEVICE

        public uint m_hCloneCapDev;               // CLONE STREAM CAPTURE DEVICE
        public bool m_bNoSignal = false;
        public string m_strFormatChangedOutput = string.Empty;
        string m_strChipName = "TW6802 PCI";


        EXPORTS.PF_NO_SIGNAL_DETECTED_CALLBACK m_pNoSignalDetectedCB;
        EXPORTS.PF_SIGNAL_REMOVED_CALLBACK m_pSignalRemovedCB;
        EXPORTS.PF_SNAPSHOT_STREAM_CALLBACK m_StreamCallBack;

        public delegate void dImageData(byte[] IMG);
        public event dImageData eImageData;
       
        public override bool CAMERAINIT(string camname, int width, int height)
        {
            CAMNAME = camname;
            m_hCapDev = 0x00000000;

            m_hCloneCapDev = 0x00000000;

            m_bNoSignal = true;
            m_strFormatChangedOutput = "";

            // CREATE CAPTURE DEVICE            
            //

            string str_chip_name = m_strChipName;

            EXPORTS.QCAP_CREATE(ref str_chip_name, Chanel, 0/*(ulong)Program.fm1.panel1.Handle.ToInt32()*/ , ref m_hCapDev, 1);



            //EXPORTS.QCAP_REGISTER_VIDEO_PREVIEW_CALLBACK(m_hCapDev, new EXPORTS.PF_VIDEO_PREVIEW_CALLBACK(on_process_preview_video_buffer), 0);

            // REGISTER NO SIGNAL DETECTED CALLBACK FUNCTION
            //
            m_pNoSignalDetectedCB = new EXPORTS.PF_NO_SIGNAL_DETECTED_CALLBACK(on_process_no_signal_detected);

            EXPORTS.QCAP_REGISTER_NO_SIGNAL_DETECTED_CALLBACK(m_hCapDev, m_pNoSignalDetectedCB, 0);

            // REGISTER SIGNAL REMOVED CALLBACK FUNCTION
            m_pSignalRemovedCB = new EXPORTS.PF_SIGNAL_REMOVED_CALLBACK(on_process_signal_removed);

            EXPORTS.QCAP_REGISTER_SIGNAL_REMOVED_CALLBACK(m_hCapDev, m_pSignalRemovedCB, 0);

            m_StreamCallBack = new EXPORTS.PF_SNAPSHOT_STREAM_CALLBACK(onStream);
            EXPORTS.QCAP_REGISTER_SNAPSHOT_STREAM_CALLBACK(m_hCapDev, m_StreamCallBack, 0);
            // SET INPUT
            //
            uint nInput = (uint)EXPORTS.InputVideoSourceEnum.QCAP_INPUT_TYPE_SDI;

            EXPORTS.QCAP_SET_VIDEO_INPUT(m_hCapDev, nInput);
            // RUN DEVICE
            //
            EXPORTS.QCAP_SET_VIDEO_DEINTERLACE(m_hCapDev, 0);
            //EXPORTS.QCAP_RUN(m_hCapDev);

            return true;
        }
        public bool HwInitialize()
        {
            m_hCapDev = 0x00000000;

            m_hCloneCapDev = 0x00000000;

            m_bNoSignal = true;
            m_strFormatChangedOutput = "";

            // CREATE CAPTURE DEVICE            
            //

            string str_chip_name = m_strChipName;

            EXPORTS.QCAP_CREATE(ref str_chip_name, 3, 0/*(ulong)Program.fm1.panel1.Handle.ToInt32()*/ , ref m_hCapDev, 1);



            //EXPORTS.QCAP_REGISTER_VIDEO_PREVIEW_CALLBACK(m_hCapDev, new EXPORTS.PF_VIDEO_PREVIEW_CALLBACK(on_process_preview_video_buffer), 0);

            // REGISTER NO SIGNAL DETECTED CALLBACK FUNCTION
            //
            m_pNoSignalDetectedCB = new EXPORTS.PF_NO_SIGNAL_DETECTED_CALLBACK(on_process_no_signal_detected);

            EXPORTS.QCAP_REGISTER_NO_SIGNAL_DETECTED_CALLBACK(m_hCapDev, m_pNoSignalDetectedCB, 0);

            // REGISTER SIGNAL REMOVED CALLBACK FUNCTION
            m_pSignalRemovedCB = new EXPORTS.PF_SIGNAL_REMOVED_CALLBACK(on_process_signal_removed);

            EXPORTS.QCAP_REGISTER_SIGNAL_REMOVED_CALLBACK(m_hCapDev, m_pSignalRemovedCB, 0);

            m_StreamCallBack = new EXPORTS.PF_SNAPSHOT_STREAM_CALLBACK(onStream);
            EXPORTS.QCAP_REGISTER_SNAPSHOT_STREAM_CALLBACK(m_hCapDev, m_StreamCallBack, 0);
            // SET INPUT
            //
            uint nInput = (uint)EXPORTS.InputVideoSourceEnum.QCAP_INPUT_TYPE_SDI;

            EXPORTS.QCAP_SET_VIDEO_INPUT(m_hCapDev, nInput);
            // RUN DEVICE
            //
            EXPORTS.QCAP_SET_VIDEO_DEINTERLACE(m_hCapDev, 0);
           // EXPORTS.QCAP_RUN(m_hCapDev);

            return true;
        }
        public override bool RunCAM()
        {
            GrabSuccess = false;
            EXPORTS.QCAP_RUN(m_hCapDev);
            return GrabSuccess;
        }

        public override void StopCAM()
        {
            EXPORTS.QCAP_STOP(m_hCapDev);
        }

        public byte[] QImage;
        public bool GrabSuccess = false;
        EXPORTS.ReturnOfCallbackEnum on_process_preview_video_buffer(ulong pDevice, double dSampleTime, ulong pFrameBuffer, uint nFrameBufferLen, ulong pUserData)
        {

            //pictureBox1.Size = bmp.Size;
            // 데이터 시작 포인터
            if (pFrameBuffer > 0)
            {
                IntPtr ptr = (IntPtr)pFrameBuffer;

                // 사이즈 ( 스캔라인 사이즈 * 높이 )
                // 일반적으로 width * height 이지만 bmp의 경우 가로크기가 4의 배수로 dummy 값이 들어가므로
                // 스캔라인 사이즈를 사용
                int size = (int)nFrameBufferLen;
                byte[] array = new byte[size];

                // lock 된 bmpData에서 array로 복사(read)
                System.Runtime.InteropServices.Marshal.Copy(ptr, array, 0, size);

                // array 에서 lock된 bmpData에 복사(write)
                //System.Runtime.InteropServices.Marshal.Copy(array, 0, ptr, size);

                //byte[] bt = new byte[nFrameBufferLen];
                //System.IO.MemoryStream st = new System.IO.MemoryStream(array);
                ////st.Write(array, 0, (int)nFrameBufferLen);
                //Image img = Image.FromStream(st);
                //var bmp = new Bitmap(img.Width, img.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                //using (var gr = Graphics.FromImage(bmp))
                //    gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height));

                //BitmapData bmpdata = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);
                //int numbytes = bmpdata.Stride * bmp.Height;
                //byte[] bytedata = new byte[numbytes];
                //IntPtr pt = bmpdata.Scan0;

                //Marshal.Copy(pt, bytedata, 0, numbytes);

                //bmp.UnlockBits(bmpdata);
                //st.Close();
                QImage = array;
                //EXPORTS.QCAP_STOP(m_hCapDev);
                GrabSuccess = true;
            }
            return EXPORTS.ReturnOfCallbackEnum.QCAP_RT_OK;
        }
        EXPORTS.ReturnOfCallbackEnum onStream(ulong Client, string FileName, ulong Buff, uint BuffLen, ulong pUserData)
        {
            //  byte[] bt = BitConverter.GetBytes(Buff);
            Console.WriteLine("OnStream in.............");

            //pictureBox1.Size = bmp.Size;
            // 데이터 시작 포인터
            IntPtr ptr = (IntPtr)Buff;

            // 사이즈 ( 스캔라인 사이즈 * 높이 )
            // 일반적으로 width * height 이지만 bmp의 경우 가로크기가 4의 배수로 dummy 값이 들어가므로
            // 스캔라인 사이즈를 사용
            int size = (int)BuffLen;
            byte[] array = new byte[size];

            // lock 된 bmpData에서 array로 복사(read)
            System.Runtime.InteropServices.Marshal.Copy(ptr, array, 0, size);

            // array 에서 lock된 bmpData에 복사(write)
            //System.Runtime.InteropServices.Marshal.Copy(array, 0, ptr, size);

            //byte[] bt = new byte[BuffLen];
            //System.IO.MemoryStream st = new System.IO.MemoryStream(array);
            //st.Write(array, 0, (int)BuffLen);
            //Image img = Image.FromStream(st);
            //var bmp = new Bitmap(img.Width, img.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            //using (var gr = Graphics.FromImage(bmp))
            //    gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height));

            //BitmapData bmpdata = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);
            //int numbytes = bmpdata.Stride * bmp.Height;
            //byte[] bytedata = new byte[numbytes];
            //IntPtr pt = bmpdata.Scan0;

            //Marshal.Copy(pt, bytedata, 0, numbytes);

            //bmp.UnlockBits(bmpdata);

            OneventGetDATA(array, CAMNAME, null);
            //st.Close();
            //bmp = null;

            //영상 획득
            QImage = array;

            GrabSuccess = true;
            return EXPORTS.ReturnOfCallbackEnum.QCAP_RT_OK;
        }

        ulong _Data;
        EXPORTS.ReturnOfCallbackEnum on_process_no_signal_detected(ulong pDevice, uint nVideoInput, uint nAudioInput, ulong pUserData)
        {
            ulong nCH = pUserData;
            m_bNoSignal = true;

            return EXPORTS.ReturnOfCallbackEnum.QCAP_RT_OK;
        }
        EXPORTS.ReturnOfCallbackEnum on_process_signal_removed(ulong pDevice, uint nVideoInput, uint nAudioInput, ulong pUserData)
        {
            ulong nCH = pUserData;
            m_bNoSignal = true;

            return EXPORTS.ReturnOfCallbackEnum.QCAP_RT_OK;
        }

        AutoResetEvent are = new AutoResetEvent(false);
        public override void GRAB()
        {
            if (m_hCapDev != 0)
            {
                GrabSuccess = false;
                string strJpgName = $@"C:\CH1.BMP";
                //string strJpgName1 = $@"D:\CH1.BMP";
                //RunCAM();
                //Thread.Sleep(100);
                are.Reset();
                EXPORTS.QCAP_SNAPSHOT_BMP(m_hCapDev, ref strJpgName, 0, 0);
                GrabSuccess = are.WaitOne(2000);
                if (!GrabSuccess)
                {
                    //StopCAM();
                //    File.Copy(strJpgName1, @"D:\CH1_1.bmp", true);
                //    File.Delete(strJpgName1);
                }
                Console.WriteLine($"그랩 완료 => {m_hCapDev}");
            }
        }

        public override void Continue()
        {
            //Stopwatch SW = new Stopwatch();
            //SW.Start();
            GrabSuccess = false;
            Task.Run(() =>
            {
                while (MAIN.Continue)
                {
                    Application.DoEvents();
                    Thread.Sleep(1);

                    if (m_hCapDev != 0)
                    {
                       // RunCAM();
                       // Thread.Sleep(100);
                        //GrabSuccess = false;
                        //SW.Restart();
                        are.Reset();
                        string strJpgName = $@"D:\CH1.BMP";
                        EXPORTS.QCAP_SNAPSHOT_BMP(m_hCapDev, ref strJpgName, 0, 0);
                        GrabSuccess = are.WaitOne(2000);
                        if (!GrabSuccess)
                        {
                         //   StopCAM();
                        }
                    }
                }
            });
        }

        public override void CloseCAM()
        {
            EXPORTS.QCAP_STOP(m_hCapDev);
            EXPORTS.QCAP_DESTROY(m_hCapDev);
        }
    }
}

