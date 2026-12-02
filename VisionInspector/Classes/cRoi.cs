using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace VisionInspector
{
    using static MAIN;
    public enum Roi_Type { RECT, ELLIPSE, PATH };
    [Serializable]
    /// <summary>
    /// 영역정보.
    /// </summary> 
    public class cRoi
    {
        public cRoi(Point loc, Size size)
        {
            Location = loc;
            Size = size;
        }
 
        public cRoi()
        {
            Location = new Point(100, 100);
            Size = new Size(100, 100);
            //Serialize를 사용할때 기본 생성자는 꼭 포함되어있어야한다. 
        }
        public string RoiPath
        {
            get;
            set;
        }
        public string RoiMaskPath
        {
            get;
            set;
        }
        public Point Offset
        {
            get; set;
        } = new Point(0, 0);

        public Rectangle Bounds
        {
            get;
            set;
        }
        public Point[] RotatePoints
        {
            get;set;
        }

        public Roi_Type Type
        {
            get; set;
        } = Roi_Type.RECT;
        /// <summary>
        /// 객체의 번호
        /// </summary>
        public int ObjNo
        {
            get;
            set;
        }
        public int X
        {
            get { return Location.X; }
            set { Location = new Point(value,Location.Y); }
        }
        public int Y
        {
            get { return Location.Y; }
            set { Location = new Point(Location.X, value); }
        }
        /// <summary>
        /// LEFT
        /// </summary>
        public int L
        {
            get { return Location.X; }
        }
        /// <summary>
        /// TOP
        /// </summary>
        public int T
        {
            get { return Location.Y; }
        }
        /// <summary>
        /// BOTTOM
        /// </summary>
        public int B
        {
            get { return T + Height; }
        }
        /// <summary>
        /// RIGHT
        /// </summary>
        public int R
        {
            get { return L + Width; }
        }
        /// <summary>
        /// LEFT TOP
        /// </summary>
        public Point LT
        {
            get { return new Point(L, T); }
        }
        /// <summary>
        /// LEFT BOTTOM
        /// </summary>
        public Point LB
        {
            get { return new Point(L, B); }
        }
        /// <summary>
        /// RIGHT TOP
        /// </summary>
        public Point RT
        {
            get { return new Point(R, T); }
        }
        /// <summary>
        /// RIGHT BOTTOM
        /// </summary>
        public Point RB
        {
            get { return new Point(R, B); }
        }
        /// <summary>
        /// 폭
        /// </summary>
        public int Width
        {
            get { return Size.Width; }
        }
        /// <summary>
        /// 높이
        /// </summary>
        public int Height
        {
            get { return Size.Height; }
        }
        /// <summary>
        /// X축 위치의 중심
        /// </summary>
        public int XC
        {
            get { return (L + (Width / 2)); }
        }
        /// <summary>
        /// Y축 위치의 중심
        /// </summary>
        public int YC
        {
            get { return (T + (Height / 2)); }
        }
        /// <summary>
        /// 위치
        /// </summary>
        public Point Location
        {
            get;
            set;
        }
        /// <summary>
        /// 크기
        /// </summary>
        public Size Size
        {
            get;
            set;
        }
        public Point[] Points
        {
            get;
            set;
        }
        /// <summary>
        /// 사각 영역
        /// </summary>
        public Rectangle RegionRect
        {
            get { return new Rectangle(Location, Size); }
        }
        /// <summary>
        /// 중심위치
        /// </summary>
        public Point Center
        {
            get { return new Point(XC, YC); }
        }
        /// <summary>
        /// 회전각도
        /// </summary>
        public int Angle
        {
            get;
            set;
        }

        public int DetectRange
        {
            get;
            set;
        }
        /// <summary>
        /// 영역별 판정값저장
        /// </summary>
        public int Judge
        {
            get;
            set;
        } = 0;

        

        public object Clone()
        {
            cRoi clone = new cRoi();
            clone.Location = Location;
            clone.Size = Size;
            clone.ObjNo = ObjNo;
            clone.Type = Roi_Type.RECT;
            clone.Angle = Angle;
            clone.DetectRange = DetectRange;
            clone.Judge = Judge;
          
            return clone;
        }
    }
}

