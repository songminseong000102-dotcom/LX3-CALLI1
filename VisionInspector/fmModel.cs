using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;

namespace VisionInspector
{
    using static MAIN;
    public partial class fmModel : Form
    {
        string SelPartNo = string.Empty;
        string SelParts = string.Empty;
        public fmModel()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Application.Idle += Application_Idle;
        }

        private void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;
            fpreadSet();
            fpreadSet2();
            fpreadSet3();
        }

        public void RefreshModel()
        {
            
        }
       
        private void BtCopy_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        public void fpreadSet()
        {
            fpSpread1.SuspendLayout();
            fpSpread1.fpSpreadSet(6, new string[] {"MODEL NO", "Part No", "ALC", "Part Name","TYPE","IMAGE"});
            fpSpread1.ActiveSheet.RowHeaderVisible = false;
            DataTable DT = SQL.GetAllModel(true);
            fpSpread1.DataSource = DT;
            fpSpread1.GetPreferredWidth1(5, 25, 120);
            fpSpread1.ResumeLayout();
        }

        public void fpreadSet2(string SelPartNo = null)
        {
            fpSpread2.SuspendLayout();
            fpSpread2.fpSpreadSet(1, new string[] { "Name" });
            fpSpread2.ActiveSheet.RowHeaderVisible = false;
            if (SelPartNo == "")
            {
                fpSpread2.DataSource = null;
            }
            else
            {
                DataTable DT = SQL.GETPeset(SelPartNo);
                fpSpread2.DataSource = DT;
            }
            fpSpread2.GetPreferredWidth1(1, 25, 120);
            fpSpread2.ResumeLayout();
        }

        public void fpreadSet3(string SelPartNo = null)
        {
            fpSpread3.SuspendLayout();
            fpSpread3.fpSpreadSet(2, new string[] { "Name", "Barcode" });
            fpSpread3.ActiveSheet.RowHeaderVisible = false;
            DataTable DT = SQL.GETALLPreset();
            fpSpread3.DataSource = DT;
            fpSpread3.GetPreferredWidth1(2, 25, 120);
            fpSpread3.ResumeLayout();

        }

        private void fpSpread1_SelectionChanged(object sender, FarPoint.Win.Spread.SelectionChangedEventArgs e)
        {
            if (fpSpread1.ActiveSheet.Rows.Count < 1) return;
            SelPartNo = fpSpread1_Sheet1.Cells[e.Range.Row, 1].Text;
            fpreadSet2(SelPartNo);

            tbModelNo.Text = fpSpread1_Sheet1.GetText(e.Range.Row, 0);
            tbALC.Text = fpSpread1_Sheet1.GetText(e.Range.Row, 2);
            tbPartNo.Text = SelPartNo;
            tbPartName.Text = fpSpread1_Sheet1.GetText(e.Range.Row, 3);
            tbType.Text = fpSpread1_Sheet1.Cells[e.Range.Row, 4].Text;
            txImageSelect.Text = fpSpread1_Sheet1.Cells[e.Range.Row, 5].Text;
            if (fpSpread1_Sheet1.Cells[e.Range.Row, 5].Text != "")
            {
                pictureBox1.Image = Image.FromFile(fpSpread1_Sheet1.Cells[e.Range.Row, 5].Text);
            }
            else
            {
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image = null;
                }
            }
        }

        List<int> NoList = new List<int>();
        private void BtADD_Click(object sender, EventArgs e)
        {
            if (tbPartNo.Text == "") return;
            int ModelNo = 0;
            NoList.Clear();
            for (int i = 0; i < fpSpread1_Sheet1.Rows.Count; i++)
            {
                int idx = fpSpread1_Sheet1.GetText(i, 0).ToInt();
                if (idx != i + 1 && ModelNo == 0)
                {
                    ModelNo = i + 1;
                }
                NoList.Add(idx);
            }

            if(ModelNo == 0 && NoList.Count > 0)
            {
                ModelNo = NoList.Last() + 1;
            }
            else if(ModelNo == 0 && NoList.Count < 1)
            {
                ModelNo = 1;
            }

            string[] Data = { "INSERT", ModelNo.ToString(), tbPartNo.Text, tbPartName.Text, tbALC.Text,tbType.Text,txImageSelect.Text};
                          //"@Process","@ModelNo", "@PartNo", "@PartName", "@ALC", "@Position"
            SQL.SETModel(Data);
            fpreadSet();
        }

        private void BtUP_Click(object sender, EventArgs e)
        {
            if (tbPartNo.Text == "") return;
            string[] Data = { "UPDATE", tbModelNo.Text, tbPartNo.Text, tbPartName.Text, tbALC.Text, tbType.Text, txImageSelect.Text };
            //"@Process","@ModelNo", "@PartNo", "@PartName", "@ALC", "@Position"
            SQL.SETModel(Data);
            fpreadSet();
        }

        private void BtDEL_Click(object sender, EventArgs e)
        {
            if (tbPartNo.Text == "") return;
            string[] Data = { "DELETE", tbModelNo.Text, tbPartNo.Text, tbPartName.Text, tbALC.Text, tbType.Text , txImageSelect.Text };
            //"@Process","@ModelNo", "@PartNo", "@PartName", "@ALC", "@Position"
            SQL.SETModel(Data);
            fpreadSet();
        }

        private void bnPartsADD_Click(object sender, EventArgs e)
        {
            if (tbPresetName.Text == "") return;
            string[] Data = { "INSERT", tbPresetName.Text, txBarcode.Text };
                            //"@stats", "@pPartNo",    "@pPartsName", "@pPartNo"
            SQL.SETParts(Data);
            fpreadSet3();
        }

        private void btnPartsDEL_Click(object sender, EventArgs e)
        {
            if (tbPresetName.Text == "") return;
            string[] Data = { "DELETE", tbPresetName.Text, txBarcode.Text };
            //@Process,       @pPartNo,     @pPartName, @pALC, @pBarcode
            SQL.SETParts(Data);
            fpreadSet3();
        }

        private void btnProcADD_Click(object sender, EventArgs e)
        {
            if (SelParts == "") return;
            for (int i = 0; i < fpSpread1_Sheet1.Rows.Count; i++)
            {
                if (fpSpread1_Sheet1.IsSelected(i, 1))
                {
                    string P = fpSpread1_Sheet1.GetText(i, 1);
                    string A = fpSpread1_Sheet1.GetText(i, 2);
                    string[] Data = { "INSERT", P, A, SelParts };
                    // "@stats", "@PartNo", "@ALC", "@pPartNo"
                    SQL.SETProcParts(Data);
                }
            }
           
            fpreadSet2(SelPartNo);
            //@Process, @PartNo, @ALC, @pPartNo, @pALC, @ProcNo
        }

        private void btnProcDEL_Click(object sender, EventArgs e)
        {
            if (SelParts == "") return;
            for (int i = 0; i < fpSpread1_Sheet1.Rows.Count; i++)
            {
                if (fpSpread1_Sheet1.IsSelected(i, 1))
                {
                    string P = fpSpread1_Sheet1.GetText(i, 1);
                    string A = fpSpread1_Sheet1.GetText(i, 2);
                    string[] Data = { "DELETE", P, A, SelParts };
                    SQL.SETProcParts(Data);
                }
            }
            
            fpreadSet2(SelPartNo);
        }

        private void fpSpread3_SelectionChanged(object sender, FarPoint.Win.Spread.SelectionChangedEventArgs e)
        {
            SelParts = fpSpread3.ActiveSheet.GetText(e.Range.Row, 0);
            tbPresetName.Text = SelParts;
            txBarcode.Text = fpSpread3.ActiveSheet.GetText(e.Range.Row, 1);
        }

        private void fpSpread2_SelectionChanged(object sender, FarPoint.Win.Spread.SelectionChangedEventArgs e)
        {
            SelParts = fpSpread2.ActiveSheet.GetText(e.Range.Row, 0);
        }

        private void btnAddModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog OF = new OpenFileDialog();
            if (OF.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamReader sr = new StreamReader(OF.FileName))
                    {
                        int idx = 0;
                        while (sr.Peek() > 0)
                        {
                            string str = sr.ReadLine();
                            if (idx < 1)
                            {
                                idx++;
                                continue;
                            }
                            List<string> L_str = str.Split(',').ToList();
                            if (L_str.Count() > 1)
                            {
                                //SQL.SetModel("U", tb_Carcode.Text, L_str[0], L_str[2], L_str[1], "", "", L_str[3], "");
                                string[] Data = { "INSERT", L_str[0], L_str[1], L_str[3], L_str[2], L_str[4] };
                                //"@Process","@ModelNo", "@PartNo", "@PartName", "@ALC", "@Position"
                                SQL.SETModel(Data);
                                idx++;
                                Stopwatch sw = new Stopwatch();
                                sw.Start();
                                while (sw.ElapsedMilliseconds > 500)
                                {
                                    Thread.Sleep(10);
                                    Application.DoEvents();
                                }
                            }
                            else
                            {
                                continue;
                            }
                        }
                        fpreadSet();
                    }
                }
                catch (Exception se)
                {
                    MessageBox.Show(se.Message);
                }
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (tbPartNo.Text == "") return;
            SQL.SetChange_ALC(tbPartNo.Text, tbALC.Text, txChange_ALC.Text);
            fpreadSet();
        }

        private void btImage_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                txImageSelect.Text = ofd.FileName;
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }
    }
}
