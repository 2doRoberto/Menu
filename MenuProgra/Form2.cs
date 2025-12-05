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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string texto = textBox1.Text;

            if (texto == "")
            {
                label2.Text = "Por favor, escribe un número.";
                return;
            }

            try
            {
                double celsius = double.Parse(texto);

                double fahrenheit = (celsius * 9 / 5) + 32;

                label2.Text = celsius + "°C son " + fahrenheit + "°F";
            }
            catch
            {
                label2.Text = "¡Eso no es un número! Escribe solo cifras.";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void saliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
