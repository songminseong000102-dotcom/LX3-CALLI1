using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using static VisionInspector.MLModel1;

namespace VisionInspector
{
    
    public static class ALG
    {
        public static Result AI(this Mat src, cInspection iparams, Result rt)
        {
            if (rt == null)
                rt = new Result();
            rt.algorithm = Algorithms.AI;

            //Thread.Sleep(100);
            ModelInput sampleData = new ModelInput()
            {
                ImageSource = src.ToBytes(),
            };

            // Make a single prediction on the sample data and print results
            var result = Predict(sampleData);
            if (iparams.AIPartsType == result.PredictedLabel)
            {
                rt.Score = Math.Round(result.Score.Max() * 100,3);
                if (rt.Score >= iparams.Min && rt.Score <= iparams.Max)
                {
                    rt.TotalJudge = true;
                }
                else
                {
                    rt.TotalJudge = false;
                }
            }
            else
            {
                rt.TotalJudge = false;
            }
            
           

            return rt;
        }
        public static Result ColorDetect(this Mat src, cInspection iparams, Result rt, Mat srcClone = null, Mat mask = null)
        {
            if (rt == null)
                rt = new Result();
            if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
            {
                src = src - mask;
            }
            rt.algorithm = Algorithms.ColorDetect;
            rt.DrawResult = new Mat();
            src = src.CvtColor(ColorConversionCodes.RGB2GRAY);
            
            //src = src.Threshold(iparams.CL_ThesholdL, 255, ThresholdTypes.BinaryInv);
            src = src.InRange(Scalar.FromRgb(iparams.CL_ThesholdL, iparams.CL_ThesholdL, iparams.CL_ThesholdL), Scalar.FromRgb(iparams.CL_ThesholdH, iparams.CL_ThesholdH, iparams.CL_ThesholdH));
            if (iparams.CL_OutRange) src = ~src;
            //Cv2.ImShow("4", src);
            Mat last = new Mat();
            Mat Cclone = new Mat();
            Cv2.CvtColor(src, rt.DrawResult, ColorConversionCodes.GRAY2BGR);
            if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
            {
                Cclone = srcClone - mask;
                Mat maskclone = mask.CvtColor(ColorConversionCodes.RGB2GRAY);
                Cv2.BitwiseAnd(~src, ~maskclone, last);
                //Cv2.ImShow("4", last);
                Mat mmm = ~last.CvtColor(ColorConversionCodes.GRAY2RGB);

                rt.DrawResult = srcClone - (mmm - mask);
                //Cv2.ImShow("5", rt.DrawResult);
            }
            else
            {
                rt.DrawResult = srcClone - rt.DrawResult;
            }


            if (iparams.ColorMode == colorMode.RGB)
            {
                Scalar color;
                if (mask != null)
                    color = Cclone.Mean(last);
                else
                    color = srcClone.Mean(~src);

                rt.ColorRGB = new Tuple<int, int, int>((int)color.Val2, (int)color.Val1, (int)color.Val0);
                rt.ColorDrRGB = new Tuple<int, int, int>((int)color.Val2, (int)color.Val1, (int)color.Val0);
                rt.saveResult = $"{rt.ColorRGB.Item1}/{rt.ColorRGB.Item2}/{rt.ColorRGB.Item3}";
                rt.saveMax = $"{iparams.cl1Max}/{iparams.cl2Max}/{iparams.cl3Max}";
                rt.saveMin = $"{iparams.cl1Min}/{iparams.cl2Min}/{iparams.cl3Min}";
                rt.colorSystem = ColorSystem.RGB;
                if (iparams.CL_RMinUse)
                {
                    rt.TotalJudge &= iparams.cl1Min <= rt.ColorRGB.Item1;
                }
                if (iparams.CL_RMaxUse)
                {
                    rt.TotalJudge &= iparams.cl1Max >= rt.ColorRGB.Item1;
                }
                if (iparams.CL_GMinUse)
                {
                    rt.TotalJudge &= iparams.cl2Min <= rt.ColorRGB.Item2;
                }
                if (iparams.CL_GMaxUse)
                {
                    rt.TotalJudge &= iparams.cl2Max >= rt.ColorRGB.Item2;
                }
                if (iparams.CL_BMinUse)
                {
                    rt.TotalJudge &= iparams.cl3Min <= rt.ColorRGB.Item3;
                }
                if (iparams.CL_BMaxUse)
                {
                    rt.TotalJudge &= iparams.cl3Max >= rt.ColorRGB.Item3;
                }
            }
            else if (iparams.ColorMode == colorMode.Extraction)
            {
                Scalar AvgCl;
                //if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
                //    AvgCl = Cclone.Mean(last);
                //else
                AvgCl = srcClone.Mean(~src);
                var HLS = srcClone.CvtColor(ColorConversionCodes.BGR2HLS);
                Scalar color = HLS.Mean(~src);
                rt.colorSystem = ColorSystem.Extraction;
                rt.ColorRGB = new Tuple<int, int, int>((int)color.Val0 * 2, (int)color.Val1, (int)color.Val2);
                rt.ColorDrRGB = new Tuple<int, int, int>((int)AvgCl.Val2, (int)AvgCl.Val1, (int)AvgCl.Val0);
                //var HL = (iparams.CL_ExtractR * 1.0) - 15;
                //var HH = (iparams.CL_ExtractR * 1.0) + 15;

                int lowB = iparams.CL_ExtractB - 60;
                int lowG = iparams.CL_ExtractG - 60;
                int lowR = (int)(iparams.CL_ExtractR / 2) - 20;
                Scalar lowColor = Scalar.FromRgb(lowB < 0 ? 0 : lowB
                                                        , lowG < 0 ? 0 : lowG
                                                        , lowR < 0 ? 0 : lowR);
                int hiB = iparams.CL_ExtractB + 60;
                int hiG = iparams.CL_ExtractG + 60;
                int hiR = (int)(iparams.CL_ExtractR / 2) + 20;
                Scalar upColor = Scalar.FromRgb(hiB > 255 ? 255 : hiB
                                                        , hiG > 255 ? 255 : hiG
                                                        , hiR > 180 ? 180 : hiR);

                Mat dst = HLS.InRange(lowColor, upColor);
                var TotalBlob = dst.ConnectedComponentsEx(PixelConnectivity.Connectivity8);
                rt.ColorExtractCount = TotalBlob.Blobs.Where(x => x.Label > 0).Sum(x => x.Area);
                rt.saveResult = $"{rt.ColorRGB.Item1}/{rt.ColorRGB.Item2}/{rt.ColorRGB.Item3}/{rt.ColorExtractCount}";
                rt.saveMax = $"{iparams.cl1Max}/{iparams.cl2Max}/{iparams.cl3Max}/{iparams.CL_ExtractMax}";
                rt.saveMin = $"{iparams.cl1Min}/{iparams.cl2Min}/{iparams.cl3Min}/{iparams.CL_ExtractMin}";
                if (iparams.CL_ExtractMinUse)
                {
                    rt.TotalJudge &= iparams.CL_ExtractMin <= rt.ColorExtractCount;
                }
                if (iparams.CL_ExtractMaxUse)
                {
                    rt.TotalJudge &= iparams.CL_ExtractMax >= rt.ColorExtractCount;
                }
                if (iparams.CL_RMinUse)
                {
                    rt.TotalJudge &= iparams.cl1Min <= rt.ColorRGB.Item1;
                }
                if (iparams.CL_RMaxUse)
                {
                    rt.TotalJudge &= iparams.cl1Max >= rt.ColorRGB.Item1;
                }
                if (iparams.CL_GMinUse)
                {
                    rt.TotalJudge &= iparams.cl2Min <= rt.ColorRGB.Item2;
                }
                if (iparams.CL_GMaxUse)
                {
                    rt.TotalJudge &= iparams.cl2Max >= rt.ColorRGB.Item2;
                }
                if (iparams.CL_BMinUse)
                {
                    rt.TotalJudge &= iparams.cl3Min <= rt.ColorRGB.Item3;
                }
                if (iparams.CL_BMaxUse)
                {
                    rt.TotalJudge &= iparams.cl3Max >= rt.ColorRGB.Item3;
                }
                dst = dst.CvtColor(ColorConversionCodes.GRAY2BGR);

                rt.DrawResult = srcClone - ~dst;

            }
            else if (iparams.ColorMode == colorMode.HLS)
            {

                Scalar AvgCl;
                if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
                    AvgCl = Cclone.Mean(last);
                else
                    AvgCl = srcClone.Mean(~src);
                var HLS = srcClone.CvtColor(ColorConversionCodes.BGR2HLS);
                Scalar color = HLS.Mean(~src);

                rt.ColorRGB = new Tuple<int, int, int>((int)color.Val0 * 2, (int)color.Val1, (int)color.Val2);
                rt.ColorDrRGB = new Tuple<int, int, int>((int)AvgCl.Val2, (int)AvgCl.Val1, (int)AvgCl.Val0);
                rt.saveResult = $"{rt.ColorRGB.Item1}:{rt.ColorRGB.Item2}:{rt.ColorRGB.Item3}";
                rt.saveMax = $"{iparams.cl1Max}/{iparams.cl2Max}/{iparams.cl3Max}";
                rt.saveMin = $"{iparams.cl1Min}/{iparams.cl2Min}/{iparams.cl3Min}";
                rt.colorSystem = ColorSystem.HLS;
                if (iparams.CL_RMinUse)
                {
                    rt.TotalJudge &= iparams.cl1Min <= rt.ColorRGB.Item1;
                }
                if (iparams.CL_RMaxUse)
                {
                    rt.TotalJudge &= iparams.cl1Max >= rt.ColorRGB.Item1;
                }
                if (iparams.CL_GMinUse)
                {
                    rt.TotalJudge &= iparams.cl2Min <= rt.ColorRGB.Item2;
                }
                if (iparams.CL_GMaxUse)
                {
                    rt.TotalJudge &= iparams.cl2Max >= rt.ColorRGB.Item2;
                }
                if (iparams.CL_BMinUse)
                {
                    rt.TotalJudge &= iparams.cl3Min <= rt.ColorRGB.Item3;
                }
                if (iparams.CL_BMaxUse)
                {
                    rt.TotalJudge &= iparams.cl3Max >= rt.ColorRGB.Item3;
                }
            }
            return rt;
        }
        public static Result BlobAnalyze(this Mat src, cInspection iparams, Result rt , Mat srcClone = null, Mat mask = null)
        {
            if( rt == null)
               rt = new Result();

            if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
            {
                src = src - mask;
            }
            rt.algorithm = Algorithms.BlobAnalyze;
            rt.DrawResult = srcClone.Clone();
            src = src.CvtColor(ColorConversionCodes.RGB2GRAY);
            //src = (src - 50) * 2.0;
            //Cv2.ImShow("S", src);
            //Cv2.CvtColor(src, rt.DrawResult, ColorConversionCodes.GRAY2BGR);
          
            if (iparams.CL_OutRange)
            {
                src = ~src;
                if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
                {
                    mask = mask.CvtColor(ColorConversionCodes.RGB2GRAY);
                    src = src - mask;
                }
            }
            src = src.InRange(Scalar.FromRgb(iparams.CL_ThesholdL, iparams.CL_ThesholdL, iparams.CL_ThesholdL), Scalar.FromRgb(iparams.CL_ThesholdH, iparams.CL_ThesholdH, iparams.CL_ThesholdH));
            if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
            {
                if (mask.Type() == MatType.CV_8UC3)
                    mask = mask.CvtColor(ColorConversionCodes.RGB2GRAY);

                src = src - mask;
            }
            src = src.MorphologyEx(MorphTypes.Open, null, null, iparams.B_Open);
            src = src.MorphologyEx(MorphTypes.Close, null, null, iparams.B_Close);
            Mat labels = new Mat();
            Mat stats = new Mat();
            Mat centroids = new Mat();
            var TotalBlob = src.ConnectedComponentsEx(PixelConnectivity.Connectivity8);
            ConnectedComponents.Blob BigB = new ConnectedComponents.Blob();
            //int TotalCount = src.ConnectedComponentsWithStats(labels, stats, centroids, iparams.Connectivity);
            if (TotalBlob != null && TotalBlob.Blobs.Count > 1)
            {
                BigB = TotalBlob.GetLargestBlob();
                rt.BlLocation = new System.Drawing.Point((int)BigB.Centroid.X, (int)BigB.Centroid.Y);

            }else
            {
                rt.BlLocation = new System.Drawing.Point();
            }
            IEnumerable<ConnectedComponents.Blob> FBlobs = null;
           
            if (iparams.B_BlobfilterMin != 0 && iparams.B_BlobfilterMax != 0)
            {
                FBlobs = TotalBlob.Blobs.Where(x => x.Area > iparams.B_BlobfilterMin && x.Area < iparams.B_BlobfilterMax && x.Label != 0);
            }
            else if(iparams.B_BlobfilterMax != 0)
            {
                FBlobs = TotalBlob.Blobs.Where(x => x.Area < iparams.B_BlobfilterMax && x.Label != 0);
            }
            else if(iparams.B_BlobfilterMin != 0)
            {
                FBlobs = TotalBlob.Blobs.Where(x => x.Area > iparams.B_BlobfilterMin && x.Label != 0);
            }else
            {
                FBlobs = TotalBlob.Blobs.AsEnumerable();
            }

            if (FBlobs != null)
            {
                rt.PixelCount = FBlobs.Where(x=>x.Label != 0).Sum(x => x.Area);
                foreach (var b in FBlobs)
                {
                    rt.DrawResult.Rectangle(b.Rect, Scalar.Green);
                }

                src = src.CvtColor(ColorConversionCodes.GRAY2BGR);

                unsafe
                {
                    for (int i = 0; i < src.Rows; i++)
                    {
                        for (int k = 0; k < src.Cols; k++)
                        {
                            byte r, g, b;
                            byte* data = (byte*)src.DataPointer;
                            byte* DD = (byte*)rt.DrawResult.DataPointer;

                            b = data[i * src.Step() + k * src.ElemSize() + 0];
                            g = data[i * src.Step() + k * src.ElemSize() + 1];
                            r = data[i * src.Step() + k * src.ElemSize() + 2];
                            if (b == 255 && g == 255 && r == 255)
                            {
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 0] = 0;
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 1] = 0;
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 2] = 255;
                            }
                        }
                    }
                }

