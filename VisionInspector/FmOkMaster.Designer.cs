namespace VisionInspector
{
    partial class FmOkMaster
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
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.ckOkbypass = new GCheckBox();
            this.gLabel2 = new GLabel();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button2.Location = new System.Drawing.Point(290, 194);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(124, 29);
            this.button2.TabIndex = 54;
            this.button2.Text = "저장";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button1.Location = new System.Drawing.Point(330, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 34);
            this.button1.TabIndex = 52;
            this.button1.Text = "닫기";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ckOkbypass
            // 
            this.ckOkbypass.BackColor = System.Drawing.Color.LightSlateGray;
            this.ckOkbypass.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ckOkbypass.ForeColor = System.Drawing.Color.White;
            this.ckOkbypass.Location = new System.Drawing.Point(5, 56);
            this.ckOkbypass.Name = "ckOkbypass";
            this.ckOkbypass.Size = new System.Drawing.Size(207, 28);
            this.ckOkbypass.TabIndex = 53;
            this.ckOkbypass.Text = "OK 마스터 사용안함";
            this.ckOkbypass.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ckOkbypass.UseVisualStyleBackColor = false;
            // 
            // gLabel2
            // 
            this.gLabel2.BeginColor = System.Drawing.Color.DeepSkyBlue;
            this.gLabel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.gLabel2.EndColor = System.Drawing.Color.DodgerBlue;
            this.gLabel2.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.gLabel2.ForeColor = System.Drawing.Color.White;
            this.gLabel2.GAngle = 90F;
            this.gLabel2.Location = new System.Drawing.Point(0, 0);
            this.gLabel2.Name = "gLabel2";
            this.gLabel2.Size = new System.Drawing.Size(437, 39);
            this.gLabel2.TabIndex = 51;
            this.gLabel2.Text = "OK 마스터 설정";
            this.gLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FmOkMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(437, 229);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.ckOkbypass);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.gLabel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FmOkMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FmOkMaster";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private GCheckBox ckOkbypass;
        private System.Windows.Forms.Button button1;
        private GLabel gLabel2;
    }
}