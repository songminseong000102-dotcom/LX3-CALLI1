using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

static public class cINI
{
    /// <summary>
    /// INi 파일의 경로
    /// </summary>
    [DllImport("kernel32.dll")]
    private static extern int GetPrivateProfileString(    // GetIniValue 를 위해
        string section,
        string key,
        string def,
        StringBuilder retVal,
        int size,
        string filePath);

    [DllImport("kernel32.dll")]
    private static extern long WritePrivateProfileString(  // SetIniValue를 위해
        string section,
        string key,
        string val,
        string filePath);
    public static string FilePath = Application.StartupPath + @"\Pass.ini";
    public static void INIWRITE(string section, string key, string val)
    {
        WritePrivateProfileString(section, key, val, FilePath);
    }

    public static string INIREAD(string section, string key)
    {
        StringBuilder StringTemp = new StringBuilder(255);
        GetPrivateProfileString(section, key, "", StringTemp, 255, FilePath);
        return StringTemp.ToString();
    }

    private static string FilePATH = Application.StartupPath + @"\setting.ini";
    public static void INIWRITE2(string section, string key, string val)
    {
        WritePrivateProfileString(section, key, val, FilePATH);
    }

    public static string INIREAD2(string section, string key)
    {
        StringBuilder StringTemp = new StringBuilder(255);
        GetPrivateProfileString(section, key, "", StringTemp, 255, FilePATH);
        return StringTemp.ToString();
    }
}
