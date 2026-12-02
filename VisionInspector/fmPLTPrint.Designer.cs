
namespace VisionInspector
{
    partial class fmPLTPrint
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
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txALC = new System.Windows.Forms.TextBox();
            this.txPARTNO = new System.Windows.Forms.TextBox();
            this.txColor = new System.Windows.Forms.TextBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.pbPage = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tx_X = new System.Windows.Forms.TextBox();
            this.tx_Y = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tb_Qty = new System.Windows.Forms.TextBox();
            this.gLabel2 = new GLabel();
            this.txSpec = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txCode = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbPage)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button1.Location = new System.Drawing.Point(636, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(106, 33);
            this.button1.TabIndex = 4;
            this.button1.Text = "닫기";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Navy;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(12, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(161, 36);
            this.label5.TabIndex = 36;
            this.label5.Text = "ALC";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Navy;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 36);
            this.label1.TabIndex = 36;
            this.label1.Text = "PARTNO";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Navy;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 242);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 36);
            this.label2.TabIndex = 36;
            this.label2.Text = "COLOR CODE";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Visible = false;
            // 
            // txALC
            // 
            this.txALC.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txALC.Location = new System.Drawing.Point(177, 53);
            this.txALC.Name = "txALC";
            this.txALC.Size = new System.Drawing.Size(303, 35);
            this.txALC.TabIndex = 37;
            // 
            // txPARTNO
            // 
            this.txPARTNO.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txPARTNO.Location = new System.Drawing.Point(177, 91);
            this.txPARTNO.Name = "txPARTNO";
            this.txPARTNO.Size = new System.Drawing.Size(303, 35);
            this.txPARTNO.TabIndex = 37;
            // 
            // txColor
            // 
            this.txColor.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txColor.Location = new System.Drawing.Point(177, 243);
            this.txColor.Name = "txColor";
            this.txColor.Size = new System.Drawing.Size(303, 35);
            this.txColor.TabIndex = 37;
            this.txColor.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnPrint.Location = new System.Drawing.Point(549, 43);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(214, 55);
            this.btnPrint.TabIndex = 38;
            this.btnPrint.Text = "수동 출력";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // pbPage
            // 
            this.pbPage.Location = new System.Drawing.Point(41, 223);
            this.pbPage.Name = "pbPage";
            this.pbPage.Size = new System.Drawing.Size(700, 431);
            this.pbPage.TabIndex = 5;
            this.pbPage.TabStop = false;
            this.pbPage.Visible = false;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Navy;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(564, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 36);
            this.label3.TabIndex = 36;
            this.label3.Text = "X";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Navy;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(659, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 36);
            this.label4.TabIndex = 36;
            this.label4.Text = "Y";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tx_X
            // 
            this.tx_X.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tx_X.Location = new System.Drawing.Point(564, 149);
            this.tx_X.Name = "tx_X";
            this.tx_X.Size = new System.Drawing.Size(89, 27);
            this.tx_X.TabIndex = 39;
            // 
            // tx_Y
            // 
            this.tx_Y.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tx_Y.Location = new System.Drawing.Point(659, 149);
            this.tx_Y.Name = "tx_Y";
            this.tx_Y.Size = new System.Drawing.Size(89, 27);
            this.tx_Y.TabIndex = 39;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Navy;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(12, 283);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(161, 36);
            this.label6.TabIndex = 36;
            this.label6.Text = "발행 수량";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tb_Qty
            // 
            this.tb_Qty.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tb_Qty.Location = new System.Drawing.Point(177, 284);
            this.tb_Qty.Name = "tb_Qty";
            this.tb_Qty.Size = new System.Drawing.Size(303, 35);
            this.tb_Qty.TabIndex = 37;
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
            this.gLabel2.Size = new System.Drawing.Size(785, 39);
            this.gLabel2.TabIndex = 3;
            this.gLabel2.Text = "수동 라벨 프린트";
            this.gLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txSpec
            // 
            this.txSpec.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txSpec.Location = new System.Drawing.Point(177, 130);
            this.txSpec.Name = "txSpec";
            this.txSpec.Size = new System.Drawing.Size(303, 35);
            this.txSpec.TabIndex = 41;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Navy;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(12, 129);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(161, 36);
            this.label7.TabIndex = 40;
            this.label7.Text = "SPEC";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Navy;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(12, 170);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(161, 36);
            this.label8.TabIndex = 40;
            this.label8.Text = "TYPE";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txCode
            // 
            this.txCode.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txCode.Location = new System.Drawing.Point(177, 171);
            this.txCode.Name = "txCode";
            this.txCode.Size = new System.Drawing.Size(303, 35);
            this.txCode.TabIndex = 41;
            // 
            // fmPLTPrint
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(785, 331);
            this.Controls.Add(this.txCode);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txSpec);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tx_Y);
            this.Controls.Add(this.tx_X);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.tb_Qty);
            this.Controls.Add(this.txColor);
            this.Controls.Add(this.txPARTNO);
            this.Controls.Add(this.txALC);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pbPage);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.gLabel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fmPLTPrint";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fmPLTPrint";
            ((System.ComponentModel.ISupportInitialize)(this.pbPage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GLabel gLabel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pbPage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txALC;
        private System.Windows.Forms.TextBox txPARTNO;
        private System.Windows.Forms.TextBox txColor;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tx_X;
        private System.Windows.Forms.TextBox tx_Y;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tb_Qty;
        private System.Windows.Forms.TextBox txSpec;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txCode;
    }
}