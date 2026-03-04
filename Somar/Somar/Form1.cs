using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Somar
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

        private void txtN1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtN2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            int n1 = 0;
            int n2 = 0;
            int resultado = 0;

            //Converter
            n1 = Convert.ToInt32(txtN1.Text);
            n2 = Convert.ToInt32(txtN2.Text);

            resultado = n1 + n2;

            txtResultado.Text = resultado.ToString();
            
        }

        private void txtResultado_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
