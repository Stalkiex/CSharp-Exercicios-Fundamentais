using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBoxTreino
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

        private void lstNomes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAdiciona_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdiciona_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Add(txtAdiciona.Text);
        }

        private void txtRemove_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Remove(txtRemove.Text);
        }

        private void txtAntigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNovo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAltera_Click(object sender, EventArgs e)
        {
            string nomeAntigo = txtAntigo.Text;

            int posicao = lstNomes.Items.IndexOf(nomeAntigo);

            if (posicao != -1)
            {
                lstNomes.Items[posicao] = txtNovo.Text;
            }
            else
            {
                txtAntigo.Text = "Nome não Encontrado";
            }
        }


        private void btnInicializa_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Add("Anabela");
            lstNomes.Items.Add("António");
            lstNomes.Items.Add("Laureana");
        }

        private void btnLimpa_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Clear();
        }

        private void btnLimpaCaixaTexto_Click(object sender, EventArgs e)
        {
            txtAdiciona.Clear();
            txtAntigo.Clear();
            txtNovo.Clear();
            txtRemove.Clear();
        }
    }
}
