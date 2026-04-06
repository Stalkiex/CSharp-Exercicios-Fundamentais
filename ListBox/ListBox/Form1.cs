using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBox
{
    public partial class form : Form
    {
        

        public form()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtAdiciona_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdiciona_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Add(txtAdiciona.Text);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Remove(txtAdiciona.Text);
        }

        private void txtRemove_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInicializa_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Add("Ana");
            lstNomes.Items.Add("Diogo");
            lstNomes.Items.Add("Laureana");
        }

        private void txtLimpa_Click(object sender, EventArgs e)
        {
            lstNomes.Items.Clear();
        }

        private void btnLimpaTexto_Click(object sender, EventArgs e)
        {
            txtAdiciona.Clear();
            txtAntigo.Clear();
            txtNovo.Clear();
            txtRemove.Clear();

        }

        private void txtAntigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNovo_TextChanged(object sender, EventArgs e)
        {

        }


        //Criar método para percorrer a lista e encontrar a posição de um nome
        int DevolvePosição(string nome)

        {
            for (int i = 0; i < lstNomes.Items.Count; i++)

            {
                if (lstNomes.Items[i].ToString() == nome)

                {
                    return i;

                }
            }
            return -1; ;
        }

        
        void AdicionarRemovidos(string nome)

        {
            for (int i = 0; i < lstNomes.Items.Count; i++) // Percorre a ListBox
        {                int pos = DevolvePosição("Removido");


                if (pos >= 0)
                {
                    lstNomes.Items.Add(nome);
                }

                else
                {
                    lstNomes.Items.Add("Removido");

                    lstNomes.Items.Add(nome);
                }

        }

       }

        
        private void btnAltera_Click(object sender, EventArgs e)
        {
            int pos = DevolvePosição(txtAntigo.Text);

            {
                if (pos >= 0)
                {
                    lstNomes.Items[pos] = txtNovo.Text;
                }
                else

                {
                    MessageBox.Show("Nome não Existe!");
                }

            }

        }
    }
}
