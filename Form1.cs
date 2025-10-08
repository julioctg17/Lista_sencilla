using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_sencilla
{
    public partial class Form1 : Form
    {
        private Lista lista = new Lista();

        public Form1()
        {
            InitializeComponent();
        }


        private void btnInicio_Click_1(object sender, EventArgs e)
        {
            if (int.TryParse(txtDato.Text, out int valor))
            {
                lista.InsertarInicio(valor);
                txtDato.Clear();
            }
            else MessageBox.Show("Por favor ingresa un número válido.");

        }

        private void btnFinal_Click_1(object sender, EventArgs e)
        {
            if (int.TryParse(txtDato.Text, out int valor))
            {
                lista.InsertarFinal(valor);
                txtDato.Clear();
            }
            else MessageBox.Show("Por favor ingresa un número válido.");

        }

        private void btnnMostrar_Click(object sender, EventArgs e)
        {
            lstElementos.Items.Clear();
            lstElementos.Items.AddRange(lista.Mostrar());

        }
    }
}
