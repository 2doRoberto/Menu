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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }
        private bool es_bisiesto(int anio)
        {
            if (anio % 400 == 0)
            {
                return true;
            }
            if (anio % 100 == 0)
            {
                return false;
            }
            if (anio % 4 == 0)
            {
                return true;
            }
            return false;
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            string entrada = txtAnio.Text.Trim();

            if (string.IsNullOrEmpty(entrada))
            {
                lblResultado.Text = "⚠️ Por favor, ingresa un año.";
                lblResultado.ForeColor = Color.Red;
                return;
            }

            if (!int.TryParse(entrada, out int anio))
            {
                lblResultado.Text = "❌ El valor ingresado no es un número válido.";
                lblResultado.ForeColor = Color.Red;
                return;
            }

            if (anio < 1 || anio > 9999)
            {
                lblResultado.Text = "ℹ️ Ingresa un año entre 1 y 9999.";
                lblResultado.ForeColor = Color.Orange;
                return;
            }

            
            bool resultado = es_bisiesto(anio);

            if (resultado)
            {
                lblResultado.Text = $"✅ El año {anio} ES bisiesto.";
                lblResultado.ForeColor = Color.Green;
            }
            else
            {
                lblResultado.Text = $"❌ El año {anio} NO es bisiesto.";
                lblResultado.ForeColor = Color.Red;
            }
        }

        private void txtAnio_TextChanged(object sender, EventArgs e)
        {

        }

        private void saliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
