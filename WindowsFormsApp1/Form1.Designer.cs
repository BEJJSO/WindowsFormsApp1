namespace WindowsFormsApp1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtN1 = new System.Windows.Forms.TextBox();
            this.txtN2 = new System.Windows.Forms.TextBox();
            this.txtN3 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtN4 = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimparcampo = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.lblMaiornota = new System.Windows.Forms.Label();
            this.lblMenornota = new System.Windows.Forms.Label();
            this.lblMedia = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nota 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.Location = new System.Drawing.Point(12, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nota 2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label3.Location = new System.Drawing.Point(12, 172);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nota 3";
            // 
            // txtN1
            // 
            this.txtN1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtN1.Location = new System.Drawing.Point(15, 39);
            this.txtN1.Name = "txtN1";
            this.txtN1.Size = new System.Drawing.Size(223, 22);
            this.txtN1.TabIndex = 3;
            this.txtN1.TextChanged += new System.EventHandler(this.txtN1_TextChanged);
            // 
            // txtN2
            // 
            this.txtN2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtN2.Location = new System.Drawing.Point(15, 123);
            this.txtN2.Name = "txtN2";
            this.txtN2.Size = new System.Drawing.Size(223, 22);
            this.txtN2.TabIndex = 4;
            // 
            // txtN3
            // 
            this.txtN3.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtN3.Location = new System.Drawing.Point(15, 217);
            this.txtN3.Name = "txtN3";
            this.txtN3.Size = new System.Drawing.Size(223, 22);
            this.txtN3.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label4.Location = new System.Drawing.Point(12, 270);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Nota 4";
            // 
            // txtN4
            // 
            this.txtN4.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtN4.Location = new System.Drawing.Point(12, 322);
            this.txtN4.Name = "txtN4";
            this.txtN4.Size = new System.Drawing.Size(226, 22);
            this.txtN4.TabIndex = 7;
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCalcular.Location = new System.Drawing.Point(244, 39);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(142, 174);
            this.btnCalcular.TabIndex = 8;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimparcampo
            // 
            this.btnLimparcampo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnLimparcampo.Location = new System.Drawing.Point(244, 219);
            this.btnLimparcampo.Name = "btnLimparcampo";
            this.btnLimparcampo.Size = new System.Drawing.Size(142, 139);
            this.btnLimparcampo.TabIndex = 9;
            this.btnLimparcampo.Text = "Limpar Campo";
            this.btnLimparcampo.UseVisualStyleBackColor = false;
            this.btnLimparcampo.Click += new System.EventHandler(this.btnLimparcampo_Click);
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnSair.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSair.Location = new System.Drawing.Point(12, 364);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(374, 23);
            this.btnSair.TabIndex = 10;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // lblMaiornota
            // 
            this.lblMaiornota.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMaiornota.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblMaiornota.Location = new System.Drawing.Point(12, 426);
            this.lblMaiornota.Name = "lblMaiornota";
            this.lblMaiornota.Size = new System.Drawing.Size(371, 23);
            this.lblMaiornota.TabIndex = 11;
            this.lblMaiornota.Text = "Maior nota:";
            // 
            // lblMenornota
            // 
            this.lblMenornota.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMenornota.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblMenornota.Location = new System.Drawing.Point(12, 458);
            this.lblMenornota.Name = "lblMenornota";
            this.lblMenornota.Size = new System.Drawing.Size(374, 29);
            this.lblMenornota.TabIndex = 12;
            this.lblMenornota.Text = "Menor nota:";
            this.lblMenornota.Click += new System.EventHandler(this.lblMenornota_Click);
            // 
            // lblMedia
            // 
            this.lblMedia.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMedia.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblMedia.Location = new System.Drawing.Point(12, 487);
            this.lblMedia.Name = "lblMedia";
            this.lblMedia.Size = new System.Drawing.Size(374, 24);
            this.lblMedia.TabIndex = 13;
            this.lblMedia.Text = "Media:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Location = new System.Drawing.Point(250, 543);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(136, 95);
            this.button1.TabIndex = 14;
            this.button1.Text = "2ºTELA";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.ClientSize = new System.Drawing.Size(482, 688);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblMedia);
            this.Controls.Add(this.lblMenornota);
            this.Controls.Add(this.lblMaiornota);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnLimparcampo);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.txtN4);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtN3);
            this.Controls.Add(this.txtN2);
            this.Controls.Add(this.txtN1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prova do 1º Bimestre";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Click += new System.EventHandler(this.Form1_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtN1;
        private System.Windows.Forms.TextBox txtN2;
        private System.Windows.Forms.TextBox txtN3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtN4;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimparcampo;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Label lblMaiornota;
        private System.Windows.Forms.Label lblMenornota;
        private System.Windows.Forms.Label lblMedia;
        private System.Windows.Forms.Button button1;
    }
}

