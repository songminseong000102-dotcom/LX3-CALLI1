using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisionInspector.Properties;

namespace VisionInspector
{
    public partial class fmPLTPrint : Form
    {
        fmInspect fmInspect = new fmInspect();
        public string PartNo { get; set; }
        public string ALC {get;set; }
        public string ColorCode { get; set; }
        public string Spec { get; set; }

        public string Code { get; set; }
        public fmPLTPrint()
        {
            InitializeComponent();
            Application.Idle += Application_Idle;
            pbPage.Paint += PbPage_Paint;
            pbPage.Refresh();
            

            tx_X.Text = cSetting.Set.X;
            tx_Y.Text = cSetting.Set.Y;
            tb_Qty.Text = cSetting.Set.PrintQty;
        }

        private void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;
            txPARTNO.Text = PartNo;
            txALC.Text = ALC;
            txColor.Text = ColorCode;
            txSpec.Text = Spec;
            txCode.Text = Code;
        }

        private void PbPage_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawImage(Resources.스캔_20220509_133310, pbPage.ClientRectangle);

            Font F = new Font("맑은 고딕", 20, FontStyle.Bold);
            Font CF = new Font("맑은 고딕", 60, FontStyle.Bold);
            SolidBrush SB = new SolidBrush(Color.Black);
            SolidBrush SBlue = new SolidBrush(Color.DodgerBlue);

            g.DrawString($"{ColorCode}", CF, SBlue, new Point(210, 90));
            g.DrawString("NE", F, SB, new Point(190, 25));
            g.DrawString($"{ColorCode}", F, SBlue, new Point(530, 25));
            g.DrawString($"{PartNo}", F, SB, new Point(310, 85));
            g.DrawString("SPOILER ASSY - RR", F, SB, new Point(260, 155));
            g.DrawString($"{cINI.INIREAD("PLTCount", "Count")}EA", F, SB, new Point(200, 230));
            g.DrawString($"{ALC}", F, SB, new Point(520, 300));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cSetting.Set.PrintQty = tb_Qty.Text;
            cSetting.Set.X = tx_X.Text;
            cSetting.Set.Y = tx_Y.Text;
            cSetting.Save();
            
            this.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string Serial = $"{txALC.Text}{DateTime.Now.ToString("yyMMdd")}{string.Format("{0:D4}", SQL.GetLotNo())}";
            BPrint.DoManualPrint(txALC.Text, Serial, txPARTNO.Text,txSpec.Text, txCode.Text, Qty: tb_Qty.Text);
            string[] Data = { Serial, txPARTNO.Text, txALC.Text, DateTime.Now.ToString("yyyyMMddHHmmss"), DateTime.Now.ToString("yyyyMMddHHmmss"), "OK", "" };
            SQL.SaveProduct(Data);
        }
    }
}
