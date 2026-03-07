using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmbienteGrafico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtN1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtN2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            // Declar as variáveis e converter os valores dos TextBox para inteiro
            int n1 = Convert.ToInt32(txtN1.Text);
            int n2 = Convert.ToInt32(txtN2.Text);

            // Realizar a soma
            int resultado = n1 + n2;

            //Mostrar o resultado na caixa de texto
            txtResultado.Text = resultado.ToString();
        }

        private void txtResultado_TextChanged(object sender, EventArgs e)
        {

        }
    }
        
}
