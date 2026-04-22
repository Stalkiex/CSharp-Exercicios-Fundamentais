using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shrek
{
    public partial class Form1 : Form
    {
        string nome;
        int ano;
        double valor;
        double resultado;

        public Form1()
        {
            InitializeComponent();

            //Cidades da Combo Box
            cboCidade.Items.Add("Amares");
            cboCidade.Items.Add("Braga");
            cboCidade.Items.Add("Guimarães");
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
           //Nome vai tomar valor da text box
           nome = txtNome.Text;
        }

        private void txtAno_TextChanged(object sender, EventArgs e)
        {
            //Converto porque é ano e atribuo a text box como valor da variavel
            ano = Convert.ToInt32(txtAno.Text);

        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {
            valor = Convert.ToInt32(txtValor.Text);
        }

        private void chkDescontoEscalao_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkDescontoSocio_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkAgravamento_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbSim_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbNao_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cboCidade_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void calculations()
        {
            resultado = valor;

            //Desconto de Ano de Nascimento
            if (ano >= 2000)
            {
                double desconto;

                desconto = valor * 10;
                desconto = desconto / 100;

                resultado = resultado - desconto;
            }

            //Desconto de Escalão
            if (chkDescontoEscalao.Checked)
            {
                double desconto;

                desconto = valor * 10;
                desconto = desconto / 100;

                resultado = resultado - desconto;
            }

            //Desconto de Socio
            if (chkDescontoSocio.Checked)
            {
                double desconto;

                desconto = valor * 5;
                desconto = desconto / 100;

                resultado = resultado - desconto;
            }

            //Desconto de Agravamento
            if (chkAgravamento.Checked)
            {
                resultado = resultado + 12;
            }

            //Descontos por Distrito
            if (rdbSim.Checked)
            {
                double desconto;

                desconto = valor * 1;
                desconto = desconto / 100;

                resultado = resultado - desconto;
            }

            if (cboCidade.Text == "Amares")
            {
                double desconto;

                desconto = valor * 20;
                desconto = desconto / 100;

                resultado = resultado - desconto;
            }

            txtCalcular.Text = Convert.ToString(resultado);
          
        }


        private void btnCalcular_Click(object sender, EventArgs e)
        {

            calculations();
        }
    }
}
