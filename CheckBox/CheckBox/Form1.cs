using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckBox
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

        // Método para atualizar os resultados com base nas checkboxes selecionadas
        private void AtualizarResultados()
        {
            int total = 0;
            string lista = "";

            if (chkCiclismo.Checked)
            {
                total++;
                lista += "Ciclismo ";
            }
            if (chkCorrida.Checked)
            {
                total++;
                lista += "Corrida ";
            }
            if (chkNatacao.Checked)
            {
                total++;
                lista += "Natação ";
            }

            // Atualiza os campos de texto com o total e a lista de atividades selecionadas
            txtSelecionados.Text = total.ToString();
            txtQuais.Text = lista;

        }


        private void chkCiclismo_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarResultados();
        }

        private void chkCorrida_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarResultados();
        }

        private void chkNatacao_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarResultados();
            
        }
    }
}
