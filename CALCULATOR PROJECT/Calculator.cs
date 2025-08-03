using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALCULATOR_PROJECT
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        private void Calculator_Load(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void btn00_Click(object sender, EventArgs e)
        {
            textBox1.Text += "00";
        }

        private void btn10_Click(object sender, EventArgs e)
        {
            textBox1.Text += ".";
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            
            textBox1.Text = "";
            label2.Text = "";
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "+";
            textBox1.Text = "";

        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "-";
            textBox1.Text = "";
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "*";
            textBox1.Text = "";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "/";
            textBox1.Text = "";
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            label1.Text = "";
            textBox1.Text = "";
            label2.Text = "";
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            if (label2.Text == "+")
            {
                double Num1 = double.Parse(label1.Text);
                double Num2 = double.Parse(textBox1.Text);
                double Result = Num1 + Num2;
                textBox1.Text = Result.ToString();

                label1.Text = "";
                label2.Text = "=";
            }
            if (label2.Text == "*")
            {
                double Num1 = double.Parse(label1.Text);
                double Num2 = double.Parse(textBox1.Text);
                double Result = Num1 * Num2;
                textBox1.Text = Result.ToString();

                label1.Text = "";
                label2.Text = "=";
            }
            if (label2.Text == "-")
            {
                double Num1 = double.Parse(label1.Text);
                double Num2 = double.Parse(textBox1.Text);
                double Result = Num1 - Num2;
                textBox1.Text = Result.ToString();

                label1.Text = "";
                label2.Text = "=";
            }
            if (label2.Text == "/")
            {
                double Num1 = double.Parse(label1.Text);
                double Num2 = double.Parse(textBox1.Text);
                double Result = Num1 / Num2;
                textBox1.Text = Result.ToString();

                label1.Text = "";
                label2.Text = "=";
            }

        }
    }
}
