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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PersonalizarDiseno(); // Aplicamos el nuevo diseño al arrancar
        }

        // MÉTODO AÑADIDO PARA SOLUCIONAR EL ERROR DE Form1_Load
        private void Form1_Load(object sender, EventArgs e)
        {
            // Este método debe estar presente porque el diseñador lo está buscando.
            // Lo dejamos vacío, ya que el diseño lo aplicamos en el constructor (PersonalizarDiseno()).
        }

        // --- LÓGICA DE DISEÑO (NUEVA) ---
        private void PersonalizarDiseno()
        {
            // 1. Fondo de la ventana (Gris Oscuro Elegante)
            this.BackColor = Color.FromArgb(45, 52, 54);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Menú de Programas - Diseño Moderno";

            // 2. Estilizar la etiqueta del título
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            label1.TextAlign = ContentAlignment.MiddleCenter;

            // 3. Estilizar los botones (Llamamos a una función para no repetir código)
            // Colores fríos (Azul) para la columna izquierda
            EstilizarBoton(button1, Color.FromArgb(9, 132, 227));
            EstilizarBoton(button2, Color.FromArgb(9, 132, 227));
            EstilizarBoton(button3, Color.FromArgb(9, 132, 227));
            EstilizarBoton(button4, Color.FromArgb(9, 132, 227));
            EstilizarBoton(button5, Color.FromArgb(9, 132, 227));

            // Colores verdes/menta para la columna derecha
            EstilizarBoton(button6, Color.FromArgb(0, 184, 148));
            EstilizarBoton(button7, Color.FromArgb(0, 184, 148));
            EstilizarBoton(button8, Color.FromArgb(0, 184, 148));
            EstilizarBoton(button9, Color.FromArgb(0, 184, 148));
            EstilizarBoton(button10, Color.FromArgb(0, 184, 148));
        }

        private void EstilizarBoton(Button btn, Color colorFondo)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = colorFondo;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 35;

            // Evento para cambiar de color cuando el mouse pasa por encima
            btn.MouseEnter += (sender, e) => {
                // Aclara el color para el efecto hover
                btn.BackColor = ControlPaint.Light(colorFondo);
            };

            // Evento para volver al color original cuando el mouse sale
            btn.MouseLeave += (sender, e) => {
                btn.BackColor = colorFondo;
            };
        }

        // --- TUS BOTONES ORIGINALES (LÓGICA INTACTA) ---

        // MÉTODO AÑADIDO PARA SOLUCIONAR EL ERROR DE pictureBox
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Este método debe existir para que el diseñador no falle.
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Este estaba vacío en tu código original
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form2 pograma1 = new Form2();
            pograma1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 pograma2 = new Form3();
            pograma2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 pograma3 = new Form4();
            pograma3.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form5 pograma4 = new Form5();
            pograma4.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form6 pograma5 = new Form6();
            pograma5.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form7 pograma6 = new Form7();
            pograma6.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form8 pograma7 = new Form8();
            pograma7.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form9 pograma8 = new Form9();
            pograma8.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form10 pograma9 = new Form10();
            pograma9.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form11 pograma10 = new Form11();
            pograma10.Show();
        }

        private void autorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Autor nombre = new Autor();
            nombre.Show();
        }
    }
}