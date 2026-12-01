using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Emni
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.label7.Text = this.textBox2.Text;
            this.label10.Text = this.textBox1.Text;
            //this.label3.Text=this.radioButton1.Text;

            if (radioButton1.Checked == true)
            {
                label3.Text = "Bsc";

            }

            else if (radioButton2.Checked == true)
            {

                label3.Text = "Msc";
                

            }

            this.label11.Text = comboBox1.Text;
            this.label14.Text = dateTimePicker1.Value.ToString("dd/MM/yyyy");




            Form2 f2 = new Form2();
            f2.label1.Text = "Helloooooooooooooo Tonmoy welcome to aiub";
            f2.Show();
            
        }

        private void edu_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
