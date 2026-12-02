using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;
using System.IO;

using System.Drawing;
using System.Drawing.Imaging;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.Threading;

namespace VisionInspector
{
    public partial class GrabberApi
    {
        enum GrabberType
        {
            MIG_GRABBER_UNKNOWN = -1,
            MIG_GRABBER_VIRTUAL = 0x00,
            MIG_GRABBER_S1 = 0x01,
            MIG_GRABBER_S2 = 0x02,
            MIG_GRABBER_MAX,
        };

        int nBoardID = 0;

        bool bGrabberOpened = false;

        GrabberType eBoardType = GrabberType.MIG_GRABBER_UNKNOWN;

        string file_config = "";

        int video_format = 0;
        int pixel_order = 0;
        int width = 1920; // 1920  1280
        int height = 1280; // 1280  944
        int bitPerPxl = 10;
        int bitPerPxl_src = 10;
        int bytePexPxl = 2;
        int sizeBuff = 0;
        byte[] pBuff = null;

        int i2c_slave = 0x6C;
        int i2c_mode = 2; //0:addr8data8,1:addr8data16,2:addr16data8,3:addr16data16
        int i2c_speed = 400;

        public int result_bringup = MIG_ERR;

        public Image img_bmp;
        public bool Grab_Err = false;
       

        public event EventHandler ImgUpdate;

        public GrabberApi()
        {
            file_config = string.Format(@"{0}\Test.ini", helper.GetCurrentDirectory());
        }

        ~GrabberApi()
        {
        }

        int UpdateRet(int retFinal, int ret2)
        {
            if (retFinal == MIG_OK)
            {
                retFinal = ret2;
            }

            return retFinal;
        }

        public static string ConvertByteToHexString(byte[] convertArr)
        {
            string convertArrString = string.Empty;
            convertArrString = string.Concat(Array.ConvertAll(convertArr, byt => byt.ToString("X2")));
            return convertArrString;
        }

        public int BringOff()
        {
            int grabing = GrabInProgress(nBoardID);

            if (grabing == 1)
            {
                StopCapture();
                Thread.Sleep(200);
            }

            int nRet = pwrPowerOffAll(nBoardID); // power off all channel

            result_bringup = MIG_ERR;

            return nRet;
        }

