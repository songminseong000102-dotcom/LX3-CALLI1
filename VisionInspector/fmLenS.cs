using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public partial class fmLenS : Form
    {
        public fmLenS()
        {
            InitializeComponent();

            Application.Idle += Application_Idle;
        }

        private void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;

            DataTable DT = SQL.GetLen();
            if (DT != null && DT.Rows.Count > 0)
            {
                foreach (DataRow V in DT.Rows)
                {
                    txMLenS.Text = V["Length"].ToString();
                    txMIN.Text = V["MIN"].ToString();
                    txMAX.Text = V["MAX"].ToString();
                    LHMaster = V["LHLength"].ToDouble();
                    RHMaster = V["RHLength"].ToDouble();
                    SSLH.Value = LHMaster.ToString();
                    SSRH.Value = RHMaster.ToString();
                }
            }

            txBMin.Text = cSetting.Set.BurnMin.ToString();
            txBMax.Text = cSetting.Set.BurnMax.ToString();

            ckLensUse.Checked = cSetting.Set.LensUse;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSpecSave_Click(object sender, EventArgs e)
        {
            string[] Data = { txMLenS.Text, SSLH.Value, SSRH.Value, txMIN.Text, txMAX.Text };
            SQL.SaveLenS(Data);

            cSetting.Set.BurnMin = txBMin.Text.ToDouble();
            cSetting.Set.BurnMax = txBMax.Text.ToDouble();

            cSetting.Set.LensUse = ckLensUse.Checked;
            cSetting.Save();

            cSetting.Load();
        }

        Stopwatch LVDTWait = new Stopwatch();
        double LHMaster = 0;
        double RHMaster = 0;
        private void btnMStart_Click(object sender, EventArgs e)
        {
            //PLC 마스터측정 시작신호 살리기
            //MAIN.PLC.ManualBitWrite(0, 0, 1, "M212", true);
            double Length = txMLenS.Text.ToDouble();
            double MIN = 0;
            double MAX = 0;
            
            double ScanLenS = 0;

            LVDTWait.Restart();
            while (LVDTWait.ElapsedMilliseconds < 5000)
            {
                Thread.Sleep(1);
                Application.DoEvents();
                this.UI(() => 
                {
                    SSLH.Value = MAIN.LHLen.ToString();
                    SSRH.Value = MAIN.RHLen.ToString();
                });
            }
            LVDTWait.Stop();
            LVDTWait.Stop();
            double LH = LHMaster - MAIN.LHLen;
            double RH = RHMaster - MAIN.RHLen;

            ScanLenS = Length + (LH + RH);
            txScanLenS.Text = ScanLenS.ToString();

            SSLH.Value = MAIN.LHLen.ToString();
            SSRH.Value = MAIN.RHLen.ToString();
            //MAIN.PLC.ManualBitWrite(0, 0, 1, "M212", false);
            //PLC 마스터 측정 종료 신호
        }
    }
}
