namespace VisionInspector
{
    partial class fmInspect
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
            this.lbSts = new System.Windows.Forms.Label();
            this.lbModelNo = new System.Windows.Forms.Label();
            this.lbModel = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.lbSpec = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbPartNo = new System.Windows.Forms.Label();
            this.label61 = new System.Windows.Forms.Label();
            this.lbLotNo = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbALC = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbTotalResult = new System.Windows.Forms.Label();
            this.fpSpread1 = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread1_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.lbLens_MIN = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.lbLens_MAX = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lbLens_Val = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.pn_MAIN = new System.Windows.Forms.FlowLayoutPanel();
            this.Dummy_1 = new System.Windows.Forms.PictureBox();
            this.Dummy_2 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lb_J5 = new System.Windows.Forms.Label();
            this.lb_J4 = new System.Windows.Forms.Label();
            this.lb_J3 = new System.Windows.Forms.Label();
            this.lb_J2 = new System.Windows.Forms.Label();
            this.lb_J1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lb_R5 = new System.Windows.Forms.Label();
            this.lb_Ck5 = new System.Windows.Forms.Label();
            this.lb_R4 = new System.Windows.Forms.Label();
            this.lb_Ck4 = new System.Windows.Forms.Label();
            this.lb_R3 = new System.Windows.Forms.Label();
            this.lb_Ck3 = new System.Windows.Forms.Label();
            this.lb_R2 = new System.Windows.Forms.Label();
            this.lb_Ck2 = new System.Windows.Forms.Label();
            this.lb_R1 = new System.Windows.Forms.Label();
            this.lb_Ck1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ledBulb1 = new Bulb.LedBulb();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1_Sheet1)).BeginInit();
            this.pn_MAIN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dummy_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dummy_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbSts
            // 
            this.lbSts.BackColor = System.Drawing.Color.Black;
            this.lbSts.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lbSts.ForeColor = System.Drawing.Color.White;
            this.lbSts.Location = new System.Drawing.Point(1662, 3);
            this.lbSts.Name = "lbSts";
            this.lbSts.Size = new System.Drawing.Size(257, 44);
            this.lbSts.TabIndex = 35;
            this.lbSts.Text = "READY";
            this.lbSts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbModelNo
            // 
            this.lbModelNo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbModelNo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbModelNo.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lbModelNo.ForeColor = System.Drawing.Color.Black;
            this.lbModelNo.Location = new System.Drawing.Point(296, 2);
            this.lbModelNo.Name = "lbModelNo";
            this.lbModelNo.Size = new System.Drawing.Size(58, 44);
            this.lbModelNo.TabIndex = 5;
            this.lbModelNo.Text = "1";
            this.lbModelNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbModel
            // 
            this.lbModel.BackColor = System.Drawing.Color.Black;
            this.lbModel.Font = new System.Drawing.Font("맑은 고딕", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbModel.ForeColor = System.Drawing.Color.LawnGreen;
            this.lbModel.Location = new System.Drawing.Point(5, 2);
            this.lbModel.Name = "lbModel";
            this.lbModel.Size = new System.Drawing.Size(289, 44);
            this.lbModel.TabIndex = 5;
            this.lbModel.Text = "MODEL SELECT";
            this.lbModel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbModel.Click += new System.EventHandler(this.lbModel_Click);
            this.lbModel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lbModel_MouseDown);
            this.lbModel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.lbModel_MouseUp);
            // 
            // label37
            // 
            this.label37.BackColor = System.Drawing.Color.Black;
            this.label37.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.label37.ForeColor = System.Drawing.Color.White;
            this.label37.Location = new System.Drawing.Point(960, 2);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(56, 44);
            this.label37.TabIndex = 5;
            this.label37.Text = "SPEC";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSpec
            // 
            this.lbSpec.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbSpec.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbSpec.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbSpec.ForeColor = System.Drawing.Color.Black;
            this.lbSpec.Location = new System.Drawing.Point(1021, 2);
            this.lbSpec.Name = "lbSpec";
            this.lbSpec.Size = new System.Drawing.Size(264, 44);
            this.lbSpec.TabIndex = 5;
            this.lbSpec.Text = "ABCD";
            this.lbSpec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(570, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 44);
            this.label1.TabIndex = 5;
            this.label1.Text = "PART NO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbPartNo
            // 
            this.lbPartNo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbPartNo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbPartNo.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lbPartNo.ForeColor = System.Drawing.Color.Blue;
            this.lbPartNo.Location = new System.Drawing.Point(692, 2);
            this.lbPartNo.Name = "lbPartNo";
            this.lbPartNo.Size = new System.Drawing.Size(263, 44);
            this.lbPartNo.TabIndex = 5;
            this.lbPartNo.Text = "ABCD";
            this.lbPartNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label61
            // 
            this.label61.BackColor = System.Drawing.Color.Black;
            this.label61.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.label61.ForeColor = System.Drawing.Color.White;
            this.label61.Location = new System.Drawing.Point(1289, 4);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(119, 44);
            this.label61.TabIndex = 5;
            this.label61.Text = "LOT NUMBER";
            this.label61.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label61.Click += new System.EventHandler(this.label61_Click);
            // 
            // lbLotNo
            // 
            this.lbLotNo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbLotNo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbLotNo.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbLotNo.ForeColor = System.Drawing.Color.Orange;
            this.lbLotNo.Location = new System.Drawing.Point(1411, 3);
            this.lbLotNo.Name = "lbLotNo";
            this.lbLotNo.Size = new System.Drawing.Size(247, 44);
            this.lbLotNo.TabIndex = 5;
            this.lbLotNo.Text = "ABCD3112190001";
            this.lbLotNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Black;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(358, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 44);
            this.label4.TabIndex = 5;
            this.label4.Text = "ALC";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbALC
            // 
            this.lbALC.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbALC.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbALC.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lbALC.ForeColor = System.Drawing.Color.Black;
            this.lbALC.Location = new System.Drawing.Point(413, 2);
            this.lbALC.Name = "lbALC";
            this.lbALC.Size = new System.Drawing.Size(152, 44);
            this.lbALC.TabIndex = 5;
            this.lbALC.Text = "ABC";
            this.lbALC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Navy;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1241, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(678, 35);
            this.label2.TabIndex = 35;
            this.label2.Text = "INSPECT RRSULT REPORT";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbTotalResult
            // 
            this.lbTotalResult.BackColor = System.Drawing.Color.Green;
            this.lbTotalResult.Font = new System.Drawing.Font("맑은 고딕", 80F, System.Drawing.FontStyle.Bold);
            this.lbTotalResult.ForeColor = System.Drawing.Color.White;
            this.lbTotalResult.Location = new System.Drawing.Point(1241, 726);
            this.lbTotalResult.Name = "lbTotalResult";
            this.lbTotalResult.Size = new System.Drawing.Size(678, 137);
            this.lbTotalResult.TabIndex = 35;
            this.lbTotalResult.Text = "OK";
            this.lbTotalResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fpSpread1
            // 
            this.fpSpread1.AccessibleDescription = "";
            this.fpSpread1.Location = new System.Drawing.Point(1241, 170);
            this.fpSpread1.Name = "fpSpread1";
            this.fpSpread1.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread1_Sheet1});
            this.fpSpread1.Size = new System.Drawing.Size(678, 517);
            this.fpSpread1.TabIndex = 36;
            this.fpSpread1.CellDoubleClick += new FarPoint.Win.Spread.CellClickEventHandler(this.fpSpread1_CellDoubleClick);
            // 
            // fpSpread1_Sheet1
            // 
            this.fpSpread1_Sheet1.Reset();
            this.fpSpread1_Sheet1.SheetName = "Sheet1";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("맑은 고딕", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button1.Location = new System.Drawing.Point(1306, 742);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(144, 49);
            this.button1.TabIndex = 37;
            this.button1.Text = "START";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox1.Location = new System.Drawing.Point(1452, 742);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(129, 39);
            this.textBox1.TabIndex = 39;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox1.Visible = false;
            this.textBox1.WordWrap = false;
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.LightSlateGray;
            this.label18.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label18.ForeColor = System.Drawing.Color.White;
            this.label18.Location = new System.Drawing.Point(1241, 86);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(83, 44);
            this.label18.TabIndex = 40;
            this.label18.Text = "MIN";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbLens_MIN
            // 
            this.lbLens_MIN.BackColor = System.Drawing.Color.White;
            this.lbLens_MIN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbLens_MIN.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbLens_MIN.ForeColor = System.Drawing.Color.Black;
            this.lbLens_MIN.Location = new System.Drawing.Point(1327, 85);
            this.lbLens_MIN.Name = "lbLens_MIN";
            this.lbLens_MIN.Size = new System.Drawing.Size(138, 45);
            this.lbLens_MIN.TabIndex = 40;
            this.lbLens_MIN.Text = "0";
            this.lbLens_MIN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbLens_MIN.Click += new System.EventHandler(this.lbLens_MIN_Click);
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.LightSlateGray;
            this.label20.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label20.ForeColor = System.Drawing.Color.White;
            this.label20.Location = new System.Drawing.Point(1696, 86);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(83, 44);
            this.label20.TabIndex = 40;
            this.label20.Text = "MAX";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbLens_MAX
            // 
            this.lbLens_MAX.BackColor = System.Drawing.Color.White;
            this.lbLens_MAX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbLens_MAX.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbLens_MAX.ForeColor = System.Drawing.Color.Black;
            this.lbLens_MAX.Location = new System.Drawing.Point(1780, 85);
            this.lbLens_MAX.Name = "lbLens_MAX";
            this.lbLens_MAX.Size = new System.Drawing.Size(138, 45);
            this.lbLens_MAX.TabIndex = 40;
            this.lbLens_MAX.Text = "0";
            this.lbLens_MAX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.LightSlateGray;
            this.label22.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label22.ForeColor = System.Drawing.Color.White;
            this.label22.Location = new System.Drawing.Point(1469, 86);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(83, 44);
            this.label22.TabIndex = 40;
            this.label22.Text = "VALUE";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbLens_Val
            // 
            this.lbLens_Val.BackColor = System.Drawing.Color.White;
            this.lbLens_Val.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbLens_Val.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbLens_Val.ForeColor = System.Drawing.Color.Black;
            this.lbLens_Val.Location = new System.Drawing.Point(1554, 85);
            this.lbLens_Val.Name = "lbLens_Val";
            this.lbLens_Val.Size = new System.Drawing.Size(138, 45);
            this.lbLens_Val.TabIndex = 40;
            this.lbLens_Val.Text = "0";
            this.lbLens_Val.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Navy;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(1241, 690);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(678, 33);
            this.label9.TabIndex = 35;
            this.label9.Text = "Total Result";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Navy;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(1241, 51);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(678, 33);
            this.label13.TabIndex = 35;
            this.label13.Text = "LENGTH Inspect Result";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pn_MAIN
            // 
            this.pn_MAIN.AutoScroll = true;
            this.pn_MAIN.BackColor = System.Drawing.Color.Black;
            this.pn_MAIN.Controls.Add(this.Dummy_1);
            this.pn_MAIN.Controls.Add(this.Dummy_2);
            this.pn_MAIN.Location = new System.Drawing.Point(6, 49);
            this.pn_MAIN.Name = "pn_MAIN";
            this.pn_MAIN.Size = new System.Drawing.Size(1232, 956);
            this.pn_MAIN.TabIndex = 41;
            this.pn_MAIN.Paint += new System.Windows.Forms.PaintEventHandler(this.pn_MAIN_Paint);
            // 
            // Dummy_1
            // 
            this.Dummy_1.BackColor = System.Drawing.Color.White;
            this.Dummy_1.Location = new System.Drawing.Point(2, 2);
            this.Dummy_1.Margin = new System.Windows.Forms.Padding(2);
            this.Dummy_1.Name = "Dummy_1";
            this.Dummy_1.Size = new System.Drawing.Size(610, 474);
            this.Dummy_1.TabIndex = 0;
            this.Dummy_1.TabStop = false;
            this.Dummy_1.Visible = false;
            // 
            // Dummy_2
            // 
            this.Dummy_2.BackColor = System.Drawing.Color.White;
            this.Dummy_2.Location = new System.Drawing.Point(616, 2);
            this.Dummy_2.Margin = new System.Windows.Forms.Padding(2);
            this.Dummy_2.Name = "Dummy_2";
            this.Dummy_2.Size = new System.Drawing.Size(610, 472);
            this.Dummy_2.TabIndex = 0;
            this.Dummy_2.TabStop = false;
            this.Dummy_2.Visible = false;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Navy;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(1241, 419);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(678, 33);
            this.label3.TabIndex = 35;
            this.label3.Text = "Barcode";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_J5
            // 
            this.lb_J5.BackColor = System.Drawing.Color.White;
            this.lb_J5.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_J5.ForeColor = System.Drawing.Color.Black;
            this.lb_J5.Location = new System.Drawing.Point(1827, 651);
            this.lb_J5.Name = "lb_J5";
            this.lb_J5.Size = new System.Drawing.Size(92, 36);
            this.lb_J5.TabIndex = 79;
            this.lb_J5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_J4
            // 
            this.lb_J4.BackColor = System.Drawing.Color.White;
            this.lb_J4.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_J4.ForeColor = System.Drawing.Color.Black;
            this.lb_J4.Location = new System.Drawing.Point(1827, 612);
            this.lb_J4.Name = "lb_J4";
            this.lb_J4.Size = new System.Drawing.Size(92, 36);
            this.lb_J4.TabIndex = 78;
            this.lb_J4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_J3
            // 
            this.lb_J3.BackColor = System.Drawing.Color.White;
            this.lb_J3.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_J3.ForeColor = System.Drawing.Color.Black;
            this.lb_J3.Location = new System.Drawing.Point(1827, 573);
            this.lb_J3.Name = "lb_J3";
            this.lb_J3.Size = new System.Drawing.Size(92, 36);
            this.lb_J3.TabIndex = 77;
            this.lb_J3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_J2
            // 
            this.lb_J2.BackColor = System.Drawing.Color.White;
            this.lb_J2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_J2.ForeColor = System.Drawing.Color.Black;
            this.lb_J2.Location = new System.Drawing.Point(1827, 534);
            this.lb_J2.Name = "lb_J2";
            this.lb_J2.Size = new System.Drawing.Size(92, 36);
            this.lb_J2.TabIndex = 76;
            this.lb_J2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_J1
            // 
            this.lb_J1.BackColor = System.Drawing.Color.White;
            this.lb_J1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_J1.ForeColor = System.Drawing.Color.Black;
            this.lb_J1.Location = new System.Drawing.Point(1827, 495);
            this.lb_J1.Name = "lb_J1";
            this.lb_J1.Size = new System.Drawing.Size(92, 36);
            this.lb_J1.TabIndex = 75;
            this.lb_J1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.LightSlateGray;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(1827, 456);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 36);
            this.label8.TabIndex = 74;
            this.label8.Text = "결과";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_R5
            // 
            this.lb_R5.BackColor = System.Drawing.Color.White;
            this.lb_R5.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_R5.ForeColor = System.Drawing.Color.Black;
            this.lb_R5.Location = new System.Drawing.Point(1418, 651);
            this.lb_R5.Name = "lb_R5";
            this.lb_R5.Size = new System.Drawing.Size(404, 36);
            this.lb_R5.TabIndex = 73;
            this.lb_R5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Ck5
            // 
            this.lb_Ck5.BackColor = System.Drawing.Color.White;
            this.lb_Ck5.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Ck5.ForeColor = System.Drawing.Color.Black;
            this.lb_Ck5.Location = new System.Drawing.Point(1241, 651);
            this.lb_Ck5.Name = "lb_Ck5";
            this.lb_Ck5.Size = new System.Drawing.Size(173, 36);
            this.lb_Ck5.TabIndex = 72;
            this.lb_Ck5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_R4
            // 
            this.lb_R4.BackColor = System.Drawing.Color.White;
            this.lb_R4.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_R4.ForeColor = System.Drawing.Color.Black;
            this.lb_R4.Location = new System.Drawing.Point(1418, 612);
            this.lb_R4.Name = "lb_R4";
            this.lb_R4.Size = new System.Drawing.Size(404, 36);
            this.lb_R4.TabIndex = 71;
            this.lb_R4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Ck4
            // 
            this.lb_Ck4.BackColor = System.Drawing.Color.White;
            this.lb_Ck4.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Ck4.ForeColor = System.Drawing.Color.Black;
            this.lb_Ck4.Location = new System.Drawing.Point(1241, 612);
            this.lb_Ck4.Name = "lb_Ck4";
            this.lb_Ck4.Size = new System.Drawing.Size(173, 36);
            this.lb_Ck4.TabIndex = 70;
            this.lb_Ck4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_R3
            // 
            this.lb_R3.BackColor = System.Drawing.Color.White;
            this.lb_R3.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_R3.ForeColor = System.Drawing.Color.Black;
            this.lb_R3.Location = new System.Drawing.Point(1418, 573);
            this.lb_R3.Name = "lb_R3";
            this.lb_R3.Size = new System.Drawing.Size(404, 36);
            this.lb_R3.TabIndex = 69;
            this.lb_R3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Ck3
            // 
            this.lb_Ck3.BackColor = System.Drawing.Color.White;
            this.lb_Ck3.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Ck3.ForeColor = System.Drawing.Color.Black;
            this.lb_Ck3.Location = new System.Drawing.Point(1241, 573);
            this.lb_Ck3.Name = "lb_Ck3";
            this.lb_Ck3.Size = new System.Drawing.Size(173, 36);
            this.lb_Ck3.TabIndex = 68;
            this.lb_Ck3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_R2
            // 
            this.lb_R2.BackColor = System.Drawing.Color.White;
            this.lb_R2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_R2.ForeColor = System.Drawing.Color.Black;
            this.lb_R2.Location = new System.Drawing.Point(1418, 534);
            this.lb_R2.Name = "lb_R2";
            this.lb_R2.Size = new System.Drawing.Size(404, 36);
            this.lb_R2.TabIndex = 67;
            this.lb_R2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Ck2
            // 
            this.lb_Ck2.BackColor = System.Drawing.Color.White;
            this.lb_Ck2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Ck2.ForeColor = System.Drawing.Color.Black;
            this.lb_Ck2.Location = new System.Drawing.Point(1241, 534);
            this.lb_Ck2.Name = "lb_Ck2";
            this.lb_Ck2.Size = new System.Drawing.Size(173, 36);
            this.lb_Ck2.TabIndex = 66;
            this.lb_Ck2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_R1
            // 
            this.lb_R1.BackColor = System.Drawing.Color.White;
            this.lb_R1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_R1.ForeColor = System.Drawing.Color.Black;
            this.lb_R1.Location = new System.Drawing.Point(1418, 495);
            this.lb_R1.Name = "lb_R1";
            this.lb_R1.Size = new System.Drawing.Size(404, 36);
            this.lb_R1.TabIndex = 65;
            this.lb_R1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lb_Ck1
            // 
            this.lb_Ck1.BackColor = System.Drawing.Color.White;
            this.lb_Ck1.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lb_Ck1.ForeColor = System.Drawing.Color.Black;
            this.lb_Ck1.Location = new System.Drawing.Point(1241, 495);
            this.lb_Ck1.Name = "lb_Ck1";
            this.lb_Ck1.Size = new System.Drawing.Size(173, 36);
            this.lb_Ck1.TabIndex = 64;
            this.lb_Ck1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.LightSlateGray;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(1418, 456);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(404, 36);
            this.label7.TabIndex = 63;
            this.label7.Text = "읽은 바코드";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.LightSlateGray;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(1241, 456);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(173, 36);
            this.label6.TabIndex = 80;
            this.label6.Text = "항목";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Navy;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(1242, 864);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(678, 33);
            this.label5.TabIndex = 35;
            this.label5.Text = "Color Image";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(1244, 900);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(676, 105);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 81;
            this.pictureBox1.TabStop = false;
            // 
            // ledBulb1
            // 
            this.ledBulb1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.ledBulb1.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ledBulb1.Location = new System.Drawing.Point(375, 23);
            this.ledBulb1.Name = "ledBulb1";
            this.ledBulb1.On = true;
            this.ledBulb1.Size = new System.Drawing.Size(75, 23);
            this.ledBulb1.TabIndex = 82;
            this.ledBulb1.Text = "ledBulb1";
            // 
            // fmInspect
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1923, 1008);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.fpSpread1);
            this.Controls.Add(this.lb_J5);
            this.Controls.Add(this.lb_J4);
            this.Controls.Add(this.lb_J3);
            this.Controls.Add(this.lb_J2);
            this.Controls.Add(this.lb_J1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lb_R5);
            this.Controls.Add(this.lb_Ck5);
            this.Controls.Add(this.lb_R4);
            this.Controls.Add(this.lb_Ck4);
            this.Controls.Add(this.lb_R3);
            this.Controls.Add(this.lb_Ck3);
            this.Controls.Add(this.lb_R2);
            this.Controls.Add(this.lb_Ck2);
            this.Controls.Add(this.lb_R1);
            this.Controls.Add(this.lb_Ck1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.pn_MAIN);
            this.Controls.Add(this.lbLens_MAX);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.lbLens_Val);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.lbLens_MIN);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbSts);
            this.Controls.Add(this.lbLotNo);
            this.Controls.Add(this.lbPartNo);
            this.Controls.Add(this.lbSpec);
            this.Controls.Add(this.lbALC);
            this.Controls.Add(this.lbModelNo);
            this.Controls.Add(this.label61);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label37);
            this.Controls.Add(this.lbModel);
            this.Controls.Add(this.lbTotalResult);
            this.Controls.Add(this.ledBulb1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fmInspect";
            this.Text = "fmInspect";
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1_Sheet1)).EndInit();
            this.pn_MAIN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Dummy_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dummy_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbSts;
        private System.Windows.Forms.Label lbModelNo;
        private System.Windows.Forms.Label lbModel;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label lbSpec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbPartNo;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.Label lbLotNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbALC;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbTotalResult;
        private FarPoint.Win.Spread.FpSpread fpSpread1;
        private FarPoint.Win.Spread.SheetView fpSpread1_Sheet1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lbLens_MIN;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label lbLens_MAX;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label lbLens_Val;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.FlowLayoutPanel pn_MAIN;
        private System.Windows.Forms.PictureBox Dummy_1;
        private System.Windows.Forms.PictureBox Dummy_2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lb_J5;
        private System.Windows.Forms.Label lb_J4;
        private System.Windows.Forms.Label lb_J3;
        private System.Windows.Forms.Label lb_J2;
        private System.Windows.Forms.Label lb_J1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lb_R5;
        private System.Windows.Forms.Label lb_Ck5;
        private System.Windows.Forms.Label lb_R4;
        private System.Windows.Forms.Label lb_Ck4;
        private System.Windows.Forms.Label lb_R3;
        private System.Windows.Forms.Label lb_Ck3;
        private System.Windows.Forms.Label lb_R2;
        private System.Windows.Forms.Label lb_Ck2;
        private System.Windows.Forms.Label lb_R1;
        private System.Windows.Forms.Label lb_Ck1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Bulb.LedBulb ledBulb1;
    }
}