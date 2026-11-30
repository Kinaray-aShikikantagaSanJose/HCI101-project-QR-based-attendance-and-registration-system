using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;
using ZXing.Aztec;
using System.Linq.Expressions;
using System.IO;
using System.Windows.Controls;
using ZstdSharp.Unsafe;
using System.Windows;


namespace HCI_UI_project_QR_scanner__final_
{
    public partial class Form4 : Form
    {

        private bool messageBoxShown = false;

        private FilterInfoCollection CaptureDevice;
        private VideoCaptureDevice FinalFrame;
        private Form2 form2;
        public Form4(Form2 frm2)
        {
            InitializeComponent();
            form2 = frm2;
        }

        private void button_WOC1_Click(object sender, EventArgs e)
        {
            form2.Visible = true;
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // tries to get the video source, either Camera or an webcam
            CaptureDevice = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo Device in CaptureDevice)
                comboBox1.Items.Add(Device.Name);

            comboBox1.SelectedIndex = 0;
            FinalFrame = new VideoCaptureDevice();
        }

        private void button_WOC2_Click(object sender, EventArgs e)
        {
            // executes code when the button is clicked 
            FinalFrame = new VideoCaptureDevice(CaptureDevice[comboBox1.SelectedIndex].MonikerString);
            FinalFrame.NewFrame += new NewFrameEventHandler(FinalFrame_NewFrame);
            FinalFrame.Start();
        }//start button

        private void FinalFrame_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            // Displays image through picturebox
            pictureBox1.Image = (Bitmap)eventArgs.Frame.Clone();
        }//display live image

        private void Form4_FormClosing(object sender, FormClosingEventArgs e)
        {
            // The program is closed when exit
            if (FinalFrame.IsRunning == true)
                FinalFrame.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                BarcodeReader reader = new BarcodeReader();
                Result result = reader.Decode((Bitmap)pictureBox1.Image);

                try
                {
                    string decoded = result.ToString().Trim();
                    if (decoded != "")
                    {
                       //put any code
                    }
                }
                catch (Exception ex)
                {
                    
                }
            }


        }
        private void button_WOC3_Click(object sender, EventArgs e)
        {
            // this will execute the program and encode it
            timer1.Start();
        }//call timer1 function and read qr button

        private void button_WOC4_Click(object sender, EventArgs e)
        {
            // resets all data you've inputted 
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            pictureBox1.Image = null;
        }
    }
}
