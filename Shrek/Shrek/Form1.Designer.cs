namespace Shrek
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.components = new System.ComponentModel.Container();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtAno = new System.Windows.Forms.TextBox();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblAno = new System.Windows.Forms.Label();
            this.lblValor = new System.Windows.Forms.Label();
            this.chkDescontoEscalao = new System.Windows.Forms.CheckBox();
            this.chkDescontoSocio = new System.Windows.Forms.CheckBox();
            this.chkAgravamento = new System.Windows.Forms.CheckBox();
            this.rdbSim = new System.Windows.Forms.RadioButton();
            this.rdbNao = new System.Windows.Forms.RadioButton();
            this.lblReside = new System.Windows.Forms.Label();
            this.cboCidade = new System.Windows.Forms.ComboBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblConcelho = new System.Windows.Forms.Label();
            this.txtCalcular = new System.Windows.Forms.TextBox();
            this.pictureBoxShrek = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShrek)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(187, 108);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(164, 20);
            this.txtNome.TabIndex = 0;
            this.txtNome.TextChanged += new System.EventHandler(this.txtNome_TextChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtAno
            // 
            this.txtAno.Location = new System.Drawing.Point(187, 144);
            this.txtAno.Name = "txtAno";
            this.txtAno.Size = new System.Drawing.Size(84, 20);
            this.txtAno.TabIndex = 2;
            this.txtAno.TextChanged += new System.EventHandler(this.txtAno_TextChanged);
            // 
            // txtValor
            // 
            this.txtValor.Location = new System.Drawing.Point(187, 184);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(164, 20);
            this.txtValor.TabIndex = 3;
            this.txtValor.TextChanged += new System.EventHandler(this.txtValor_TextChanged);
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Location = new System.Drawing.Point(116, 106);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(51, 20);
            this.lblNome.TabIndex = 4;
            this.lblNome.Text = "Nome";
            // 
            // lblAno
            // 
            this.lblAno.AutoSize = true;
            this.lblAno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAno.Location = new System.Drawing.Point(33, 144);
            this.lblAno.Name = "lblAno";
            this.lblAno.Size = new System.Drawing.Size(148, 20);
            this.lblAno.TabIndex = 5;
            this.lblAno.Text = "Ano de Nascimento";
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValor.Location = new System.Drawing.Point(94, 182);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(87, 20);
            this.lblValor.TabIndex = 6;
            this.lblValor.Text = "Valor Base";
            // 
            // chkDescontoEscalao
            // 
            this.chkDescontoEscalao.AutoSize = true;
            this.chkDescontoEscalao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDescontoEscalao.Location = new System.Drawing.Point(187, 260);
            this.chkDescontoEscalao.Name = "chkDescontoEscalao";
            this.chkDescontoEscalao.Size = new System.Drawing.Size(233, 24);
            this.chkDescontoEscalao.TabIndex = 7;
            this.chkDescontoEscalao.Text = "Desconto de escalão? (10%)";
            this.chkDescontoEscalao.UseVisualStyleBackColor = true;
            this.chkDescontoEscalao.CheckedChanged += new System.EventHandler(this.chkDescontoEscalao_CheckedChanged);
            // 
            // chkDescontoSocio
            // 
            this.chkDescontoSocio.AutoSize = true;
            this.chkDescontoSocio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDescontoSocio.Location = new System.Drawing.Point(187, 283);
            this.chkDescontoSocio.Name = "chkDescontoSocio";
            this.chkDescontoSocio.Size = new System.Drawing.Size(206, 24);
            this.chkDescontoSocio.TabIndex = 8;
            this.chkDescontoSocio.Text = "Desconto de sócio? (5%)";
            this.chkDescontoSocio.UseVisualStyleBackColor = true;
            this.chkDescontoSocio.CheckedChanged += new System.EventHandler(this.chkDescontoSocio_CheckedChanged);
            // 
            // chkAgravamento
            // 
            this.chkAgravamento.AutoSize = true;
            this.chkAgravamento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAgravamento.Location = new System.Drawing.Point(187, 306);
            this.chkAgravamento.Name = "chkAgravamento";
            this.chkAgravamento.Size = new System.Drawing.Size(206, 24);
            this.chkAgravamento.TabIndex = 9;
            this.chkAgravamento.Text = "Tem agravamento? (12€)";
            this.chkAgravamento.UseVisualStyleBackColor = true;
            this.chkAgravamento.CheckedChanged += new System.EventHandler(this.chkAgravamento_CheckedChanged);
            // 
            // rdbSim
            // 
            this.rdbSim.AutoSize = true;
            this.rdbSim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSim.Location = new System.Drawing.Point(187, 387);
            this.rdbSim.Name = "rdbSim";
            this.rdbSim.Size = new System.Drawing.Size(54, 24);
            this.rdbSim.TabIndex = 10;
            this.rdbSim.TabStop = true;
            this.rdbSim.Text = "Sim";
            this.rdbSim.UseVisualStyleBackColor = true;
            this.rdbSim.CheckedChanged += new System.EventHandler(this.rdbSim_CheckedChanged);
            // 
            // rdbNao
            // 
            this.rdbNao.AutoSize = true;
            this.rdbNao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbNao.Location = new System.Drawing.Point(247, 387);
            this.rdbNao.Name = "rdbNao";
            this.rdbNao.Size = new System.Drawing.Size(56, 24);
            this.rdbNao.TabIndex = 11;
            this.rdbNao.TabStop = true;
            this.rdbNao.Text = "Não";
            this.rdbNao.UseVisualStyleBackColor = true;
            this.rdbNao.CheckedChanged += new System.EventHandler(this.rdbNao_CheckedChanged);
            // 
            // lblReside
            // 
            this.lblReside.AutoSize = true;
            this.lblReside.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReside.Location = new System.Drawing.Point(40, 389);
            this.lblReside.Name = "lblReside";
            this.lblReside.Size = new System.Drawing.Size(141, 20);
            this.lblReside.TabIndex = 12;
            this.lblReside.Text = "Reside no distrito?";
            // 
            // cboCidade
            // 
            this.cboCidade.FormattingEnabled = true;
            this.cboCidade.Location = new System.Drawing.Point(544, 402);
            this.cboCidade.Name = "cboCidade";
            this.cboCidade.Size = new System.Drawing.Size(138, 21);
            this.cboCidade.TabIndex = 13;
            this.cboCidade.SelectedIndexChanged += new System.EventHandler(this.cboCidade_SelectedIndexChanged);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(450, 453);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(88, 33);
            this.btnCalcular.TabIndex = 15;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblConcelho
            // 
            this.lblConcelho.AutoSize = true;
            this.lblConcelho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConcelho.Location = new System.Drawing.Point(462, 403);
            this.lblConcelho.Name = "lblConcelho";
            this.lblConcelho.Size = new System.Drawing.Size(76, 20);
            this.lblConcelho.TabIndex = 16;
            this.lblConcelho.Text = "Concelho";
            // 
            // txtCalcular
            // 
            this.txtCalcular.Location = new System.Drawing.Point(544, 461);
            this.txtCalcular.Name = "txtCalcular";
            this.txtCalcular.Size = new System.Drawing.Size(138, 20);
            this.txtCalcular.TabIndex = 17;
            // 
            // pictureBoxShrek
            // 
            this.pictureBoxShrek.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxShrek.Image")));
            this.pictureBoxShrek.Location = new System.Drawing.Point(950, 100);
            this.pictureBoxShrek.Name = "pictureBoxShrek";
            this.pictureBoxShrek.Size = new System.Drawing.Size(220, 220);
            this.pictureBoxShrek.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxShrek.TabIndex = 18;
            this.pictureBoxShrek.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1418, 811);
            this.Controls.Add(this.pictureBoxShrek);
            this.Controls.Add(this.txtCalcular);
            this.Controls.Add(this.lblConcelho);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.cboCidade);
            this.Controls.Add(this.lblReside);
            this.Controls.Add(this.rdbNao);
            this.Controls.Add(this.rdbSim);
            this.Controls.Add(this.chkAgravamento);
            this.Controls.Add(this.chkDescontoSocio);
            this.Controls.Add(this.chkDescontoEscalao);
            this.Controls.Add(this.lblValor);
            this.Controls.Add(this.lblAno);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.txtAno);
            this.Controls.Add(this.txtNome);
            this.Name = "Form1";
            this.Text = "Desconto de Sócio? (5%)";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShrek)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxShrek;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtAno;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblAno;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.CheckBox chkDescontoEscalao;
        private System.Windows.Forms.CheckBox chkDescontoSocio;
        private System.Windows.Forms.CheckBox chkAgravamento;
        private System.Windows.Forms.RadioButton rdbSim;
        private System.Windows.Forms.RadioButton rdbNao;
        private System.Windows.Forms.Label lblReside;
        private System.Windows.Forms.ComboBox cboCidade;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblConcelho;
        private System.Windows.Forms.TextBox txtCalcular;
    }
}

