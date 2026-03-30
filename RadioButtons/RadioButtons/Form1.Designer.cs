namespace RadioButtons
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
            this.rbbMasculino = new System.Windows.Forms.RadioButton();
            this.rbdFeminino = new System.Windows.Forms.RadioButton();
            this.txtSexo = new System.Windows.Forms.TextBox();
            this.lblMasculino = new System.Windows.Forms.Label();
            this.lblFeminino = new System.Windows.Forms.Label();
            this.lblSexo = new System.Windows.Forms.Label();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // rbbMasculino
            // 
            this.rbbMasculino.AutoSize = true;
            this.rbbMasculino.Location = new System.Drawing.Point(456, 317);
            this.rbbMasculino.Name = "rbbMasculino";
            this.rbbMasculino.Size = new System.Drawing.Size(27, 26);
            this.rbbMasculino.TabIndex = 0;
            this.rbbMasculino.UseVisualStyleBackColor = true;
            this.rbbMasculino.CheckedChanged += new System.EventHandler(this.rbbMasculino_CheckedChanged);
            // 
            // rbdFeminino
            // 
            this.rbdFeminino.AutoSize = true;
            this.rbdFeminino.Location = new System.Drawing.Point(575, 317);
            this.rbdFeminino.Name = "rbdFeminino";
            this.rbdFeminino.Size = new System.Drawing.Size(27, 26);
            this.rbdFeminino.TabIndex = 1;
            this.rbdFeminino.UseVisualStyleBackColor = true;
            this.rbdFeminino.CheckedChanged += new System.EventHandler(this.rbdFeminino_CheckedChanged);
            // 
            // txtSexo
            // 
            this.txtSexo.Location = new System.Drawing.Point(575, 464);
            this.txtSexo.Name = "txtSexo";
            this.txtSexo.Size = new System.Drawing.Size(165, 31);
            this.txtSexo.TabIndex = 2;
            this.txtSexo.TextChanged += new System.EventHandler(this.txtSexo_TextChanged);
            // 
            // lblMasculino
            // 
            this.lblMasculino.AutoSize = true;
            this.lblMasculino.Location = new System.Drawing.Point(453, 273);
            this.lblMasculino.Name = "lblMasculino";
            this.lblMasculino.Size = new System.Drawing.Size(30, 25);
            this.lblMasculino.TabIndex = 3;
            this.lblMasculino.Text = "M";
            // 
            // lblFeminino
            // 
            this.lblFeminino.AutoSize = true;
            this.lblFeminino.Location = new System.Drawing.Point(577, 273);
            this.lblFeminino.Name = "lblFeminino";
            this.lblFeminino.Size = new System.Drawing.Size(25, 25);
            this.lblFeminino.TabIndex = 4;
            this.lblFeminino.Text = "F";
            // 
            // lblSexo
            // 
            this.lblSexo.AutoSize = true;
            this.lblSexo.Location = new System.Drawing.Point(502, 467);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(67, 25);
            this.lblSexo.TabIndex = 5;
            this.lblSexo.Text = "Sexo:";
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(482, 566);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(107, 76);
            this.btnLimpar.TabIndex = 6;
            this.btnLimpar.Text = "Limpar Escolha";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1298, 1062);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.lblSexo);
            this.Controls.Add(this.lblFeminino);
            this.Controls.Add(this.lblMasculino);
            this.Controls.Add(this.txtSexo);
            this.Controls.Add(this.rbdFeminino);
            this.Controls.Add(this.rbbMasculino);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbbMasculino;
        private System.Windows.Forms.RadioButton rbdFeminino;
        private System.Windows.Forms.TextBox txtSexo;
        private System.Windows.Forms.Label lblMasculino;
        private System.Windows.Forms.Label lblFeminino;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.Button btnLimpar;
    }
}

