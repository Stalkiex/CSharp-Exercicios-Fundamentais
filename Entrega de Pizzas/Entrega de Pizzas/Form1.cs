using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Entrega_de_Pizzas
{
    public partial class Form1 : Form
    {
        // preço base da pizza selecionada, guardado para os cálculos dos extras/desconto
        int precoPizza = 0;

        public Form1()
        {
            InitializeComponent();

            //Adicionar as Pizzas
            cboPizza.Items.Add("Carbonara");
            cboPizza.Items.Add("Ananas");
            cboPizza.Items.Add("Anchovas");
        }

        //Método principal: calcula o preço final (pizza x quantidade + extras - desconto)
        void AssociarPizza()
        {
            int quantidade = 0;
            int precoFinalPizza = 0;
            int valorExtras = 0;

            if (cboPizza.Text == "Carbonara")
            {
                lblPreco.Text = "Preço 10€";
                precoPizza = 10;
            }
            if (cboPizza.Text == "Ananas")
            {
                lblPreco.Text = "Preço 12€";
                precoPizza = 12;
            }
            if (cboPizza.Text == "Anchovas")
            {
                lblPreco.Text = "Preço 11€";
                precoPizza = 11;
            }

            if (txtQuantidade.Text == "")
            {
                lblPreco.Text = "Introduza a quantidade!";
                txtPrecoFinalPizza.Text = "";
                return;
            }

            //Converter o texto de quantidade para int
            quantidade = Convert.ToInt32(txtQuantidade.Text);

            //Apurar os extras
            if (chkExtraQueijo.Checked) valorExtras += 1;
            if (chkPimentos.Checked) valorExtras += 2;
            if (chkMolhoEspecial.Checked) valorExtras += 1;

            //Preço final da Pizza (base x quantidade + extras)
            precoFinalPizza = precoPizza * quantidade + valorExtras;

            //Aplicar desconto de 10%, se selecionado
            if (rbtComDesconto.Checked)
            {
                precoFinalPizza = precoFinalPizza - (precoFinalPizza * 10 / 100);
            }

            txtPrecoFinalPizza.Text = precoFinalPizza.ToString();
        }

        private void cboPizza_SelectedIndexChanged(object sender, EventArgs e)
        {
            AssociarPizza();
        }

        private void chkExtras_CheckedChanged(object sender, EventArgs e)
        {
            AssociarPizza();
        }

        private void rbtDesconto_CheckedChanged(object sender, EventArgs e)
        {
            AssociarPizza();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            AssociarPizza();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //inicializar a pizza e o desconto por omissão
            cboPizza.SelectedIndex = 0;
            rbtSemDesconto.Checked = true;
        }

        private void lblPreco_Click(object sender, EventArgs e)
        {

        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {
            AssociarPizza();
        }

        private void txtPrecoFinalPizza_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
