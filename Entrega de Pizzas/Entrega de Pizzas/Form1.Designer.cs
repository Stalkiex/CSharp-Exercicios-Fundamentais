namespace Entrega_de_Pizzas
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cboPizza = new System.Windows.Forms.ComboBox();
            this.lblPreco = new System.Windows.Forms.Label();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.txtPrecoFinalPizza = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // cboPizza
            // 
            this.cboPizza.FormattingEnabled = true;
            this.cboPizza.Location = new System.Drawing.Point(137, 160);
            this.cboPizza.Name = "cboPizza";
            this.cboPizza.Size = new System.Drawing.Size(186, 33);
            this.cboPizza.TabIndex = 0;
            this.cboPizza.SelectedIndexChanged += new System.EventHandler(this.cboPizza_SelectedIndexChanged);
            // 
            // lblPreco
            // 
            this.lblPreco.AutoSize = true;
            this.lblPreco.Location = new System.Drawing.Point(406, 160);
            this.lblPreco.Name = "lblPreco";
            this.lblPreco.Size = new System.Drawing.Size(0, 25);
            this.lblPreco.TabIndex = 1;
            this.lblPreco.Click += new System.EventHandler(this.lblPreco_Click);
            // 
            // txtQuantidade
            // 
            this.txtQuantidade.Location = new System.Drawing.Point(628, 154);
            this.txtQuantidade.Name = "txtQuantidade";
            this.txtQuantidade.Size = new System.Drawing.Size(217, 31);
            this.txtQuantidade.TabIndex = 2;
            this.txtQuantidade.TextChanged += new System.EventHandler(this.txtQuantidade_TextChanged);
            // 
            // txtPrecoFinalPizza
            // 
            this.txtPrecoFinalPizza.Location = new System.Drawing.Point(955, 154);
            this.txtPrecoFinalPizza.Name = "txtPrecoFinalPizza";
            this.txtPrecoFinalPizza.Size = new System.Drawing.Size(224, 31);
            this.txtPrecoFinalPizza.TabIndex = 3;
            this.txtPrecoFinalPizza.TextChanged += new System.EventHandler(this.txtPrecoFinalPizza_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1402, 913);
            this.Controls.Add(this.txtPrecoFinalPizza);
            this.Controls.Add(this.txtQuantidade);
            this.Controls.Add(this.lblPreco);
            this.Controls.Add(this.cboPizza);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboPizza;
        private System.Windows.Forms.Label lblPreco;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.TextBox txtPrecoFinalPizza;
    }
}

