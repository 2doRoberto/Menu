using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuProgra
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }
        string operador = "";
        double num1 = 0;
        double num2 = 0;

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "3";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "6";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "8";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBox1.TextLength == 1) textBox1.Text = "0";
            else textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1); 

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            num1 = 0;
            num2 = 0;
            operador = "";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "2";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "5";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "7";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0") textBox1.Text = "0";
            textBox1.Text = textBox1.Text + "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ",";
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            operador = "+";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            operador = "-";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            operador = "*";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btnDivicion_Click(object sender, EventArgs e)
        {
            operador = "/";
            num1 = Convert.ToDouble(textBox1.Text);
            textBox1.Text = "0";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToInt32(textBox1.Text);

            switch (operador)
            {
                case "+":
                    textBox1.Text = $"{num1 + num2}";
                    break;
                case "-":
                    textBox1.Text = $"{num1 + num2}";
                    break;
                case "*":
                    textBox1.Text = $"{num1 + num2}";
                    break;
                case "/":
                    textBox1.Text = $"{num1 + num2}";
                    break;
            }
        }

        private void saliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }
    }
}
