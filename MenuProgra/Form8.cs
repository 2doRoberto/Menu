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
    public partial class Form8 : Form
    {
        private TimeSpan tiempoTranscurrido = TimeSpan.Zero;
        private DateTime tiempoInicio;
        private bool estaCorriendo = false;
    
        public Form8()
        {
            InitializeComponent();
            ActualizarPantalla(); // muestra 00:00:00.0 al inicio
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (!estaCorriendo)
            {
                estaCorriendo = true;
                tiempoInicio = DateTime.Now - tiempoTranscurrido;
                tmrCronometro.Start(); // empieza el temporizador
            }
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            if (estaCorriendo)
            {
                estaCorriendo = false;
                tmrCronometro.Stop(); // pausa
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            estaCorriendo = false;
            tmrCronometro.Stop();
            tiempoTranscurrido = TimeSpan.Zero;
            lstVueltas.Items.Clear(); // limpia las vueltas
            ActualizarPantalla();
        }

        private void btnVuelta_Click(object sender, EventArgs e)
        {
            if (estaCorriendo)
            {
                string tiempoActual = tiempoTranscurrido.ToString(@"hh\:mm\:ss\.f");
                lstVueltas.Items.Add($"Vuelta {lstVueltas.Items.Count + 1}: {tiempoActual}");
                // Opcional: desplaza al final
                lstVueltas.TopIndex = lstVueltas.Items.Count - 1;
            }
        }

        private void lstVuelta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tmrCronometro_Tick(object sender, EventArgs e)
        {
            tiempoTranscurrido = DateTime.Now - tiempoInicio;
            ActualizarPantalla();
        }
       private void ActualizarPantalla()
        {
            lblTiempo.Text = tiempoTranscurrido.ToString(@"hh\:mm\:ss\.f");
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
