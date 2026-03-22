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
        public Form1()
        {
            InitializeComponent();

            //Adicionar as Pizza
            cboPizza.Items.Add("Carbonara");
            cboPizza.Items.Add("Ananas");
            cboPizza.Items.Add("Anchovas");
        }

        //Método para fazer os cálculos e fazer por partes
        void AssociarPizza()
        {
            int precoPizza = 0;
            int quantidade = 0;
            int precoFinalPizza = 0;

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

            //Preço final da Pizza
            precoFinalPizza = precoPizza * quantidade;

            txtPrecoFinalPizza.Text = precoFinalPizza.ToString();

          

        }

        private void cboPizza_SelectedIndexChanged(object sender, EventArgs e)
        {
            AssociarPizza();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblPreco_Click(object sender, EventArgs e)
        {
            
        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtPrecoFinalPizza_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
