using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionInspector
{
    public partial class fmChangePass : Form
    {
        public fmChangePass()
        {
            InitializeComponent();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            string Pass = cINI.INIREAD("PASS", "KEY");
            if (Pass == txOldPass.Text)
            {
                cINI.INIWRITE("PASS", "KEY", txNewPass.Text);
                this.Close();
            }
            else
            {
                lbmsg.Text = "OLD Passwords do not match.";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
