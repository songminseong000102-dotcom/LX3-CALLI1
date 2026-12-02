using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Serialization;

namespace VisionInspector
{
    using static Db;
    public static class SQL
    {
        internal static DataTable GetAllModel(bool Flag = false)
        {
            string sql = string.Empty;
            if (Flag)
                sql = $"select ModelNo,PartNo,ALC,DOM,POSITION,LineInfo from mModel";
            else
                sql = $"select * from mModel";

            return RETRIEVESQL(sql);
        }

/*        internal static DataTable GetModelInfo(string partNo, string ALC)
        {
            string sql = $"select * from mModel where PartNo ='{partNo}' and ALC = '{ALC}'";
            return RETRIEVESQL(sql);
        }*/
        internal static DataTable GetModelInfo(string partNo)
        {
            string sql = $"select * from mModel where PartNo ='{partNo}'";
            return RETRIEVESQL(sql);
        }
        internal static DataTable GetModelInfo(int modelno)
        {
            string sql = $"select ModelNo,ALC,PartNo,PartName,Position from tModel where ModelNo = {modelno}";
            return RETRIEVESQL(sql);
        }

        internal static DataTable GetSaveData(string startdate, string enddate)
        {
            //     string sql = $"select Serial,PartNo,ALC,StartDateTime,EndDateTime,Judge,Burn_J from rProduct where StartDateTime like '%{value}%' order by Serial";
            //   string sql = $"select a.SERIAL, PartNo, ALC, StartDateTime, EndDateTime, Judge,Preset, vCamNo, vStepNo, vObjNo, vPointJude, vAlgorithm, vSpec, vResultValue from (select * from rProduct where StartDateTime >= '{startdate}' and StartDateTime <= '{enddate}') a inner join rVisionPointResult b on a.SERIAL = b.SERIAL";
            string sql = $"select distinct a.SERIAL, PartNo, ALC, StartDateTime, EndDateTime, Judge,ProcNo,pPartNo,Preset, vCamNo, vStepNo, vObjNo, vPointJude, vAlgorithm, vSpec, vResultValue from (select * from rProduct where StartDateTime >= '{startdate}' and StartDateTime <= '{enddate}') a inner join rVisionPointResult b on a.SERIAL = b.SERIAL inner join rBarcodeHis c on a.SERIAL = c.SERIAL";

            return RETRIEVESQL(sql);
        }

        internal static DataTable GETModelParts(string partNo, string ALC)
        {
            string sql = $"select pPartNo from mProcParts where PartNo = '{partNo}'";
            return RETRIEVESQL(sql);
        }

        internal static DataTable GETPeset(string selPartNo)
        {
            string sql = $"select pPartNo from mProcParts where PartNo = '{selPartNo}'";
            return RETRIEVESQL(sql);
        }

        internal static DataTable GETALLPreset()
        {
            string sql = $"select pPartNo, Barcode from mParts";
            return RETRIEVESQL(sql);
        }

        internal static DataTable GEtVision(string selSerial)
        {
            string sql = $"select Serial,Preset,vAlgorithm,vCamNo,vStepNo,vObjNo,vResultValue,vSpec,vPointJude from rVisionPointResult where Serial = '{selSerial}'";
            return RETRIEVESQL(sql);
        }

        internal static DataTable GetModel(int ModelNo)
        {
            string sql = $"select PartNo,ALC from mModel where ModelNo = '{ModelNo}'";
            return RETRIEVESQL(sql);
        }

        internal static void SETModel(string[] Data)
        {
            //@ModelNo, @PartNo, @ALC, @POSITION, @Mission, @DOM, @CarType, @stats, @LineInfo
            EXECUTE("Up_M_mModel", PARAMS(new string[] { "@stats", "@ModelNo", "@PartNo", "@DOM", "@ALC","@POSITION","@LineInfo" }, Data));
        }

        internal static void SETParts(string[] Data)
        {
            //@pPartNo, @PartsName, @pPartsName, @BarCode, @stats, @LIneInfo
            EXECUTE("Up_M_mParts", PARAMS(new string[] { "@stats", "@pPartNo", "@Barcode" }, Data));
        }

