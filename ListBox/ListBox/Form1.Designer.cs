namespace ListBox
{
    partial class form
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
            this.lstNomes = new System.Windows.Forms.ListBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtAdiciona = new System.Windows.Forms.TextBox();
            this.btnAdiciona = new System.Windows.Forms.Button();
            this.txtRemove = new System.Windows.Forms.TextBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.txtAntigo = new System.Windows.Forms.TextBox();
            this.txtNovo = new System.Windows.Forms.TextBox();
            this.btnAltera = new System.Windows.Forms.Button();
            this.txtLimpa = new System.Windows.Forms.Button();
            this.btnInicializa = new System.Windows.Forms.Button();
            this.btnLimpaTexto = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstNomes
            // 
            this.lstNomes.FormattingEnabled = true;
            this.lstNomes.ItemHeight = 25;
            this.lstNomes.Location = new System.Drawing.Point(932, 99);
            this.lstNomes.Name = "lstNomes";
            this.lstNomes.Size = new System.Drawing.Size(589, 754);
            this.lstNomes.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(0, 0);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 31);
            this.textBox1.TabIndex = 1;
            // 
            // txtAdiciona
            // 
            this.txtAdiciona.Location = new System.Drawing.Point(159, 154);
            this.txtAdiciona.Name = "txtAdiciona";
            this.txtAdiciona.Size = new System.Drawing.Size(269, 31);
            this.txtAdiciona.TabIndex = 2;
            this.txtAdiciona.TextChanged += new System.EventHandler(this.txtAdiciona_TextChanged);
            // 
            // btnAdiciona
            // 
            this.btnAdiciona.Location = new System.Drawing.Point(499, 107);
            this.btnAdiciona.Name = "btnAdiciona";
            this.btnAdiciona.Size = new System.Drawing.Size(139, 125);
            this.btnAdiciona.TabIndex = 3;
            this.btnAdiciona.Text = "Adicionar Nome";
            this.btnAdiciona.UseVisualStyleBackColor = true;
            this.btnAdiciona.Click += new System.EventHandler(this.btnAdiciona_Click);
            // 
            // txtRemove
            // 
            this.txtRemove.Location = new System.Drawing.Point(159, 330);
            this.txtRemove.Name = "txtRemove";
            this.txtRemove.Size = new System.Drawing.Size(269, 31);
            this.txtRemove.TabIndex = 4;
            this.txtRemove.TextChanged += new System.EventHandler(this.txtRemove_TextChanged);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(488, 298);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(150, 108);
            this.btnRemove.TabIndex = 5;
            this.btnRemove.Text = "Remover Nome";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // txtAntigo
            // 
            this.txtAntigo.Location = new System.Drawing.Point(159, 513);
            this.txtAntigo.Name = "txtAntigo";
            this.txtAntigo.Size = new System.Drawing.Size(269, 31);
            this.txtAntigo.TabIndex = 6;
            this.txtAntigo.TextChanged += new System.EventHandler(this.txtAntigo_TextChanged);
            // 
            // txtNovo
            // 
            this.txtNovo.Location = new System.Drawing.Point(159, 573);
            this.txtNovo.Name = "txtNovo";
            this.txtNovo.Size = new System.Drawing.Size(269, 31);
            this.txtNovo.TabIndex = 7;
            this.txtNovo.TextChanged += new System.EventHandler(this.txtNovo_TextChanged);
            // 
            // btnAltera
            // 
            this.btnAltera.Location = new System.Drawing.Point(488, 513);
            this.btnAltera.Name = "btnAltera";
            this.btnAltera.Size = new System.Drawing.Size(150, 111);
            this.btnAltera.TabIndex = 8;
            this.btnAltera.Text = "Alterar Nome";
            this.btnAltera.UseVisualStyleBackColor = true;
            this.btnAltera.Click += new System.EventHandler(this.btnAltera_Click);
            // 
            // txtLimpa
            // 
            this.txtLimpa.Location = new System.Drawing.Point(625, 718);
            this.txtLimpa.Name = "txtLimpa";
            this.txtLimpa.Size = new System.Drawing.Size(173, 135);
            this.txtLimpa.TabIndex = 9;
            this.txtLimpa.Text = "Limpar a Lista";
            this.txtLimpa.UseVisualStyleBackColor = true;
            this.txtLimpa.Click += new System.EventHandler(this.txtLimpa_Click);
            // 
            // btnInicializa
            // 
            this.btnInicializa.Location = new System.Drawing.Point(385, 718);
            this.btnInicializa.Name = "btnInicializa";
            this.btnInicializa.Size = new System.Drawing.Size(170, 135);
            this.btnInicializa.TabIndex = 10;
            this.btnInicializa.Text = "Inicializar ListBox com nomes predefinidos";
            this.btnInicializa.UseVisualStyleBackColor = true;
            this.btnInicializa.Click += new System.EventHandler(this.btnInicializa_Click);
            // 
            // btnLimpaTexto
            // 
            this.btnLimpaTexto.Location = new System.Drawing.Point(159, 718);
            this.btnLimpaTexto.Name = "btnLimpaTexto";
            this.btnLimpaTexto.Size = new System.Drawing.Size(150, 135);
            this.btnLimpaTexto.TabIndex = 11;
            this.btnLimpaTexto.Text = "Limpar as Caixas de Texto";
            this.btnLimpaTexto.UseVisualStyleBackColor = true;
            this.btnLimpaTexto.Click += new System.EventHandler(this.btnLimpaTexto_Click);
            // 
            // form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1533, 903);
            this.Controls.Add(this.btnLimpaTexto);
            this.Controls.Add(this.btnInicializa);
            this.Controls.Add(this.txtLimpa);
            this.Controls.Add(this.btnAltera);
            this.Controls.Add(this.txtNovo);
            this.Controls.Add(this.txtAntigo);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.txtRemove);
            this.Controls.Add(this.btnAdiciona);
            this.Controls.Add(this.txtAdiciona);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lstNomes);
            this.Name = "form";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstNomes;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txtAdiciona;
        private System.Windows.Forms.Button btnAdiciona;
        private System.Windows.Forms.TextBox txtRemove;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.TextBox txtAntigo;
        private System.Windows.Forms.TextBox txtNovo;
        private System.Windows.Forms.Button btnAltera;
        private System.Windows.Forms.Button txtLimpa;
        private System.Windows.Forms.Button btnInicializa;
        private System.Windows.Forms.Button btnLimpaTexto;
    }
}

