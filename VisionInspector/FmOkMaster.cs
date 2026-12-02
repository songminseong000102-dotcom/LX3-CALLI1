using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisionInspector.Classes;

namespace VisionInspector
{
    using static MAIN;

    public partial class FmOkMaster : Form
    {
        public FmOkMaster()
        {
            InitializeComponent();
        }
        public void RefreshData()
        {
            string filename = $@"{Application.StartupPath}\OkMaster.xml";
            if (!File.Exists(filename))
            {
                OKM.Serialize(filename);
            }
            OKM = OKM.DeSerialize(filename);
            ckOkbypass.Checked = OKM.Okbypass;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Hide();
        }

    private void button2_Click(object sender, EventArgs e)
    {
        OKM.Okbypass = ckOkbypass.Checked;
      //NGM.Ngtime = tbResetTime.Text;
        OKM.Serialize($@"{Application.StartupPath}\OkMaster.xml");
        this.DialogResult = DialogResult.OK;
        this.Hide();

        }
}
}
