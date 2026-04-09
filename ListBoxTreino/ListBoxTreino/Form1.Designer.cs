namespace ListBoxTreino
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
            this.lstNomes = new System.Windows.Forms.ListBox();
            this.txtAdiciona = new System.Windows.Forms.TextBox();
            this.btnAdiciona = new System.Windows.Forms.Button();
            this.txtRemove = new System.Windows.Forms.TextBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.txtAntigo = new System.Windows.Forms.TextBox();
            this.txtNovo = new System.Windows.Forms.TextBox();
            this.btnAltera = new System.Windows.Forms.Button();
            this.btnInicializa = new System.Windows.Forms.Button();
            this.btnLimpa = new System.Windows.Forms.Button();
            this.btnLimpaCaixaTexto = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstNomes
            // 
            this.lstNomes.FormattingEnabled = true;
            this.lstNomes.ItemHeight = 25;
            this.lstNomes.Location = new System.Drawing.Point(1070, 22);
            this.lstNomes.Name = "lstNomes";
            this.lstNomes.Size = new System.Drawing.Size(337, 804);
            this.lstNomes.TabIndex = 0;
            this.lstNomes.SelectedIndexChanged += new System.EventHandler(this.lstNomes_SelectedIndexChanged);
            // 
            // txtAdiciona
            // 
            this.txtAdiciona.Location = new System.Drawing.Point(204, 159);
            this.txtAdiciona.Name = "txtAdiciona";
            this.txtAdiciona.Size = new System.Drawing.Size(185, 31);
            this.txtAdiciona.TabIndex = 1;
            this.txtAdiciona.TextChanged += new System.EventHandler(this.txtAdiciona_TextChanged);
            // 
            // btnAdiciona
            // 
            this.btnAdiciona.Location = new System.Drawing.Point(465, 117);
            this.btnAdiciona.Name = "btnAdiciona";
            this.btnAdiciona.Size = new System.Drawing.Size(119, 114);
            this.btnAdiciona.TabIndex = 2;
            this.btnAdiciona.Text = "Adicionar Nome";
            this.btnAdiciona.UseVisualStyleBackColor = true;
            this.btnAdiciona.Click += new System.EventHandler(this.btnAdiciona_Click);
            // 
            // txtRemove
            // 
            this.txtRemove.Location = new System.Drawing.Point(204, 333);
            this.txtRemove.Name = "txtRemove";
            this.txtRemove.Size = new System.Drawing.Size(185, 31);
            this.txtRemove.TabIndex = 3;
            this.txtRemove.TextChanged += new System.EventHandler(this.txtRemove_TextChanged);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(465, 306);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(119, 85);
            this.btnRemove.TabIndex = 4;
            this.btnRemove.Text = "Remove nome";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // txtAntigo
            // 
            this.txtAntigo.Location = new System.Drawing.Point(204, 492);
            this.txtAntigo.Name = "txtAntigo";
            this.txtAntigo.Size = new System.Drawing.Size(185, 31);
            this.txtAntigo.TabIndex = 5;
            this.txtAntigo.TextChanged += new System.EventHandler(this.txtAntigo_TextChanged);
            // 
            // txtNovo
            // 
            this.txtNovo.Location = new System.Drawing.Point(204, 560);
            this.txtNovo.Name = "txtNovo";
            this.txtNovo.Size = new System.Drawing.Size(185, 31);
            this.txtNovo.TabIndex = 6;
            this.txtNovo.TextChanged += new System.EventHandler(this.txtNovo_TextChanged);
            // 
            // btnAltera
            // 
            this.btnAltera.Location = new System.Drawing.Point(465, 492);
            this.btnAltera.Name = "btnAltera";
            this.btnAltera.Size = new System.Drawing.Size(106, 99);
            this.btnAltera.TabIndex = 7;
            this.btnAltera.Text = "Alterar Nome";
            this.btnAltera.UseVisualStyleBackColor = true;
            this.btnAltera.Click += new System.EventHandler(this.btnAltera_Click);
            // 
            // btnInicializa
            // 
            this.btnInicializa.Location = new System.Drawing.Point(509, 689);
            this.btnInicializa.Name = "btnInicializa";
            this.btnInicializa.Size = new System.Drawing.Size(119, 108);
            this.btnInicializa.TabIndex = 8;
            this.btnInicializa.Text = "Inicializa Nomes";
            this.btnInicializa.UseVisualStyleBackColor = true;
            this.btnInicializa.Click += new System.EventHandler(this.btnInicializa_Click);
            // 
            // btnLimpa
            // 
            this.btnLimpa.Location = new System.Drawing.Point(771, 689);
            this.btnLimpa.Name = "btnLimpa";
            this.btnLimpa.Size = new System.Drawing.Size(101, 108);
            this.btnLimpa.TabIndex = 9;
            this.btnLimpa.Text = "Limpar Nomes";
            this.btnLimpa.UseVisualStyleBackColor = true;
            this.btnLimpa.Click += new System.EventHandler(this.btnLimpa_Click);
            // 
            // btnLimpaCaixaTexto
            // 
            this.btnLimpaCaixaTexto.Location = new System.Drawing.Point(276, 689);
            this.btnLimpaCaixaTexto.Name = "btnLimpaCaixaTexto";
            this.btnLimpaCaixaTexto.Size = new System.Drawing.Size(113, 108);
            this.btnLimpaCaixaTexto.TabIndex = 10;
            this.btnLimpaCaixaTexto.Text = "Limpa as caixas de Texto";
            this.btnLimpaCaixaTexto.UseVisualStyleBackColor = true;
            this.btnLimpaCaixaTexto.Click += new System.EventHandler(this.btnLimpaCaixaTexto_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1430, 853);
            this.Controls.Add(this.btnLimpaCaixaTexto);
            this.Controls.Add(this.btnLimpa);
            this.Controls.Add(this.btnInicializa);
            this.Controls.Add(this.btnAltera);
            this.Controls.Add(this.txtNovo);
            this.Controls.Add(this.txtAntigo);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.txtRemove);
            this.Controls.Add(this.btnAdiciona);
            this.Controls.Add(this.txtAdiciona);
            this.Controls.Add(this.lstNomes);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstNomes;
        private System.Windows.Forms.TextBox txtAdiciona;
        private System.Windows.Forms.Button btnAdiciona;
        private System.Windows.Forms.TextBox txtRemove;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.TextBox txtAntigo;
        private System.Windows.Forms.TextBox txtNovo;
        private System.Windows.Forms.Button btnAltera;
        private System.Windows.Forms.Button btnInicializa;
        private System.Windows.Forms.Button btnLimpa;
        private System.Windows.Forms.Button btnLimpaCaixaTexto;
    }
}