                //rt.DrawResult += src;
                rt.Totalblobs = FBlobs.Where(x => x.Label != 0).Count();
                if(iparams.B_TotalPixelMinUse && rt.TotalJudge)
                {
                    rt.TotalJudge = iparams.Min <= rt.PixelCount;
                }
                if (iparams.B_TotalPixelMaxUse && rt.TotalJudge)
                {
                    rt.TotalJudge = iparams.Max >= rt.PixelCount;
                }
                if(iparams.B_TotalBlobCountMinUse && rt.TotalJudge)
                {
                    rt.TotalJudge = iparams.B_MIN <= rt.Totalblobs;
                }
                if (iparams.B_TotalBlobCountMaxUse && rt.TotalJudge)
                {
                    rt.TotalJudge = iparams.B_MAX >= rt.Totalblobs;
                }
                if (iparams.B_LocXMinUse && rt.TotalJudge)
                {
                    rt.TotalJudge = (iparams.B_Base_Point.X - iparams.B_Loc_X_Min) <= BigB.Centroid.X;
                }
                if (iparams.B_LocXMaxUse && rt.TotalJudge)
                {
                    rt.TotalJudge = (iparams.B_Base_Point.X + iparams.B_Loc_X_Max) >= BigB.Centroid.X;
                }
                if (iparams.B_LocYMinUse && rt.TotalJudge)
                {
                    rt.TotalJudge = (iparams.B_Base_Point.Y - iparams.B_Loc_Y_Min) <= BigB.Centroid.Y;
                }
                if (iparams.B_LocYMaxUse && rt.TotalJudge)
                {
                    rt.TotalJudge = (iparams.B_Base_Point.Y + iparams.B_Loc_Y_Max) >= BigB.Centroid.Y;
                }
                //Console.WriteLine($"BLOB Judge = {rt.TotalJudge}");
                rt.saveResult = $"{rt.Totalblobs}/{rt.PixelCount}/({rt.BlLocation.X},{rt.BlLocation.Y})";
                rt.saveMin = $"{iparams.B_MIN}/{iparams.Min}/({iparams.B_Loc_X_Min},{iparams.B_Loc_Y_Min})";
                rt.saveMax = $"{iparams.B_MAX}/{iparams.Max}/({iparams.B_Loc_X_Max},{iparams.B_Loc_Y_Max})";
                
            }
            else
            {
                rt.BlobJudge = false;
                rt.TotalJudge = false;
            }
            return rt;
        }

        #region TEST
        //public static Result PatternMatching(this Mat src, cInspection iparams, Result rt, Mat srcClone = null, Mat mask = null)
        //{
        //    if (rt == null)
        //        rt = new Result();
        //    rt.DrawResult = src.Clone();
        //    rt.algorithm = Algorithms.PatternMatching;
        //    MIL_ID MilApplication = MIL.M_NULL;     // Application identifier.
        //    MIL_ID MilSystem = MIL.M_NULL;          // System identifier.
        //    MIL_ID MilDisplay = MIL.M_NULL;         // Display identifier.
        //    int SINGLE_MODEL_SEARCH_SPEED = MIL.M_MEDIUM;
        //    byte[] Bbyte = new byte[src.Width * src.Height];
        //    // Allocate defaults.
        //    MIL.MappAllocDefault(MIL.M_DEFAULT, ref MilApplication, ref MilSystem, ref MilDisplay, MIL.M_NULL, MIL.M_NULL);

        //    /////////////////////////////////////////////////////////////////////////////////////////


        //    MIL_ID MilImage = MIL.M_NULL;                               // Image buffer identifier.
        //    MIL_ID rMilImage = MIL.M_NULL;
        //    MIL_ID DCMilImage = MIL.M_NULL;
        //    MIL_ID DRMilImage = MIL.M_NULL;
        //    MIL_ID m_Graphic = MIL.M_NULL;                            // Graphic list indentifier.
        //    MIL_ID MilSearchContext = MIL.M_NULL;                       // Search context.
        //    MIL_ID MilResult = MIL.M_NULL;                              // Result identifier.
        //    MIL_INT[] Model = new MIL_INT[1];               // Model index.
        //    MIL_INT NumResults = 0;                                         // Number of results found.
        //    var rMat = new Mat();

        //    double[] Score = new double[1];         // Model correlation score.
        //    double[] XPosition = new double[1];     // Model X position.
        //    double[] YPosition = new double[1];     // Model Y position. 
        //    double[] Angle = new double[1];         // Model occurrence angle.
        //    double[] Scale = new double[1];         // Model occurrence scale.
        //    double Time = 0.0;
        //    var srcgray = src.Clone().CvtColor(ColorConversionCodes.RGB2GRAY);

        //    // Bench variable.
        //    MIL.MbufAlloc2d(MilSystem, src.Width, src.Height, 8 + MIL.M_UNSIGNED, MIL.M_IMAGE + MIL.M_PROC + MIL.M_DISP, ref MilImage);
        //    Marshal.Copy(srcgray.DataStart, Bbyte, 0, Bbyte.Length);
        //    MIL.MbufAllocColor(MilSystem, 3, src.Width, src.Height, 8 + MIL.M_UNSIGNED, MIL.M_IMAGE + MIL.M_PROC + MIL.M_DISP, ref DRMilImage);
        //    MIL.MbufPut(MilImage, Bbyte);
        //    byte[] Cbyte = new byte[src.Width * src.Height * 3];
        //    Marshal.Copy(src.DataStart, Cbyte, 0, Cbyte.Length);
        //    MIL.MbufPutColor(DRMilImage, MIL.M_PACKED + MIL.M_RGB24, MIL.M_ALL_BANDS, Cbyte);
        //    // MIL.MdispSelect(MilDisplay, DRMilImage);
        //    // Restore the model image and display it.
        //    if (File.Exists(iparams.Path))
        //    {
        //        rMat = new Mat(iparams.Path).CvtColor(ColorConversionCodes.RGB2GRAY);
        //        byte[] rByte = new byte[rMat.Width * rMat.Height];

        //        MIL.MbufAlloc2d(MilSystem, rMat.Width, rMat.Height, 8 + MIL.M_UNSIGNED, MIL.M_IMAGE + MIL.M_PROC, ref rMilImage);
        //        Marshal.Copy(rMat.DataStart, rByte, 0, rByte.Length);
        //        MIL.MbufPut(rMilImage, rByte);

        //    }
        //    else return null;


        //    //MIL.MdispSelect(MilDisplay, MilImage);
        //    MIL.MmodAlloc(MilSystem, MIL.M_GEOMETRIC, MIL.M_DEFAULT, ref MilSearchContext);

        //    // Allocate a result buffer.
        //    MIL.MmodAllocResult(MilSystem, MIL.M_DEFAULT, ref MilResult);
        //    // Define the model.
        //    MIL.MmodDefine(MilSearchContext, MIL.M_IMAGE, rMilImage, 0d, 0d, (double)rMat.Width, (double)rMat.Height);
        //    //Smooth
        //    MIL.MmodControl(MilSearchContext, MIL.M_CONTEXT, MIL.M_SMOOTHNESS, (double)iparams.Smooth);
        //    int addedIndex = 0;
        //    MIL.MmodInquire(MilSearchContext, MIL.M_CONTEXT, MIL.M_NUMBER_MODELS + MIL.M_TYPE_MIL_INT, ref addedIndex);
        //    if (addedIndex >= 0)
        //    {
        //        MIL.MmodControl(MilSearchContext, MIL.M_CONTEXT, MIL.M_NUMBER, 1);
        //        MIL.MmodControl(MilSearchContext, MIL.M_CONTEXT, MIL.M_TIMEOUT, iparams.PtTimeOut);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_ACCEPTANCE, 10.0);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_CERTAINTY, 90);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_ANGLE_DELTA_NEG, iparams.DetectAngleB);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_ANGLE_DELTA_POS, iparams.DetectAngleE);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_SCALE_MIN_FACTOR, 0.95);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_SCALE_MAX_FACTOR, 1.15);
        //        // Set the search speed.
        //        MIL.MmodControl(MilSearchContext, MIL.M_CONTEXT, MIL.M_SPEED, SINGLE_MODEL_SEARCH_SPEED);
        //        MIL.MmodControl(MilSearchContext, MIL.M_CONTEXT, MIL.M_DETAIL_LEVEL, SINGLE_MODEL_SEARCH_SPEED);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_POSITION_DELTA_NEG_X, (src.Width / 2) - iparams.DetectRange);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_POSITION_DELTA_NEG_Y, (src.Height / 2) - iparams.DetectRange);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_POSITION_DELTA_POS_X, (src.Width / 2) + iparams.DetectRange);
        //        MIL.MmodControl(MilSearchContext, MIL.M_DEFAULT, MIL.M_POSITION_DELTA_POS_Y, (src.Height / 2) + iparams.DetectRange);

        //        // Preprocess the search context.
        //        MIL.MmodPreprocess(MilSearchContext, MIL.M_DEFAULT);

        //        // Clear annotations.
        //        //MIL.MgraClear(MIL.M_DEFAULT, GraphicList);

        //        // Load the single model target image.
        //        //MIL.MbufLoad(SINGLE_MODEL_TARGET_IMAGE, MilImage);

        //        // Dummy first call for bench measure purpose only (bench stabilization, cache effect, etc...). This first call is NOT required by the application.
        //        MIL.MmodFind(MilSearchContext, MilImage, MilResult);

        //        // Reset the timer.


        //        // Find the model.
        //        MIL.MmodFind(MilSearchContext, MilImage, MilResult);

        //        // Read the find time.


        //        // Get the number of models found.
        //        MIL.MmodGetResult(MilResult, MIL.M_DEFAULT, MIL.M_NUMBER + MIL.M_TYPE_MIL_INT, ref NumResults);

        //        MIL.MgraAlloc(MilSystem, ref m_Graphic);

        //        MIL.MgraBackColor(m_Graphic, MIL.M_COLOR_GREEN);
        //        MIL.MgraControl(m_Graphic, MIL.M_COLOR, MIL.M_COLOR_GREEN);

        //        MIL.MmodDraw(m_Graphic, MilResult, DRMilImage, MIL.M_DRAW_BOX + MIL.M_DRAW_POSITION + MIL.M_DRAW_EDGES, MIL.M_ALL, MIL.M_DEFAULT);
        //        MIL.MbufGetColor(DRMilImage, MIL.M_PACKED + MIL.M_RGB24, MIL.M_ALL_BANDS, Cbyte);
        //        Mat ReMat = new Mat(src.Height, src.Width, MatType.CV_8UC3);

        //        Marshal.Copy(Cbyte, 0, ReMat.DataStart, Cbyte.Length);
        //        rt.DrawResult = ReMat;
        //        //Cv2.ImShow("Edge", ReMat);
        //        if (NumResults >= 1)
        //        {
        //            MIL.MmodGetResult(MilResult, MIL.M_DEFAULT, MIL.M_INDEX + MIL.M_TYPE_MIL_INT, Model);
        //            MIL.MmodGetResult(MilResult, MIL.M_DEFAULT, MIL.M_POSITION_X, XPosition);
        //            MIL.MmodGetResult(MilResult, MIL.M_DEFAULT, MIL.M_POSITION_Y, YPosition);
        //            MIL.MmodGetResult(MilResult, MIL.M_DEFAULT, MIL.M_ANGLE, Angle);
        //            MIL.MmodGetResult(MilResult, MIL.M_DEFAULT, MIL.M_SCALE, Scale);
        //            MIL.MmodGetResult(MilResult, MIL.M_DEFAULT, MIL.M_SCORE, Score);

        //            rt.Score = Math.Round(Score[0], 2);
        //            rt.Angle = Math.Round(Angle[0], 2);
        //            rt.Scale = Math.Round(Scale[0], 2);
        //            var LocX = (src.Width / 2) - XPosition[0];
        //            var LocY = (src.Height / 2) - YPosition[0];
        //            rt.LocationX = Math.Round(LocX, 2);
        //            rt.LocationY = Math.Round(LocY, 2);
        //            bool Judge = true;
        //            if (iparams.PtUseScoreMin)
        //            {
        //                Judge = rt.Score >= iparams.Min;
        //            }
        //            if (iparams.PtUseScoreMax && Judge)
        //            {
        //                Judge &= rt.Score <= iparams.Max;
        //            }
        //            if (iparams.PtUseLocXMin && Judge)
        //            {
        //                Judge &= rt.LocationX >= iparams.locXMin;
        //            }
        //            if (iparams.PtUseLocXMax && Judge)
        //            {
        //                Judge &= rt.LocationX <= iparams.locXMax;
        //            }
        //            if (iparams.PtUseLocYMin && Judge)
        //            {
        //                Judge &= rt.LocationY >= iparams.locYMin;
        //            }
        //            if (iparams.PtUseLocYMax && Judge)
        //            {
        //                Judge &= rt.LocationY <= iparams.locYMax;
        //            }
        //            if (iparams.PtUseAngle && Judge)
        //            {
        //                Judge &= Math.Abs(rt.Angle) <= iparams.PtAngleSpec;
        //            }
        //            rt.PatternJudge = Judge;
        //            rt.TotalJudge = Judge;
        //        }
        //        else
        //        {
        //            rt.Score = 0;
        //            rt.Angle = 0;
        //            rt.Scale = 0;
        //            rt.LocationX = 0;
        //            rt.LocationY = 0;

        //            bool Judge = true;
        //            if (iparams.PtUseScoreMin)
        //            {
        //                Judge = rt.Score >= iparams.Min;
        //            }
        //            if (iparams.PtUseScoreMax && Judge)
        //            {
        //                Judge &= rt.Score <= iparams.Max;
        //            }

        //            rt.PatternJudge = Judge;
        //            rt.TotalJudge = Judge;
        //        }

        //    }
        //    // Free MIL objects.
        //    MIL.MgraFree(m_Graphic);
        //    MIL.MbufFree(MilImage);
        //    MIL.MbufFree(rMilImage);
        //    MIL.MbufFree(DRMilImage);
        //    MIL.MmodFree(MilSearchContext);
        //    MIL.MmodFree(MilResult);
        //    MIL.MappFreeDefault(MilApplication, MilSystem, MilDisplay, MIL.M_NULL, MIL.M_NULL);
        //    return rt;
        //}

        //public static Result PatternMatching(this Mat src, cInspection iparams, Result rt, Mat srcClone = null, Mat mask = null)
        //{
        //    if (rt == null)
        //        rt = new Result();
        //    if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
        //    {
        //        src = src - mask;
        //    }
        //    rt.algorithm = Algorithms.ColorDetect;
        //    rt.DrawResult = srcClone.Clone();
        //    src = src.CvtColor(ColorConversionCodes.RGB2GRAY);

        //    src = (src - 50) * 2;
        //    src = src.GaussianBlur(new Size(7, 7), 2);

        //    src = src.Canny(iparams.Loc_Th_MIN, iparams.Loc_Th_MAX, 5);
        //    Point[][] contour;
        //    HierarchyIndex[] hier;
        //    src.FindContours(out contour, out hier, RetrievalModes.External, ContourApproximationModes.ApproxNone);
        //    double bigist = 0;
        //    Rect bigrect = new Rect();
        //    int bigidx = 0;
        //    for (int i = 0; i < contour.Length; i++)
        //    {
        //        var area = Cv2.ContourArea(contour[i]);
        //        var brect = Cv2.BoundingRect(contour[i]);
        //        if ((bigist < area) && brect.Width > iparams.B_BlobfilterMin && brect.Height > iparams.B_BlobfilterMin && brect.Width < iparams.B_BlobfilterMax && brect.Height < iparams.B_BlobfilterMax)
        //        {
        //            bigist = area;
        //            bigrect = brect;
        //            bigidx = i;
        //        }
        //    }
        //    //Cv2.ImShow("s", src);
        //    src.PutText($"{bigrect.Width}", new Point(10, 30), HersheyFonts.HersheyComplexSmall, 1, Scalar.White);
        //    rt.Length_Ret = (double)bigrect.Width;
        //    rt.BlStats = src.Clone();

        //    src = Mat.Zeros(src.Size(), src.Type());
        //    src.DrawContours(contour, bigidx, Scalar.White);

        //    if (src != null && src.Width > 0 && src.Height > 0)
        //    {
        //        //M = M.MorphologyEx(MorphTypes.Dilate, Cv2.GetStructuringElement(MorphShapes.Cross, new Size(3, 3)));
        //        src = src.CvtColor(ColorConversionCodes.GRAY2BGR);
        //        //Cv2.ImShow("2", src);

        //        unsafe
        //        {
        //            for (int i = 0; i < src.Rows; i++)
        //            {
        //                for (int k = 0; k < src.Cols; k++)
        //                {
        //                    byte r, g, b;
        //                    byte* data = (byte*)src.DataPointer;
        //                    byte* DD = (byte*)rt.DrawResult.DataPointer;

        //                    b = data[i * src.Step() + k * src.ElemSize() + 0];
        //                    g = data[i * src.Step() + k * src.ElemSize() + 1];
        //                    r = data[i * src.Step() + k * src.ElemSize() + 2];
        //                    if (b == 255 && g == 255 && r == 255)
        //                    {
        //                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 0] = 0;
        //                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 1] = 255;
        //                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 2] = 0;
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    if (iparams.Length_MIN <= rt.Length_Ret && iparams.Length_MAX >= rt.Length_Ret)
        //    {
        //        rt.TotalJudge = true;
        //    }
        //    else
        //    {
        //        rt.TotalJudge = false;
        //    }

        //    //src.DrawContours(contour, bigidx, Scalar.White);
        //    //src.PutText($"{bigrect.Width}", new Point(10, 10), HersheyFonts.HersheyComplexSmall, 1, Scalar.White);
        //    //Cv2.ImShow("src", src);

        //    return rt;
        //}

        //public static Result PatternMatching(this Mat src, cInspection iparams, Result rt, Mat srcClone = null, Mat mask = null)
        //{
        //    if (rt == null)
        //        rt = new Result();
        //    if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
        //    {
        //        src = src - mask;
        //    }
        //    rt.algorithm = Algorithms.PatternMatching;
        //    rt.DrawResult = srcClone.Clone();
        //    src = src.CvtColor(ColorConversionCodes.RGB2GRAY);

        //    src = (src - 40) * 2;
        //    src = src.GaussianBlur(new Size(7, 7), 5);

        //    CircleSegment[] cire;
        //    cire = src.HoughCircles(HoughMethods.Gradient, 1, 100, iparams.Loc_Th_MIN, iparams.Loc_Th_MAX, iparams.B_BlobfilterMin, iparams.B_BlobfilterMax);

        //    Point[][] contour;
        //    HierarchyIndex[] hier;
        //    double bigist = 0;
        //    Rect bigrect = new Rect();
        //    int bigidx = 0;

        //    for (int i = 0; i < cire.Count(); i++)
        //    {
        //        if (bigist < cire[i].Radius)
        //        {
        //            bigist = cire[i].Radius;
        //            bigidx = i;
        //        }
        //    }

        //    if (cire.Count() > 0)
        //    {
        //        src.Circle(new Point(cire[bigidx].Center.X, cire[bigidx].Center.Y), (int)cire[bigidx].Radius, Scalar.White, 2);
        //        src.PutText($"{cire[bigidx].Radius * 2}", new Point(10, 30), HersheyFonts.HersheyComplexSmall, 1, Scalar.White);
        //        rt.Length_Ret = Math.Round((double)cire[bigidx].Radius * 2, 2);
        //    }
        //    else
        //        rt.Length_Ret = 0;

        //    rt.BlStats = src.Clone();
        //    rt.Totalblobs = cire.Count();

        //    src = Mat.Zeros(src.Size(), src.Type());
        //    //for (int i = 0; i < cire.Count(); i++)
        //    //{
        //    if (cire.Count() > 0)
        //    {
        //        src.Circle(new Point(cire[bigidx].Center.X, cire[bigidx].Center.Y), (int)cire[bigidx].Radius, Scalar.White, 5);
        //    }
        //    //}
        //    //src.DrawContours(contour, bigidx, Scalar.White);

        //    if (src != null && src.Width > 0 && src.Height > 0)
        //    {
        //        //M = M.MorphologyEx(MorphTypes.Dilate, Cv2.GetStructuringElement(MorphShapes.Cross, new Size(3, 3)));
        //        src = src.CvtColor(ColorConversionCodes.GRAY2BGR);
        //        //Cv2.ImShow("2", src);

        //        unsafe
        //        {
        //            for (int i = 0; i < src.Rows; i++)
        //            {
        //                for (int k = 0; k < src.Cols; k++)
        //                {
        //                    byte r, g, b;
        //                    byte* data = (byte*)src.DataPointer;
        //                    byte* DD = (byte*)rt.DrawResult.DataPointer;

        //                    b = data[i * src.Step() + k * src.ElemSize() + 0];
        //                    g = data[i * src.Step() + k * src.ElemSize() + 1];
        //                    r = data[i * src.Step() + k * src.ElemSize() + 2];
        //                    if (b == 255 && g == 255 && r == 255)
        //                    {
        //                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 0] = 0;
        //                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 1] = 255;
        //                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 2] = 0;
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    if (iparams.EdgeMINUse && rt.TotalJudge)
        //    {
        //        rt.TotalJudge = iparams.Length_MIN <= rt.Length_Ret;
        //    }
        //    if (iparams.EdgeMAXUse && rt.TotalJudge)
        //    {
        //        rt.TotalJudge = iparams.Length_MAX >= rt.Length_Ret;
        //    }
        //    //if (iparams.EdgeCntMINUse && rt.TotalJudge)
        //    //{
        //    //    rt.TotalJudge = iparams.B_MIN <= rt.Totalblobs;
        //    //}
        //    //if (iparams.EdgeCntMAXUse && rt.TotalJudge)
        //    //{
        //    //    rt.TotalJudge = iparams.B_MAX >= rt.Totalblobs;
        //    //}

        //    return rt;
        //}
        #endregion

        public static Result PatternMatching(this Mat src, cInspection iparams, Result rt, Mat srcClone = null, Mat mask = null)
        {
            if (rt == null)
                rt = new Result();
            if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
            {
                src = src - mask;
            }
            rt.algorithm = Algorithms.PatternMatching;
            rt.DrawResult = srcClone.Clone();
            src = src.CvtColor(ColorConversionCodes.RGB2GRAY);
            //src *= 5;
            //src = src - 100;
            //src = (src - 50) * 2;
            src = src.Normalize(0, 230, NormTypes.MinMax);
            //src = src.GaussianBlur(new Size(7, 7), 2);
            //Cv2.ImShow("dabe", src);
            //src = src.Canny(iparams.Threshold, iparams.ThresholdMAX);

            CircleSegment[] cire;
            cire = src.HoughCircles( HoughModes.Gradient, 1, 100, iparams.Loc_Th_MIN, iparams.Loc_Th_MAX, iparams.B_BlobfilterMin, iparams.B_BlobfilterMax);

            double bigist = 0;
            int bigidx = 0;

            for (int i = 0; i < cire.Count(); i++)
            {
                if (bigist < cire[i].Radius)
                {
                    bigist = cire[i].Radius;
                    bigidx = i;
                }
            }

            if (cire.Count() > 0)
            {
                Mat RetMask = Mat.Zeros(src.Size(), src.Type());
                RetMask.Circle(new Point(cire[bigidx].Center.X, cire[bigidx].Center.Y), (int)cire[bigidx].Radius, Scalar.White, -1);
                //Cv2.ImShow("M", ~RetMask);
                src = src - ~RetMask;
                //Cv2.ImShow("S", src);
                //src.Circle(new Point(cire[bigidx].Center.X, cire[bigidx].Center.Y), (int)cire[bigidx].Radius, Scalar.White, 2);
                //src.PutText($"{cire[bigidx].Radius * 2}", new Point(10, 30), HersheyFonts.HersheyComplexSmall, 1, Scalar.White);
                rt.Length_Ret = Math.Round((double)cire[bigidx].Radius * 2, 2);
                rt.BlStats = src.Clone();
                Mat blobRet = src.Clone();

                //blobRet = blobRet.InRange(Scalar.FromRgb(iparams.Threshold, iparams.Threshold, iparams.Threshold), Scalar.FromRgb(iparams.ThresholdMAX, iparams.ThresholdMAX, iparams.ThresholdMAX));
                blobRet = blobRet.Threshold(iparams.Threshold, iparams.ThresholdMAX, ThresholdTypes.BinaryInv);

                blobRet = blobRet - ~RetMask;
                //Cv2.ImShow("R", blobRet);
                var TotalBlob = blobRet.ConnectedComponentsEx(PixelConnectivity.Connectivity8);
                IEnumerable<ConnectedComponents.Blob> FBlobs = null;
                FBlobs = TotalBlob.Blobs.AsEnumerable();
                if (FBlobs != null)
                {
                    rt.PixelCount = FBlobs.Where(x => x.Label != 0).Sum(x => x.Area);

                    if (blobRet != null && blobRet.Width > 0 && blobRet.Height > 0)
                    {
                        unsafe
                        {
                            for (int i = 0; i < blobRet.Rows; i++)
                            {
                                for (int k = 0; k < blobRet.Cols; k++)
                                {
                                    byte r, g, b;
                                    byte* data = (byte*)blobRet.DataPointer;
                                    byte* DD = (byte*)rt.DrawResult.DataPointer;

                                    b = data[i * blobRet.Step() + k * blobRet.ElemSize() + 0];
                                    g = data[i * blobRet.Step() + k * blobRet.ElemSize() + 1];
                                    r = data[i * blobRet.Step() + k * blobRet.ElemSize() + 2];
                                    if (b == 255 && g == 255 && r == 255)
                                    {
                                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 0] = 0;
                                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 1] = 0;
                                        DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 2] = 255;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
                rt.Length_Ret = 0;

            src = Mat.Zeros(src.Size(), src.Type());
            if (cire.Count() > 0)
            {
                src.Circle(new Point(cire[bigidx].Center.X, cire[bigidx].Center.Y), (int)cire[bigidx].Radius, Scalar.White, 5);
            }

            if (src != null && src.Width > 0 && src.Height > 0)
            {
                src = src.CvtColor(ColorConversionCodes.GRAY2BGR);

                unsafe
                {
                    for (int i = 0; i < src.Rows; i++)
                    {
                        for (int k = 0; k < src.Cols; k++)
                        {
                            byte r, g, b;
                            byte* data = (byte*)src.DataPointer;
                            byte* DD = (byte*)rt.DrawResult.DataPointer;

                            b = data[i * src.Step() + k * src.ElemSize() + 0];
                            g = data[i * src.Step() + k * src.ElemSize() + 1];
                            r = data[i * src.Step() + k * src.ElemSize() + 2];
                            if (b == 255 && g == 255 && r == 255)
                            {
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 0] = 0;
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 1] = 255;
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 2] = 0;
                            }
                        }
                    }
                }
            }

            if (iparams.EdgeMINUse && rt.TotalJudge)
            {
                rt.TotalJudge = iparams.Length_MIN <= rt.Length_Ret;
            }
            if (iparams.EdgeMAXUse && rt.TotalJudge)
            {
                rt.TotalJudge = iparams.Length_MAX >= rt.Length_Ret;
            }
            if (iparams.B_TotalPixelMinUse && rt.TotalJudge)
            {
                rt.TotalJudge = iparams.Min <= rt.PixelCount;
            }
            if (iparams.B_TotalPixelMaxUse && rt.TotalJudge)
            {
                rt.TotalJudge = iparams.Max >= rt.PixelCount;
            }

            return rt;
        }
        public static Result Measure(this Mat src, cInspection iparams, Result rt, Mat srcClone = null, Mat mask = null)
        {
            if (rt == null)
                rt = new Result();
            rt.DrawResult = src.Clone();
            rt.algorithm = Algorithms.Measure;

            Mat pMat = src.Clone().CvtColor(ColorConversionCodes.RGB2GRAY);
            pMat = pMat.Threshold(iparams.CL_ThesholdL, 255, ThresholdTypes.Binary);
            if (iparams.BrReverse)
            {
                pMat = ~pMat;
            }
            var Blobs = pMat.ConnectedComponentsEx();
            int top = src.Height;
            int bottom = 0;
            int left = src.Width;
            int right = 0;
            for (int b = 0; b < Blobs.Blobs.Count; b++)
            {
                if (Blobs.Blobs[b].Label > 0
                    && (iparams.B_BlobfilterMin == 0 || iparams.B_BlobfilterMin <= Blobs.Blobs[b].Area)
                    && (iparams.B_BlobfilterMax == 0 || iparams.B_BlobfilterMax >= Blobs.Blobs[b].Area)
                    )
                {
                    if (top > Blobs.Blobs[b].Top)
                    {
                        top = Blobs.Blobs[b].Top;
                    }
                    if (bottom < Blobs.Blobs[b].Rect.Bottom)
                    {
                        bottom = Blobs.Blobs[b].Rect.Bottom;
                    }
                    if (left > Blobs.Blobs[b].Left)
                    {
                        left = Blobs.Blobs[b].Left;
                    }
                    if (right < Blobs.Blobs[b].Rect.Right)
                    {
                        right = Blobs.Blobs[b].Rect.Right;
                    }
                    rt.BlobList.Add(Blobs.Blobs[b].Area);
                }

            }
            int width = right - left;
            int height = bottom - top;
            double length = (double)(iparams.Direction == 0 ? width : height) * iparams.pxResolution;
            if (iparams.Direction == 0)
            {
                rt.DrawResult.Line(left, top, left, bottom, Scalar.Magenta, 2);
                rt.DrawResult.Line(right, top, right, bottom, Scalar.Magenta, 2);
                rt.DrawResult.Line(left, top + (height / 2), right, top + (height / 2), Scalar.Magenta, 2);
                rt.DrawResult.Line(left + 20, top + (height / 2) - 5, left, top + (height / 2), Scalar.Magenta, 2);
                rt.DrawResult.Line(left + 20, top + (height / 2) + 5, left, top + (height / 2), Scalar.Magenta, 2);
                rt.DrawResult.Line(right - 20, top + (height / 2) - 5, right, top + (height / 2), Scalar.Magenta, 2);
                rt.DrawResult.Line(right - 20, top + (height / 2) + 5, right, top + (height / 2), Scalar.Magenta, 2);

            }
            else
            {
                rt.DrawResult.Line(left, top, right, top, Scalar.Magenta, 2);
                rt.DrawResult.Line(left, bottom, right, bottom, Scalar.Magenta, 2);
                rt.DrawResult.Line(left + (width / 2), top, left + (width / 2), bottom, Scalar.Magenta, 2);
                rt.DrawResult.Line(left + (width / 2), top, left + (width / 2) - 5, top + 20, Scalar.Magenta, 2);
                rt.DrawResult.Line(left + (width / 2), top, left + (width / 2) + 5, top + 20, Scalar.Magenta, 2);
                rt.DrawResult.Line(left + (width / 2), bottom, left + (width / 2) - 5, bottom - 20, Scalar.Magenta, 2);
                rt.DrawResult.Line(left + (width / 2), bottom, left + (width / 2) + 5, bottom - 20, Scalar.Magenta, 2);
            }
            
                rt.Ms_Length = Math.Round(length, 3);
            
            
            if (iparams.Ms_Length_Min_Use)
            {
                rt.TotalJudge &= iparams.Ms_Length_Min <= length;
            }
            if (iparams.Ms_Length_Max_Use && rt.TotalJudge)
            {
                rt.TotalJudge &= iparams.Ms_Length_Max >= length;
            }
            rt.saveResult = $"{rt.Ms_Length})";
            rt.saveMin = $"{iparams.Ms_Length_Min}";
            rt.saveMax = $"{iparams.Ms_Length_Max}";
            return rt;
        }

        public static Result Length(this Mat src, cInspection iparams, Result rt, Mat srcClone = null, Mat mask = null)
        {
            
            Mat M = new Mat();
            
            if (rt == null)
                rt = new Result();

            if (mask != null && src.Width == mask.Width && src.Height == mask.Height)
            {
                src = src - mask;
            }
            rt.algorithm = Algorithms.LENGTH;
            rt.DrawResult = srcClone.Clone();
            src = src.CvtColor(ColorConversionCodes.RGB2GRAY);
            src = src.GaussianBlur(new Size(), 5);
            src = src.Sobel(src.Depth(), 0, 1);
            src = src.Canny(iparams.Loc_Th_MIN, iparams.Loc_Th_MAX, 5);
            //src = src.Laplacian(src.Depth(), 5);

            //src = src.Normalize(40, 255, NormTypes.MinMax);
            Cv2.ImShow("Sobel", src);
            //src = src.Threshold(iparams.Loc_Th_MIN, 255, ThresholdTypes.Binary);
            //src = src.Canny(iparams.Loc_Th_MIN, iparams.Loc_Th_MAX);

            //src = src.MorphologyEx(MorphTypes.Gradient, Cv2.GetStructuringElement(MorphShapes.Cross, new Size(3, 3)));

            LineSegmentPoint[] Line = src.HoughLinesP(1, (Math.PI / 180), 10, 1, 10);
            M = src.EmptyClone();
            M.Rectangle(new Rect(new Point(0, 0), src.Size()), Scalar.Black, -1);

            //var L = Line.ToList();

            //int MinLine = Line.Min(x => x.P1.Y);
            //int MaxLine = Line.Max(x => x.P1.Y);

            //LineSegmentPoint MInP = L.Where(x => x.P1.Y == MinLine).FirstOrDefault();
            //LineSegmentPoint MaxP = L.Where(x => x.P1.Y == MaxLine).FirstOrDefault();

            for (int i = 0; i < Line.Length; i++)
            {
                double mX = Line[i].P2.X - Line[i].P1.X;
                double mY = Line[i].P2.Y - Line[i].P1.Y;
                double Angle = 0;
                if (mX > 0 && mY > 0)
                {
                    Angle = Math.Atan(mX / mY) * (180 / Math.PI);
                }
                if (Math.Abs(Line[i].P1.X - Line[i].P2.X) > (M.Width * 0.5) /*&& Math.Abs(Angle) <= 25*/)
                {
                    M.Line(Line[i].P1, Line[i].P2, Scalar.White, 2);
                }
            }



            
            Cv2.ImShow("W", M);
            src = Mat.Zeros(src.Size(), MatType.CV_8UC1);
            src.Rectangle(new Rect(new Point(0, 0), src.Size()), Scalar.Black, -1);
            var TotalBlob = M.ConnectedComponentsEx(PixelConnectivity.Connectivity8);
            if (iparams.LenSYorX)
            {
                var S = TotalBlob.Blobs.Where(y => y.Height >= iparams.Loc_Pixel_MIN && y.Height <= iparams.Loc_Pixel_MAX && y.Label != 0).OrderBy(x => x.Centroid.X).ToList();
                if (S != null && S.Count > 0)
                {
                    Console.WriteLine($"{S[0].Centroid.X} - {S[S.Count - 1].Centroid.X}");
                    TotalBlob.FilterByLabels(M, M, new List<int>() { S[0].Label, S[S.Count - 1].Label }.AsEnumerable());
                }
                    
                if (S != null && S.Count > 0)
                {
                    rt.Length_Ret = Math.Round(Math.Abs(S[0].Centroid.X - S[S.Count - 1].Centroid.X), 2);
                }
            }
            else
            {
                var S = TotalBlob.Blobs.Where(y => y.Width >= iparams.Loc_Pixel_MIN && y.Width <= iparams.Loc_Pixel_MAX && y.Label != 0).OrderBy(x => x.Centroid.Y).ToList();
                if (S != null && S.Count > 0)
                {
                    Console.WriteLine($"{S[0].Centroid.Y} - {S[S.Count - 1].Centroid.Y}");

                    TotalBlob.FilterByLabels(M, src, new List<int>() { S[0].Label, S[S.Count - 1].Label }.AsEnumerable());
                    // Cv2.ImShow("W1", M);
                }

                if (S != null && S.Count > 0)
                {
                    rt.Length_Ret = Math.Round(Math.Abs(S[0].Centroid.Y - S[S.Count - 1].Centroid.Y), 2);
                }
            }

            if (src != null && src.Width > 0 && src.Height > 0)
            {
                //M = M.MorphologyEx(MorphTypes.Dilate, Cv2.GetStructuringElement(MorphShapes.Cross, new Size(3, 3)));
                src = src.CvtColor(ColorConversionCodes.GRAY2BGR);
                Cv2.ImShow("2", src);

                unsafe
                {
                    for (int i = 0; i < src.Rows; i++)
                    {
                        for (int k = 0; k < src.Cols; k++)
                        {
                            byte r, g, b;
                            byte* data = (byte*)src.DataPointer;
                            byte* DD = (byte*)rt.DrawResult.DataPointer;

                            b = data[i * src.Step() + k * src.ElemSize() + 0];
                            g = data[i * src.Step() + k * src.ElemSize() + 1];
                            r = data[i * src.Step() + k * src.ElemSize() + 2];
                            if (b == 255 && g == 255 && r == 255)
                            {
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 0] = 0;
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 1] = 255;
                                DD[i * rt.DrawResult.Step() + k * rt.DrawResult.ElemSize() + 2] = 0;
                            }
                        }
                    }
                }
            }


            if (iparams.Length_MIN <= rt.Length_Ret && iparams.Length_MAX >= rt.Length_Ret)
            {
                rt.TotalJudge = true;
            }
            else
            {
                rt.TotalJudge = false;
            }

            return rt;
        }

        //public static Result Light_Distribution(this Mat SrcImg, InspectParam iparams, Result rt, Mat srcClone = null)
        //{
        //    if (SrcImg.Rows < 500 || SrcImg.Cols < 500)
        //    {
        //        System.Windows.Forms.MessageBox.Show("영역을 500 이상으로 설정 해 주십시오!");
        //        return rt;
        //    }
        //    if (rt == null)
        //        rt = new Result();
        //    Mat ProcImg = new Mat(new OpenCvSharp.Size(SrcImg.Width, SrcImg.Height), MatType.CV_8U);
        //    SrcImg.ConvertTo(ProcImg, MatType.CV_8U, 0.06);
        //    Mat DrawImg = ProcImg.CvtColor(ColorConversionCodes.GRAY2RGB);
        //    int cx = 0;
        //    int cy = 0;
        //    double CutOffX = 0;
        //    double CutOffY = 0;

        //    #region 밝기 최대 최소 값 찾기 및 이미지를 배열로...
        //    int pxMax = 0;
        //    int pxMin = 4096;
        //    int[,] pxData;
        //    OpenCvSharp.Point minPt, maxPt;
        //    pxData = new int[SrcImg.Cols, SrcImg.Rows];
        //    MatOfShort mats = new MatOfShort(SrcImg);
        //    var idx = mats.GetIndexer();
        //    pxMax = 0;
        //    pxMin = 4096;
        //    for (int y = 0; y < SrcImg.Rows; y++)
        //    {
        //        for (int x = 0; x < SrcImg.Cols; x++)
        //        {
        //            pxData[x, y] = idx[y, x];
        //            if (pxMax < pxData[x, y])
        //            {
        //                maxPt = new OpenCvSharp.Point(x, y);
        //                pxMax = pxData[x, y];
        //            }
        //            if (pxMin > pxData[x, y])
        //            {
        //                minPt = new OpenCvSharp.Point(x, y);
        //                pxMin = pxData[x, y];
        //            }
        //        }
        //    }
        //    #endregion

        //    if (iparams.L_UseLightcurve && !iparams.L_FLAG_AIM)
        //    {
        //        #region 등조도 곡선 그리기 
        //        int cnt = 0;
        //        int cn = 0;
        //        int nB = 20;
        //        int[] gc = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 26, 51, 77, 102, 128, 153, 178, 204, 229, 255, 255, 198 };
        //        int[] bc = new int[] { 255, 231, 191, 159, 128, 96, 64, 32, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 98, 153 };
        //        int[] rc = new int[] { 0, 32, 64, 96, 128, 159, 191, 233, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 176, 253 };
        //        Mat ThrDst = new Mat();
        //        SrcImg.ConvertTo(ThrDst, MatType.CV_32F);

        //        for (int i = 1; i < 21; i += (int)(20 / nB))
        //        {
        //            cnt++;
        //            if (nB == 20)
        //                cn = i - 1;
        //            else if (nB == 10)
        //                cn = i;

        //            var M = ThrDst.Threshold(pxMax * (((double)cnt * (double)(100 / nB)) / 100.0), 255, ThresholdTypes.Binary);
        //            M.ConvertTo(M, MatType.CV_8U);
        //            Point[][] Pt;
        //            HierarchyIndex[] tt;
        //            Cv2.FindContours(M, out Pt, out tt, RetrievalModes.External, ContourApproximationModes.ApproxNone);
        //            //var DM = M.FindContoursAsArray(RetrievalModes.CComp, ContourApproximationModes.ApproxNone);

        //            DrawImg.DrawContours(Pt, 0, Scalar.FromRgb(rc[cn], gc[cn], bc[cn]), 3);

        //            DrawImg.Rectangle(new Rect(10, 10 + 40 * (i - 1), 40, 40), Scalar.FromRgb(rc[cn], gc[cn], bc[cn]), -1);
        //            DrawImg.Rectangle(new Rect(10, 10 + 40 * (i - 1), 40, 40), Scalar.AntiqueWhite, 2);
        //            string st = $"{(cnt) * (int)(100 / nB)}%"; ;
        //            DrawImg.PutText(st, new Point(55, 25 + 40 * (i - 1)), HersheyFonts.HersheyComplex, 0.5, Scalar.FloralWhite);

        //        }
        //        #endregion
        //    }

        //    #region 핫존 찾기
        //    Mat ProcLine = ProcImg.EmptyClone();
        //    double SigX = 0, SigY = 0;
        //    int count = 0;
        //    int maxval = pxMax;
        //    int minval = pxMin;
        //    int HotThr = (int)(maxval * iparams.L_HZ_Ratio);
        //    List<double> mm = new List<double>();
        //    double ny = 0;

        //    for (int y = 0; y < SrcImg.Rows; y++)
        //    {
        //        for (int x = 0; x < SrcImg.Cols; x++)
        //        {
        //            if (pxData[x, y] >= HotThr)
        //            {

        //                SigX += x;
        //                SigY += y;
        //                count++;
        //            }
        //        }
        //    }
        //    int HotX = (int)(SigX / count);
        //    int HotY = (int)(SigY / count);
        //    #endregion

        //    if (iparams.L_UseCutOff)
        //    {
        //        #region 수평, 기울기 구간 픽셀 찾기
        //        //핫존을 기준으로 Start X를 뺀 부분 부터 시작 End X를 더한 부분 까지만 찾음.
        //        int thr = pxData.OtsuThr(4096); //(int)(maxval * 0.2);// (0.01 + rateHotzone));
        //        if (!iparams.L_UseOtsu) thr = (int)(maxval * iparams.L_CO_Ratio);
        //        SigX = 0;
        //        SigY = 0;
        //        count = 0;
        //        List<System.Drawing.Point> PointList = new List<System.Drawing.Point>();
        //        int y1 = 0;
        //        for (int x = HotX - iparams.L_StartPtX; x < HotX + iparams.L_EndPtX; x++)
        //        {
        //            for (int y = 0; y < SrcImg.Rows; y += 1)
        //            {
        //                int data = pxData[x, y];
        //                if (y > 2)
        //                {
        //                    int ymm = Math.Abs(data - y1);

        //                    if (data >= thr && HotY > y && (HotY - (HotY / 2)) < y)

        //                    {
        //                        // DrawImg.Rectangle(new Rect(x, y, 1, 1), Scalar.Red);
        //                        SigX += x;
        //                        SigY += y;
        //                        count++;
        //                        PointList.Add(new System.Drawing.Point(x, y));
        //                        break;
        //                    }
        //                }
        //                y1 = data;

        //            }
        //        }

        //        #endregion


        //        double AvgX = SigX / count;
        //        double AvgY = SigY / count;
        //        double distanceX = 0, distanceY = 0;
        //        double TAvgY = SigY / count;


        //        //DrawImg.Line((HotX - 400), (int)AvgY, (HotX + 300), (int)AvgY, Scalar.Blue);

        //        #region 곡선구간 찾고 곡선 구간 X 위치 표준 편차 구함.
        //        List<System.Drawing.Point> curvePos = new List<System.Drawing.Point>();
        //        List<double> Mvalue = new List<double>();
        //        double maxitem = 0;
        //        int didx = 0;
        //        int maxidx = 0;
        //        for (int indx = 2; indx < PointList.Count - 2; indx += 2)
        //        {
        //            var dyy = ((double)PointList[indx].Y / (double)PointList[indx - 2].Y);
        //            if (dyy < 1)
        //            {
        //                curvePos.Add(PointList[indx]);
        //                Mvalue.Add(dyy);
        //                if (maxitem < dyy && didx > 0)
        //                {
        //                    maxitem = dyy;
        //                    maxidx = didx;
        //                }
        //                didx++;
        //            }
        //        }
        //        List<int> XLenth = new List<int>();
        //        for (int a = 1; a < curvePos.Count; a++)
        //        {
        //            XLenth.Add(curvePos[a].X - curvePos[a - 1].X);
        //        }

        //        var xlenAvg = XLenth.Count > 0 ? XLenth.Average() : 0; //X 표준 편차
        //        List<System.Drawing.Point> FilterCurver = new List<System.Drawing.Point>();
        //        int lastX = 0;
        //        for (int c = 1; c < curvePos.Count; c++)
        //        {
        //            if ((curvePos[c].X - curvePos[c - 1].X) < (xlenAvg)) //X의 위치가 표준 편차 보다 가까운 것만 필터링.
        //            {
        //                FilterCurver.Add(curvePos[c]);
        //            }
        //        }
        //        #endregion

        //        // DrawImg.Rectangle(new Rect(curvePos[maxidx].X - 2, curvePos[maxidx].Y - 10, 4, 20), Scalar.Aqua);
        //        //var SlopeX = PointList.Where(x => x.X >= HotX - 100 && x.Y <= TAvgY + 5 && x.Y >= TAvgY - 5).Select(d => d.X).Min();
        //        //var SlopTop = PointList.Where(x => x.Y >= TAvgY - 100 && x.X <= SlopeX + 100).Select(d => d.Y).Min();
        //        //var SlopTopX = PointList.Where(x => x.Y == SlopTop).Min(d => d.X);
        //        //DrawImg.Rectangle(new Rect(SlopTopX - 3, SlopTop - 3, 6, 6), Scalar.OrangeRed);

        //        #region 곡선 구간 기울기 구함.
        //        var SlopePoints = FilterCurver.GetRange(1, FilterCurver.Count / 2); //멀리 있는 점들을 걸러 냄.
        //        AvgX = 0;
        //        AvgY = 0;
        //        SigX = 0;
        //        SigY = 0;
        //        count = 0;
        //        distanceX = 0;
        //        distanceY = 0;
        //        for (int i = 0; i < SlopePoints.Count; i++)
        //        {
        //            //DrawImg.Rectangle(new Rect(SlopePoints[i].X, SlopePoints[i].Y, 1, 1), Scalar.Green);
        //            SigX += SlopePoints[i].X;
        //            SigY += SlopePoints[i].Y;
        //            count++;
        //        }
        //        //슬로프 구간 피팅.
        //        AvgX = SigX / count;
        //        AvgY = SigY / count;
        //        for (int i = 0; i < SlopePoints.Count; i++)
        //        {
        //            distanceX += ((double)SlopePoints[i].X - AvgX) * ((double)SlopePoints[i].Y - AvgY);
        //            distanceY += Math.Pow(((double)SlopePoints[i].X - AvgX), 2);
        //        }
        //        double m2 = distanceX / distanceY;
        //        double b2 = AvgY - m2 * AvgX;
        //        #endregion

        //        int SlopMinY = SlopePoints.Max(x => x.Y); //슬로프 구간중 가장 높은 위치 값을 가져옴. 수평 구간 연산을 위하여 필요.
        //        int SlopMinX = SlopePoints.Min(x => x.X);

        //        #region 수평 구간 찾기

        //        var Linearpoints = PointList.Where(x => x.X > (HotX - iparams.L_StartPtX) && x.X < SlopMinX && x.Y <= SlopMinY + 5 && x.Y >= SlopMinY - 5).ToList();
        //        distanceX = 0;
        //        distanceY = 0;
        //        //DrawImg.Line((HotX - 400), (int)AvgY, (HotX + 300), (int)AvgY, Scalar.Red);
        //        AvgX = 0;
        //        AvgY = 0;
        //        SigX = 0;
        //        SigY = 0;
        //        count = 0;
        //        for (int i = 0; i < Linearpoints.Count; i++)
        //        {
        //            DrawImg.Rectangle(new Rect(Linearpoints[i].X, Linearpoints[i].Y, 1, 1), Scalar.Cyan);
        //            SigX += Linearpoints[i].X;
        //            SigY += Linearpoints[i].Y;
        //            count++;
        //        }
        //        AvgX = SigX / count;
        //        AvgY = SigY / count;
        //        double fAvgY = SigY / count;
        //        for (int i = 0; i < Linearpoints.Count; i++)
        //        {
        //            distanceX += ((double)Linearpoints[i].X - AvgX) * ((double)Linearpoints[i].Y - AvgY);
        //            distanceY += Math.Pow(((double)Linearpoints[i].X - AvgX), 2);
        //        }
        //        double m = distanceX / distanceY;
        //        double b = AvgY - m * AvgX;
        //        int LinearY = (int)AvgY;
        //        #endregion

        //        int TopLinearY = FilterCurver.GetRange(0, FilterCurver.Count).Min(x => x.Y);

        //        // DrawImg.Line((HotX - 400), (int)(m2 * (HotX - 400) + b2), (HotX + 300), (int)(m2 * (HotX + 300) + b2), Scalar.Magenta);
        //        // Ms.Add(new KeyValuePair<double, double>(m, b));

        //        #region 수평 라인, 최상단 라인 곡선 구간 직선이 만나는 점 구함 - CutOFF 찾기
        //        CutOffX = (b2 - fAvgY) / (0.0 - m2);
        //        CutOffY = fAvgY;
        //        double TopCutOffX = (double)(b2 - TopLinearY) / (0.0 - m2);
        //        double TopCutOffY = TopLinearY;
        //        #endregion

        //        #region G값 찾기
        //        GResult G1, G2, G3 = new GResult();

        //        G1 = pxData.FindGValue((int)CutOffX, (int)CutOffY, 1.5, 1.5, iparams, true);
        //        G2 = pxData.FindGValue((int)CutOffX, (int)CutOffY, 2.5, 2.5, iparams, true);
        //        G3 = pxData.FindGValue((int)CutOffX, (int)CutOffY, 3.5, 3.5, iparams, true);
        //        DrawImg.DrawMarker(new Point((int)G1.GPoint.X, (int)G1.GPoint.Y), Scalar.LightPink,  MarkerTypes.TiltedCross, 20, 3, LineTypes.Link8);
        //        DrawImg.PutText($"G1:{G1.GMaxValue:0.000}", new OpenCvSharp.Point(G1.GPoint.X - 40, G1.GPoint.Y - 20), HersheyFonts.HersheySimplex, 0.6, Scalar.LightPink, 2);
        //        DrawImg.DrawMarker(new Point((int)G2.GPoint.X, (int)G2.GPoint.Y), Scalar.Pink, MarkerTypes.TiltedCross, 20, 3, LineTypes.Link8);
        //        DrawImg.PutText($"G2:{G2.GMaxValue:0.000}", new OpenCvSharp.Point(G2.GPoint.X - 40, G2.GPoint.Y - 20), HersheyFonts.HersheySimplex, 0.6, Scalar.Pink, 2);
        //        DrawImg.DrawMarker(new Point((int)G3.GPoint.X, (int)G3.GPoint.Y), Scalar.DeepPink, MarkerTypes.TiltedCross, 20, 3, LineTypes.Link8);
        //        DrawImg.PutText($"G3:{G3.GMaxValue:0.000}", new OpenCvSharp.Point(G3.GPoint.X - 40, G3.GPoint.Y - 20), HersheyFonts.HersheySimplex, 0.6, Scalar.DeepPink, 2);

        //        // DrawImg.PutText($"OK", new OpenCvSharp.Point(100,150), HersheyFonts.HersheyDuplex, 5.5, Scalar.Lime, 20);
        //        #endregion

        //        #region 결과 그리기
        //        DrawImg.Line((int)CutOffX - 200, (int)fAvgY, (int)CutOffX, (int)fAvgY, Scalar.Cyan, 3);
        //        DrawImg.Line((int)CutOffX, (int)(m2 * CutOffX + b2), (int)TopCutOffX, (int)TopCutOffY, Scalar.Cyan, 3);
        //        DrawImg.Line((int)TopCutOffX, (int)TopCutOffY, (int)TopCutOffX + 200, (int)TopCutOffY, Scalar.Cyan, 3);
        //        DrawImg.Rectangle(new Rect((int)CutOffX - 5, (int)CutOffY - 5, 10, 10), Scalar.Lime, -1);
        //        DrawImg.DrawMarker(new Point((int)CutOffX, (int)CutOffY), Scalar.Lime, MarkerTypes.TiltedCross, 20, 3, LineTypes.Link8);
        //        DrawImg.Rectangle(new Rect(iparams.L_HZ_Master.X - iparams.L_HZ_LR
        //                                            , iparams.L_HZ_Master.Y - iparams.L_HZ_UD
        //                                            , iparams.L_HZ_LR * 2
        //                                            , iparams.L_HZ_UD * 2)
        //                                  , Scalar.Violet, 2);
        //        //if (!MAIN.isLDTest)
        //        //{
        //        //    //마스터 상단 라인
        //        //    DrawImg.Line((int)iparams.L_CO_Master.X - iparams.L_CO_LR - 200, (int)iparams.L_CO_Master.Y - iparams.L_CO_UD
        //        //                    , (int)iparams.L_CO_Master.X - iparams.L_CO_LR, (int)iparams.L_CO_Master.Y - iparams.L_CO_UD, Scalar.Yellow, 2);
        //        //    DrawImg.Line((int)iparams.L_CO_Master.X - iparams.L_CO_LR, (int)iparams.L_CO_Master.Y - iparams.L_CO_UD
        //        //                    , (int)TopCutOffX - iparams.L_CO_LR, (int)TopCutOffY - iparams.L_CO_UD, Scalar.Yellow, 2);
        //        //    DrawImg.Line((int)TopCutOffX - iparams.L_CO_LR, (int)TopCutOffY - iparams.L_CO_UD, (int)TopCutOffX + 200, (int)TopCutOffY - iparams.L_CO_UD, Scalar.Yellow, 2);
        //        //    //마스터 하단 라인
        //        //    DrawImg.Line((int)iparams.L_CO_Master.X + iparams.L_CO_LR - 200, (int)iparams.L_CO_Master.Y + iparams.L_CO_UD
        //        //                    , (int)iparams.L_CO_Master.X + iparams.L_CO_LR, (int)iparams.L_CO_Master.Y + iparams.L_CO_UD, Scalar.Yellow, 2);
        //        //    DrawImg.Line((int)iparams.L_CO_Master.X + iparams.L_CO_LR, (int)iparams.L_CO_Master.Y + iparams.L_CO_UD
        //        //                    , (int)TopCutOffX + iparams.L_CO_LR, (int)TopCutOffY + iparams.L_CO_UD, Scalar.Yellow, 2);
        //        //    DrawImg.Line((int)TopCutOffX + iparams.L_CO_LR, (int)TopCutOffY + iparams.L_CO_UD, (int)TopCutOffX + 200, (int)TopCutOffY + iparams.L_CO_UD, Scalar.Yellow, 2);
        //        //    //마스터 사각 영역
        //        //    DrawImg.Rectangle(new Rect(iparams.L_CO_Master.X - iparams.L_CO_LR
        //        //                                        , iparams.L_CO_Master.Y - iparams.L_CO_UD
        //        //                                        , iparams.L_CO_LR * 2
        //        //                                        , iparams.L_CO_UD * 2)
        //        //                              , Scalar.Yellow, 2);
        //        //} 
        //        #endregion

        //        rt.CutoffPt = new System.Drawing.Point((int)CutOffX, (int)CutOffY);
        //        cx = (int)CutOffX;
        //        cy = (int)(CutOffY - (0.57 / iparams.L_PixelResolution));

        //    }
        //    else
        //    {
        //        cx = HotX;
        //        cy = HotY;
        //        DrawImg.Rectangle(new Rect(iparams.L_HZ_Master.X - iparams.L_HZ_LR
        //                                           , iparams.L_HZ_Master.Y - iparams.L_HZ_UD
        //                                           , iparams.L_HZ_LR * 2
        //                                           , iparams.L_HZ_UD * 2)
        //                                 , Scalar.Violet, 2);
        //    }

        //    DrawImg.Rectangle(new Rect(HotX - 5, HotY - 5, 10, 10), Scalar.Red, -1);

        //    DrawImg.DrawMarker(new Point(HotX, HotY), Scalar.Red, MarkerTypes.TiltedCross, 20, 3, LineTypes.Link8);


        //    #region 그리드 그리기

        //    if (!iparams.L_FLAG_AIM)
        //    {
        //        DrawImg.Line((cx - cx), cy, cx + cx, cy, Scalar.Cyan, 2);
        //        DrawImg.Line(cx, cy - cy, cx, cy + cy, Scalar.Cyan, 2);
        //        if (cx > 0 && cy < 800)
        //        {
        //            int sx, sy, ex, ey;
        //            for (int i = 0; i < 10; i++)
        //            {
        //                sx = cx + (int)(i * (1 / iparams.L_PixelResolution));
        //                ex = cx - (int)(i * (1 / iparams.L_PixelResolution));
        //                if (sx < 1200)
        //                    DrawImg.Line(sx, cy - 5, sx, cy + 5, Scalar.White, 2);
        //                if (ex > 200)
        //                    DrawImg.Line(ex, cy - 5, ex, cy + 5, Scalar.White, 2);

        //                sy = cy + (int)(i * (1 / iparams.L_PixelResolution));
        //                ey = cy - (int)(i * (1 / iparams.L_PixelResolution));
        //                if (sy < 800)
        //                    DrawImg.Line(cx - 5, sy, cx + 5, sy, Scalar.White, 2);
        //                if (ey > 50)
        //                    DrawImg.Line(cx - 5, ey, cx + 5, ey, Scalar.White, 2);

        //            }
        //        }
        //    }
        //    #endregion

        //    // FilterCurver.ForEach(x => DrawImg.Rectangle(new Rect(x.X - 2, x.Y - 4, 4, 8), Scalar.Yellow));
        //    #region 판정진행
        //    rt.DrawResult = DrawImg;
        //    rt.HotZonePt = new System.Drawing.Point(HotX, HotY);
        //    bool judge = true;
        //    //if (MAIN.isLDTest)
        //    //{
        //    //    if (iparams.L_Use_LD && iparams.L_Use_LD_UD)
        //    //    {
        //    //        DrawImg.Line(10, (int)iparams.L_LD_Master.Y - iparams.L_LD_SPEC, 1590, iparams.L_LD_Master.Y - iparams.L_LD_SPEC, Scalar.Yellow, 2);
        //    //        DrawImg.Line(10, (int)iparams.L_LD_Master.Y + iparams.L_LD_SPEC, 1590, iparams.L_LD_Master.Y + iparams.L_LD_SPEC, Scalar.Yellow, 2);
        //    //        judge &= iparams.L_LD_Master.Y - iparams.L_LD_SPEC <= CutOffY && iparams.L_LD_Master.Y + iparams.L_LD_SPEC >= CutOffY;
        //    //    }
        //    //}
        //    //else
        //    {
        //        if (iparams.L_Use_HZ_LR)
        //        {
        //            judge &= iparams.L_HZ_Master.X - iparams.L_HZ_LR <= HotX && iparams.L_HZ_Master.X + iparams.L_HZ_LR >= HotX;
        //        }
        //        if (iparams.L_Use_HZ_UD)
        //        {
        //            judge &= iparams.L_HZ_Master.Y - iparams.L_HZ_UD <= HotY && iparams.L_HZ_Master.Y + iparams.L_HZ_UD >= HotY;
        //        }
        //        if (iparams.L_UseCutOff && iparams.L_Use_CO_LR)
        //        {
        //            judge &= iparams.L_CO_Master.X - iparams.L_CO_LR <= CutOffX && iparams.L_CO_Master.X + iparams.L_CO_LR >= CutOffX;
        //        }
        //        if (iparams.L_UseCutOff && iparams.L_Use_CO_UD)
        //        {
        //            judge &= iparams.L_CO_Master.Y - iparams.L_CO_UD <= CutOffY && iparams.L_CO_Master.Y + iparams.L_CO_UD >= CutOffY;
        //        }
        //    }
        //    rt.TotalJudge = judge;
        //    #endregion

        //    return rt;
        //}
        public static GResult FindGValue(this int[,] Buffer, int cx, int cy, double p1, double p2, InspectParam iParam, bool isLhd)
        {
            GResult GR = new GResult();
            int Bp, i;
            int sy, ey;
            //int AVG_V = FindThValue(common.pixels, 5.0);

            int MaxGp = 0, BetaP1, BetaP2;
            double G = 0;
            double P;
            double maxGValue;
            P = isLhd ? -1 * p1 : p1;
            Bp = cx + (int)(P / iParam.L_PixelResolution);//컷오프 포인트의 좌표로 부터  1.5떨어진 점 (약  1.5도, 2.5,3.5 떨어진 점 이어야함)
            sy = cy - (int)(p2 / iParam.L_PixelResolution);
            if (sy < 0)
                sy = 0;
            ey = cy + (int)(p2 / iParam.L_PixelResolution);
            //if (ey > )
           //     ey = XML.MainModel.DEF_IMAGE_SIZE_Y - 10;


            maxGValue = -1000.0;
            Point cp1 = new Point();
            Point cp2 = new Point();
            for (i = sy; i < ey; i++)
            {
                BetaP1 = i;
                BetaP2 = (i + (int)(0.1 / iParam.L_PixelResolution));
                cp1.X = cp2.X = (Bp <= 0 ? 0 : Bp);
                cp1.Y = BetaP1;
                cp2.Y = BetaP2;
                if (BetaP1 >= Buffer.GetLength(0) || BetaP2 >= Buffer.GetLength(1)) continue;
                //if ((int)GetBufferAreaAvg(Buffer, cp1, 2, 0) > common.AVG_V / 3)//이 부분이 필요한가를 고민해야함
                //{
                    G = (Math.Log10(Buffer[cp2.X,cp2.Y]) - Math.Log10(Buffer[cp1.X,cp1.Y]));//

                    if (G < 0)
                        G = G * -1.0;//좌표의 진행 방향상 -값이 발생. 
                //}


                if (G > maxGValue)
                {
                    maxGValue = G;
                    MaxGp = i;
                }
            }

            GR.GPoint.X = Bp;
            GR.GPoint.Y = MaxGp;
            GR.GMaxValue = maxGValue;

            return GR;
        }
        public struct GResult
        {
            public Point GPoint;
            public double GMaxValue;
        }
        public static byte[] Mat2Bytes(Mat mat)
        {
            byte[] b = new byte[mat.Channels() * mat.Cols * mat.Rows];

            return b;
        }

        //public static int GetModelCount(MIL_ID MilID)
        //{
        //    long modelCount = 0;
        //    Inquire(MilID, MIL.M_CONTEXT, MIL.M_NUMBER_MODELS + MIL.M_TYPE_LONG, ref modelCount);
        //    return (int)modelCount;
        //}
        //public static long Inquire(MIL_ID MilID, int Index, long InquireType, ref long UserVarPtr)
        //{
        //    long result = MIL.MmodInquire(MilID, Index, InquireType, ref UserVarPtr);
        //    return result;
        //}
        //public static void ModSetAcceptance(MIL_ID MillID,int Index, double acceptance /*=60.0*/)
        //{
        //    // Modify the acceptance and the certainty for all the models that were defined.
        //    MIL.MmodControl(MillID, MIL.M_DEFAULT, MIL.M_ACCEPTANCE, acceptance);
        //}
        //public static void ModSetCertainty(MIL_ID MillID, int Index, double certainty /*=80.0*/)
        //{
        //    // Modify the acceptance and the certainty for all the models that were defined.
        //    MIL.MmodControl(MillID, MIL.M_DEFAULT, MIL.M_CERTAINTY, certainty);
        //}
        //public static void Control(MIL_ID MillID, int Index, int ControlType, double ControlValue)
        //{
        //    MIL.MmodControl(MillID, Index, ControlType, ControlValue);
        //}
        //public static void ModSetAngleRange(MIL_ID MillID, int Index /*=M_DEFAULT*/, double deltaNeg /*=180.0*/, double deltaPos /*=180.0*/)
        //{
        //    Control(MillID,Index, MIL.M_ANGLE_DELTA_NEG, deltaNeg);
        //    Control(MillID,Index, MIL.M_ANGLE_DELTA_POS, deltaPos);
        //}
        //public static void ModSetScaleRange(MIL_ID MillID, int Index /*=M_DEFAULT*/, double minScale /*=1.0*/, double maxScale /*=1.0*/)
        //{
        //    Control(MillID,Index, MIL.M_SCALE_MIN_FACTOR, minScale);
        //    Control(MillID,Index, MIL.M_SCALE_MAX_FACTOR, maxScale);
        //}
        //public static Result Sequential(this Mat src, InspectParam iparams, Result rt, int SeqtimeStamp = 0, Mat srcClone = null)
        //{

        //    if(iparams.SeqType == SeqPositionType.Start && !rt.SeqFirstOk && rt.TotalJudge)
        //    {
        //        rt.SeqFirstOk = true;
        //        rt.SeqFirstTime = SeqtimeStamp;
        //        Console.WriteLine($"Pixel Count = {rt.PixelCount}  First = {rt.SeqFirstOk} Last = {rt.SeqLastOk} ");
        //        rt.SeqGroup = iparams.SeqGroupNo;
        //        rt.SeqNo = iparams.SeqNo;
        //        rt.saveResult = $"Group : {rt.SeqGroup} => Start:{rt.SeqFirstTime}";
        //        rt.saveMin = "";
        //        rt.saveMax = "";
        //    }
        //    if(iparams.SeqType == SeqPositionType.SeqPosition)
        //    {
        //        rt.saveResult = rt.TotalJudge ? "OK":"NG";
        //        rt.saveMin = "";
        //        rt.saveMax = "";
        //    }
        //    if (iparams.SeqType == SeqPositionType.End && !rt.SeqLastOk && rt.TotalJudge)
        //    {
        //        rt.SeqGroup = iparams.SeqGroupNo;
        //        rt.SeqNo = iparams.SeqNo;
        //        rt.SeqLastOk = true;
        //        rt.SeqLastTime = SeqtimeStamp;
        //        rt.SeqTime = rt.SeqLastTime - rt.SeqFirstTime;
        //        rt.SeqEnd = true;
        //        if (iparams.SeqTimeMaxUse)
        //        {
        //            rt.TotalJudge &= iparams.SeqTimeMax >= rt.SeqTime;
        //        }
        //        if (iparams.SeqTimeMinUse)
        //        {
        //            rt.TotalJudge &= iparams.SeqTimeMin <= rt.SeqTime;
        //        }
        //        rt.saveResult = $"Group : {rt.SeqGroup} => LastTime : {rt.SeqLastTime} SeqTime : {rt.SeqTime}";
        //        rt.saveMin = $"{iparams.SeqTimeMin}";
        //        rt.saveMax = $"{iparams.SeqTimeMax}";
        //        rt.SequentialResult += $"[{rt.SeqGroup}:{(double)rt.SeqTime/1000:0.000}]";
        //        Console.WriteLine($"Pixel Count = {rt.PixelCount}  First = {rt.SeqFirstOk} Last = {rt.SeqLastOk} ");
        //    }
        //    return rt;
        //}
    }
}
