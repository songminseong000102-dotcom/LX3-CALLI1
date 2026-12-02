using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;

namespace VisionInspector
{
    using static MAIN;
    public partial class fmMain : Form
    {
        private Thread thMain;
        private bool Running = true;
        private bool Flag = false;
        public double[] Mdatas = new double[2] { 0, 0 };

        public fmMain()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Application.Idle += Application_Idle;
        }

        Stopwatch ScanTime = new Stopwatch();
        private void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;
            cSetting.Load();
            if (cSetting.Set.Scanuse)
            {
                ledScan.On = true;
            }
            else
            {
                ledScan.On = false;
            }
            //TODO : 메인폼 - 로딩 초기화
            if (string.IsNullOrEmpty(cINI.INIREAD("PASS","KEY")))
            {
                cINI.INIWRITE("PASS", "KEY", "");
            }

            if(string.IsNullOrEmpty(cINI.INIREAD("PLTCount","Count")))
            {
                cINI.INIWRITE("PLTCount", "Count", "6");
            }
            else
            {
                PLTCount = cINI.INIREAD("PLTCount", "Count").ToInt();
            }

            pnFrame.Controls.AddRange(new Control[] { fModel, fInspect, fSetting, fInQuiry });
            foreach (var c in pnFrame.Controls)
            {
                Form f = c as Form;
                f.Show();
            }
            fInspect.BringToFront();
            ScanTime.Start();
            Stopwatch AliveCh = new Stopwatch();
            Stopwatch PingTime = new Stopwatch();
            AliveCh.Start();
            PingTime.Start();
            thMain = new Thread(() =>
            {
                //TODO : 메인폼 - MAIN THREAD

                while (Running)
                {
                    Thread.Sleep(10);
                    Application.DoEvents();
#if !TEST
                   if (PLC.M.Count < 1) continue;

                    if (PLCSTS)
                    {
                        lpPLC.On = !lpPLC.On;
                        lpPOC.On = PLC.M[8000];
                    }
                    else
                    {
                        lpPLC.On = false;
                    }

                    Debug.WriteLine($"MAIN Thr ScanTime : {ScanTime.ElapsedMilliseconds}");
                    ScanTime.Restart();
#endif
                }
            });