        public int BringUp()
        {
            //Close();
            int nRet = MIG_OK;

            if (File.Exists(file_config) == false)
            {
                
               Console.WriteLine($"There is no config file!");
                Console.WriteLine($"        {(file_config)}");
                return (result_bringup = MIG_ERR);
            }

            IniFile ini = new IniFile();
            ini.Load(file_config);

            video_format = ini["SENSOR_CONFIG"]["VIDEO_FORMAT"].ToInt(0); // VIDEO_FORMAT.FORMAT_BAYER
            pixel_order = ini["SENSOR_CONFIG"]["PIXEL_ORDER"].ToInt(0); // PIXEL_ORDER.PORDER_BGGR
            width = ini["SENSOR_CONFIG"]["IMAGE_WIDTH"].ToInt(800);
            height = ini["SENSOR_CONFIG"]["IMAGE_HEIGHT"].ToInt(600);
            bitPerPxl = ini["SENSOR_CONFIG"]["BIT_PIXEL"].ToInt(10);
            bitPerPxl_src = ini["SENSOR_CONFIG"]["SRC_BIT_PIXEL"].ToInt(0);
            if (bitPerPxl_src == 0)
            {
                bitPerPxl_src = bitPerPxl;
            }

            bytePexPxl = (bitPerPxl > 8) ? 2 : 1;

            i2c_slave = ini["SENSOR_CONFIG"]["SLAVEADDR"].ToInt(0x6C);
            i2c_mode = ini["SENSOR_CONFIG"]["I2C_MODE"].ToInt(2);
            i2c_speed = ini["SENSOR_CONFIG"]["I2C_SPEED"].ToInt(400);
            
            int i2c_addr = (i2c_mode == 0 || i2c_mode == 1) ? 0 : 1;
            int i2c_data = (i2c_mode == 0 || i2c_mode == 2) ? 0 : 1;

            int count = GetNumOfBoard();
            if (count <= 0)
            {
                Console.WriteLine($"There is no connected Grabber!");
                //return (result_bringup = MIG_ERR);

                eBoardType = GrabberType.MIG_GRABBER_VIRTUAL;
            }
            else
            {
                bool validBoard = false;
                for (int i = 0; i < count; i++)
                {
                    int getID = GetBoardId(i);
                    if (getID == nBoardID)
                    {
                        validBoard = true;
                        break;
                    }
                }

                if (validBoard == false)
                {
                    Console.WriteLine($"There is no valid Grabber!");
                    return (result_bringup = MIG_ERR);
                }

                eBoardType = GrabberType.MIG_GRABBER_S1;
            }

            if (bGrabberOpened == false)
            {
                
                nRet = OpenGrabber(nBoardID, (int)eBoardType, 0);
                if (nRet == MIG_OK)
                {
                    bGrabberOpened = true;
                }
            }

            Console.WriteLine($"OpenGrabber Return = {nRet.ToString()}");

            if (nRet != MIG_OK)
                return (result_bringup = nRet);

            if (nRet == MIG_OK)
            {
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_VIDEO_FMT, video_format);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_PIXEL_ORDER, pixel_order);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_HOR_RES, width);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_VER_RES, height);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_BITS_PER_PIXEL, bitPerPxl);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_SRC_BITS_PER_PIXEL, bitPerPxl_src);

                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_I2C_SLAVE_ADDR, i2c_slave);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_I2C_ADDR_TYPE_WORD, i2c_addr);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_I2C_DATA_TYPE_WORD, i2c_data);
                if (nRet == MIG_OK)
                    nRet = SetParamInt(nBoardID, MIG_PARAM_I2C_SPEED_KHZ, i2c_speed);
            }

            Console.WriteLine($"Param Image Size: {width.ToString()} x {height.ToString()} (Return = {nRet.ToString()})");

            if (nRet != MIG_OK)
                return (result_bringup = nRet);

            HaltGrab(nBoardID);

            SetConfigPathName(nBoardID, file_config);

            if (false)
            {
                int modeDPS = 0; // 0:DPS , 1:OS_CH_1 , 2:OS_CH_2
                int modeOS = 2; // 0:DPS , 1:OS_CH_1 , 2:OS_CH_2

                nRet = pwrSetMode(nBoardID, modeOS);
                if (nRet != MIG_OK)
                {
                    pwrSetMode(nBoardID, modeDPS);
                    return (result_bringup = nRet);
                }

                Thread.Sleep(500);

                int nOSResult_mV = 0;

                unsafe
                {
                    int nOSTestCh = 0; // 0: CH_1 , 1: CH_2

                    int presult_mV = new int();

                    nRet = pwrMeasureOS(nBoardID, nOSTestCh, &presult_mV);

                    nOSResult_mV = presult_mV;
                }

                nOSResult_mV = Math.Abs(nOSResult_mV);

                int limitShort = 300; // mV
                int limitOpen = 2000; // 2000; // mV

                bool bOSResult = true;

                string os_result = "OK";

                if (nOSResult_mV < limitShort)
                {
                    os_result = "Short";
                    bOSResult = false;
                }
                else if (nOSResult_mV > limitOpen)
                {
                    os_result = "Open";
                    bOSResult = false;
                }

                //MainDialog.AppendLog($"OS Result = {nOSResult_mV.ToString()} mV ({os_result})");

                pwrSetMode(nBoardID, modeDPS);

                if (bOSResult == false)
                {
                    return (result_bringup = MIG_ERR);
                }

                Thread.Sleep(500);
            }

            string poweron_section = "POWERON"; // POWERON  POWERON_SEQ

            nRet = WriteRegisterSet(nBoardID, file_config.ToString(), poweron_section.ToString(), IntPtr.Zero); // power on

            Console.WriteLine($"PowerOn {file_config.ToString()}");
            Console.WriteLine($"        {poweron_section.ToString()} (Return = {nRet.ToString()})");

            // int channel = 0;
            // int level_mv = 8000;
            // nRet = pwrSetVoltage(nBoardID, channel, level_mv); // power on channel 1
            // 
            // MainDialog.AppendLog($"pwrSetVoltage Channel 1({level_mv.ToString()} mV). (Return = {nRet.ToString()})");

            // int channel_2 = 1;
            // int level_mv_2 = 6000;
            // if (nRet == MIG_OK)
            // {
            //     nRet = pwrSetVoltage(nBoardID, channel_2, level_mv_2); // power on channel 2
            //     MainDialog.AppendLog($"pwrSetVoltage Channel 2({level_mv.ToString()} mV). (Return = {nRet.ToString()})");
            // }

            if (nRet != MIG_OK)
            {
                pwrPowerOffAll(nBoardID);
                return (result_bringup = nRet);
            }

            Thread.Sleep(500);

            string init_section = "REGISTER_INIT"; // REGISTER_INIT  REGPAGE_INIT

            nRet = WriteRegisterSet(nBoardID, file_config.ToString(), init_section.ToString(), IntPtr.Zero); // send sensor reg init

            Console.WriteLine($"SensorInit {file_config.ToString()}");
            Console.WriteLine($"           {init_section.ToString()} (Return = {nRet.ToString()})");

            if (nRet != MIG_OK)
            {
                pwrPowerOffAll(nBoardID);

                return (result_bringup = nRet);
            }

            Thread.Sleep(200);

            //if (false)
            if (nRet == MIG_OK)
            {
                int h_sync = 0;
                int v_sync = 0;

                unsafe
                {
                    int get_h_sync = new int();
                    int get_v_sync = new int();
                    UInt32 get_p_clk = new UInt32();

                    nRet = ReadSyncCount(nBoardID, 500, &get_h_sync, &get_v_sync, &get_p_clk);

                    h_sync = get_h_sync;
                    v_sync = get_v_sync;
                }

                Console.WriteLine($"ReadSyncCount Return = {nRet.ToString()}");
                if (nRet == MIG_OK)
                {
                    bool result_h_sync = (h_sync == width);
                    bool result_v_sync = (v_sync == height);

                    Console.WriteLine($"H_Sync {result_h_sync.ToString()} {width.ToString()} , {h_sync.ToString()}");

                    Console.WriteLine($"V_Sync {result_h_sync.ToString()} {height.ToString()} , {v_sync.ToString()}");

                    if (result_h_sync == false || result_h_sync == false)
                    {
                        nRet = -1;
                    }
                }
            }

            if (nRet == MIG_OK)
            {
                //Test_i2c();
            }

            if (nRet != MIG_OK)
            {
                pwrPowerOffAll(nBoardID);
            }

            return (result_bringup = nRet);
        }

        public void Close()
        {
            BringOff();

            CloseGrabber(nBoardID);

            bGrabberOpened = false;
        }

        public int Test_i2c()
        {
            int nRet = MIG_OK;

            int nRet2 = MIG_OK;

            int i2c_slave = 0x6C;
            int i2c_type_addr = 1;
            int i2c_type_data = 0;
            int i2c_speed = 400;

            nRet2 = SetParamInt(nBoardID, MIG_PARAM_I2C_SLAVE_ADDR, i2c_slave); nRet = UpdateRet(nRet, nRet2);
            nRet2 = SetParamInt(nBoardID, MIG_PARAM_I2C_ADDR_TYPE_WORD, i2c_type_addr); nRet = UpdateRet(nRet, nRet2);
            nRet2 = SetParamInt(nBoardID, MIG_PARAM_I2C_DATA_TYPE_WORD, i2c_type_data); nRet = UpdateRet(nRet, nRet2);
            nRet2 = SetParamInt(nBoardID, MIG_PARAM_I2C_SPEED_KHZ, i2c_speed); nRet = UpdateRet(nRet, nRet2);

            if (nRet == MIG_OK)
            {
                Int16 addr = 0x3501;

                byte[] pData_w = new byte[2];
                byte[] pData_r = new byte[2];
                pData_w[0] = 0x01;
                pData_w[1] = 0x02;

                nRet = i2cWrite(nBoardID, addr, pData_w, 2);
                Console.WriteLine($"i2cWrite. (nRet={nRet.ToString()}) {addr.ToString(string.Format("x4"))} : {ConvertByteToHexString(pData_w)}");

                if (nRet == MIG_OK)
                {
                    nRet = i2cRead(nBoardID, addr, pData_r, 2);
                    Console.WriteLine($"i2cRead. (nRet={nRet.ToString()}) {addr.ToString(string.Format("x4"))} : {ConvertByteToHexString(pData_r)}");
                }
            }

            return nRet;
        }

        public int CaptureSingle()
        {
            if (result_bringup != MIG_OK)
            {
                Console.WriteLine($"Fail Capture. Not bringup  = {result_bringup.ToString()}");
                Mat Black = Mat.Zeros(new OpenCvSharp.Size(height, width), MatType.CV_8UC3);
                img_bmp = Black.ToBitmap();
                Grab_Err = true;
                ImgUpdate?.Invoke(this, EventArgs.Empty);
                return result_bringup;
            }

            int sizeBuff_new = width * height * bytePexPxl;
            if (sizeBuff_new <= 0)
            {
                Console.WriteLine($"Fail Capture. Image Size Invalid. {width.ToString()} x {height.ToString()} ({bytePexPxl.ToString()})");
                return MIG_ERR;
            }

            if (sizeBuff != sizeBuff_new)
            {
                sizeBuff = sizeBuff_new;

                pBuff = new byte[sizeBuff];
            }

            int nRet = MIG_OK;

            nRet = Grab(nBoardID, 1, 1000);

            if (nRet == MIG_OK)
            {
                nRet = GetImage(nBoardID, pBuff, width, height, width * bytePexPxl);

                if (nRet == MIG_OK)
                {
                    //M_Img = RawtoMat(pBuff);
                    //M_Img = new Mat(new OpenCvSharp.Size(width, height), MatType.CV_8UC1);
                    //Marshal.Copy(pBuff, 0, M_Img.DataStart, pBuff.Length);
                    img_bmp = RawToBitmap(pBuff, width, height, bitPerPxl);
                    Grab_Err = false;
                    ImgUpdate?.Invoke(this, EventArgs.Empty);
                }
            }

            if (nRet != MIG_OK)
            {
                Console.WriteLine($"Fail Capture. Return = {nRet.ToString()}");
                Mat Black = Mat.Zeros(new OpenCvSharp.Size(height, width), MatType.CV_8UC3);
                img_bmp = Black.ToBitmap();
                Grab_Err = true;
                ImgUpdate?.Invoke(this, EventArgs.Empty);
            }

            //pwrPowerOffAll(nBoardID);

            return nRet;
        }

        public int CaptureContinues()
        {
            if (result_bringup != MIG_OK)
            {
                Console.WriteLine($"Fail Capture. Not bringup  = {result_bringup.ToString()}");
                return result_bringup;
            }

            int sizeBuff_new = width * height * bytePexPxl;
            if (sizeBuff_new <= 0)
            {
                Console.WriteLine($"Fail Capture. Image Size Invalid. {width.ToString()} x {height.ToString()} ({bytePexPxl.ToString()})");
                return MIG_ERR;
            }

            if (sizeBuff != sizeBuff_new)
            {
                sizeBuff = sizeBuff_new;

                pBuff = new byte[sizeBuff];
            }

            int nRet = GrabContinuous(nBoardID);
            if (nRet != MIG_OK)
            {
                Console.WriteLine($"GrabContinuous. Return = {nRet.ToString()}");
            }

            return nRet;
        }

        public int StopCapture()
        {
            return HaltGrab(nBoardID);
        }

        public int GatherImage()
        {
            if (result_bringup != MIG_OK)
            {
                Console.WriteLine($"Fail Capture. Not bringup  = {result_bringup.ToString()}");
                return result_bringup;
            }

            int nRet = WaitForFrameDone(nBoardID, 500);

            if (nRet != MIG_OK)
            {
                Console.WriteLine($"WaitForFrameDone. Return = {nRet.ToString()}");
                return nRet;
            }

            if (nRet == MIG_OK)
            {
                nRet = GetImage(nBoardID, pBuff, width, height, width * bytePexPxl);

                if (nRet == MIG_OK)
                {
                    
                    img_bmp = RawToBitmap(pBuff, width, height, bitPerPxl);

                    ImgUpdate?.Invoke(this, EventArgs.Empty);
                }
            }

            if (nRet != MIG_OK)
            {
                Console.WriteLine($"Fail GetImage. Return = {nRet.ToString()}");
            }

            return nRet;
        }

        private Mat RawtoMat(byte[] raw)
        {
            Mat RR = new Mat();

            MemoryStream ms = new MemoryStream(raw);//그랩된 이미지를 메모리스트림으로 재배열
            Bitmap img = (Bitmap)Image.FromStream(ms);//재배열된 이미지를 비트맵으로 전환
            RR = img.ToMat();//비트맵으로 전환된 이미지를 RRCam에 저장

            return RR;
        }

        private Bitmap RawToBitmap(byte[] raw, int width, int height, int bitperpxl)
        {
            PixelFormat pxlfmt = PixelFormat.Format24bppRgb;
            //PixelFormat pxlfmt = PixelFormat.Format8bppIndexed;
            //pxlfmt = PixelFormat.Format16bppGrayScale;

            Bitmap bmp = new Bitmap(width, height, pxlfmt);

            BitmapData data = bmp.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.ReadWrite,
                pxlfmt);

            IntPtr ptr = data.Scan0;

            int shift = bitperpxl - 8;

            byte[] raw8bit = new byte[width * height];

            if (bitperpxl == 8)
            {
                //Marshal.Copy(raw, 0, ptr, width * height);
            }
            else if (shift > 0)
            {
                byte maxval = (byte)((int)(1<<shift)-1);

                int idx = 0;
                int idx2 = 0;
                for (int ver = 0; ver < height; ver++)
                {
                    for (int hor = 0; hor < width; hor++)
                    {
                        if (raw[idx+1] > maxval)
                        {
                            raw[idx+1] = maxval;
                        }
                        byte byval = (byte)((raw[idx] >> shift) | (raw[idx+1] << (8 - shift)));

                        idx += 2;

                        raw8bit[idx2++] = byval;
                    }
                }
            }

            if (pxlfmt == PixelFormat.Format24bppRgb)
            {
                //helper.dc1394_bayer_Simple(raw8bit, ptr, width, height, helper.dc1394color_filter_t.DC1394_COLOR_FILTER_BGGR);
                helper.dc1394_bayer_HQLinear(raw8bit, ptr, width, height, helper.dc1394color_filter_t.DC1394_COLOR_FILTER_RGGB); // DC1394_COLOR_FILTER_BGGR 
                //MAIN.M_Img = new Mat(new OpenCvSharp.Size(height, width), MatType.CV_8UC1);
                //Marshal.Copy(raw8bit, 0, MAIN.M_Img.DataStart, raw8bit.Length);

            }

            // unsafe
            // {
            //     byte* ptest = (byte*)ptr;
            // 
            //     int idx = 0;
            //     int idx2 = 0;
            //     for (int ver = 0; ver < height; ver++)
            //     {
            //         for (int hor = 0; hor < width; hor++)
            //         {
            //             byte val = (byte)((raw[idx++] << 8 | raw[idx++]) >> 2);
            // 
            //             raw8bit[idx2] = val;
            // 
            //             * ptest = raw8bit[idx2]; ptest++;
            //             * ptest = raw8bit[idx2]; ptest++;
            //             * ptest = raw8bit[idx2]; ptest++;
            // 
            //             idx2++;
            //         }
            //     }
            // }

            bmp.UnlockBits(data);

            // ColorPalette cp = bmp.Palette;
            // 
            // for (int i = 0; i < 256; i++)
            //     cp.Entries[i] = Color.FromArgb(i, i, i);
            // 
            // bmp.Palette = cp;

            return bmp;
        }
    }
}
