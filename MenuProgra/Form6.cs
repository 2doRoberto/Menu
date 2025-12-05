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

namespace MenuProgra
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            label1.Text = Convert.ToString(hScrollBar1.Value);
            label3.Text = Convert.ToString(hScrollBar1.Value);
            int n = hScrollBar1.Value, k;
            string binario = label1.Text + "-->";

            for (k = 128; k > 0; k /= 2)
            {
                if (n >= k)
                {
                    binario += "1";
                    n -= k;
                }
                else
                {
                    binario += "0";
                }
                label1.Text = binario;
            }
    }
        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void hScrollBar2_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
