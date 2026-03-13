namespace CheckBoxTry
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
            this.chkPersonalidade = new System.Windows.Forms.CheckBox();
            this.chkStyle = new System.Windows.Forms.CheckBox();
            this.chkDick = new System.Windows.Forms.CheckBox();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.txtQuantasQualidades = new System.Windows.Forms.TextBox();
            this.txtQuais = new System.Windows.Forms.TextBox();
            this.lblQuantas = new System.Windows.Forms.Label();
            this.lblQuais = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // chkPersonalidade
            // 
            this.chkPersonalidade.AutoSize = true;
            this.chkPersonalidade.Location = new System.Drawing.Point(297, 147);
            this.chkPersonalidade.Name = "chkPersonalidade";
            this.chkPersonalidade.Size = new System.Drawing.Size(182, 29);
            this.chkPersonalidade.TabIndex = 0;
            this.chkPersonalidade.Text = "Personalidade";
            this.chkPersonalidade.UseVisualStyleBackColor = true;
            this.chkPersonalidade.CheckedChanged += new System.EventHandler(this.chkPersonalidade_CheckedChanged);
            // 
            // chkStyle
            // 
            this.chkStyle.AutoSize = true;
            this.chkStyle.Location = new System.Drawing.Point(297, 210);
            this.chkStyle.Name = "chkStyle";
            this.chkStyle.Size = new System.Drawing.Size(329, 29);
            this.chkStyle.TabIndex = 1;
            this.chkStyle.Text = "My handsome Style and Face";
            this.chkStyle.UseVisualStyleBackColor = true;
            this.chkStyle.CheckedChanged += new System.EventHandler(this.chkStyle_CheckedChanged);
            // 
            // chkDick
            // 
            this.chkDick.AutoSize = true;
            this.chkDick.Location = new System.Drawing.Point(297, 271);
            this.chkDick.Name = "chkDick";
            this.chkDick.Size = new System.Drawing.Size(86, 29);
            this.chkDick.TabIndex = 2;
            this.chkDick.Text = "Dick";
            this.chkDick.UseVisualStyleBackColor = true;
            this.chkDick.CheckedChanged += new System.EventHandler(this.chkDick_CheckedChanged);
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Location = new System.Drawing.Point(292, 82);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(340, 25);
            this.lblQuestion.TabIndex = 3;
            this.lblQuestion.Text = "What do you love more about me?";
            // 
            // txtQuantasQualidades
            // 
            this.txtQuantasQualidades.Location = new System.Drawing.Point(568, 449);
            this.txtQuantasQualidades.Name = "txtQuantasQualidades";
            this.txtQuantasQualidades.Size = new System.Drawing.Size(135, 31);
            this.txtQuantasQualidades.TabIndex = 4;
            this.txtQuantasQualidades.TextChanged += new System.EventHandler(this.txtQuantasQualidades_TextChanged);
            // 
            // txtQuais
            // 
            this.txtQuais.Location = new System.Drawing.Point(422, 528);
            this.txtQuais.Name = "txtQuais";
            this.txtQuais.Size = new System.Drawing.Size(981, 31);
            this.txtQuais.TabIndex = 5;
            this.txtQuais.TextChanged += new System.EventHandler(this.txtQuais_TextChanged);
            // 
            // lblQuantas
            // 
            this.lblQuantas.AutoSize = true;
            this.lblQuantas.Location = new System.Drawing.Point(336, 449);
            this.lblQuantas.Name = "lblQuantas";
            this.lblQuantas.Size = new System.Drawing.Size(214, 25);
            this.lblQuantas.TabIndex = 6;
            this.lblQuantas.Text = "Quantas Qualidades:";
            // 
            // lblQuais
            // 
            this.lblQuais.AutoSize = true;
            this.lblQuais.Location = new System.Drawing.Point(336, 528);
            this.lblQuais.Name = "lblQuais";
            this.lblQuais.Size = new System.Drawing.Size(80, 25);
            this.lblQuais.TabIndex = 7;
            this.lblQuais.Text = "Quais?";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1430, 825);
            this.Controls.Add(this.lblQuais);
            this.Controls.Add(this.lblQuantas);
            this.Controls.Add(this.txtQuais);
            this.Controls.Add(this.txtQuantasQualidades);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.chkDick);
            this.Controls.Add(this.chkStyle);
            this.Controls.Add(this.chkPersonalidade);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkPersonalidade;
        private System.Windows.Forms.CheckBox chkStyle;
        private System.Windows.Forms.CheckBox chkDick;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.TextBox txtQuantasQualidades;
        private System.Windows.Forms.TextBox txtQuais;
        private System.Windows.Forms.Label lblQuantas;
        private System.Windows.Forms.Label lblQuais;
    }
}

