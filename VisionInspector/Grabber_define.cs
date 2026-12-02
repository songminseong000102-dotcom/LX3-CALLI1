using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace VisionInspector
{
    partial class GrabberApi
    {
        const int MIG_OK = 0;
        const int MIG_ERR = -1;
        const int MIG_ERR_GRABBER_NOT_FOUND = -300;

        const int MIG_ERR_INTERFACE_NOT_IMPLEMENTED = -400;

        const int MIG_ERR_CONFIG_FILE_NOT_EXIST = -499;
        const int MIG_ERR_BUFFER_ALLOC_FAILED = -500;
        const int MIG_ERR_ALLOC_FAILED = MIG_ERR_BUFFER_ALLOC_FAILED;
        const int MIG_ERR_FILE_NOT_EXIST = -501;
        const int MIG_ERR_GRABBER_DLL_LOAD = -502;
        const int MIG_ERR_INVALID_PARAMETER = -503;
        const int MIG_ERR_COMMAND_SYNTAX = -504;
        const int MIG_ERR_UNKNOWN_SLAVE_ADDR = -505;
        const int MIG_ERR_INVALID_CONFIG_SECTION_NAME = -506;
        const int MIG_ERR_EMPTY_REGISTER_SET = -507;
        const int MIG_ERR_EMPTY_POWERON_SEQ = -508;
        const int MIG_ERR_INVALID_VIDEO_CONFIG = -509;
        const int MIG_ERR_NOT_SUPPORTED_FORMAT = -510;
        const int MIG_ERR_INVALID_CHANNEL = -511;

        const int MIG_ERR_COMMAND_TIMEOUT = -521;

        const int MIG_ERR_USB_SEND_COMMAND = -550;
        const int MIG_ERR_PREVIOUS_COMMAND_PROCESS = -551;
        const int MIG_ERR_USB_COMMAND_RESULT = -552;

        const int MIG_ERR_GET_ERR_CODE = -580;

        const int MIG_ERR_I2C_NO_ACK_DEV_ADDR = -591;
        const int MIG_ERR_I2C_NO_ACK_REG_ADDR = -592;
        const int MIG_ERR_I2C_NO_ACK_REG_DATA = -593;
        const int MIG_ERR_I2C_UNKNOWN = -594;

        const int MIG_ERR_READ_EEPROM = -601;
        const int MIG_ERR_WRITE_EEPROM = -602;
        const int MIG_ERR_EEPROM_CRC16 = -603;
        const int MIG_ERR_TERMINAL_NOT_OPENED = -604;
        const int MIG_ERR_INVALID_SIGNATURE = -605;

        const int MIG_ERR_GRABBER_ALREADY_OPENED = -1000;
        const int MIG_ERR_GRABBER_NOT_OPENED = -1001;
        const int MIG_ERR_GRABBER_OPEN_FAILED = -1002;
        const int MIG_ERR_GRABBER_NOT_SUPPORTED_TYPE = -1003;
        const int MIG_ERR_GRABBER_INVALID_MCLK = -1004;
        const int MIG_ERR_GRABBER_FAAME_BUFFER_ALLOC = -1005;

        const int MIG_ERR_GRAB_BUFFER_ALLOC = -1100;
        const int MIG_ERR_GRAB_BUFFER_INVALID_DEPTH = -1101;
        const int MIG_ERR_GRAB_BUFFER_ALREADY_ALLOCAED = -1102;
        const int MIG_ERR_GRAB_BUFFER_NOT_ALLOCAED = -1103;
        const int MIG_ERR_GRAB_TIMEOUT = -1104;
        const int MIG_ERR_GRAB_PACKET_LOSSS = -1105;
        const int MIG_ERR_GRAB_IN_PROGRESS = -1106;
        const int MIG_ERR_GRAB_NO_IMAGE = -1107;

        const int MIG_ERR_INTERFACE_NOT_OPENED = -1150;
        const int MIG_ERR_INTERFACE_ALLOC = -1151;
        const int MIG_ERR_INTERFACE_ALLOC_TERMINAL = -1152;

        const int MIG_ERR_DISP_ALLOC = -1200;
        const int MIG_ERR_DISP_NO_PARENT_WND = -1201;
        const int MIG_ERR_DISP_NOT_OPENED = -1202;
        const int MIG_ERR_DISP_ALREADY_OPENED = -1203;
        const int MIG_ERR_DISP_INVALID_OVERLAY_SURFACE = -1204;
        const int MIG_ERR_DISP_GET_OVERLAY_SURFACE_DC = -1205;
        const int MIG_ERR_DISP_UNSUPPORTED_RGB_BIT = -1206;
        const int MIG_ERR_DISP_INVALID_OVERLAY_DC = -1207;

        const int MIG_ERR_TIMEOUT_CHECKSYNC = -1300;

        const int MIG_ERR_TIMEOUT_FPGA_FLASH_STATUS_CHK = -2001;
        const int MIG_ERR_FPGA_ERASE_FLASH = -2002;
        const int MIG_ERR_FPGA_WRITE_FLASH_DOWNLOAD = -2003;
        const int MIG_ERR_FPGA_VERIFY_FLASH_DOWNLOAD = -2004;
        const int MIG_ERR_TIMEOUT_GET_FLASH_STATUS = -2005;


        public enum VIDEO_FORMAT
        {
            // pixel format from image sensor
            FORMAT_BAYER = 0,
            FORMAT_GRAY = 1,
            FORMAT_YUV422 = 2,
            FORMAT_RGB16 = 3,
            FORMAT_RGB24 = 4,   // 3-channel packed format
            FORMAT_RGB32 = 5,

            //// Intermediate format
            //FMT_BAYERPLAN = 6,    // Planar format
            //FMT_RGBPLAN = 7,  // Planar format

            VIDEO_FORMAT_MAX,
            FORMAT_UNKNOWN = VIDEO_FORMAT_MAX,
            VIDEO_FORMAT_RGB_MAX = 3,
        };

        public enum PIXEL_ORDER
        {
            // Sequence for YUV422
            PORDER_YCBYCR = 0,
            PORDER_YUYV = PORDER_YCBYCR,
            PORDER_YCRYCB/* = 1*/,
            PORDER_YVYU = PORDER_YCRYCB,
            PORDER_CBYCRY/* = 2*/,
            PORDER_UYVY = PORDER_CBYCRY,
            PORDER_CRYCBY/* = 3*/,
            PORDER_VYUY = PORDER_CRYCBY,

            // Sequence for RGB565
            PORDER_R5G6B5 = 0,
            PORDER_B5G6R5/* = 1*/,

            // Sequence for RGB888
            PORDER_RGB = 0,
            PORDER_BGR/* = 1*/,
            PIXEL_ORDER_RGB_MAX,

            // Sequence for RGB bayer
            PORDER_BGGR = 0,
            PORDER_GBRG/* = 1*/,
            PORDER_RGGB/* = 2*/,
            PORDER_GRBG/* = 3*/,

            MAX_PIXEL_ORDER,
            ORDER_UNKNOWN = MAX_PIXEL_ORDER,
        };


        const int MIG_PARAM_VIDEO_FMT = 1; // 0:BAYER, 1:GRAY, 2:YUV422, 3:RGB16
        const int MIG_PARAM_PIXEL_ORDER = 2; // 0:BGGR, 1:GBRG, 2:RGGB, 3:GRBG,
        const int MIG_PARAM_HOR_RES = 3; // HORIZONTAL RESOLUTION
        const int MIG_PARAM_VER_RES = 4; // VERTICAL RESOLUTION
        const int MIG_PARAM_BITS_PER_PIXEL = 5;
        const int MIG_PARAM_SRC_BITS_PER_PIXEL = 6; // SOURCE BITS PER PIXEL
        const int MIG_PARAM_HOR_BACK_PORCH = 7;
        const int MIG_PARAM_HOR_FRONT_PORCH = 8;
        const int MIG_PARAM_VER_BACK_PORCH = 9;
        const int MIG_PARAM_VER_FRONT_PORCH = 10;

        const int MIG_PARAM_I2C_SLAVE_ADDR = 11; // 1byte data
        const int MIG_PARAM_I2C_ADDR_TYPE_WORD = 12; // 0:byte Address, 1:word Address
        const int MIG_PARAM_I2C_DATA_TYPE_WORD = 13; // 0:byte Data, 1:word Data
        const int MIG_PARAM_I2C_CHECK_ACK = 14; // Check Acknowledge
        const int MIG_PARAM_I2C_REPEAT_START = 15; // Repeated Start Mode
        const int MIG_PARAM_I2C_SPEED_KHZ = 16; // 400: 400Khz

        const string sdk_dll = "migGrabberU.dll";

        // declares functions of migGrabberU.dll
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetNumOfBoard();
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetBoardId(int nUsbIndex);

        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int OpenGrabber(int BoardId, int nGrabberType, int hwndParent);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int CloseGrabber(int nBoardID);

        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetParamInt(int BoardId, int type, int val);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetParamInt(int BoardId, int type);

        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetParamDouble(int BoardId, int type, double val);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern double GetParamDouble(int BoardId, int type);

        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetConfigPathName(int nBoardID, string pConfigFilePath);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int pwrSetVoltage(int nBoardID, int nChannel, int nLevel_mv);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int pwrPowerOffAll(int nBoardID);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int pwrSetMode(int BoardId, int mode);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        unsafe public static extern int pwrMeasureOS(int BoardId, int nPwrChannel, int* pPwrResult_mV);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int WriteRegisterSet(int nBoardID, string strFile, string strSection, IntPtr ErrIndex);

        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        unsafe public static extern int ReadSyncCount(int nBoardID, UInt32 dwTimeOut_ms, int* pDestHsync, int* pDestVsync, UInt32* pDestPClk_Hz);

        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GrabInProgress(int nBoardID);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int Grab(int nBoardID, int nNBImage, int nTimeout);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GrabContinuous(int BoardId);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int HaltGrab(int BoardId);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int WaitForFrameDone(int BoardId, UInt32 dwTimeOut);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetImage(int nBoardID, byte[] buffer, int nWidth, int nHeight, int nPitchBytes);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int i2cRead(int nBoardID, Int16 addr, byte[] pData, int nLength);
        [DllImport(sdk_dll, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern int i2cWrite(int nBoardID, Int16 addr, byte[] pData, int nLength);
    }
}
