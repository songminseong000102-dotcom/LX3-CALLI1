using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace VisionInspector
{
    static class helper
    {
        static public string GetCurrentDirectory()
        {
            return System.IO.Directory.GetCurrentDirectory();
        }
        static public string ByteToString(byte[] strByte)
        {
            string str = Encoding.Default.GetString(strByte);
            return str;
        }

        static public byte[] StringToByte(string str)
        {
            byte[] StrByte = Encoding.UTF8.GetBytes(str);
            return StrByte;
        }

        static public void ByteToFile(string filename, byte[] source)
        {
            FileStream file = new FileStream(filename, FileMode.Create);

            file.Write(source, 0, source.Length);

            file.Close();
        }

        static public void ReadByteFromFile(string filename, byte[] source)
        {
            FileStream file = new FileStream(filename, FileMode.Open);

            int ret = file.Read(source, 0, source.Length);

            //string msg = string.Format("read length={0}", ret);
            //App.WriteLog(msg);

            file.Close();
        }

        public enum dc1394color_filter_t
        {
            DC1394_COLOR_FILTER_RGGB = 512,
            DC1394_COLOR_FILTER_GBRG,
            DC1394_COLOR_FILTER_GRBG,
            DC1394_COLOR_FILTER_BGGR,

            DC1394_COLOR_FILTER_MIN = DC1394_COLOR_FILTER_RGGB,
            DC1394_COLOR_FILTER_MAX = DC1394_COLOR_FILTER_BGGR,
            DC1394_COLOR_FILTER_NUM = (DC1394_COLOR_FILTER_MAX - DC1394_COLOR_FILTER_MIN + 1),

        }

        public static unsafe int dc1394_bayer_Simple(byte[] bayerArr, /*byte[]*/IntPtr rgbArr, int sx, int sy, dc1394color_filter_t tile)
        {
            int bayerStep = sx;
            int rgbStep = 3 * sx;
            int width = sx;
            int height = sy;
            int blue = ((tile == dc1394color_filter_t.DC1394_COLOR_FILTER_BGGR) || (tile == dc1394color_filter_t.DC1394_COLOR_FILTER_GBRG)) ? -1 : 1;
            int start_with_green = ((tile == dc1394color_filter_t.DC1394_COLOR_FILTER_GBRG) || (tile == dc1394color_filter_t.DC1394_COLOR_FILTER_GRBG)) ? 0 : 1;
            int i, imax, iinc;

            if ((tile > dc1394color_filter_t.DC1394_COLOR_FILTER_MAX) || (tile < dc1394color_filter_t.DC1394_COLOR_FILTER_MIN))
                return -1/*DC1394_INVALID_COLOR_FILTER*/;

            //ref byte bayer = ref bayerArr[0];
            //ref byte rgb = rgbArr;

            //char* bayer;
            //byte* rgb;
            //             IntPtr bayer;
            //             IntPtr rgb;

            //fixed(byte* bayerfixed = bayerArr, rgbfixed = rgbArr)
            fixed (byte* bayerfixed = bayerArr)
            {
                var bayer = (byte*)bayerfixed;
                //var rgb = (byte*)rgbfixed;
                var rgb = (byte*)rgbArr.ToPointer();

                /* add black border */
                imax = sx * sy * 3;
                for (i = sx * (sy - 1) * 3; i < imax; i++)
                {
                    rgb[i] = 0;
                }
                iinc = (sx - 1) * 3;
                for (i = (sx - 1) * 3; i < imax; i += iinc)
                {
                    rgb[i++] = 0;
                    rgb[i++] = 0;
                    rgb[i++] = 0;
                }

                rgb += 1;
                width -= 1;
                height -= 1;

                for (; (height--) != 0; bayer += bayerStep, rgb += rgbStep)
                {
                    byte* bayerEnd = bayer + width;

                    if (start_with_green != 0)
                    {
                        rgb[-blue] = bayer[1];
                        rgb[0] = (byte)((bayer[0] + bayer[(bayerStep + 1)] + 1) >> 1);
                        rgb[blue] = bayer[bayerStep];
                        bayer++;
                        rgb += 3;
                    }

                    if (blue > 0)
                    {
                        for (; bayer <= bayerEnd - 2; bayer += 2, rgb += 6)
                        {
                            rgb[-1] = bayer[0];
                            rgb[0] = (byte)((bayer[1] + bayer[bayerStep] + 1) >> 1);
                            rgb[1] = bayer[bayerStep + 1];

                            rgb[2] = bayer[2];
                            rgb[3] = (byte)((bayer[1] + bayer[bayerStep + 2] + 1) >> 1);
                            rgb[4] = bayer[bayerStep + 1];
                        }
                    }
                    else
                    {
                        for (; bayer <= bayerEnd - 2; bayer += 2, rgb += 6)
                        {
                            rgb[1] = bayer[0];
                            rgb[0] = (byte)((bayer[1] + bayer[bayerStep] + 1) >> 1);
                            rgb[-1] = bayer[bayerStep + 1];

                            rgb[4] = bayer[2];
                            rgb[3] = (byte)((bayer[1] + bayer[bayerStep + 2] + 1) >> 1);
                            rgb[2] = bayer[bayerStep + 1];
                        }
                    }

                    if (bayer < bayerEnd)
                    {
                        rgb[-blue] = bayer[0];
                        rgb[0] = (byte)((bayer[1] + bayer[bayerStep] + 1) >> 1);
                        rgb[blue] = bayer[bayerStep + 1];
                        bayer++;
                        rgb += 3;
                    }

                    bayer -= width;
                    rgb -= width * 3;

                    blue = -blue;
                    start_with_green = (start_with_green == 0) ? 1 : 0;
                }
            }

            return 0;
        }

        public static unsafe void ClearBorders(byte* rgb, int sx, int sy, int w)
        {
            int i, j;
            // black edges are added with a width w:
            i = 3 * sx * w - 1;
            j = 3 * sx * sy - 1;
            while (i >= 0)
            {
                rgb[i--] = 0;
                rgb[j--] = 0;
            }

            int low = sx * (w - 1) * 3 - 1 + w * 3;
            i = low + sx * (sy - w * 2 + 1) * 3;
            while (i > low)
            {
                j = 6 * w;
                while (j > 0)
                {
                    rgb[i--] = 0;
                    j--;
                }
                i -= (sx - 2 * w) * 3;
            }
        }
        public static unsafe void CLIP(int aa, out byte rgb)
        {
            aa = aa < 0 ? 0 : aa;
            aa = aa > 255 ? 255 : aa;

            rgb = (byte)aa;
        }
        public static unsafe int dc1394_bayer_HQLinear(byte[] bayerArr, /*byte[]*/IntPtr rgbArr, int sx, int sy, dc1394color_filter_t tile)
        {
            // High-Quality Linear Interpolation For Demosaicing Of
            // Bayer-Patterned Color Images, by Henrique S. Malvar, Li-wei He, and
            // Ross Cutler, in ICASSP'04

            int bayerStep = sx;
            int rgbStep = 3 * sx;
            int width = sx;
            int height = sy;
            int blue = (tile == dc1394color_filter_t.DC1394_COLOR_FILTER_BGGR || tile == dc1394color_filter_t.DC1394_COLOR_FILTER_GBRG) ? -1 : 1;
            int start_with_green = (tile == dc1394color_filter_t.DC1394_COLOR_FILTER_GBRG || tile == dc1394color_filter_t.DC1394_COLOR_FILTER_GRBG) ? 1 : 0;

            if ((tile > dc1394color_filter_t.DC1394_COLOR_FILTER_MAX) || (tile < dc1394color_filter_t.DC1394_COLOR_FILTER_MIN))
                return -1;

            fixed (byte* bayerfixed = bayerArr)
            {
                var bayer = (byte*)bayerfixed;
                //var rgb = (byte*)rgbfixed;
                var rgb = (byte*)rgbArr.ToPointer();

                ClearBorders(rgb, sx, sy, 2);
                rgb += 2 * rgbStep + 6 + 1;
                height -= 4;
                width -= 4;

                /* We begin with a (+1 line,+1 column) offset with respect to bilinear decoding, so start_with_green is the same, but blue is opposite */
                blue = -blue;

                for (; (height--) != 0; bayer += bayerStep, rgb += rgbStep)
                {
                    int t0, t1;
                    byte* bayerEnd = bayer + width;
                    int bayerStep2 = bayerStep * 2;
                    int bayerStep3 = bayerStep * 3;
                    int bayerStep4 = bayerStep * 4;

                    if (start_with_green == 1)
                    {
                        /* at green pixel */
                        rgb[0] = bayer[bayerStep2 + 2];
                        t0 = rgb[0] * 5
                            + ((bayer[bayerStep + 2] + bayer[bayerStep3 + 2]) << 2)
                            - bayer[2]
                            - bayer[bayerStep + 1]
                            - bayer[bayerStep + 3]
                            - bayer[bayerStep3 + 1]
                            - bayer[bayerStep3 + 3]
                            - bayer[bayerStep4 + 2]
                            + ((bayer[bayerStep2] + bayer[bayerStep2 + 4] + 1) >> 1);
                        t1 = rgb[0] * 5 +
                            ((bayer[bayerStep2 + 1] + bayer[bayerStep2 + 3]) << 2)
                            - bayer[bayerStep2]
                            - bayer[bayerStep + 1]
                            - bayer[bayerStep + 3]
                            - bayer[bayerStep3 + 1]
                            - bayer[bayerStep3 + 3]
                            - bayer[bayerStep2 + 4]
                            + ((bayer[2] + bayer[bayerStep4 + 2] + 1) >> 1);
                        t0 = (t0 + 4) >> 3;
                        CLIP(t0, out rgb[-blue]);
                        t1 = (t1 + 4) >> 3;
                        CLIP(t1, out rgb[blue]);
                        bayer++;
                        rgb += 3;
                    }

                    if (blue > 0)
                    {
                        for (; bayer <= bayerEnd - 2; bayer += 2, rgb += 6)
                        {
                            /* B at B */
                            rgb[1] = bayer[bayerStep2 + 2];
                            /* R at B */
                            t0 = ((bayer[bayerStep + 1] + bayer[bayerStep + 3] +
                                   bayer[bayerStep3 + 1] + bayer[bayerStep3 + 3]) << 1)
                                -
                                (((bayer[2] + bayer[bayerStep2] +
                                   bayer[bayerStep2 + 4] + bayer[bayerStep4 +
                                                                 2]) * 3 + 1) >> 1)
                                + rgb[1] * 6;
                            /* G at B */
                            t1 = ((bayer[bayerStep + 2] + bayer[bayerStep2 + 1] +
                                   bayer[bayerStep2 + 3] + bayer[bayerStep3 + 2]) << 1)
                                - (bayer[2] + bayer[bayerStep2] +
                                   bayer[bayerStep2 + 4] + bayer[bayerStep4 + 2])
                                + (rgb[1] << 2);
                            t0 = (t0 + 4) >> 3;
                            CLIP(t0, out rgb[-1]);
                            t1 = (t1 + 4) >> 3;
                            CLIP(t1, out rgb[0]);
                            /* at green pixel */
                            rgb[3] = bayer[bayerStep2 + 3];
                            t0 = rgb[3] * 5
                                + ((bayer[bayerStep + 3] + bayer[bayerStep3 + 3]) << 2)
                                - bayer[3]
                                - bayer[bayerStep + 2]
                                - bayer[bayerStep + 4]
                                - bayer[bayerStep3 + 2]
                                - bayer[bayerStep3 + 4]
                                - bayer[bayerStep4 + 3]
                                +
                                ((bayer[bayerStep2 + 1] + bayer[bayerStep2 + 5] +
                                  1) >> 1);
                            t1 = rgb[3] * 5 +
                                ((bayer[bayerStep2 + 2] + bayer[bayerStep2 + 4]) << 2)
                                - bayer[bayerStep2 + 1]
                                - bayer[bayerStep + 2]
                                - bayer[bayerStep + 4]
                                - bayer[bayerStep3 + 2]
                                - bayer[bayerStep3 + 4]
                                - bayer[bayerStep2 + 5]
                                + ((bayer[3] + bayer[bayerStep4 + 3] + 1) >> 1);
                            t0 = (t0 + 4) >> 3;
                            CLIP(t0, out rgb[2]);
                            t1 = (t1 + 4) >> 3;
                            CLIP(t1, out rgb[4]);
                        }
                    }
                    else
                    {
                        for (; bayer <= bayerEnd - 2; bayer += 2, rgb += 6)
                        {
                            /* R at R */
                            rgb[-1] = bayer[bayerStep2 + 2];
                            /* B at R */
                            t0 = ((bayer[bayerStep + 1] + bayer[bayerStep + 3] +
                                   bayer[bayerStep3 + 1] + bayer[bayerStep3 + 3]) << 1)
                                -
                                (((bayer[2] + bayer[bayerStep2] +
                                   bayer[bayerStep2 + 4] + bayer[bayerStep4 +
                                                                 2]) * 3 + 1) >> 1)
                                + rgb[-1] * 6;
                            /* G at R */
                            t1 = ((bayer[bayerStep + 2] + bayer[bayerStep2 + 1] +
                                   bayer[bayerStep2 + 3] + bayer[bayerStep * 3 +
                                                                 2]) << 1)
                                - (bayer[2] + bayer[bayerStep2] +
                                   bayer[bayerStep2 + 4] + bayer[bayerStep4 + 2])
                                + (rgb[-1] << 2);
                            t0 = (t0 + 4) >> 3;
                            CLIP(t0, out rgb[1]);
                            t1 = (t1 + 4) >> 3;
                            CLIP(t1, out rgb[0]);

                            /* at green pixel */
                            rgb[3] = bayer[bayerStep2 + 3];
                            t0 = rgb[3] * 5
                                + ((bayer[bayerStep + 3] + bayer[bayerStep3 + 3]) << 2)
                                - bayer[3]
                                - bayer[bayerStep + 2]
                                - bayer[bayerStep + 4]
                                - bayer[bayerStep3 + 2]
                                - bayer[bayerStep3 + 4]
                                - bayer[bayerStep4 + 3]
                                +
                                ((bayer[bayerStep2 + 1] + bayer[bayerStep2 + 5] +
                                  1) >> 1);
                            t1 = rgb[3] * 5 +
                                ((bayer[bayerStep2 + 2] + bayer[bayerStep2 + 4]) << 2)
                                - bayer[bayerStep2 + 1]
                                - bayer[bayerStep + 2]
                                - bayer[bayerStep + 4]
                                - bayer[bayerStep3 + 2]
                                - bayer[bayerStep3 + 4]
                                - bayer[bayerStep2 + 5]
                                + ((bayer[3] + bayer[bayerStep4 + 3] + 1) >> 1);
                            t0 = (t0 + 4) >> 3;
                            CLIP(t0, out rgb[4]);
                            t1 = (t1 + 4) >> 3;
                            CLIP(t1, out rgb[2]);
                        }
                    }

                    if (bayer < bayerEnd)
                    {
                        /* B at B */
                        rgb[blue] = bayer[bayerStep2 + 2];
                        /* R at B */
                        t0 = ((bayer[bayerStep + 1] + bayer[bayerStep + 3] +
                               bayer[bayerStep3 + 1] + bayer[bayerStep3 + 3]) << 1)
                            -
                            (((bayer[2] + bayer[bayerStep2] +
                               bayer[bayerStep2 + 4] + bayer[bayerStep4 +
                                                             2]) * 3 + 1) >> 1)
                            + rgb[blue] * 6;
                        /* G at B */
                        t1 = (((bayer[bayerStep + 2] + bayer[bayerStep2 + 1] +
                                bayer[bayerStep2 + 3] + bayer[bayerStep3 + 2])) << 1)
                            - (bayer[2] + bayer[bayerStep2] +
                               bayer[bayerStep2 + 4] + bayer[bayerStep4 + 2])
                            + (rgb[blue] << 2);
                        t0 = (t0 + 4) >> 3;
                        CLIP(t0, out rgb[-blue]);
                        t1 = (t1 + 4) >> 3;
                        CLIP(t1, out rgb[0]);
                        bayer++;
                        rgb += 3;
                    }

                    bayer -= width;
                    rgb -= width * 3;

                    blue = -blue;
                    start_with_green = (start_with_green == 0) ? 1 : 0;
                }
            }

            return 0;

        }
    }
}
