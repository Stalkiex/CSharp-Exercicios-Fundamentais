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
            this.lblExtras = new System.Windows.Forms.Label();
            this.chkExtraQueijo = new System.Windows.Forms.CheckBox();
            this.chkPimentos = new System.Windows.Forms.CheckBox();
            this.chkMolhoEspecial = new System.Windows.Forms.CheckBox();
            this.lblDesconto = new System.Windows.Forms.Label();
            this.rbtSemDesconto = new System.Windows.Forms.RadioButton();
            this.rbtComDesconto = new System.Windows.Forms.RadioButton();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cboPizza
            // 
            this.cboPizza.FormattingEnabled = true;
            this.cboPizza.Location = new System.Drawing.Point(137, 60);
            this.cboPizza.Name = "cboPizza";
            this.cboPizza.Size = new System.Drawing.Size(186, 33);
            this.cboPizza.TabIndex = 0;
            this.cboPizza.SelectedIndexChanged += new System.EventHandler(this.cboPizza_SelectedIndexChanged);
            // 
            // lblPreco
            // 
            this.lblPreco.AutoSize = true;
            this.lblPreco.Location = new System.Drawing.Point(406, 65);
            this.lblPreco.Name = "lblPreco";
            this.lblPreco.Size = new System.Drawing.Size(0, 25);
            this.lblPreco.TabIndex = 1;
            this.lblPreco.Click += new System.EventHandler(this.lblPreco_Click);
            // 
            // txtQuantidade
            // 
            this.txtQuantidade.Location = new System.Drawing.Point(628, 60);
            this.txtQuantidade.Name = "txtQuantidade";
            this.txtQuantidade.Size = new System.Drawing.Size(217, 31);
            this.txtQuantidade.TabIndex = 2;
            this.txtQuantidade.TextChanged += new System.EventHandler(this.txtQuantidade_TextChanged);
            // 
            // txtPrecoFinalPizza
            // 
            this.txtPrecoFinalPizza.Location = new System.Drawing.Point(955, 60);
            this.txtPrecoFinalPizza.Name = "txtPrecoFinalPizza";
            this.txtPrecoFinalPizza.ReadOnly = true;
            this.txtPrecoFinalPizza.Size = new System.Drawing.Size(224, 31);
            this.txtPrecoFinalPizza.TabIndex = 3;
            this.txtPrecoFinalPizza.TextChanged += new System.EventHandler(this.txtPrecoFinalPizza_TextChanged);
            // 
            // lblExtras
            // 
            this.lblExtras.AutoSize = true;
            this.lblExtras.Location = new System.Drawing.Point(137, 160);
            this.lblExtras.Name = "lblExtras";
            this.lblExtras.Size = new System.Drawing.Size(75, 25);
            this.lblExtras.TabIndex = 4;
            this.lblExtras.Text = "Extras:";
            // 
            // chkExtraQueijo
            // 
            this.chkExtraQueijo.AutoSize = true;
            this.chkExtraQueijo.Location = new System.Drawing.Point(137, 200);
            this.chkExtraQueijo.Name = "chkExtraQueijo";
            this.chkExtraQueijo.Size = new System.Drawing.Size(174, 29);
            this.chkExtraQueijo.TabIndex = 5;
            this.chkExtraQueijo.Text = "Extra-queijo (+1€)";
            this.chkExtraQueijo.UseVisualStyleBackColor = true;
            this.chkExtraQueijo.CheckedChanged += new System.EventHandler(this.chkExtras_CheckedChanged);
            // 
            // chkPimentos
            // 
            this.chkPimentos.AutoSize = true;
            this.chkPimentos.Location = new System.Drawing.Point(137, 240);
            this.chkPimentos.Name = "chkPimentos";
            this.chkPimentos.Size = new System.Drawing.Size(152, 29);
            this.chkPimentos.TabIndex = 6;
            this.chkPimentos.Text = "Pimentos (+2€)";
            this.chkPimentos.UseVisualStyleBackColor = true;
            this.chkPimentos.CheckedChanged += new System.EventHandler(this.chkExtras_CheckedChanged);
            // 
            // chkMolhoEspecial
            // 
            this.chkMolhoEspecial.AutoSize = true;
            this.chkMolhoEspecial.Location = new System.Drawing.Point(137, 280);
            this.chkMolhoEspecial.Name = "chkMolhoEspecial";
            this.chkMolhoEspecial.Size = new System.Drawing.Size(208, 29);
            this.chkMolhoEspecial.TabIndex = 7;
            this.chkMolhoEspecial.Text = "Molho especial (+1€)";
            this.chkMolhoEspecial.UseVisualStyleBackColor = true;
            this.chkMolhoEspecial.CheckedChanged += new System.EventHandler(this.chkExtras_CheckedChanged);
            // 
            // lblDesconto
            // 
            this.lblDesconto.AutoSize = true;
            this.lblDesconto.Location = new System.Drawing.Point(500, 160);
            this.lblDesconto.Name = "lblDesconto";
            this.lblDesconto.Size = new System.Drawing.Size(100, 25);
            this.lblDesconto.TabIndex = 8;
            this.lblDesconto.Text = "Desconto:";
            // 
            // rbtSemDesconto
            // 
            this.rbtSemDesconto.AutoSize = true;
            this.rbtSemDesconto.Checked = true;
            this.rbtSemDesconto.Location = new System.Drawing.Point(500, 200);
            this.rbtSemDesconto.Name = "rbtSemDesconto";
            this.rbtSemDesconto.Size = new System.Drawing.Size(140, 29);
            this.rbtSemDesconto.TabIndex = 9;
            this.rbtSemDesconto.TabStop = true;
            this.rbtSemDesconto.Text = "Sem desconto";
            this.rbtSemDesconto.UseVisualStyleBackColor = true;
            this.rbtSemDesconto.CheckedChanged += new System.EventHandler(this.rbtDesconto_CheckedChanged);
            // 
            // rbtComDesconto
            // 
            this.rbtComDesconto.AutoSize = true;
            this.rbtComDesconto.Location = new System.Drawing.Point(500, 240);
            this.rbtComDesconto.Name = "rbtComDesconto";
            this.rbtComDesconto.Size = new System.Drawing.Size(200, 29);
            this.rbtComDesconto.TabIndex = 10;
            this.rbtComDesconto.Text = "Com desconto (10%)";
            this.rbtComDesconto.UseVisualStyleBackColor = true;
            this.rbtComDesconto.CheckedChanged += new System.EventHandler(this.rbtDesconto_CheckedChanged);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(137, 340);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(150, 40);
            this.btnCalcular.TabIndex = 11;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1402, 913);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.rbtComDesconto);
            this.Controls.Add(this.rbtSemDesconto);
            this.Controls.Add(this.lblDesconto);
            this.Controls.Add(this.chkMolhoEspecial);
            this.Controls.Add(this.chkPimentos);
            this.Controls.Add(this.chkExtraQueijo);
            this.Controls.Add(this.lblExtras);
            this.Controls.Add(this.txtPrecoFinalPizza);
            this.Controls.Add(this.txtQuantidade);
            this.Controls.Add(this.lblPreco);
            this.Controls.Add(this.cboPizza);
            this.Name = "Form1";
            this.Text = "Entrega de Pizzas";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboPizza;
        private System.Windows.Forms.Label lblPreco;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.TextBox txtPrecoFinalPizza;
        private System.Windows.Forms.Label lblExtras;
        private System.Windows.Forms.CheckBox chkExtraQueijo;
        private System.Windows.Forms.CheckBox chkPimentos;
        private System.Windows.Forms.CheckBox chkMolhoEspecial;
        private System.Windows.Forms.Label lblDesconto;
        private System.Windows.Forms.RadioButton rbtSemDesconto;
        private System.Windows.Forms.RadioButton rbtComDesconto;
        private System.Windows.Forms.Button btnCalcular;
    }
}
