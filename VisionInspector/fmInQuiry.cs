using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using OneOf.Types;
using OpenCvSharp;

namespace VisionInspector
{
    using static MAIN;
    public partial class fmInQuiry : Form
    {
        string SelLotNo = "";
        string StartDateTime = string.Empty;
        public fmInQuiry()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            RefreshInquiry();
        }

        internal void RefreshInquiry()
        {

            //오늘 날짜로 조회 되도록
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;
            fpreadSet();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            
            fpreadSet();
            
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            FarPoint.Win.Spread.FpSpread SaveSheet = new FarPoint.Win.Spread.FpSpread();
            SaveFileDialog ofd = new SaveFileDialog();
            ofd.CreatePrompt = false;
            ofd.OverwritePrompt = true;
            ofd.Filter = "Excel File (*.xls)|*.xls";
            ofd.FileName = $"{dtpStartDate.Value.ToString("yyMMdd")}_InQuiry.xls";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                fpSpread1_Sheet1.SheetName = "전체 이력";
                // fpSpread2_Sheet1.SheetName = "비전 이력";
                //fpSpread3_Sheet1.SheetName = "통전 이력";
                SaveSheet.Sheets.Add(fpSpread1_Sheet1);
                //SaveSheet.Sheets.Add(fpSpread2_Sheet1);
                //SaveSheet.Sheets.Add(fpSpread3_Sheet1);
                SaveSheet.SaveExcel(ofd.FileName, FarPoint.Excel.ExcelSaveFlags.SaveCustomColumnHeaders | FarPoint.Excel.ExcelSaveFlags.SaveAsViewed);
            }
        }

        private void fpSpread1_SelectionChanged(object sender, FarPoint.Win.Spread.SelectionChangedEventArgs e)
        {
            if (fpSpread1_Sheet1.Rows.Count < 1) return;
            string SelSerial = string.Empty;
            DataTable DT = new DataTable();
            SelSerial = fpSpread1_Sheet1.Cells[e.Range.Row, 0].Text;

            DT = SQL.GEtVision(SelSerial);
            fpreadSet2(DT);
        }
        public void fpreadSet()
        {
            fpSpread1_Sheet1.RowCount = 0;
            DataTable DT = new DataTable();
            StartDateTime = $"{dtpStartDate.Value:yyyyMMdd}000000";
            var EndDateTime = $"{dtpEndDate.Value:yyyyMMdd}235959";
            DT = SQL.GetSaveData(StartDateTime, EndDateTime);
            var Names = new string[] { "SERIAL", "PartNo", "ALC", "StartDateTime", "EndDateTime", "Judge","ScanNO","ScanData", "Preset",  "CAMNO","Algorithm", "STEPNO", "ROINO", "Value", "SEPC", "Judge" };
            fpSpread1.fpSpreadSet(Names.Length, Names);
            fpSpread1.SuspendLayout();
            fpSpread1_Sheet1.DataSource = DT;

            fpSpread1_Sheet1.AllowGroup = true;
            for (int i = 0; i < 11; i++)
            { fpSpread1_Sheet1.SetColumnMerge(i, FarPoint.Win.Spread.Model.MergePolicy.Restricted); }
            fpSpread1.ActiveSheet.RowHeaderVisible = false;
            fpSpread1.GetPreferredWidth1(Names.Length, 30, 120);
            for (int i = 0; i < fpSpread1_Sheet1.Rows.Count; i++)
            {
                if (fpSpread1_Sheet1.Cells[i, 5].Text == "NG")
                {
                    fpSpread1_Sheet1.Cells[i, 5].ForeColor = Color.Red;
                    fpSpread1_Sheet1.Cells[i, 5].BackColor = Color.HotPink;
                }
                else
                {
                    fpSpread1_Sheet1.Cells[i, 5].ForeColor = Color.Blue;
                    fpSpread1_Sheet1.Cells[i, 5].BackColor = Color.White;
                }
            }
            fpSpread1.ResumeLayout();
            //fpSpread1_Sheet1.RowCount = 0;
        }

        public void fpreadSet2(DataTable DT)
        {
            fpSpread2.SuspendLayout();
            //Serial,Preset,vAlgorithm,vCamNo,vStepNo,vObjNo,vResultValue,vSpec,vPointJude
            fpSpread2.fpSpreadSet(9, new string[] { "LotNo", "Preset", "Algorithm", "CAMNO", "STEPNO", "ROINO", "Value", "SEPC", "Judge" });
            fpSpread2.ActiveSheet.RowHeaderVisible = false;
            fpSpread2.ActiveSheet.RowCount = 0;
            fpSpread2.ActiveSheet.DataSource = DT;
            fpSpread2.GetPreferredWidth1(9, 30, 120);
            for (int i = 0; i < fpSpread2_Sheet1.Rows.Count; i++)
            {
                if (fpSpread2_Sheet1.Cells[i, 8].Text == "NG")
                {
                    fpSpread2_Sheet1.Cells[i, 8].ForeColor = Color.Red;
                    fpSpread2_Sheet1.Rows[i].BackColor = Color.HotPink;
                }
                else
                {
                    fpSpread2_Sheet1.Cells[i, 8].ForeColor = Color.Blue;
                    fpSpread2_Sheet1.Rows[i].BackColor = Color.White;
                }
            }
            fpSpread2.ResumeLayout();
        }
    }
}
