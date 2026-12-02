using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;


/// <summary> 로그클래스 </summary>
public static class cLog
{
    public enum eKind : int
    {
        Log = 0,
        Plc = 1,
        Err = 2,
        DB = 3
    }
    public static void SAVE(string LOT,string PartNo, string spec, string Position, string[] Datas)
    {
        if (!Directory.Exists(WorkingSavePath)) Directory.CreateDirectory(WorkingSavePath);
        string savefolder = $@"{WorkingSavePath}{DateTime.Now.ToString("yyyyMM")}\";
        if (!Directory.Exists(savefolder)) Directory.CreateDirectory(savefolder);

        FileStream fs = new FileStream($@"{savefolder}{DateTime.Now.ToString("dd")}.csv", FileMode.Append);
        try
        {
            using (StreamWriter sw = new StreamWriter(fs))
            {
                string savedata = $"{LOT},{PartNo},{spec},{Position}";
                foreach (var d in Datas)
                {
                    savedata.Concat($",{d}");
                }
                sw.WriteLine(savedata);
                sw.Flush();
            }
        }
        finally
        {
            fs.Close();
        }


    }
    public static readonly string WorkingSavePath = $@"D:\SAVE\";
    public static void WorkingdataCreate(string lotno,string MeasureCount,string RunDiatance,string Weight)
    {
        FileStream fs = new FileStream($"{WorkingSavePath}{lotno}{MeasureCount}.txt", FileMode.Append);
        try
        {
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine($"LotNumber={lotno}");
                sw.WriteLine($"Date={DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                sw.WriteLine($"Distance={RunDiatance}");
                sw.WriteLine($"Weight={Weight}");
                sw.WriteLine("");
                sw.Flush();
            }
        }
        finally
        {
            fs.Close();
        }
    }
    public static void Workingdata(string lotno, string MeasureCount, string WorkingDistance ,string Dia,string HalfDiaLeft, string HalfDiaRight,string BodyPosition)
    {
        FileStream fs = new FileStream($"{WorkingSavePath}{lotno}{MeasureCount}.txt", FileMode.Append);
        try
        {
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine($"{WorkingDistance},{Dia},{HalfDiaLeft},{HalfDiaRight},{BodyPosition}");
                sw.Flush();
            }
        }
        finally
        {
            fs.Close();
        }
    }
    static object locking = new object();
    /// <summary> pKind종류의 pData문자열을 로그파일에 추가한다. </summary>
    public static void Write(eKind pKind, string pData)
    {

        string Path = Application.StartupPath + @"\Log\";
        lock (locking)
        {
            //해당 경로가 존재하지 않으면 경로(디렉토리)를 새로 만든다.
            if (!Directory.Exists(Path)) Directory.CreateDirectory(Path);
            string FilePath = Path + DateTime.Now.ToString("yyyyMMdd") + ".log";
            string delfile = Path + DateTime.Now.AddDays(-5).ToString("yyyyMMdd") + ".log";
            if (File.Exists(delfile))
            {
                File.Delete(delfile);
            }
            //파일경로를 지정
            FileStream fs = new FileStream(FilePath, FileMode.Append);
            try
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.WriteLine(HHmmsss() + pKind.ToString() + " => " + pData);
                    sw.Flush();
                }
            }
            finally
            {
                fs.Close();
            }
            //파일이 없으면 만들고 있으면 마지막에 데이터를 추가한다.
        }

    }

    /// <summary> 에러로그를 남긴다.</summary>
    /// <param name="pLoc">에러가 발생한 위치</param>
    /// <param name="pData">에러 내용</param>
    public static void Error(string pLoc, string pData)
    {
        Write(eKind.Err, pLoc + @" : " + pData);
    }

    /// <summary> pDT 날짜 또는 현재날짜의 연월일의 yyyyMMdd를 반환한다. </summary>
    public static string yyyyMMdd(DateTime? pDT = null)
    {
        return (pDT ?? DateTime.Now).ToString("yyyyMMdd");
    }

    /// <summary> 현재 시분초를 반환한다. </summary>
    static string HHmmsss()
    {

        //현재 시간을 초값으로 변환
        string tm = DateTime.Now.TimeOfDay.TotalSeconds.ToString();

        //문자열을 조립하여 반환
        return "[" + DateTime.Now.ToString("HH:mm:ss") + "." + tm.Substring(tm.IndexOf('.') + 1, Math.Min(2, tm.Length - (tm.IndexOf('.') + 1))) + "] ";
    }
}
