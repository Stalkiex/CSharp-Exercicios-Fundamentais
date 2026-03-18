using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //Adicionar cidades na Combo Box
            cboCidades.Items.Add("Braga");
            cboCidades.Items.Add("Porto");
            cboCidades.Items.Add("Aveiro");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cboCidades_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string lista = "";

            if (cboCidades.SelectedIndex != -1)
            {
                lista += cboCidades.SelectedItem.ToString();
            }
            else
            {
                lista += "Nenhuma cidade selecionada";
            }

            txtEscolhida.Text = lista;
        }

        private void txtEscolhida_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
