using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HCI_UI_project_QR_scanner__final_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button_WOC1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(this);
            form2.Show();
            this.Visible = false;
        }

        private void button_WOC2_Click(object sender, EventArgs e)
        {
            DialogResult a;
            a = MessageBox.Show("Are you really want to exit?", "Infomation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

            if (a == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