        internal static void SETProcParts(string[] data)
        {
            //@stats, @PartNo, @ALC, @pPartNo
            EXECUTE("Up_M_mProcParts", PARAMS(new string[] { "@stats", "@PartNo", "@ALC", "@pPartNo"}, data));
        }

        internal static void SaveProduct(string[] data)
        {
            //@SERIAL, @PartNo, @ALC, @StartDateTime, @EndDateTime, @Judge, @SENDYN, @LineInFo, @WorkEnd
            EXECUTE("Up_R_rProduct", PARAMS(new string[] { "@SERIAL", "@PartNo", "@ALC", "@StartDateTime", "@EndDateTime", "@Judge","@Burn_J" }, data));
        }

        internal static void SaveVision(string[] data)
        {
            // Serial, Preset, vCamNo, vStepNo, vObjNo, vPointJude, vAlgorithm, vSpec, vResultValue
            //  @Serial,@Preset, @vCamNo, @vStepNo, @vObjNo, @vPointJude, @vAlgorithm, @vSpec, @vResultValue
            EXECUTE("Up_R_rVisionPointResult", PARAMS(new string[] { "@Serial", "@Preset", "@vCamNo", "@vStepNo", "@vObjNo", "@vPointJude", "@vAlgorithm", "@vSpec", "@vResultValue" }, data));
        }

        internal static void SaveBarcod(string[] data)
        {
            EXECUTE("Up_R_rBarcodeHis", PARAMS(new string[] { "@SERIAL", "@ProcNo", "@pPartNo ", "@BarCode" }, data));

        }

        internal static int GetLotNo()
        {
            string Date = DateTime.Now.ToString("yyyyMMdd");
            string sql = $"select COUNT(*) from rProduct where StartDateTime like '{Date}%'";
            object ret = SCALARSQL(sql);
            return ret.ToInt() == 0 ? 1 : ret.ToInt() + 1;
        }

        internal static string GetRework(string Serial)
        {
            string sql = $"select Top(1) Rework  from tVsInquiry where Serial = '{Serial}' order by Rework DESC";
            object ret = SCALARSQL(sql);
            return ret?.ToString() == "" ? "1" : ret?.ToString();
        }

        internal static bool CheckSerial(string v)
        {
            string sql = $"select COUNT(*) from tInquiry where Serial = '{v}' and Result = 'OK'";
            object ret = SCALARSQL(sql);
            return ret.ToInt() == 1 ? true : false;
        }
        internal static DataTable GetLen()
        {
            string sql = $"select * from mLength";
            return RETRIEVESQL(sql);
        }

        internal static void SaveLenS(string[] data)
        {
            EXECUTE("p_MLength", PARAMS(new string[] { "@Length", "@LHLength", "@RHLength", "@MIN", "@MAX" }, data));
        }

        internal static string GetBoxCount(string PartNo , string ALC)
        {
            string sql = $"select COUNT(*) from rProduct where PartNo = '{PartNo}' and ALC = '{ALC}'";
            object ret = SCALARSQL(sql);
            return ret?.ToString();
        }

        internal static DataTable GetBarcode(string PartNo)
        {
            string sql = string.Empty;
            sql = $"select Barcode from mProcParts a join mParts b on a.pPartNo = b.pPartNo where PartNo = '{PartNo}'";
            return RETRIEVESQL(sql);
        }

        internal static void SetChange_ALC(string PartNo, string ALC, string Change)
        {
            EXECUTE("Up_Change_ALC", PARAMS(new string[] { "@PartNo", "@ALC", "@Change" }, new object[] { PartNo, ALC, Change }));
        }

        internal static void SetLH_Lens(string M_Lens)
        {
            string sql = $"update mLength set LHLength = '{M_Lens}'";
            RETRIEVESQL(sql);
        }

        internal static void SetRH_Lens(string M_Lens)
        {
            string sql = $"update mLength set RHLength = '{M_Lens}'";
            RETRIEVESQL(sql);
        }
    }
}
