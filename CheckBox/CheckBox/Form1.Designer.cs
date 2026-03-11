namespace CheckBox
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
            this.chkCiclismo = new System.Windows.Forms.CheckBox();
            this.chkCorrida = new System.Windows.Forms.CheckBox();
            this.chkNatacao = new System.Windows.Forms.CheckBox();
            this.txtSelecionados = new System.Windows.Forms.TextBox();
            this.txtQuais = new System.Windows.Forms.TextBox();
            this.lblSelecionados = new System.Windows.Forms.Label();
            this.lblQuais = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // chkCiclismo
            // 
            this.chkCiclismo.AutoSize = true;
            this.chkCiclismo.Location = new System.Drawing.Point(338, 196);
            this.chkCiclismo.Name = "chkCiclismo";
            this.chkCiclismo.Size = new System.Drawing.Size(125, 29);
            this.chkCiclismo.TabIndex = 0;
            this.chkCiclismo.Text = "Ciclismo";
            this.chkCiclismo.UseVisualStyleBackColor = true;
            this.chkCiclismo.CheckedChanged += new System.EventHandler(this.chkCiclismo_CheckedChanged);
            // 
            // chkCorrida
            // 
            this.chkCorrida.AutoSize = true;
            this.chkCorrida.Location = new System.Drawing.Point(338, 254);
            this.chkCorrida.Name = "chkCorrida";
            this.chkCorrida.Size = new System.Drawing.Size(114, 29);
            this.chkCorrida.TabIndex = 1;
            this.chkCorrida.Text = "Corrida";
            this.chkCorrida.UseVisualStyleBackColor = true;
            this.chkCorrida.CheckedChanged += new System.EventHandler(this.chkCorrida_CheckedChanged);
            // 
            // chkNatacao
            // 
            this.chkNatacao.AutoSize = true;
            this.chkNatacao.Location = new System.Drawing.Point(338, 318);
            this.chkNatacao.Name = "chkNatacao";
            this.chkNatacao.Size = new System.Drawing.Size(124, 29);
            this.chkNatacao.TabIndex = 2;
            this.chkNatacao.Text = "Natação";
            this.chkNatacao.UseVisualStyleBackColor = true;
            this.chkNatacao.CheckedChanged += new System.EventHandler(this.chkNatacao_CheckedChanged);
            // 
            // txtSelecionados
            // 
            this.txtSelecionados.Location = new System.Drawing.Point(459, 431);
            this.txtSelecionados.Name = "txtSelecionados";
            this.txtSelecionados.Size = new System.Drawing.Size(201, 31);
            this.txtSelecionados.TabIndex = 3;
            // 
            // txtQuais
            // 
            this.txtQuais.Location = new System.Drawing.Point(459, 514);
            this.txtQuais.Name = "txtQuais";
            this.txtQuais.Size = new System.Drawing.Size(200, 31);
            this.txtQuais.TabIndex = 4;
            // 
            // lblSelecionados
            // 
            this.lblSelecionados.AutoSize = true;
            this.lblSelecionados.Location = new System.Drawing.Point(310, 434);
            this.lblSelecionados.Name = "lblSelecionados";
            this.lblSelecionados.Size = new System.Drawing.Size(142, 25);
            this.lblSelecionados.TabIndex = 5;
            this.lblSelecionados.Text = "Selecionados";
            // 
            // lblQuais
            // 
            this.lblQuais.AutoSize = true;
            this.lblQuais.Location = new System.Drawing.Point(357, 514);
            this.lblQuais.Name = "lblQuais";
            this.lblQuais.Size = new System.Drawing.Size(80, 25);
            this.lblQuais.TabIndex = 6;
            this.lblQuais.Text = "Quais?";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 937);
            this.Controls.Add(this.lblQuais);
            this.Controls.Add(this.lblSelecionados);
            this.Controls.Add(this.txtQuais);
            this.Controls.Add(this.txtSelecionados);
            this.Controls.Add(this.chkNatacao);
            this.Controls.Add(this.chkCorrida);
            this.Controls.Add(this.chkCiclismo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkCiclismo;
        private System.Windows.Forms.CheckBox chkCorrida;
        private System.Windows.Forms.CheckBox chkNatacao;
        private System.Windows.Forms.TextBox txtSelecionados;
        private System.Windows.Forms.TextBox txtQuais;
        private System.Windows.Forms.Label lblSelecionados;
        private System.Windows.Forms.Label lblQuais;
    }
}

