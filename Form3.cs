using MySql.Data.MySqlClient;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.DataFormats;
using System.Windows.Controls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HCI_UI_project_QR_scanner__final_
{
    public partial class Form3 : Form
    {
        private Form2 form2;
        QRCodeGenerator qrGenerator = new QRCodeGenerator();

        public Form3(Form2 frm2)
        {
            InitializeComponent();
            form2 = frm2;
        }

        private void button_WOC1_Click(object sender, EventArgs e)
        {
            form2.Visible = true;
            this.Close();
        }

        private void button_WOC2_Click(object sender, EventArgs e)
        {
            string firstname = textBox1.Text;
            string MI = textBox3.Text;
            string lastname = textBox4.Text;
            string name = $"{firstname} {MI} {lastname}";
            string gender = "";
            string LRN = textBox2.Text;
            string Course = comboBox2.SelectedItem.ToString();
            string Year = comboBox1.SelectedItem.ToString();


            if (comboBox1.SelectedItem == null)
            {
                Year = "";
            }
            if (comboBox2.SelectedItem == null)
            {
                Course = "";
            }
            if (string.IsNullOrEmpty(name))
            {
                // no name 
                textBox1.BackColor = Color.Red;
                DialogResult a;
                a = MessageBox.Show("Please enter your name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (a == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(Course))
            {
                // no course
                comboBox2.BackColor = Color.Red;
                DialogResult b;
                b = MessageBox.Show("Please enter your Course", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (b == DialogResult.OK)
                {
                    comboBox2.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(LRN))
            {
                // no LRN
                textBox2.BackColor = Color.Red;
                DialogResult c;
                c = MessageBox.Show("Please enter your LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (c == DialogResult.OK)
                {
                    textBox2.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(Year))
            {
                // no year
                comboBox1.BackColor = Color.Red;
                DialogResult d;
                d = MessageBox.Show("Please enter your Year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (d == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course))
            {
                // Condition 1: Name and Course
                textBox1.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                DialogResult f;
                f = MessageBox.Show("Please enter your name and course", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (f == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Year))
            {
                // Condition 2: Name and Year
                textBox1.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                DialogResult g;
                g = MessageBox.Show("Please enter your name and year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (g == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    textBox1.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(LRN))
            {
                // Condition 3: Name and LRN
                textBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                DialogResult h;
                h = MessageBox.Show("Please enter your name and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (h == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(Year))
            {
                // Condition 4: Course and Year
                comboBox2.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                DialogResult j;
                j = MessageBox.Show("Please enter your course and year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (j == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(LRN))
            {
                // Condition 5: Course and LRN
                textBox2.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                DialogResult k;
                k = MessageBox.Show("Please enter your course and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (k == DialogResult.OK)
                {
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(LRN) && string.IsNullOrEmpty(Year))
            {
                // Condition 6: LRN and Year
                textBox2.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                DialogResult l;
                l = MessageBox.Show("Please enter your LRN and year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (l == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(Year))
            {
                // Condition 7: Name, Year and Course
                comboBox1.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                DialogResult m;
                m = MessageBox.Show("Please enter your name, year and course", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (m == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(LRN) && string.IsNullOrEmpty(Year))
            {
                // Condition 8: Name, Year and LRN
                textBox2.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                DialogResult o;
                o = MessageBox.Show("Please enter your name year and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (o == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    comboBox1.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(LRN))
            {
                // Condition 9: Name, Course and LRN
                comboBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                textBox2.BackColor = Color.Red;
                DialogResult p;
                p = MessageBox.Show("Please enter your name, course and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (p == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(LRN) && string.IsNullOrEmpty(Year))
            {
                // Condition 11: all of them are empty
                comboBox1.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                textBox2.BackColor = Color.Red;
                DialogResult q;
                q = MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (q == DialogResult.OK)
                {
                    comboBox1.BackColor= SystemColors.Control;
                    textBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }

            // If any field is empty, return
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(Course) || string.IsNullOrEmpty(LRN) || string.IsNullOrEmpty(Year))
            {
                MessageBox.Show("Please fill all the information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (radioButton1.Checked == true)
            {
                gender = "Male";
            }
            else if (radioButton2.Checked == true)
            {
                gender = "Female";
            }
            // Check if no radio button is selected
            else if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Please select your gender", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string information = $"{name}, {LRN}, {Course}, {Year}, {gender}";
            string data = information;


            QRCodeGenerator qRGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.L);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(15);

            float ratio = (float)qrCodeImage.Width / (float)qrCodeImage.Height;
            if (pictureBox1.Width / ratio > pictureBox1.Height)
            {
                pictureBox1.Image = new Bitmap(qrCodeImage, new Size(pictureBox1.Height * (int)ratio, pictureBox1.Height));
            }
            else
            {
                pictureBox1.Image = new Bitmap(qrCodeImage, new Size(pictureBox1.Width, pictureBox1.Width / (int)ratio));
            }

            pictureBox1.Image = qrCodeImage;
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;

        }
        private int qrCounter = 1;

        private void button_WOC3_Click(object sender, EventArgs e)
        {
           


            string firstname = textBox1.Text.Trim();
            string MI = textBox3.Text.Trim();
            string lastname = textBox4.Text.Trim();
            string name = $"{firstname} {MI} {lastname}";
            string gender = "";
            string LRN = textBox2.Text.Trim();
            string Course = comboBox2.SelectedItem.ToString().Trim();
            string Year = comboBox1.SelectedItem.ToString().Trim();
            DateTime date = DateTime.Now;

            string information = $"{name}, {LRN}, {Course}, {Year}, {gender}";
            string data = information;

            QRCodeGenerator qRGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qRGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.L);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(15);

            float ratio = (float)qrCodeImage.Width / (float)qrCodeImage.Height;
            if (pictureBox1.Width / ratio > pictureBox1.Height)
            {
                pictureBox1.Image = new Bitmap(qrCodeImage, new Size(pictureBox1.Height * (int)ratio, pictureBox1.Height));
            }
            else
            {
                pictureBox1.Image = new Bitmap(qrCodeImage, new Size(pictureBox1.Width, pictureBox1.Width / (int)ratio));
            }

            pictureBox1.Image = qrCodeImage;
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;

            string Savepath = $@"C:\Users\user\source\repos\HCI UI project-QR scanner (final)\QR codes 111\qrImgCopy_{qrCounter}";

            qrCounter++;




            if (comboBox1.SelectedItem == null)
            {
                Year = "";
            }
            if (comboBox2.SelectedItem == null)
            {
                Course = "";
            }
            if (string.IsNullOrEmpty(name))
            {
                // no name 
                textBox1.BackColor = Color.Red;
                DialogResult a;
                a = MessageBox.Show("Please enter your name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (a == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(Course))
            {
                // no course
                comboBox2.BackColor = Color.Red;
                DialogResult b;
                b = MessageBox.Show("Please enter your Course", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (b == DialogResult.OK)
                {
                    comboBox2.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(LRN))
            {
                // no LRN
                textBox2.BackColor = Color.Red;
                DialogResult c;
                c = MessageBox.Show("Please enter your LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (c == DialogResult.OK)
                {
                    textBox2.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(Year))
            {
                // no year
                comboBox1.BackColor = Color.Red;
                DialogResult d;
                d = MessageBox.Show("Please enter your Year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (d == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                }
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course))
            {
                // Condition 1: Name and Course
                textBox1.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                DialogResult f;
                f = MessageBox.Show("Please enter your name and course", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (f == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Year))
            {
                // Condition 2: Name and Year
                textBox1.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                DialogResult g;
                g = MessageBox.Show("Please enter your name and year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (g == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    textBox1.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(LRN))
            {
                // Condition 3: Name and LRN
                textBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                DialogResult h;
                h = MessageBox.Show("Please enter your name and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (h == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(Year))
            {
                // Condition 4: Course and Year
                comboBox2.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                DialogResult j;
                j = MessageBox.Show("Please enter your course and year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (j == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(LRN))
            {
                // Condition 5: Course and LRN
                textBox2.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                DialogResult k;
                k = MessageBox.Show("Please enter your course and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (k == DialogResult.OK)
                {
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(LRN) && string.IsNullOrEmpty(Year))
            {
                // Condition 6: LRN and Year
                textBox2.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                DialogResult l;
                l = MessageBox.Show("Please enter your LRN and year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (l == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(Year))
            {
                // Condition 7: Name, Year and Course
                comboBox1.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                DialogResult m;
                m = MessageBox.Show("Please enter your name, year and course", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (m == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(LRN) && string.IsNullOrEmpty(Year))
            {
                // Condition 8: Name, Year and LRN
                textBox2.BackColor = Color.Red;
                comboBox1.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                DialogResult o;
                o = MessageBox.Show("Please enter your name year and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (o == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    comboBox1.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(LRN))
            {
                // Condition 9: Name, Course and LRN
                comboBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                textBox2.BackColor = Color.Red;
                DialogResult p;
                p = MessageBox.Show("Please enter your name, course and LRN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (p == DialogResult.OK)
                {
                    textBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(Course) && string.IsNullOrEmpty(LRN) && string.IsNullOrEmpty(Year))
            {
                // Condition 11: all of them are empty
                comboBox1.BackColor = Color.Red;
                comboBox2.BackColor = Color.Red;
                textBox1.BackColor = Color.Red;
                textBox2.BackColor = Color.Red;
                DialogResult q;
                q = MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (q == DialogResult.OK)
                {
                    comboBox1.BackColor = SystemColors.Control;
                    textBox1.BackColor = SystemColors.Control;
                    comboBox2.BackColor = SystemColors.Control;
                    textBox2.BackColor = SystemColors.Control;
                }
                return;
            }

            if (radioButton1.Checked == true)
            {
                gender = "Male";
            }
            else if (radioButton2.Checked == true)
            {
                gender = "Female";
            }

            // If field is either empty or completely filled up, return
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(Course) || string.IsNullOrEmpty(LRN) || string.IsNullOrEmpty(Year) || gender == null)
            {
                MessageBox.Show("Please fill all the information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(Course) || !string.IsNullOrEmpty(LRN) || !string.IsNullOrEmpty(Year) || !radioButton1.Checked == false || gender != null)
            {
                DialogResult ab;
                ab = MessageBox.Show($"Please Check your data here: \nName: {name} \nLRN: {LRN} \nGender: {gender} \nCourse: {Course} \nYear Level: {Year} \nDate created: {date}", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (ab == DialogResult.Yes)
                {
                    // Crucial!!! This code will saved directly to the XAMPP database!!

                    string LinkConnect = "server=localhost;user id=root;password=;database=studentqrsys";
                    string query = "INSERT INTO tbl_sacqrscan(FIRSTNAME,MIDDLENAME,LASTNAME,LRN,GENDER,YEAR,COURSE,TIMEdata)VALUES('" + firstname + "', '" + MI + "', '" + lastname + "','" + LRN + "','" + gender + "','" + Year + "','" + Course + "', '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "')";
                    MySqlConnection conn = new MySqlConnection(LinkConnect);
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader dr;
                    conn.Open();
                    dr = cmd.ExecuteReader();
                    DialogResult doublecheck;
                    doublecheck = MessageBox.Show("Data saved sucessfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (doublecheck == DialogResult.OK)
                    {
                        conn.Close();
                        textBox1.Clear();
                        textBox2.Clear();
                        textBox3.Clear();
                        textBox4.Clear();
                        comboBox1.SelectedIndex = comboBox1.Items.IndexOf(0);
                        comboBox2.SelectedIndex = comboBox2.Items.IndexOf(0);
                        radioButton1.Checked = false;
                        radioButton2.Checked = false;
                        pictureBox1.Image = null;
                    }
                }
                else if (ab == DialogResult.No)
                {
                    return;
                }
            }
        }
        
        private void button_WOC4_Click(object sender, EventArgs e)
        {
            // resets all data you've inputted 
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = comboBox1.Items.IndexOf(0);
            comboBox2.SelectedIndex = comboBox2.Items.IndexOf(0);
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            pictureBox1.Image = null;
        }
    }
}
