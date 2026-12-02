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
    public partial class fmPassword : Form
    {
        public fmPassword()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string SavePass = cINI.INIREAD("PASS", "KEY");
            if(SavePass == txPass.Text)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lbmsg.Text = "Passwords do not match.";
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            fmChangePass FC = new fmChangePass();
            FC.ShowDialog();

        }
    }
}
