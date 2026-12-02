using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Numerics;

namespace VisionInspector
{
    public class cTracker : IDisposable
    {
        public enum HtPoint { LT = 1, CT = 2, RT = 3, RC = 4, RB = 5, CB = 6, LB = 7, LC = 8, RO = 9, MOVE = 10, NONE = 0 };
        HtPoint htpoint = HtPoint.NONE;
        public event Action vLocationchanged;
        public event Action<cRoi> vRoiChanged;
        public event Action vNotExistRoi;
        public string PixelValue { get; set; } = "0";
        private const int T_HANDLESIZE = 3;
        private const float T_SLINEWIDTH = 1.0f;
        private const float T_LINEWIDTH = 1.5f;
        public int imageSizeX { get; set; } = 1024;
        public int imageSizeY { get; set; } = 768;
        //  Graphics GDC;
        private List<cRoi> RoiList = new List<cRoi>();
        public bool isColorPicker = false;
        //IntPtr Handle;
        public cTracker(Graphics handle, Rectangle client)
        {
            //Handle = handle;
            //  GDC = handle;
            ClientRect = client;
            ClientSize = client.Size;
            ImageSize = new System.Drawing.Size(imageSizeX, imageSizeY);
            //  BuffDC = BufferedGraphicsManager.Current.Allocate(GDC, ClientRect);
        }
        public string CamName
        {
            get; set;
        }
        public cRoi GetRoi(int index)
        {
            cRoi roi = null;
            try
            {
                roi = RoiList.Where(x => x.ObjNo == index).FirstOrDefault();
            }
            catch { }

            return roi;
        }
        public void AddRoi(cRoi roi)
        {
            RoiList.Add(roi);
        }
        public void AddRangeRois(List<cRoi> rois)
        {
            //RoiList.Clear();
            //GDC.Clear(Color.Black);
            //List<cRoi> Ins_Rois = new List<cRoi>();
            //foreach (var item in rois)
            //{
            //    Ins_Rois.Add(item);
            //    Ins_Rois[Ins_Rois.Count - 1].Location = new System.Drawing.Point(Ins_Rois[Ins_Rois.Count - 1].L + roioffset.X, Ins_Rois[Ins_Rois.Count - 1].T + roioffset.Y);
            //}
            RoiList = rois;
        }
        public void ClearRois()
        {
            RoiList.Clear();
            //GDC.Clear(Color.Black);
        }
        public void RemoveRoi(cRoi roi)
        {
            RoiList.Remove(roi);
        }
        cRoi currentRoi;
        /// <summary>
        /// 선택된 ROI
        /// </summary>
        public cRoi SelectedRoi
        {
            get { return currentRoi; }
            set { currentRoi = value; vRoiChanged?.Invoke(value); }
        }
        /// <summary>
        /// 세팅모드 여부
        /// </summary>
        public bool SettingMode
        {
            get;
            set;
        }

        public bool MStart
        {
            get;
            set;
        }

        public System.Drawing.Size ImageSize
        {
            get;
            set;
        }
        public System.Drawing.Size ClientSize
        {
            get;
            set;
        }
        public Rectangle ClientRect
        {
            get;
            set;
        }

        Cursor CursorChange(Point pt, ref HtPoint HtPoint)
        {
            if (isColorPicker)
            {
                return Cursors.Hand;
            }
            else
            {
                if (SelectedRoi == null) return Cursors.Default;

                HtPoint = (HitLT(pt, SelectedRoi) ? HtPoint.LT : HitRB(pt, SelectedRoi) ? HtPoint.RB :
                           HitCT(pt, SelectedRoi) ? HtPoint.CT : HitCB(pt, SelectedRoi) ? HtPoint.CB :
                           HitRT(pt, SelectedRoi) ? HtPoint.RT : HitLB(pt, SelectedRoi) ? HtPoint.LB :
                           HitRC(pt, SelectedRoi) ? HtPoint.RC : HitLC(pt, SelectedRoi) ? HtPoint.LC :
                           HitRO(pt, SelectedRoi) ? HtPoint.RO : HtPoint.NONE);

                Cursor cursor = HtPoint == HtPoint.LT || HtPoint == HtPoint.RB ? Cursors.SizeNWSE :
                                HtPoint == HtPoint.CT || HtPoint == HtPoint.CB ? Cursors.SizeNS :
                                HtPoint == HtPoint.LB || HtPoint == HtPoint.RT ? Cursors.SizeNESW :
                                HtPoint == HtPoint.LC || HtPoint == HtPoint.RC ? Cursors.SizeWE :
                                HtPoint == HtPoint.RO ? Cursors.Hand : Cursors.Default;
                return cursor;
            }
        }

