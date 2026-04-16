using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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

            rdbInvisible.Visible = false;
            rdbInvisible.Checked = true;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rdbMasculino.Checked = false;
            rdbFeminino.Checked = false;
            txtSexo.Text = "";
        }

  

        private void rdbMasculino_CheckedChanged(object sender, EventArgs e)
        {
           
           if (rdbMasculino.Checked)
            {
                txtSexo.Text = "Masculino";
            }
         

        }

        private void rdbFeminino_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbFeminino.Checked)
            {
                txtSexo.Text = "Feminino";
            }
         
         
        }

        private void txtSexo_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpa_Click(object sender, EventArgs e)
        {
            rdbMasculino.Checked = false;
            rdbFeminino.Checked = false;

            txtSexo.Text = "";
        }

        private void rdbInvisible_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
