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
    public partial class Form2 : Form
    {
        private Form1 form1;

        public Form2(Form1 frm1)
        {
            InitializeComponent();
            form1 = frm1;
        }

        private void button_WOC1_Click(object sender, EventArgs e)
        {
            form1.Visible = true;
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            string picBox1 = @"C:\Users\user\Downloads\Screenshot_2024-04-08_201544-removebg-preview.png";
            Image image1 = Image.FromFile(picBox1);

            pictureBox1.Image = image1;

            string picBox2 = @"C:\Users\user\Downloads\zzz\Screenshot 2024-04-08 201716.png";
            Image image2 = Image.FromFile(picBox2);

            pictureBox2.Image = image2;

            string picBox3 = @"C:\Users\user\Downloads\Screenshot_2024-04-08_201704-removebg-preview.png";
            Image image3 = Image.FromFile(picBox3);

            pictureBox3.Image = image3;
        }

        private void button_WOC2_Click(object sender, EventArgs e)
        {

            Form3 form3 = new Form3(this);
            form3.Show();
            this.Visible = false;
        }

        private void button_WOC3_Click(object sender, EventArgs e)
        {

            Form4 form4 = new Form4(this);
            form4.Show();
            this.Visible = false;
        }

        private void button_WOC4_Click(object sender, EventArgs e)
        {

            Form5 form5 = new Form5(this);
            form5.Show(); 
            this.Visible = false;
        }
    }
}