        private Cursor RotateCursor
        {
            get
            {
                using (MemoryStream ms = new MemoryStream(VisionInspector.Properties.Resources.rotate))
                {
                    Cursor Cur = new Cursor(ms);
                    return Cur;
                }
            }
        }
        private Cursor MoveCursor
        {
            get
            {
                using (MemoryStream ms = new MemoryStream(VisionInspector.Properties.Resources.hand_open))
                {
                    Cursor Cur = new Cursor(ms);
                    return Cur;
                }
            }
        }

        System.Drawing.Point mousePT;
        Stopwatch mouseDownChecker = new Stopwatch();
        bool MouseDown = false;
        public void eMouseDown(System.Drawing.Point pt)
        {
            mouseDownChecker.Start();
            MouseDown = true;
            if (htpoint == HtPoint.NONE)
            {
                cRoi roi = HitTest(pt);
                if (roi != null && SelectedRoi != roi)
                {
                    SelectedRoi = roi;

                    // Draw();
                }
                else if (roi == null)
                {
                    SelectedRoi = null;
                    vNotExistRoi?.Invoke();
                }
            }
        }
        bool isMouseMove = false;
        public void eMouseMove(object sender, System.Drawing.Point pt)
        {
            //마우스가 이동할 때 각 위치마다 Roi가 있는지 확인하고 처리한다.
            //  System.Drawing.Point iPt = pt.ConvertClientPoint(ImageSize, ClientSize);
            if (MouseDown)
            {
                if (mousePT != pt) isMouseMove = true;
                if (SelectedRoi == null) { mousePT = pt; return; }
                if (!ClientRect.Contains(pt)) { mousePT = pt; return; }
                if ((ClientRect.Left - 1 >= SelectedRoi.L + (pt.X - mousePT.X))
                    || (ClientRect.Top - 1 >= SelectedRoi.T + (pt.Y - mousePT.Y))
                    || (ClientRect.Right + 1 <= SelectedRoi.R + (pt.X - mousePT.X))
                    || (ClientRect.Bottom + 1 <= SelectedRoi.B + (pt.Y - mousePT.Y))) { mousePT = pt; return; }

                switch (htpoint)
                {
                    case HtPoint.NONE:
                        SelectedRoi.Location = new System.Drawing.Point(SelectedRoi.L + (pt.X - mousePT.X), SelectedRoi.T + (pt.Y - mousePT.Y));
                        break;
                    case HtPoint.LT:
                        if (SelectedRoi.R - 10 < pt.X || SelectedRoi.B - 10 < pt.Y) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width + (SelectedRoi.L - pt.X), SelectedRoi.Height + (SelectedRoi.T - pt.Y));
                        SelectedRoi.Location = new System.Drawing.Point(pt.X, pt.Y);
                        break;

                    case HtPoint.CT:
                        if (SelectedRoi.B - 10 < pt.Y) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width, SelectedRoi.Height + (SelectedRoi.T - pt.Y));
                        SelectedRoi.Location = new System.Drawing.Point(SelectedRoi.L, pt.Y);
                        break;

                    case HtPoint.RT:
                        if (SelectedRoi.L + 10 > pt.X || SelectedRoi.B - 10 < pt.Y) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width + (pt.X - SelectedRoi.R), SelectedRoi.Height + (SelectedRoi.T - pt.Y));
                        SelectedRoi.Location = new System.Drawing.Point(SelectedRoi.L, pt.Y);
                        break;

                    case HtPoint.RC:
                        if (SelectedRoi.L + 10 > pt.X) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width + (pt.X - mousePT.X), SelectedRoi.Height);
                        break;

