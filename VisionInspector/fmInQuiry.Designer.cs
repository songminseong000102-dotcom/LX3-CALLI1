namespace VisionInspector
{
    partial class fmInQuiry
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
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.gLabel2 = new GLabel();
            this.fpSpread1 = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread1_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.gLabel1 = new GLabel();
            this.gLabel3 = new GLabel();
            this.fpSpread2 = new FarPoint.Win.Spread.FpSpread();
            this.fpSpread2_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1_Sheet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread2_Sheet1)).BeginInit();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.LightSlateGray;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(6, 77);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(207, 27);
            this.label7.TabIndex = 36;
            this.label7.Text = "END DATE";
            this.label7.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.label7.Visible = false;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.LightSlateGray;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(6, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(460, 27);
            this.label4.TabIndex = 35;
            this.label4.Text = "Start DATE";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button1.Image = global::VisionInspector.Properties.Resources.zoom_in_32;
            this.button1.Location = new System.Drawing.Point(1145, 46);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(124, 58);
            this.button1.TabIndex = 37;
            this.button1.Text = "INQUIRY";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button2.Image = global::VisionInspector.Properties.Resources.if_microsoft_office_excel_1784856;
            this.button2.Location = new System.Drawing.Point(996, 47);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(132, 58);
            this.button2.TabIndex = 37;
            this.button2.Text = "EXPORT EXCEL";
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CalendarFont = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dtpStartDate.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dtpStartDate.Location = new System.Drawing.Point(6, 73);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(460, 33);
            this.dtpStartDate.TabIndex = 38;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarFont = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dtpEndDate.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.dtpEndDate.Location = new System.Drawing.Point(472, 73);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(460, 33);
            this.dtpEndDate.TabIndex = 38;
            // 
            // gLabel2
            // 
            this.gLabel2.BeginColor = System.Drawing.Color.DeepSkyBlue;
            this.gLabel2.EndColor = System.Drawing.Color.DodgerBlue;
            this.gLabel2.Font = new System.Drawing.Font("휴먼둥근헤드라인", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gLabel2.ForeColor = System.Drawing.Color.White;
            this.gLabel2.GAngle = 90F;
            this.gLabel2.Location = new System.Drawing.Point(5, 4);
            this.gLabel2.Name = "gLabel2";
            this.gLabel2.Size = new System.Drawing.Size(1914, 39);
            this.gLabel2.TabIndex = 1;
            this.gLabel2.Text = "INSPECTION HISTORY";
            this.gLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fpSpread1
            // 
            this.fpSpread1.AccessibleDescription = "";
            this.fpSpread1.Location = new System.Drawing.Point(4, 139);
            this.fpSpread1.Name = "fpSpread1";
            this.fpSpread1.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread1_Sheet1});
            this.fpSpread1.Size = new System.Drawing.Size(1917, 867);
            this.fpSpread1.TabIndex = 39;
            this.fpSpread1.SelectionChanged += new FarPoint.Win.Spread.SelectionChangedEventHandler(this.fpSpread1_SelectionChanged);
            // 
            // fpSpread1_Sheet1
            // 
            this.fpSpread1_Sheet1.Reset();
            this.fpSpread1_Sheet1.SheetName = "Sheet1";
            // 
            // gLabel1
            // 
            this.gLabel1.BeginColor = System.Drawing.Color.DarkBlue;
            this.gLabel1.EndColor = System.Drawing.Color.RoyalBlue;
            this.gLabel1.Font = new System.Drawing.Font("휴먼둥근헤드라인", 10F);
            this.gLabel1.ForeColor = System.Drawing.Color.White;
            this.gLabel1.GAngle = 90F;
            this.gLabel1.Location = new System.Drawing.Point(4, 109);
            this.gLabel1.Name = "gLabel1";
            this.gLabel1.Size = new System.Drawing.Size(1915, 28);
            this.gLabel1.TabIndex = 40;
            this.gLabel1.Text = "생산 이력";
            this.gLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gLabel3
            // 
            this.gLabel3.BeginColor = System.Drawing.Color.DarkBlue;
            this.gLabel3.EndColor = System.Drawing.Color.RoyalBlue;
            this.gLabel3.Font = new System.Drawing.Font("휴먼둥근헤드라인", 10F);
            this.gLabel3.ForeColor = System.Drawing.Color.White;
            this.gLabel3.GAngle = 90F;
            this.gLabel3.Location = new System.Drawing.Point(3, 587);
            this.gLabel3.Name = "gLabel3";
            this.gLabel3.Size = new System.Drawing.Size(1915, 28);
            this.gLabel3.TabIndex = 40;
            this.gLabel3.Text = "VISION DATA";
            this.gLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.gLabel3.Visible = false;
            // 
            // fpSpread2
            // 
            this.fpSpread2.AccessibleDescription = "";
            this.fpSpread2.Location = new System.Drawing.Point(4, 618);
            this.fpSpread2.Name = "fpSpread2";
            this.fpSpread2.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.fpSpread2_Sheet1});
            this.fpSpread2.Size = new System.Drawing.Size(1917, 388);
            this.fpSpread2.TabIndex = 41;
            this.fpSpread2.Visible = false;
            // 
            // fpSpread2_Sheet1
            // 
            this.fpSpread2_Sheet1.Reset();
            this.fpSpread2_Sheet1.SheetName = "Sheet1";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.LightSlateGray;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(472, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(460, 27);
            this.label1.TabIndex = 35;
            this.label1.Text = "End DATE";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // fmInQuiry
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1923, 1008);
            this.Controls.Add(this.fpSpread1);
            this.Controls.Add(this.fpSpread2);
            this.Controls.Add(this.gLabel3);
            this.Controls.Add(this.gLabel1);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gLabel2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fmInQuiry";
            this.Text = "fmModel";
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread1_Sheet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpSpread2_Sheet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private GLabel gLabel2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private FarPoint.Win.Spread.FpSpread fpSpread1;
        private FarPoint.Win.Spread.SheetView fpSpread1_Sheet1;
        private GLabel gLabel1;
        private GLabel gLabel3;
        private FarPoint.Win.Spread.FpSpread fpSpread2;
        private FarPoint.Win.Spread.SheetView fpSpread2_Sheet1;
        private System.Windows.Forms.Label label1;
    }
}