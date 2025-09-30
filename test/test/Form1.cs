using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace test
{
    public partial class Form1 : Form

    {


        public Form1()
        {
            InitializeComponent();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            int a = 0;
            int b = 1;
            int c = int.Parse(textBox6.Text);
            int next = 0;
            for (int i = 1; i < c; i++)
            {
                next = a + b;
                a = b;
                b = next;
            }
            textBox1.Text = next.ToString();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            double ans = 0;
            for (double i = 0.5; i <= 10; i = i + 0.5)
            {
                ans = ans + i;
                textBox1.Text = ans.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ans = 0;
            for (int i = 1; i <= 10; i = i + 1)
            {
                ans = ans + i;
                textBox1.Text = ans.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int ans = 0;
            for (int i = 11; i >= 1; i = i - 2)
            {
                ans = ans + i;
                textBox1.Text = ans.ToString();
            }
        }

        
        private void button5_Click(object sender, EventArgs e)
        {
            

            ulong n = ulong.Parse(textBox5.Text);
            ulong num = 1;
            for (ulong i = 2; i <= n; i++) {
                num *= i;


            } 
            textBox1.Text = num.ToString();
    } 

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double ans = 0;
            double sr = double.Parse(textBox2.Text);
            double end = double.Parse(textBox3.Text);
            double inin = double.Parse(textBox4.Text);
            for (double i = sr; i <= end; i = i + inin)
            {
                ans = ans + i;
                textBox1.Text = ans.ToString();
            }
        }
    }
}