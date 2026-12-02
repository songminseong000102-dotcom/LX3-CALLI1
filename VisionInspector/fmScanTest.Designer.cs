
namespace VisionInspector
{
    partial class fmScanTest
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
            this.lbTitle = new System.Windows.Forms.Label();
            this.lbMode = new System.Windows.Forms.Label();
            this.lbRead1Title = new System.Windows.Forms.Label();
            this.txRead1 = new System.Windows.Forms.TextBox();
            this.lbRead1Ret = new System.Windows.Forms.Label();
            this.lbRead2Title = new System.Windows.Forms.Label();
            this.txRead2 = new System.Windows.Forms.TextBox();
            this.lbRead2Ret = new System.Windows.Forms.Label();
            this.lbResult = new System.Windows.Forms.Label();
            this.btPrint = new System.Windows.Forms.Button();
            this.btClear = new System.Windows.Forms.Button();
            this.btClose = new System.Windows.Forms.Button();
            this.txZpl = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            //
            // lbTitle
            //
            this.lbTitle.BackColor = System.Drawing.Color.SteelBlue;
            this.lbTitle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbTitle.ForeColor = System.Drawing.Color.White;
            this.lbTitle.Location = new System.Drawing.Point(12, 10);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(836, 42);
            this.lbTitle.TabIndex = 0;
            this.lbTitle.Text = "스캔 테스트 모드";
            this.lbTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lbMode
            //
            this.lbMode.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbMode.ForeColor = System.Drawing.Color.DimGray;
            this.lbMode.Location = new System.Drawing.Point(12, 56);
            this.lbMode.Name = "lbMode";
            this.lbMode.Size = new System.Drawing.Size(836, 24);
            this.lbMode.TabIndex = 1;
            this.lbMode.Text = "출력 :";
            this.lbMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lbRead1Title
            //
            this.lbRead1Title.BackColor = System.Drawing.Color.Gainsboro;
            this.lbRead1Title.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbRead1Title.Location = new System.Drawing.Point(12, 92);
            this.lbRead1Title.Name = "lbRead1Title";
            this.lbRead1Title.Size = new System.Drawing.Size(160, 40);
            this.lbRead1Title.TabIndex = 2;
            this.lbRead1Title.Text = "1번 리딩 (컬러)";
            this.lbRead1Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txRead1
            //
            this.txRead1.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txRead1.Location = new System.Drawing.Point(180, 92);
            this.txRead1.Name = "txRead1";
            this.txRead1.Size = new System.Drawing.Size(668, 34);
            this.txRead1.TabIndex = 0;
            this.txRead1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txRead_KeyDown);
            //
            // lbRead1Ret
            //
            this.lbRead1Ret.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbRead1Ret.Location = new System.Drawing.Point(180, 134);
            this.lbRead1Ret.Name = "lbRead1Ret";
            this.lbRead1Ret.Size = new System.Drawing.Size(668, 26);
            this.lbRead1Ret.TabIndex = 4;
            this.lbRead1Ret.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lbRead2Title
            //
            this.lbRead2Title.BackColor = System.Drawing.Color.Gainsboro;
            this.lbRead2Title.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbRead2Title.Location = new System.Drawing.Point(12, 172);
            this.lbRead2Title.Name = "lbRead2Title";
            this.lbRead2Title.Size = new System.Drawing.Size(160, 40);
            this.lbRead2Title.TabIndex = 5;
            this.lbRead2Title.Text = "2번 리딩 (피스)";
            this.lbRead2Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // txRead2
            //
            this.txRead2.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txRead2.Location = new System.Drawing.Point(180, 172);
            this.txRead2.Name = "txRead2";
            this.txRead2.Size = new System.Drawing.Size(668, 34);
            this.txRead2.TabIndex = 1;
            this.txRead2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txRead_KeyDown);
            //
            // lbRead2Ret
            //
            this.lbRead2Ret.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbRead2Ret.Location = new System.Drawing.Point(180, 214);
            this.lbRead2Ret.Name = "lbRead2Ret";
            this.lbRead2Ret.Size = new System.Drawing.Size(668, 26);
            this.lbRead2Ret.TabIndex = 7;
            this.lbRead2Ret.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lbResult
            //
            this.lbResult.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbResult.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbResult.Location = new System.Drawing.Point(12, 252);
            this.lbResult.Name = "lbResult";
            this.lbResult.Padding = new System.Windows.Forms.Padding(6);
            this.lbResult.Size = new System.Drawing.Size(836, 96);
            this.lbResult.TabIndex = 8;
            //
            // btPrint
            //
            this.btPrint.BackColor = System.Drawing.Color.SteelBlue;
            this.btPrint.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btPrint.ForeColor = System.Drawing.Color.White;
            this.btPrint.Location = new System.Drawing.Point(12, 360);
            this.btPrint.Name = "btPrint";
            this.btPrint.Size = new System.Drawing.Size(270, 60);
            this.btPrint.TabIndex = 2;
            this.btPrint.Text = "출력하기";
            this.btPrint.UseVisualStyleBackColor = false;
            this.btPrint.Click += new System.EventHandler(this.btPrint_Click);
            //
            // btClear
            //
            this.btClear.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btClear.Location = new System.Drawing.Point(295, 360);
            this.btClear.Name = "btClear";
            this.btClear.Size = new System.Drawing.Size(270, 60);
            this.btClear.TabIndex = 3;
            this.btClear.Text = "초기화";
            this.btClear.UseVisualStyleBackColor = true;
            this.btClear.Click += new System.EventHandler(this.btClear_Click);
            //
            // btClose
            //
            this.btClose.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btClose.Location = new System.Drawing.Point(578, 360);
            this.btClose.Name = "btClose";
            this.btClose.Size = new System.Drawing.Size(270, 60);
            this.btClose.TabIndex = 4;
            this.btClose.Text = "닫기";
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btClose_Click);
            //
            // txZpl
            //
            this.txZpl.BackColor = System.Drawing.Color.White;
            this.txZpl.Font = new System.Drawing.Font("Consolas", 10F);
            this.txZpl.Location = new System.Drawing.Point(12, 432);
            this.txZpl.Multiline = true;
            this.txZpl.Name = "txZpl";
            this.txZpl.ReadOnly = true;
            this.txZpl.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txZpl.Size = new System.Drawing.Size(836, 150);
            this.txZpl.TabIndex = 5;
            this.txZpl.TabStop = false;
            //
            // fmScanTest
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 594);
            this.Controls.Add(this.txZpl);
            this.Controls.Add(this.btClose);
            this.Controls.Add(this.btClear);
            this.Controls.Add(this.btPrint);
            this.Controls.Add(this.lbResult);
            this.Controls.Add(this.lbRead2Ret);
            this.Controls.Add(this.txRead2);
            this.Controls.Add(this.lbRead2Title);
            this.Controls.Add(this.lbRead1Ret);
            this.Controls.Add(this.txRead1);
            this.Controls.Add(this.lbRead1Title);
            this.Controls.Add(this.lbMode);
            this.Controls.Add(this.lbTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "fmScanTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAN TEST";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Label lbMode;
        private System.Windows.Forms.Label lbRead1Title;
        private System.Windows.Forms.TextBox txRead1;
        private System.Windows.Forms.Label lbRead1Ret;
        private System.Windows.Forms.Label lbRead2Title;
        private System.Windows.Forms.TextBox txRead2;
        private System.Windows.Forms.Label lbRead2Ret;
        private System.Windows.Forms.Label lbResult;
        private System.Windows.Forms.Button btPrint;
        private System.Windows.Forms.Button btClear;
        private System.Windows.Forms.Button btClose;
        private System.Windows.Forms.TextBox txZpl;
    }
}