                    case HtPoint.RB:
                        if (SelectedRoi.L + 10 > pt.X || SelectedRoi.T + 10 > pt.Y) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width + (pt.X - mousePT.X), SelectedRoi.Height + (pt.Y - mousePT.Y));
                        break;

                    case HtPoint.CB:
                        if (SelectedRoi.T + 10 > pt.Y) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width, SelectedRoi.Height + (pt.Y - SelectedRoi.B));
                        break;

                    case HtPoint.LB:
                        if (SelectedRoi.R - 10 < pt.X || SelectedRoi.T + 10 > pt.Y) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width + (SelectedRoi.L - pt.X), SelectedRoi.Height + (pt.Y - SelectedRoi.B));
                        SelectedRoi.Location = new System.Drawing.Point(pt.X, SelectedRoi.T);
                        break;

                    case HtPoint.LC:
                        if (SelectedRoi.R - 10 < pt.X) return;
                        SelectedRoi.Size = new System.Drawing.Size(SelectedRoi.Width + (SelectedRoi.L - pt.X), SelectedRoi.Height);
                        SelectedRoi.Location = new System.Drawing.Point(pt.X, SelectedRoi.T);
                        break;
                    case HtPoint.RO:
                        SelectedRoi.Angle = (int)((Math.Atan2(-(SelectedRoi.Center.X - pt.X), SelectedRoi.Center.Y - pt.Y) * 180) / Math.PI);
                        break;

                }
            }
            else
            {
                Control c = sender as Control;
                if (c != null) c.Cursor = CursorChange(pt, ref htpoint);
            }
            mousePT = pt;
            // Draw();
        }
        public void eMouseUp(System.Drawing.Point pt)
        {
            
            if (SelectedRoi != null && mouseDownChecker.ElapsedMilliseconds > 200 && isMouseMove)
            {
                isMouseMove = false;
                vLocationchanged?.Invoke();
            }
            MouseDown = false;
            mouseDownChecker.Reset();
            mouseDownChecker.Stop();
        }
        Pen UnSelectRoiPen = new Pen(Brushes.Lime) { DashStyle = DashStyle.Solid, Width = T_LINEWIDTH };//세팅모드에서 선택되지 않은 영역
        Pen SelectRoiPen = new Pen(Brushes.Magenta) { DashStyle = DashStyle.Dot, Width = T_SLINEWIDTH };//세팅모드에서 선택된 영역
        Pen NgMasterPen = new Pen(Brushes.Green) { DashStyle = DashStyle.Dash, Width = T_SLINEWIDTH };//세팅모드에서 선택된 영역
                                                                                                      //NG 마스터
        Pen OKPen = new Pen(Brushes.Lime) { DashStyle = DashStyle.Solid, Width = T_LINEWIDTH };//검사모드에서 합격된 영역
        Pen NGPen = new Pen(Brushes.Red) { DashStyle = DashStyle.Solid, Width = T_LINEWIDTH };//검사모드에서 불합격된 영역
        SolidBrush TrackerHandleBrush = new SolidBrush(Color.White);
        // BufferedGraphics BuffDC;
        //Image Lastimage;
        public void Draw(Graphics Gdc = null)
        {
            //BuffDC.Graphics.Clear(Color.Black);
            // BuffDC.Graphics.Clear(Color.Black);
            // BuffDC.Graphics.DrawString($"{mousePT.X}:{mousePT.Y}", new Font("Arial", 10,  FontStyle.Bold), Brushes.Lime, ClientRect.Location);
            //lock (GDC)
            //{
            if (SettingMode)
            {
                System.Drawing.Point iPoint = mousePT.ConvertClientPoint(ImageSize, ClientSize);

                //System.Drawing.Point imagepoint = mousePT.ConvertClientPoint(new System.Drawing.Size(MAIN.imageSizeX, MAIN.imageSizeY), ClientSize);
                Gdc.DrawString($"{iPoint.X}:{iPoint.Y}:{PixelValue}", new Font("Arial", 10, FontStyle.Bold), Brushes.Lime, new System.Drawing.Point(mousePT.X + 10, mousePT.Y + 3));
                if (SelectedRoi != null)
                    Gdc.DrawString($"{SelectedRoi.Angle}", new Font("Arial", 10, FontStyle.Bold), Brushes.Lime, new System.Drawing.Point(mousePT.X + 20, mousePT.Y + 23));
                Debug.WriteLine($"{iPoint.X}, {iPoint.Y}");
                Debug.WriteLine(new System.Drawing.Point(mousePT.X, mousePT.Y));
            }

            //if(MStart)
            //{

            //}
            //if (image != null)
            //{ Lastimage = image; BuffDC.Graphics.DrawImage(image, ClientRect); }
            //else if (Lastimage != null) BuffDC.Graphics.DrawImage(Lastimage, ClientRect);
            //if (image == null)


            var wait = Parallel.ForEach(RoiList, roi => DrawRoisAll(roi, Gdc));
            //BuffDC.Render(GDC);

            //else
            //    Parallel.ForEach(RoiList, roi => DrawRoisAll(roi, Graphics.FromImage(image)));
            //RoiList.ForEach(x => DrawRoisAll(x, GDC));
            //}


        }
        private void DrawRoisAll(cRoi roi, Graphics gdc)
        {
            lock (gdc)
            {
                if (!MStart && SettingMode) //세팅모드 일때 모두 그려줌.
                {
                    bool isselect = SelectedRoi != null && roi.ObjNo == SelectedRoi.ObjNo;


                    if (roi.Type == Roi_Type.RECT)
                    {
                        //GraphicsPath path = new GraphicsPath();
                        //path.AddRectangle(roi.RegionRect);
                        //if (roi.Angle != 0)
                        //{
                        //    Matrix mx = new Matrix();
                        //    mx.RotateAt(roi.Angle, roi.Center);
                        //    path.Transform(mx);
                        //}

                        //gdc.DrawPath(roi.Equals(SelectedRoi) ? SelectRoiPen : UnSelectRoiPen, path);
                        GraphicsPath path = new GraphicsPath();
                        Rectangle rect = roi.RegionRect;//.ConvertImageRect(ImageSize, ClientSize);
                        path.AddRectangle(rect);
                        //if (roi.Angle != 0)
                        //{
                        Matrix mx = new Matrix();
                        mx.RotateAt(roi.Angle, new PointF(rect.X + (rect.Width / 2), rect.Y + (rect.Height / 2)));
                        path.Transform(mx);
                        //}

                        gdc.DrawPath(isselect ? SelectRoiPen : UnSelectRoiPen, path);
                        //gdc.DrawRectangle(roi.Equals(SelectedRoi) ? SelectRoiPen : roi.Judge == 9 ? NgMasterPen : UnSelectRoiPen, roi.RegionRect.ConvertCientRect(ImageSize,ClientSize));
                        //gdc.DrawRectangle(roi.Equals(SelectedRoi) ? SelectRoiPen : roi.Judge == 9 ? NgMasterPen : UnSelectRoiPen, roi.RegionRect);

                        if (roi.DetectRange != 0)
                        {
                            gdc.DrawRectangle(new Pen(Color.LightSeaGreen, 2f), (roi.L + (roi.Width / 2) - roi.DetectRange), roi.T + (roi.Height / 2) - roi.DetectRange, (roi.DetectRange * 2), (roi.DetectRange * 2));

                        }
                    }
                    else gdc.DrawEllipse(isselect ? SelectRoiPen : UnSelectRoiPen, roi.RegionRect);

                    gdc.DrawRectangle(isselect ? SelectRoiPen : roi.Judge == 9 ? NgMasterPen : UnSelectRoiPen, new Rectangle(roi.Center.X - 3, roi.Center.Y - 1, 6, 2));
                    gdc.DrawRectangle(isselect ? SelectRoiPen : roi.Judge == 9 ? NgMasterPen : UnSelectRoiPen, new Rectangle(roi.Center.X - 1, roi.Center.Y - 3, 2, 6));
                    //gdc.DrawString(roi.ObjNo.ToString(), new Font("Arial", 10, FontStyle.Italic | FontStyle.Bold), Brushes.Red, new System.Drawing.Point(roi.L + 5, roi.T + 5).ConvertClientPoint(ImageSize,ClientSize));
                    gdc.DrawString(roi.ObjNo.ToString(), new Font("Arial", 15, FontStyle.Italic | FontStyle.Bold), isselect ? Brushes.Yellow : Brushes.Red, new System.Drawing.Point(roi.XC - 35, roi.YC - 5));
                    //세팅모드일때만 트래커 핸들을 그려줌.
                    var sRoi = RoiList.Where(sroi => isselect && sroi.ObjNo == SelectedRoi.ObjNo);
                    if (sRoi.Count() > 0)
                    {
                        var lastRoi = sRoi.Last();
                        if (lastRoi != null)
                        {
                            //gdc.FillRectangles(TrackerHandleBrush, GetTrackerRects(lastRoi));
                            //Matrix mx = new Matrix();
                            //mx.RotateAt(lastRoi.Angle, lastRoi.Center);
                            //gdc.Transform = mx;
                            ////gdc.DrawLine(lastRoi.Equals(SelectedRoi) ? SelectRoiPen : lastRoi.Judge == 9 ? NgMasterPen : UnSelectRoiPen
                            ////                   , new System.Drawing.Point(SelectedRoi.XC, SelectedRoi.T), new System.Drawing.Point(SelectedRoi.XC, SelectedRoi.T - T_HANDLESIZE * 10));
                            //gdc.FillRectangles(TrackerHandleBrush, GetTrackerRects(lastRoi));
                            //mx.RotateAt(lastRoi.Angle * -1, lastRoi.Center);
                            //gdc.Transform = mx;
                            Matrix mx = new Matrix();
                            Rectangle rect = lastRoi.RegionRect;//.ConvertImageRect(ImageSize, ClientSize);
                            mx.RotateAt(lastRoi.Angle, new PointF(rect.X + (rect.Width / 2), rect.Y + (rect.Height / 2)));
                            gdc.Transform = mx;
                            gdc.FillRectangles(TrackerHandleBrush, GetTrackerRects(lastRoi));
                            mx.RotateAt(lastRoi.Angle * -1, new PointF(rect.X + (rect.Width / 2), rect.Y + (rect.Height / 2)));
                            gdc.Transform = mx;

                        }
                    }
                }
                else
                {
                    if (roi.Judge != 0)
                    {
                        if (roi.Type == Roi_Type.RECT)
                        {
                            Rectangle roioffset = new Rectangle(roi.L + roi.Offset.X, roi.T + roi.Offset.Y, roi.Width, roi.Height);
                            gdc.DrawRectangle(roi.Judge == 1 ? OKPen : NGPen, roioffset);
                        }
                        else gdc.DrawEllipse(roi.Judge == 1 ? OKPen : NGPen, roi.RegionRect);
                        gdc.DrawString(roi.ObjNo.ToString(), new Font("Arial", 30, FontStyle.Italic | FontStyle.Bold), roi.Judge == 1 ? Brushes.Lime : Brushes.Red, new System.Drawing.Point(roi.Center.X + roi.Offset.X, roi.Center.Y + roi.Offset.Y));
                    }
                }
            }
        }



        /// <summary>
        /// ROI영역 들 중에 마우스가 눌려진 위치의 ROI를 리턴한다.
        /// </summary>
        /// <param name="P">마우스가 눌려진 위치</param>
        /// <returns>ROI</returns>
        public cRoi HitTest(System.Drawing.Point Pos)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);

            //System.Drawing.Point P = Pos;// Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;

            //// var troi = RoiList.Where(x => x.L <= P.X && x.R >= P.X && x.T <= P.Y && x.B >= P.Y);
            //var troi = RoiList.Where(x => GetTransformRect(x).Contains(P.Transformation(x.Center,-x.Angle)));
            //// var troi = RoiList.Where(x => isInROI(new OpenCvSharp.Point(P.X, P.Y), new RotatedRect(new Point2f(x.XC, x.YC), new Size2f(x.Width, x.Height), x.Angle).Points()));
            //var Roi = troi.Count() > 0 ? troi.Last() : null;
            //return Roi != null ? Roi : null;
            //Rectangle GetTransformRect(cRoi roi)
            //{
            //    System.Drawing.Point pt = roi.Location.Transformation(roi.Center, -roi.Angle);
            //    Rectangle rect = new Rectangle(pt, roi.Size);
            //    return rect;
            //}
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            var troi = RoiList.Where(x => x.L <= P.X && x.R >= P.X && x.T <= P.Y && x.B >= P.Y);
            var Roi = troi.Count() > 0 ? troi.Last() : null;
            return Roi != null ? Roi : null;
        }
        public HtPoint LeaveROI(System.Drawing.Point Pos)
        {
            if (SelectedRoi == null) return HtPoint.NONE;
            System.Drawing.Point P = Pos;

            // var troi = RoiList.Where(x => x.L <= P.X && x.R >= P.X && x.T <= P.Y && x.B >= P.Y);
            var troi = GetTransformRect(SelectedRoi).Contains(P.Transformation(SelectedRoi.Center, -SelectedRoi.Angle));
            // var troi = RoiList.Where(x => isInROI(new OpenCvSharp.Point(P.X, P.Y), new RotatedRect(new Point2f(x.XC, x.YC), new Size2f(x.Width, x.Height), x.Angle).Points()));
            return troi ? HtPoint.MOVE : HtPoint.NONE;

            Rectangle GetTransformRect(cRoi roi)
            {
                System.Drawing.Point pt = roi.Location.Transformation(roi.Center, -roi.Angle);
                Rectangle rect = new Rectangle(pt, roi.Size);
                return rect;
            }
        }


        /// <summary>
        /// 트래킹 핸들영역 LT에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitLT(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //RotatedRect rect = new RotatedRect(new Point2f(roi.XC, roi.YC), new Size2f(roi.Width, roi.Height), roi.Angle);
            //var Points = rect.Points();
            //if (roi == null) return false;
            //return (((Points[1].X + T_HANDLESIZE) >= P.X) && ((Points[1].X - T_HANDLESIZE) <= P.X) && ((Points[1].Y + T_HANDLESIZE) >= P.Y) && ((Points[1].Y - T_HANDLESIZE) <= P.Y));
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.Location.Y;
            double rx = ((roi.Location.X - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.Location.X - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            //Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return (((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y));
        }
        /// <summary>
        /// 트래킹 핸들영역 LT에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="Pos">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitRO(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //RotatedRect rect = new RotatedRect(new Point2f(roi.XC, roi.YC), new Size2f(roi.Width, roi.Height), roi.Angle);
            //var Points = rect.Points();
            ////System.Drawing.Point _P = new System.Drawing.Point(roi.XC  , roi.T).Transformation(new System.Drawing.Point(roi.XC, roi.YC), roi.Angle);
            ////Rectangle rect = new Rectangle(new System.Drawing.Point(_P.X - 5, _P.Y - (T_HANDLESIZE * 10))
            ////                                       , new System.Drawing.Size( 10, 10));
            ////return (((roi.L + T_HANDLESIZE) >= P.X) && ((roi.L - T_HANDLESIZE) <= P.X) && ((roi.T + T_HANDLESIZE * 4) >= P.Y) && ((roi.T - T_HANDLESIZE * 4) <= P.Y));
            //bool isExist = (((Points[1].X - 10) >= P.X) && ((Points[1].X - 30) <= P.X) && ((Points[1].Y - 10) >= P.Y) && ((Points[1].Y - 30) <= P.Y))
            //                || (((Points[0].X - 10) >= P.X) && ((Points[0].X - 30) <= P.X) && ((Points[0].Y - 10) >= P.Y) && ((Points[0].Y - 30) <= P.Y))
            //                 || (((Points[2].X - 10) >= P.X) && ((Points[2].X - 30) <= P.X) && ((Points[2].Y - 10) >= P.Y) && ((Points[2].Y - 30) <= P.Y))
            //                  || (((Points[3].X - 10) >= P.X) && ((Points[3].X - 30) <= P.X) && ((Points[3].Y - 10) >= P.Y) && ((Points[3].Y - 30) <= P.Y));
            //return isExist;
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.Location.Y - T_HANDLESIZE * 4 - (T_HANDLESIZE / 2);
            double rx = ((roi.Location.X - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.Location.X - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;

            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);

            if (roi == null) return false;
            return (((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE * 4) >= P.Y) && ((ry - T_HANDLESIZE * 4) <= P.Y));
        }
        /// <summary>
        /// 트래킹 핸들영역 CT에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitCT(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //return (((roi.XC + T_HANDLESIZE) >= P.X) && ((roi.XC - T_HANDLESIZE) <= P.X) && ((roi.T + T_HANDLESIZE) >= P.Y) && ((roi.T - T_HANDLESIZE) <= P.Y));
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.Location.Y;
            double rx = ((roi.XC - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.XC - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            //Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return (((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y));
        }
        /// <summary>
        /// 트래킹 핸들영역 RT에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitRT(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //return ((roi.R + T_HANDLESIZE) >= P.X) && ((roi.R - T_HANDLESIZE) <= P.X) && ((roi.T + T_HANDLESIZE) >= P.Y) && ((roi.T - T_HANDLESIZE) <= P.Y);
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.RT.Y;
            double rx = ((roi.R - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.R - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            //Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return ((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y);
        }
        /// <summary>
        /// 트래킹 핸들영역 RC에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitRC(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //return ((roi.R + T_HANDLESIZE) >= P.X) && ((roi.R - T_HANDLESIZE) <= P.X) && ((roi.YC + T_HANDLESIZE) >= P.Y) && ((roi.YC - T_HANDLESIZE) <= P.Y);
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.YC;
            double rx = ((roi.R - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.R - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return ((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y);
        }
        /// <summary>
        /// 트래킹 핸들영역 RB에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitRB(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //return ((roi.R + T_HANDLESIZE) >= P.X) && ((roi.R - T_HANDLESIZE) <= P.X) && ((roi.B + T_HANDLESIZE) >= P.Y) && ((roi.B - T_HANDLESIZE) <= P.Y);
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.RB.Y;
            double rx = ((roi.RB.X - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.RB.X - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            //Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return ((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y);
        }
        /// <summary>
        /// 트래킹 핸들영역 CB에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitCB(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //return ((roi.XC + T_HANDLESIZE) >= P.X) && ((roi.XC - T_HANDLESIZE) <= P.X) && ((roi.B + T_HANDLESIZE) >= P.Y) && ((roi.B - T_HANDLESIZE) <= P.Y);
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.B;
            double rx = ((roi.XC - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.XC - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            //Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return ((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y);
        }

        /// <summary>
        /// 트래킹 핸들영역 LB에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitLB(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //return ((roi.L + T_HANDLESIZE) >= P.X) && ((roi.L - T_HANDLESIZE) <= P.X) && ((roi.B + T_HANDLESIZE) >= P.Y) && ((roi.B - T_HANDLESIZE) <= P.Y);
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.B;
            double rx = ((roi.Location.X - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.Location.X - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            //Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return ((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y);
        }

        /// <summary>
        /// 트래킹 핸들영역 LC에 마우스가 위치했는지 확인한다.
        /// </summary>
        /// <param name="P">마우스 위치</param>
        /// <param name="roi">선택된 영역</param>
        /// <returns>위치에있는지 여부</returns>
        public bool HitLC(System.Drawing.Point Pos, cRoi roi)
        {
            //System.Drawing.Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            //System.Drawing.Point P = Pos;
            //if (roi == null) return false;
            //return ((roi.L + T_HANDLESIZE) >= P.X) && ((roi.L - T_HANDLESIZE) <= P.X) && ((roi.YC + T_HANDLESIZE) >= P.Y) && ((roi.YC - T_HANDLESIZE) <= P.Y);
            double rad = roi.Angle * Math.PI / 180;
            double Rloc = roi.YC;
            double rx = ((roi.Location.X - roi.Center.X) * Math.Cos(rad) - (Rloc - roi.Center.Y) * Math.Sin(rad)) + roi.Center.X;
            double ry = ((roi.Location.X - roi.Center.X) * Math.Sin(rad) + (Rloc - roi.Center.Y) * Math.Cos(rad)) + roi.Center.Y;
            //Point P = Pos.ConvertClientPoint(ImageSize, ClientSize);
            Point P = Pos;//.ConvertImagePoint(ImageSize, ClientSize);
            if (roi == null) return false;
            return ((rx + T_HANDLESIZE) >= P.X) && ((rx - T_HANDLESIZE) <= P.X) && ((ry + T_HANDLESIZE) >= P.Y) && ((ry - T_HANDLESIZE) <= P.Y);
        }
        /// <summary>
        /// 선택된 ROI에 그려질 트래킹 핸들 영역
        /// </summary>
        /// <param name="roi">선택된 ROI</param>
        /// <returns>영역 배열</returns>
        public Rectangle[] GetTrackerRects(cRoi roi)
        {
            Rectangle[] TrackerRects = new Rectangle[9];
            //TrackerRects[0] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.T - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //LT
            //TrackerRects[1] = new Rectangle(new System.Drawing.Point(roi.XC - T_HANDLESIZE, roi.T - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //CT
            //TrackerRects[2] = new Rectangle(new System.Drawing.Point(roi.R - T_HANDLESIZE, roi.T - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RT
            //TrackerRects[3] = new Rectangle(new System.Drawing.Point(roi.R - T_HANDLESIZE, roi.YC - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RC
            //TrackerRects[4] = new Rectangle(new System.Drawing.Point(roi.R - T_HANDLESIZE, roi.B - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RB
            //TrackerRects[5] = new Rectangle(new System.Drawing.Point(roi.XC - T_HANDLESIZE, roi.B - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //CB
            //TrackerRects[6] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.B - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //LB
            //TrackerRects[7] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.YC - T_HANDLESIZE).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2));//LC
            //TrackerRects[8] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.T - T_HANDLESIZE * 4).ConvertImagePoint(ImageSize, ClientSize), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2));//LC
            //TrackerRects[0] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.T - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //LT
            //TrackerRects[1] = new Rectangle(new System.Drawing.Point(roi.XC - T_HANDLESIZE, roi.T - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //CT
            //TrackerRects[2] = new Rectangle(new System.Drawing.Point(roi.R - T_HANDLESIZE, roi.T - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RT
            //TrackerRects[3] = new Rectangle(new System.Drawing.Point(roi.R - T_HANDLESIZE, roi.YC - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RC
            //TrackerRects[4] = new Rectangle(new System.Drawing.Point(roi.R - T_HANDLESIZE, roi.B - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RB
            //TrackerRects[5] = new Rectangle(new System.Drawing.Point(roi.XC - T_HANDLESIZE, roi.B - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //CB
            //TrackerRects[6] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.B - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //LB
            //TrackerRects[7] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.YC - T_HANDLESIZE), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2));//LC
            ////TrackerRects[8] = new Rectangle(new System.Drawing.Point(roi.XC - T_HANDLESIZE, roi.T - T_HANDLESIZE * 10), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2));//RO
            //TrackerRects[8] = new Rectangle(new System.Drawing.Point(roi.L - T_HANDLESIZE, roi.T - T_HANDLESIZE * 4), new System.Drawing.Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2));//LC
            //return TrackerRects;
            TrackerRects[0] = new Rectangle(new Point(roi.L - T_HANDLESIZE, roi.T - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //LT
            TrackerRects[1] = new Rectangle(new Point(roi.XC - T_HANDLESIZE, roi.T - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //CT
            TrackerRects[2] = new Rectangle(new Point(roi.R - T_HANDLESIZE, roi.T - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RT
            TrackerRects[3] = new Rectangle(new Point(roi.R - T_HANDLESIZE, roi.YC - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RC
            TrackerRects[4] = new Rectangle(new Point(roi.R - T_HANDLESIZE, roi.B - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //RB
            TrackerRects[5] = new Rectangle(new Point(roi.XC - T_HANDLESIZE, roi.B - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //CB
            TrackerRects[6] = new Rectangle(new Point(roi.L - T_HANDLESIZE, roi.B - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2)); //LB
            TrackerRects[7] = new Rectangle(new Point(roi.L - T_HANDLESIZE, roi.YC - T_HANDLESIZE), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2));//LC
            TrackerRects[8] = new Rectangle(new Point(roi.L - T_HANDLESIZE, roi.T - T_HANDLESIZE * 4), new Size(T_HANDLESIZE * 2, T_HANDLESIZE * 2));//LC
            return TrackerRects;
        }
        public void End()
        {
            //GDC.Dispose();
            //GDC = null;
            RoiList.Clear();
            RoiList = null;
        }

        //bool isInROI(OpenCvSharp.Point p, Point2f[] roi)
        //{
        //    double[] pro = new double[4];
        //    pro.Initialize();
        //    for (int i = 0; i < 4; ++i)
        //    {
        //        pro[i] = computeProduct(p, roi[i], roi[(i + 1) % 4]);
        //    }
        //    if (pro[0] * pro[2] < 0 && pro[1] * pro[3] < 0)
        //    {
        //        return true;
        //    }
        //    return false;
        //}
        //double computeProduct(OpenCvSharp.Point p, Point2f a, Point2f b)
        //{
        //    double k = (a.Y - b.Y) / (a.X - b.X);
        //    if (double.IsInfinity(k)) k = 0;
        //    double j = a.Y - k * a.X;
        //    if (double.IsNaN(j)) j = 0;
        //    return k * p.X - p.Y + j;
        //}
        //Mat MakeMask(Mat image, RotatedRect vertices)
        //{
        //    Mat mask = new Mat(image.Size(), MatType.CV_8U, Scalar.All(0));

        //    for (int i = 0; i < image.Rows; ++i)
        //    {
        //        for (int j = 0; j < image.Cols; ++j)
        //        {
        //            OpenCvSharp.Point p = new OpenCvSharp.Point(j, i);
        //            if (isInROI(p, vertices.Points()))
        //            {
        //                mask.Set<int>(i, j, 255);
        //            }
        //        }
        //    }
        //    return mask;
        //}
        #region IDisposable Support
        private bool disposedValue = false; // 중복 호출을 검색하려면

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    //if (GDC != null)
                    //{
                    //    GDC.Dispose();
                    //    GDC = null;
                    //}
                    if (RoiList != null)
                    {
                        RoiList.Clear();
                        RoiList = null;
                    }
                }
                disposedValue = true;
            }
        }

        // 삭제 가능한 패턴을 올바르게 구현하기 위해 추가된 코드입니다.
        void IDisposable.Dispose()
        {
            // 이 코드를 변경하지 마세요. 위의 Dispose(bool disposing)에 정리 코드를 입력하세요.
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}

