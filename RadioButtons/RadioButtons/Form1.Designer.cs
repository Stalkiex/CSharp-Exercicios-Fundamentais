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
            this.rdbMasculino = new System.Windows.Forms.RadioButton();
            this.rdbFeminino = new System.Windows.Forms.RadioButton();
            this.txtSexo = new System.Windows.Forms.TextBox();
            this.lblMasculino = new System.Windows.Forms.Label();
            this.lblFeminino = new System.Windows.Forms.Label();
            this.lblSexo = new System.Windows.Forms.Label();
            this.btnLimpa = new System.Windows.Forms.Button();
            this.rdbInvisible = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // rdbMasculino
            // 
            this.rdbMasculino.AutoSize = true;
            this.rdbMasculino.Location = new System.Drawing.Point(452, 223);
            this.rdbMasculino.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdbMasculino.Name = "rdbMasculino";
            this.rdbMasculino.Size = new System.Drawing.Size(27, 26);
            this.rdbMasculino.TabIndex = 0;
            this.rdbMasculino.TabStop = true;
            this.rdbMasculino.UseVisualStyleBackColor = true;
            this.rdbMasculino.CheckedChanged += new System.EventHandler(this.rdbMasculino_CheckedChanged);
            // 
            // rdbFeminino
            // 
            this.rdbFeminino.AutoSize = true;
            this.rdbFeminino.Location = new System.Drawing.Point(576, 223);
            this.rdbFeminino.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdbFeminino.Name = "rdbFeminino";
            this.rdbFeminino.Size = new System.Drawing.Size(27, 26);
            this.rdbFeminino.TabIndex = 1;
            this.rdbFeminino.TabStop = true;
            this.rdbFeminino.UseVisualStyleBackColor = true;
            this.rdbFeminino.CheckedChanged += new System.EventHandler(this.rdbFeminino_CheckedChanged);
            // 
            // txtSexo
            // 
            this.txtSexo.Location = new System.Drawing.Point(608, 362);
            this.txtSexo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSexo.Name = "txtSexo";
            this.txtSexo.Size = new System.Drawing.Size(330, 31);
            this.txtSexo.TabIndex = 2;
            // 
            // lblMasculino
            // 
            this.lblMasculino.AutoSize = true;
            this.lblMasculino.Location = new System.Drawing.Point(448, 177);
            this.lblMasculino.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMasculino.Name = "lblMasculino";
            this.lblMasculino.Size = new System.Drawing.Size(30, 25);
            this.lblMasculino.TabIndex = 3;
            this.lblMasculino.Text = "M";
            // 
            // lblFeminino
            // 
            this.lblFeminino.AutoSize = true;
            this.lblFeminino.Location = new System.Drawing.Point(580, 177);
            this.lblFeminino.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFeminino.Name = "lblFeminino";
            this.lblFeminino.Size = new System.Drawing.Size(25, 25);
            this.lblFeminino.TabIndex = 4;
            this.lblFeminino.Text = "F";
            // 
            // lblSexo
            // 
            this.lblSexo.AutoSize = true;
            this.lblSexo.Location = new System.Drawing.Point(524, 362);
            this.lblSexo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(61, 25);
            this.lblSexo.TabIndex = 5;
            this.lblSexo.Text = "Sexo";
            // 
            // btnLimpa
            // 
            this.btnLimpa.Location = new System.Drawing.Point(952, 338);
            this.btnLimpa.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnLimpa.Name = "btnLimpa";
            this.btnLimpa.Size = new System.Drawing.Size(116, 81);
            this.btnLimpa.TabIndex = 6;
            this.btnLimpa.Text = "Limpar o Sexo";
            this.btnLimpa.UseVisualStyleBackColor = true;
            this.btnLimpa.Click += new System.EventHandler(this.btnLimpa_Click);
            // 
            // rdbInvisible
            // 
            this.rdbInvisible.AutoSize = true;
            this.rdbInvisible.Location = new System.Drawing.Point(649, 220);
            this.rdbInvisible.Name = "rdbInvisible";
            this.rdbInvisible.Size = new System.Drawing.Size(27, 26);
            this.rdbInvisible.TabIndex = 7;
            this.rdbInvisible.TabStop = true;
            this.rdbInvisible.UseVisualStyleBackColor = true;
            this.rdbInvisible.CheckedChanged += new System.EventHandler(this.rdbInvisible_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 781);
            this.Controls.Add(this.rdbInvisible);
            this.Controls.Add(this.btnLimpa);
            this.Controls.Add(this.lblSexo);
            this.Controls.Add(this.lblFeminino);
            this.Controls.Add(this.lblMasculino);
            this.Controls.Add(this.txtSexo);
            this.Controls.Add(this.rdbFeminino);
            this.Controls.Add(this.rdbMasculino);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rdbMasculino;
        private System.Windows.Forms.RadioButton rdbFeminino;
        private System.Windows.Forms.TextBox txtSexo;
        private System.Windows.Forms.Label lblMasculino;
        private System.Windows.Forms.Label lblFeminino;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.Button btnLimpa;
        private System.Windows.Forms.RadioButton rdbInvisible;
    }
}

