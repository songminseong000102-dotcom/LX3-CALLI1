using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public partial class fmOKPopUp : Form
    {
        public fmOKPopUp()
        {
            InitializeComponent();
        }
        public bool Running = true;
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Application.Idle += Application_Idle;
            isShown = true;
           
        }

        public bool isShown = false;
        private void Application_Idle(object sender, EventArgs e)
        {
            Application.Idle -= Application_Idle;
            Task.Run(() => {
                Stopwatch flicker = Stopwatch.StartNew();
                while (Running)
                {
                    if (flicker.ElapsedMilliseconds > 500)
                    {
                        flicker.Restart();
                        this.UI(() => {
                            if (label1.ForeColor == Color.White)
                            {
                                label1.ForeColor = Color.Orange;
                            }
                            else
                            {
                                label1.ForeColor = Color.White;
                            }
                        });
                    }
                }
                isShown = false;
                this.Hide();
            });
        }
    }
}
