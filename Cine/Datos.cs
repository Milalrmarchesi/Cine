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
    public partial class Datos : Form
    {
        public Datos()
        {
            InitializeComponent();
        }

        private void txtApellido_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Datos_Load(object sender, EventArgs e)
        {
            cboPago.Items.Add("Tarjeta de Crédito");
            cboPago.Items.Add("Tarjeta de Débito");
            cboPago.Items.Add("Mercado Pago");
        }

        private void btnContinuarDatos_Click(object sender, EventArgs e)
        {

        }
    }
}
