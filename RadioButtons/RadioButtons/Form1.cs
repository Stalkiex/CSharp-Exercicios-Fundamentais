using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RadioButtons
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

        private void rbbMasculino_CheckedChanged(object sender, EventArgs e)
        {
            if (rbbMasculino.Checked)
            {
                txtSexo.Text = "Masculino";
            }

        }

        private void rbdFeminino_CheckedChanged(object sender, EventArgs e)
        {
            if (rbdFeminino.Checked)
            {
                txtSexo.Text = "Feminino";
            }
        }

        private void txtSexo_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            rbbMasculino.Checked = false;
            rbdFeminino.Checked = false;
            txtSexo.Text = "";
        }
    }
}