            thMain.Start();
        }

        private void BtVisionSet_Click(object sender, EventArgs e)
        {
            //TODO : 메인폼 - 세팅 폼 열기 버튼
            
            if (NowForm == CurrentForm.Model) return;
            if (NowForm == CurrentForm.InQuiry) return;
            if (NowForm == CurrentForm.Inspect)
            {
                if (SelectedALC == "") return;
                fmPassword password = new fmPassword();
                var DR = password.ShowDialog();
                if (DR == DialogResult.Cancel) return;
                NowForm = CurrentForm.Setting;
                btVisionSet.Text = "DONE";
                fSetting.BringToFront();
                fSetting.BringFront();
            }
            else
            {
                fSetting.button3.Text = "LIGHT ON";
                NowForm = CurrentForm.Inspect;
                fInspect.BringToFront();
                btVisionSet.Text = "VISION SET";
                //cMKPLC.SetWriteAdd("M0652", 0);
            }
        }

        private void BtExit_Click(object sender, EventArgs e)
        {
            //TODO : 메인폼 - 프로그램 종료 버튼 
            if (NowForm != CurrentForm.Inspect) return;
            Running = false;
            Stopwatch timeout = new Stopwatch();
            timeout.Start();
            while (thMain.IsAlive)
            {
                Application.DoEvents();
                Thread.Sleep(1);
                if (timeout.ElapsedMilliseconds > 2000)
                    break;
            }
            fInspect.SetEnd();
            timeout.Restart();
            while (fInspect.GetEnd())
            {
                Application.DoEvents();
                Thread.Sleep(1);
                if (timeout.ElapsedMilliseconds > 2000)
                    break;
            }
            this.Close();
        }

        private void BtModel_Click(object sender, EventArgs e)
        {
            //TODO : 메인폼 - 모델 폼 열기 버튼
            //if (Current_BulbsSet == null) return;
            
            if (NowForm == CurrentForm.Setting) return;
            if (NowForm == CurrentForm.InQuiry) return;
            if (NowForm == CurrentForm.Inspect)
            {
                fmPassword password = new fmPassword();
                var DR = password.ShowDialog();
                if (DR == DialogResult.Cancel) return;
                NowForm = CurrentForm.Model;
                btModel.Text = "DONE";
                fModel.RefreshModel();
                fModel.BringToFront();
            }
            else
            {

                btModel.Text = "MODEL SET";
                NowForm = CurrentForm.Inspect;
                fInspect.BringToFront();
            }
        }

        private void BtInQuiry_Click(object sender, EventArgs e)
        {
            if (NowForm == CurrentForm.Setting) return;
            if (NowForm == CurrentForm.Model) return;
            if (NowForm == CurrentForm.Inspect)
            {
                NowForm = CurrentForm.InQuiry;
                btInQuiry.Text = "DONE";
                fInQuiry.RefreshInquiry();
                fInQuiry.BringToFront();
            }
            else
            {
                NowForm = CurrentForm.Inspect;
                btInQuiry.Text = "HISTORY";
                fInspect.BringToFront();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                TestGrabEnd("CAM1",ofd.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                TestGrabEnd("CAM2", ofd.FileName);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                TestGrabEnd("CAM3", ofd.FileName);
            }
        }

        private void lpRROK_Click(object sender, EventArgs e)
        {
        }

        private void lpRRNG_Click(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void btnFIle_Click(object sender, EventArgs e)
        {
            OpenFileDialog OF = new OpenFileDialog();
            OF.InitialDirectory = ReImgPath;
            OF.ShowDialog();
        }

        public void ModelChange(string PartNo,string ALC)
        {
            SelectedPartNo = PartNo;
            SelectedALC = ALC;
        }

        private void btnLens_Click(object sender, EventArgs e)
        {
            fmPassword fpS = new fmPassword();
            if (fpS.ShowDialog() != DialogResult.OK) return;
            fmLenS fmL = new fmLenS();
            fmL.Show();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            fmPassword password = new fmPassword();
            var DR = password.ShowDialog();
            if (DR == DialogResult.Cancel) return;
            fmPLTPrint fpp = new fmPLTPrint();
            fpp.PartNo = SelectedPartNo;
            fpp.ALC = SelectedALC;
            fpp.ColorCode = SelectedSpec;
            fpp.Spec = SelectedSpec;
            fpp.Code = SelectedCode;
            fpp.ShowDialog();
        }

        /// <summary>스캔 테스트 화면 열기 (검사 화면에서만, 비밀번호 확인)</summary>
        private void btnScanTest_Click(object sender, EventArgs e)
        {
            if (NowForm != CurrentForm.Inspect) return;
            fmPassword password = new fmPassword();
            if (password.ShowDialog() != DialogResult.OK) return;
            using (fmScanTest fst = new fmScanTest())
            {
                fst.ShowDialog(this);
            }
        }

        private void lbMeter_DoubleClick(object sender, EventArgs e)
        {
            //string S = meter.Read("01");
            //MetaVal = S.ToDouble();
            //this.UI(() =>
            //{
            //    lbMeter.Text = MetaVal.ToString();
            //});
        }

        public  bool Ping()
        {
            Ping pingSender = new Ping();
            try
            {
                PingReply reply = pingSender.Send("10.1.1.201");

                if (reply.Status == IPStatus.Success) //핑이 제대로 들어가고 있을 경우
                {
                    return true;
                }
                else //핑이 제대로 들어가지 않고 있을 경우 
                {
                    return false;
                }
            }catch
            {
                return false;
            }
        }

        private void btnPC_Reset_Click(object sender, EventArgs e)
        {
            cMKPLC.SetWriteAdd("M0658", 1);
        }
        private void ledScan_Click(object sender, EventArgs e)
        {
            fmPassword password = new fmPassword();
            var DR = password.ShowDialog();
            if (DR == DialogResult.Cancel) return;
            if (DR == DialogResult.OK)
            {
                if (cSetting.Set.Scanuse)
                {
                    ledScan.On = false;
                    cSetting.Set.Scanuse = false;
                    fInspect.ScanOk = true;
                }
                else
                {
                    ledScan.On = true;
                    cSetting.Set.Scanuse = true;
                    fInspect.ScanOk = false;
                }
                cSetting.Save();
                cSetting.Load();
                Console.WriteLine($"스캐너 사용 :{fInspect.ScanOk}");
            }
        }

        private void label5_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            fmPassword password = new fmPassword();
            var DR = password.ShowDialog();
            if (DR == DialogResult.Cancel) return;
            fOkm.RefreshData();
            if (fOkm.ShowDialog() == DialogResult.OK)
            {

            }
        }
    }
}
