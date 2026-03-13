using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckBoxTry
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

        //Criar um método que receba o que foi checked e que coloque lá
        void AtualizarResultado()
        {
            int qual = 0;


            txtQuais.Text = "";

            if (chkPersonalidade.Checked)
            {
                //Fazer aparecer na TextBox
                txtQuais.Text += "Personalidade, ";
                qual++; //Adicionar mais um
                
            }
            if (chkStyle.Checked)
            {
                //Fazer aparecer na TextBox
                txtQuais.Text += "Estilo, ";
                qual++; //Adicionar mais um
            }
            if (chkDick.Checked)
            {
                //Fazer aparecer na TextBox
                txtQuais.Text += "Sentido de humor";
                qual++; //Adicionar mais um
            }

            txtQuantasQualidades.Text = qual.ToString();
        }
        private void chkPersonalidade_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarResultado();
        }

        private void chkStyle_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarResultado();
        }

        private void chkDick_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarResultado();
        }

        private void txtQuantasQualidades_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQuais_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
