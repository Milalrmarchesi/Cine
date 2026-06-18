using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cine
{
    public partial class Cartelera : Form
    {
        int imagenActual = 0;
        Image[] imagenes;

        string asientoSeleccionado = "";
        Button botonAsientoAnterior = null;

        public Cartelera()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboPelicula.Items.Add("Lilo y Stitch");
            cboPelicula.Items.Add("Minecraft");
            cboPelicula.Items.Add("Misión Imposible");

            cboSala.Items.Add("2D");
            cboSala.Items.Add("3D");
            cboSala.Items.Add("XD");

            cboHorario.Items.Add("14:00");
            cboHorario.Items.Add("17:00");
            cboHorario.Items.Add("20:00");


            imagenes = new Image[3];

            imagenes[0] = Image.FromFile(@"C:\Users\mila\OneDrive\Documentos\Visual Studio 2010\Projects\Cine\Cine\Banner-scary-movie-entrada.png");
            imagenes[1] = Image.FromFile(@"C:\Users\mila\OneDrive\Documentos\Visual Studio 2010\Projects\Cine\Cine\Banner-Toy-Story-anticipada-4d.png");
            imagenes[2] = Image.FromFile(@"C:\Users\mila\OneDrive\Documentos\Visual Studio 2010\Projects\Cine\Cine\Side-Banner-Amos-del-universo-entrada-4D.png");

            picCartelera.Image = imagenes[0];
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            imagenActual++;

            if (imagenActual >= imagenes.Length)
            {
                imagenActual = 0;
            }

            picCartelera.Image = imagenes[imagenActual];
        }
        private void SeleccionarAsiento(Button boton)
        {
            if (botonAsientoAnterior != null)
            {
                botonAsientoAnterior.BackColor = SystemColors.Control;
            }

            asientoSeleccionado = boton.Text;

            lblAsientoSeleccionado.Text = "Asiento seleccionado: " + asientoSeleccionado;

            boton.BackColor = Color.LightGreen;

            botonAsientoAnterior = boton;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnA1);
        }

        private void btnA2_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnA2);
        }

        private void btnA3_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnA3);
        }

        private void btnA4_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnA4);
        }

        private void btnA5_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnA5);
        }

        private void btnA6_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnA6);
        }

        private void btnB1_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnB1);
        }

        private void btnB2_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnB2);
        }

        private void btnB3_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnB3);
        }

        private void btnB4_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnB4);
        }

        private void btnB5_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnB5);
        }

        private void btnB6_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnB6);
        }

        private void btnC1_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnC1);
        }

        private void btnC2_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnC2);
        }

        private void btnC3_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnC3);
        }

        private void btnC4_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnC4);
        }

        private void btnC5_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnC5);
        }

        private void btnC6_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnC6);
        }

        private void btnD1_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnD1);
        }

        private void btnD2_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnD2);
        }

        private void btnD3_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnD3);
        }

        private void btnD4_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnD4);
        }

        private void btnD5_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnD5);
        }

        private void btnD6_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnD6);
        }

        private void btnE1_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnE1);
        }

        private void btnE2_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnE2);
        }

        private void btnE3_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnE3);
        }

        private void btnE4_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnE4);
        }

        private void btnE5_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnE5);
        }

        private void btnE6_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnE6);
        }

        private void btnF1_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnF1);
        }

        private void btnF2_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnF2);
        }

        private void btnF3_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnF3);
        }

        private void btnF4_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnF4);
        }

        private void btnF5_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnF5);
        }

        private void btnF6_Click(object sender, EventArgs e)
        {
            SeleccionarAsiento(btnF6);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblPelicula_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cboPelicula.SelectedIndex = -1;
            cboSala.SelectedIndex = -1;
            cboHorario.SelectedIndex = -1;

            asientoSeleccionado = "";
            lblAsientoSeleccionado.Text = "Asiento seleccionado:";

            if (botonAsientoAnterior != null)
            {
                botonAsientoAnterior.BackColor = SystemColors.Control;
                botonAsientoAnterior = null;
            }
        }
    }
}
