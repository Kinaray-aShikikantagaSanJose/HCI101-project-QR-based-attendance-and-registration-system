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
    public partial class Form5 : Form
    {
        private Form2 form2;
        public Form5(Form2 frm2)
        {
            InitializeComponent();
            form2 = frm2;
        }

        private void button_WOC1_Click(object sender, EventArgs e)
        {
            form2.Visible = true;
            this.Close();
        }
    }
}
