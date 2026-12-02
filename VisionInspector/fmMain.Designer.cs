namespace VisionInspector
{
    partial class fmMain
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnFrame = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btExit = new System.Windows.Forms.Button();
            this.btVisionSet = new System.Windows.Forms.Button();
            this.btnPC_Reset = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnScanTest = new System.Windows.Forms.Button();
            this.btInQuiry = new System.Windows.Forms.Button();
            this.btnLens = new System.Windows.Forms.Button();
            this.btModel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.gPanel1 = new GPanel();
            this.lpVisionNG = new Bulb.LedBulb();
            this.lpReadNG = new Bulb.LedBulb();
            this.lpReadOK = new Bulb.LedBulb();
            this.lpVisionOK = new Bulb.LedBulb();
            this.lpBarPass = new Bulb.LedBulb();
            this.lpVisionStart = new Bulb.LedBulb();
            this.ledScan = new Bulb.LedBulb();
            this.lpPOC = new Bulb.LedBulb();
            this.label8 = new System.Windows.Forms.Label();
            this.lbMeter = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lpPLC = new Bulb.LedBulb();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.gPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnFrame
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.pnFrame, 3);
            this.pnFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnFrame.Location = new System.Drawing.Point(1, 51);
            this.pnFrame.Margin = new System.Windows.Forms.Padding(1);
            this.pnFrame.Name = "pnFrame";
            this.pnFrame.Size = new System.Drawing.Size(1918, 1008);
            this.pnFrame.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.SteelBlue;
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.Location = new System.Drawing.Point(248, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(270, 39);
            this.label5.TabIndex = 2;
            this.label5.Text = "VISION INSPECTOR";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.label5_MouseDoubleClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.SetColumnSpan(this.panel2, 3);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.btExit);
            this.panel2.Controls.Add(this.btVisionSet);
            this.panel2.Controls.Add(this.btnPC_Reset);
            this.panel2.Controls.Add(this.btnPrint);
            this.panel2.Controls.Add(this.btnScanTest);
            this.panel2.Controls.Add(this.btInQuiry);
            this.panel2.Controls.Add(this.btnLens);
            this.panel2.Controls.Add(this.btModel);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(1, 1);
            this.panel2.Margin = new System.Windows.Forms.Padding(1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1918, 48);
            this.panel2.TabIndex = 1;
            // 
            // btExit
            // 
            this.btExit.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btExit.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btExit.Image = global::VisionInspector.Properties.Resources._1472652665_exit;
            this.btExit.Location = new System.Drawing.Point(1792, 2);
            this.btExit.Name = "btExit";
            this.btExit.Size = new System.Drawing.Size(122, 45);
            this.btExit.TabIndex = 0;
            this.btExit.Text = "EXIT";
            this.btExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btExit.UseVisualStyleBackColor = true;
            this.btExit.Click += new System.EventHandler(this.BtExit_Click);
            // 
            // btVisionSet
            // 
            this.btVisionSet.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btVisionSet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btVisionSet.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btVisionSet.Image = global::VisionInspector.Properties.Resources.setting01_32;
            this.btVisionSet.Location = new System.Drawing.Point(1661, 2);
            this.btVisionSet.Name = "btVisionSet";
            this.btVisionSet.Size = new System.Drawing.Size(131, 45);
            this.btVisionSet.TabIndex = 0;
            this.btVisionSet.Text = "VISION SET";
            this.btVisionSet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btVisionSet.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btVisionSet.UseVisualStyleBackColor = true;
            this.btVisionSet.Click += new System.EventHandler(this.BtVisionSet_Click);
            // 
            // btnPC_Reset
            // 
            this.btnPC_Reset.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnPC_Reset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnPC_Reset.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnPC_Reset.Image = global::VisionInspector.Properties.Resources.refresh_32;
            this.btnPC_Reset.Location = new System.Drawing.Point(801, 6);
            this.btnPC_Reset.Name = "btnPC_Reset";
            this.btnPC_Reset.Size = new System.Drawing.Size(155, 39);
            this.btnPC_Reset.TabIndex = 0;
            this.btnPC_Reset.Text = "GAT PC RESET";
            this.btnPC_Reset.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPC_Reset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPC_Reset.UseVisualStyleBackColor = true;
            this.btnPC_Reset.Visible = false;
            this.btnPC_Reset.Click += new System.EventHandler(this.btnPC_Reset_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnPrint.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnPrint.Image = global::VisionInspector.Properties.Resources.iconfinder_binary_1574;
            this.btnPrint.Location = new System.Drawing.Point(1135, 2);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(130, 45);
            this.btnPrint.TabIndex = 0;
            this.btnPrint.Text = "MANUAL\r\nPRINT";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnScanTest
            // 
            this.btnScanTest.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnScanTest.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnScanTest.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnScanTest.Image = global::VisionInspector.Properties.Resources.Tests32;
            this.btnScanTest.Location = new System.Drawing.Point(1004, 2);
            this.btnScanTest.Name = "btnScanTest";
            this.btnScanTest.Size = new System.Drawing.Size(130, 45);
            this.btnScanTest.TabIndex = 0;
            this.btnScanTest.Text = "SCAN\r\nTEST";
            this.btnScanTest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnScanTest.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnScanTest.UseVisualStyleBackColor = true;
            this.btnScanTest.Visible = false;
            this.btnScanTest.Click += new System.EventHandler(this.btnScanTest_Click);
            // 
            // btInQuiry
            // 
            this.btInQuiry.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btInQuiry.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btInQuiry.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btInQuiry.Image = global::VisionInspector.Properties.Resources.zoom_in_32;
            this.btInQuiry.Location = new System.Drawing.Point(1266, 2);
            this.btInQuiry.Name = "btInQuiry";
            this.btInQuiry.Size = new System.Drawing.Size(122, 45);
            this.btInQuiry.TabIndex = 0;
            this.btInQuiry.Text = "HISTORY";
            this.btInQuiry.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btInQuiry.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btInQuiry.UseVisualStyleBackColor = true;
            this.btInQuiry.Click += new System.EventHandler(this.BtInQuiry_Click);
            // 
            // btnLens
            // 
            this.btnLens.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnLens.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnLens.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnLens.Image = global::VisionInspector.Properties.Resources.iconfinder_ic_open_with_48px_3669313;
            this.btnLens.Location = new System.Drawing.Point(1521, 2);
            this.btnLens.Name = "btnLens";
            this.btnLens.Size = new System.Drawing.Size(139, 45);
            this.btnLens.TabIndex = 0;
            this.btnLens.Text = "LENGTH SET";
            this.btnLens.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLens.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLens.UseVisualStyleBackColor = true;
            this.btnLens.Click += new System.EventHandler(this.btnLens_Click);
            // 
            // btModel
            // 
            this.btModel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btModel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btModel.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btModel.Image = global::VisionInspector.Properties.Resources.color_32;
            this.btModel.Location = new System.Drawing.Point(1390, 2);
            this.btModel.Name = "btModel";
            this.btModel.Size = new System.Drawing.Size(130, 45);
            this.btModel.TabIndex = 0;
            this.btModel.Text = "MODEL SET";
            this.btModel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btModel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btModel.UseVisualStyleBackColor = true;
            this.btModel.Click += new System.EventHandler(this.BtModel_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1119F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.gPanel1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.pnFrame, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1920, 1080);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // gPanel1
            // 
            this.gPanel1.AllowDrop = true;
            this.gPanel1.BeginColor = System.Drawing.Color.White;
            this.gPanel1.Border3DStyle = System.Windows.Forms.Border3DStyle.Flat;
            this.gPanel1.BorderLineStyle = System.Windows.Forms.ButtonBorderStyle.None;
            this.gPanel1.BorderLineWidth = 0;
            this.tableLayoutPanel1.SetColumnSpan(this.gPanel1, 3);
            this.gPanel1.Controls.Add(this.lpVisionNG);
            this.gPanel1.Controls.Add(this.lpReadNG);
            this.gPanel1.Controls.Add(this.lpReadOK);
            this.gPanel1.Controls.Add(this.lpVisionOK);
            this.gPanel1.Controls.Add(this.lpBarPass);
            this.gPanel1.Controls.Add(this.lpVisionStart);
            this.gPanel1.Controls.Add(this.ledScan);
            this.gPanel1.Controls.Add(this.lpPOC);
            this.gPanel1.Controls.Add(this.label8);
            this.gPanel1.Controls.Add(this.lbMeter);
            this.gPanel1.Controls.Add(this.label7);
            this.gPanel1.Controls.Add(this.label9);
            this.gPanel1.Controls.Add(this.label6);
            this.gPanel1.Controls.Add(this.label2);
            this.gPanel1.Controls.Add(this.label3);
            this.gPanel1.Controls.Add(this.label1);
            this.gPanel1.Controls.Add(this.label4);
            this.gPanel1.Controls.Add(this.lpPLC);
            this.gPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanel1.EndColor = System.Drawing.Color.White;
            this.gPanel1.GAngle = 90F;
            this.gPanel1.LineAlign = System.Drawing.StringAlignment.Near;
            this.gPanel1.Location = new System.Drawing.Point(0, 1060);
            this.gPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.gPanel1.MoveSpeed = 1000;
            this.gPanel1.Name = "gPanel1";
            this.gPanel1.Size = new System.Drawing.Size(1920, 20);
            this.gPanel1.StringAlign = System.Drawing.StringAlignment.Near;
            this.gPanel1.TabIndex = 3;
            // 
            // lpVisionNG
            // 
            this.lpVisionNG.Color = System.Drawing.Color.Blue;
            this.lpVisionNG.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(150)))));
            this.lpVisionNG.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpVisionNG.Location = new System.Drawing.Point(1258, 2);
            this.lpVisionNG.Name = "lpVisionNG";
            this.lpVisionNG.On = true;
            this.lpVisionNG.Size = new System.Drawing.Size(16, 16);
            this.lpVisionNG.TabIndex = 0;
            this.lpVisionNG.Text = "ledBulb1";
            this.lpVisionNG.Visible = false;
            // 
            // lpReadNG
            // 
            this.lpReadNG.Color = System.Drawing.Color.Blue;
            this.lpReadNG.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(150)))));
            this.lpReadNG.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpReadNG.Location = new System.Drawing.Point(1012, 2);
            this.lpReadNG.Name = "lpReadNG";
            this.lpReadNG.On = true;
            this.lpReadNG.Size = new System.Drawing.Size(16, 16);
            this.lpReadNG.TabIndex = 0;
            this.lpReadNG.Text = "ledBulb1";
            this.lpReadNG.Visible = false;
            // 
            // lpReadOK
            // 
            this.lpReadOK.Color = System.Drawing.Color.Blue;
            this.lpReadOK.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(150)))));
            this.lpReadOK.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpReadOK.Location = new System.Drawing.Point(883, 2);
            this.lpReadOK.Name = "lpReadOK";
            this.lpReadOK.On = true;
            this.lpReadOK.Size = new System.Drawing.Size(16, 16);
            this.lpReadOK.TabIndex = 0;
            this.lpReadOK.Text = "ledBulb1";
            this.lpReadOK.Visible = false;
            // 
            // lpVisionOK
            // 
            this.lpVisionOK.Color = System.Drawing.Color.Blue;
            this.lpVisionOK.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(150)))));
            this.lpVisionOK.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpVisionOK.Location = new System.Drawing.Point(1142, 2);
            this.lpVisionOK.Name = "lpVisionOK";
            this.lpVisionOK.On = true;
            this.lpVisionOK.Size = new System.Drawing.Size(16, 16);
            this.lpVisionOK.TabIndex = 0;
            this.lpVisionOK.Text = "ledBulb1";
            this.lpVisionOK.Visible = false;
            // 
            // lpBarPass
            // 
            this.lpBarPass.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.lpBarPass.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpBarPass.Location = new System.Drawing.Point(404, 2);
            this.lpBarPass.Name = "lpBarPass";
            this.lpBarPass.On = true;
            this.lpBarPass.Size = new System.Drawing.Size(16, 16);
            this.lpBarPass.TabIndex = 0;
            this.lpBarPass.Text = "ledBulb1";
            this.lpBarPass.Visible = false;
            // 
            // lpVisionStart
            // 
            this.lpVisionStart.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.lpVisionStart.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpVisionStart.Location = new System.Drawing.Point(256, 2);
            this.lpVisionStart.Name = "lpVisionStart";
            this.lpVisionStart.On = true;
            this.lpVisionStart.Size = new System.Drawing.Size(16, 16);
            this.lpVisionStart.TabIndex = 0;
            this.lpVisionStart.Text = "ledBulb1";
            this.lpVisionStart.Visible = false;
            // 
            // ledScan
            // 
            this.ledScan.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.ledScan.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ledScan.Location = new System.Drawing.Point(152, 2);
            this.ledScan.Name = "ledScan";
            this.ledScan.On = true;
            this.ledScan.Size = new System.Drawing.Size(16, 16);
            this.ledScan.TabIndex = 0;
            this.ledScan.Text = "ledBulb1";
            this.ledScan.Click += new System.EventHandler(this.ledScan_Click);
            // 
            // lpPOC
            // 
            this.lpPOC.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.lpPOC.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpPOC.Location = new System.Drawing.Point(75, 2);
            this.lpPOC.Name = "lpPOC";
            this.lpPOC.On = true;
            this.lpPOC.Size = new System.Drawing.Size(16, 16);
            this.lpPOC.TabIndex = 0;
            this.lpPOC.Text = "ledBulb1";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(1029, 2);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(114, 17);
            this.label8.TabIndex = 1;
            this.label8.Text = "READING NG SIG";
            this.label8.Visible = false;
            // 
            // lbMeter
            // 
            this.lbMeter.AutoSize = true;
            this.lbMeter.BackColor = System.Drawing.Color.Transparent;
            this.lbMeter.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMeter.Location = new System.Drawing.Point(1277, 2);
            this.lbMeter.Name = "lbMeter";
            this.lbMeter.Size = new System.Drawing.Size(45, 17);
            this.lbMeter.TabIndex = 1;
            this.lbMeter.Text = "Meter";
            this.lbMeter.DoubleClick += new System.EventHandler(this.lbMeter_DoubleClick);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(900, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(113, 17);
            this.label7.TabIndex = 1;
            this.label7.Text = "READING OK SIG";
            this.label7.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(435, 3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(93, 17);
            this.label9.TabIndex = 1;
            this.label9.Text = "Barcode PASS";
            this.label9.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(276, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "VISION START SIG";
            this.label6.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(1159, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "VISION OK SIG";
            this.label2.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(172, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 17);
            this.label3.TabIndex = 1;
            this.label3.Text = "SCAN USE";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(95, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "START";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(23, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 17);
            this.label4.TabIndex = 1;
            this.label4.Text = "PLC";
            // 
            // lpPLC
            // 
            this.lpPLC.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.lpPLC.DarkDarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lpPLC.Location = new System.Drawing.Point(3, 2);
            this.lpPLC.Name = "lpPLC";
            this.lpPLC.On = true;
            this.lpPLC.Size = new System.Drawing.Size(16, 16);
            this.lpPLC.TabIndex = 0;
            this.lpPLC.Text = "ledBulb1";
            // 
            // fmMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vision Inspector For PLAKOR by FDS";
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.gPanel1.ResumeLayout(false);
            this.gPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnFrame;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btExit;
        private System.Windows.Forms.Button btVisionSet;
        private System.Windows.Forms.Button btModel;
        private GPanel gPanel1;
        private System.Windows.Forms.Label label4;
        private Bulb.LedBulb lpPLC;
        private System.Windows.Forms.Button btInQuiry;
        private Bulb.LedBulb lpVisionNG;
        private Bulb.LedBulb lpVisionOK;
        private Bulb.LedBulb lpPOC;
        private System.Windows.Forms.Label lbMeter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Bulb.LedBulb lpVisionStart;
        private System.Windows.Forms.Label label6;
        private Bulb.LedBulb lpReadNG;
        private Bulb.LedBulb lpReadOK;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private Bulb.LedBulb lpBarPass;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnLens;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnScanTest;
        private System.Windows.Forms.Button btnPC_Reset;
        private Bulb.LedBulb ledScan;
        private System.Windows.Forms.Label label3;
    }
}

