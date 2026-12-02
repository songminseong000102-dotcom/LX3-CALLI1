
namespace VisionInspector
{
    partial class fmLenS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gLabel2 = new GLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.SSRH = new DmitryBrant.CustomControls.SevenSegmentArray();
            this.SSLH = new DmitryBrant.CustomControls.SevenSegmentArray();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txMLenS = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txMIN = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txMAX = new System.Windows.Forms.TextBox();
            this.btnMStart = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txScanLenS = new System.Windows.Forms.TextBox();
            this.btnSpecSave = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txBMax = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txBMin = new System.Windows.Forms.TextBox();
            this.ckLensUse = new GCheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // gLabel2
            // 
            this.gLabel2.BeginColor = System.Drawing.Color.DeepSkyBlue;
            this.gLabel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.gLabel2.EndColor = System.Drawing.Color.DodgerBlue;
            this.gLabel2.Font = new System.Drawing.Font("휴먼둥근헤드라인", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gLabel2.ForeColor = System.Drawing.Color.White;
            this.gLabel2.GAngle = 90F;
            this.gLabel2.Location = new System.Drawing.Point(0, 0);
            this.gLabel2.Name = "gLabel2";
            this.gLabel2.Size = new System.Drawing.Size(571, 39);
            this.gLabel2.TabIndex = 2;
            this.gLabel2.Text = "LENGTH SETTING";
            this.gLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button1.Location = new System.Drawing.Point(460, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 34);
            this.button1.TabIndex = 3;
            this.button1.Text = "닫기";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // SSRH
            // 
            this.SSRH.ArrayCount = 5;
            this.SSRH.ColorBackground = System.Drawing.Color.Black;
            this.SSRH.ColorDark = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.SSRH.ColorLight = System.Drawing.Color.Red;
            this.SSRH.DecimalShow = true;
            this.SSRH.ElementPadding = new System.Windows.Forms.Padding(4);
            this.SSRH.ElementWidth = 10;
            this.SSRH.ItalicFactor = 0F;
            this.SSRH.Location = new System.Drawing.Point(284, 53);
            this.SSRH.Name = "SSRH";
            this.SSRH.Size = new System.Drawing.Size(275, 56);
            this.SSRH.TabIndex = 43;
            this.SSRH.TabStop = false;
            this.SSRH.Value = "40.0";
            // 
            // SSLH
            // 
            this.SSLH.ArrayCount = 5;
            this.SSLH.ColorBackground = System.Drawing.Color.Black;
            this.SSLH.ColorDark = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.SSLH.ColorLight = System.Drawing.Color.Red;
            this.SSLH.DecimalShow = true;
            this.SSLH.ElementPadding = new System.Windows.Forms.Padding(4);
            this.SSLH.ElementWidth = 10;
            this.SSLH.ForeColor = System.Drawing.Color.Black;
            this.SSLH.ItalicFactor = 0F;
            this.SSLH.Location = new System.Drawing.Point(6, 53);
            this.SSLH.Name = "SSLH";
            this.SSLH.Size = new System.Drawing.Size(275, 56);
            this.SSLH.TabIndex = 44;
            this.SSLH.TabStop = false;
            this.SSLH.Value = "40.0";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.LightSlateGray;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(284, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(275, 29);
            this.label7.TabIndex = 41;
            this.label7.Text = "RH";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.LightSlateGray;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(6, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(275, 29);
            this.label6.TabIndex = 42;
            this.label6.Text = "LH";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.LightSlateGray;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(5, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(207, 28);
            this.label4.TabIndex = 45;
            this.label4.Text = "마스터 길이";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // txMLenS
            // 
            this.txMLenS.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txMLenS.Location = new System.Drawing.Point(217, 25);
            this.txMLenS.Name = "txMLenS";
            this.txMLenS.Size = new System.Drawing.Size(169, 29);
            this.txMLenS.TabIndex = 46;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.LightSlateGray;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(5, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 28);
            this.label1.TabIndex = 45;
            this.label1.Text = "전장 길이 MIN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // txMIN
            // 
            this.txMIN.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txMIN.Location = new System.Drawing.Point(217, 58);
            this.txMIN.Name = "txMIN";
            this.txMIN.Size = new System.Drawing.Size(169, 29);
            this.txMIN.TabIndex = 46;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.LightSlateGray;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(5, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(207, 28);
            this.label2.TabIndex = 45;
            this.label2.Text = "전장 길이 MAX";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // txMAX
            // 
            this.txMAX.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txMAX.Location = new System.Drawing.Point(217, 91);
            this.txMAX.Name = "txMAX";
            this.txMAX.Size = new System.Drawing.Size(169, 29);
            this.txMAX.TabIndex = 46;
            // 
            // btnMStart
            // 
            this.btnMStart.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMStart.Location = new System.Drawing.Point(7, 154);
            this.btnMStart.Name = "btnMStart";
            this.btnMStart.Size = new System.Drawing.Size(207, 71);
            this.btnMStart.TabIndex = 47;
            this.btnMStart.Text = "전장 길이 \r\n마스터 측정";
            this.btnMStart.UseVisualStyleBackColor = true;
            this.btnMStart.Click += new System.EventHandler(this.btnMStart_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.LightSlateGray;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(7, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(207, 28);
            this.label3.TabIndex = 45;
            this.label3.Text = "마스터 측정 결과";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.label3.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txMAX);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txMIN);
            this.groupBox1.Controls.Add(this.txMLenS);
            this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(3, 101);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(560, 134);
            this.groupBox1.TabIndex = 48;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "전장 길이 스팩 설정";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(386, 100);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(37, 20);
            this.label9.TabIndex = 48;
            this.label9.Text = "mm";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(386, 66);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 20);
            this.label8.TabIndex = 48;
            this.label8.Text = "mm";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(386, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 20);
            this.label5.TabIndex = 48;
            this.label5.Text = "mm";
            // 
            // txScanLenS
            // 
            this.txScanLenS.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txScanLenS.Location = new System.Drawing.Point(220, 117);
            this.txScanLenS.Name = "txScanLenS";
            this.txScanLenS.Size = new System.Drawing.Size(192, 29);
            this.txScanLenS.TabIndex = 46;
            this.txScanLenS.Visible = false;
            // 
            // btnSpecSave
            // 
            this.btnSpecSave.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSpecSave.Location = new System.Drawing.Point(432, 243);
            this.btnSpecSave.Name = "btnSpecSave";
            this.btnSpecSave.Size = new System.Drawing.Size(131, 53);
            this.btnSpecSave.TabIndex = 47;
            this.btnSpecSave.Text = "저장";
            this.btnSpecSave.UseVisualStyleBackColor = true;
            this.btnSpecSave.Click += new System.EventHandler(this.btnSpecSave_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.SSLH);
            this.groupBox2.Controls.Add(this.btnMStart);
            this.groupBox2.Controls.Add(this.SSRH);
            this.groupBox2.Controls.Add(this.txScanLenS);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.Location = new System.Drawing.Point(4, 393);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(564, 234);
            this.groupBox2.TabIndex = 49;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "전장 길이 마스터 측정 && 저장";
            this.groupBox2.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(412, 125);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(40, 21);
            this.label10.TabIndex = 48;
            this.label10.Text = "mm";
            this.label10.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.txBMax);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.txBMin);
            this.groupBox3.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox3.Location = new System.Drawing.Point(4, 562);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(560, 134);
            this.groupBox3.TabIndex = 50;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "통전 스팩 설정";
            this.groupBox3.Visible = false;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.LightSlateGray;
            this.label14.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(5, 62);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(207, 28);
            this.label14.TabIndex = 45;
            this.label14.Text = "통전 MAX";
            this.label14.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // txBMax
            // 
            this.txBMax.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txBMax.Location = new System.Drawing.Point(217, 62);
            this.txBMax.Name = "txBMax";
            this.txBMax.Size = new System.Drawing.Size(169, 29);
            this.txBMax.TabIndex = 46;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.LightSlateGray;
            this.label16.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(5, 29);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(207, 28);
            this.label16.TabIndex = 45;
            this.label16.Text = "통전 MIN";
            this.label16.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // txBMin
            // 
            this.txBMin.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txBMin.Location = new System.Drawing.Point(217, 29);
            this.txBMin.Name = "txBMin";
            this.txBMin.Size = new System.Drawing.Size(169, 29);
            this.txBMin.TabIndex = 46;
            // 
            // ckLensUse
            // 
            this.ckLensUse.Font = new System.Drawing.Font("맑은 고딕", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ckLensUse.Location = new System.Drawing.Point(4, 42);
            this.ckLensUse.Name = "ckLensUse";
            this.ckLensUse.Size = new System.Drawing.Size(337, 53);
            this.ckLensUse.TabIndex = 51;
            this.ckLensUse.Text = "전장 길이 측정 사용";
            this.ckLensUse.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckLensUse.UseVisualStyleBackColor = true;
            // 
            // fmLenS
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(571, 308);
            this.Controls.Add(this.ckLensUse);
            this.Controls.Add(this.btnSpecSave);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.gLabel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fmLenS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fmLenS";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GLabel gLabel2;
        private System.Windows.Forms.Button button1;
        private DmitryBrant.CustomControls.SevenSegmentArray SSRH;
        private DmitryBrant.CustomControls.SevenSegmentArray SSLH;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txMLenS;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txMIN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txMAX;
        private System.Windows.Forms.Button btnMStart;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSpecSave;
        private System.Windows.Forms.TextBox txScanLenS;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txBMax;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txBMin;
        private GCheckBox ckLensUse;
    }
}