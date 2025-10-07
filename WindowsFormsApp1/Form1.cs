using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult retorno = MessageBox.Show("Deseja sair?",
                                                    "Conirma saida",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Error);
            
            Application.Exit();
        }

        private void btnLimparcampo_Click(object sender, EventArgs e)
        {
            txtN1.Clear();
            txtN2.Clear();
            txtN3.Clear();
            txtN4.Clear();
            lblMaiornota.Text = "";
            lblMenornota.Text = "";
            lblMedia.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            MessageBox.Show("As notas devem ser entre 0.0 e 10.0.", "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);


            double N1 = 0,
                   N2 = 0,
                   N3 = 0,
                   N4 = 0,
                   Maiornota = 0,
                   Menornota = 0,
                   Media = 0;

            N1 = double.Parse(txtN1.Text);
            N2 = double.Parse(txtN2.Text);
            N3 = double.Parse(txtN3.Text);
            N4 = double.Parse(txtN4.Text);
            Maiornota = (N1 + N2 + N3 + N4);
            Menornota = (N1 - N2 - N3 - N4);
            Media = (N1 + N2 + N3 + N4) / 3;
            lblMaiornota.Text = Maiornota.ToString();
            lblMenornota.Text = Menornota.ToString();
            lblMedia.Text = Media.ToString();


            if (Media >= 6.0)
            {
                MessageBox.Show("Aluno aprovado com média", 
                    "Aprovado",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);
            }
            else if (Media >= 3.0)
            {
                MessageBox.Show("Aluno em recuperação com média",
                    "Recuperação", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Aluno reprovado com média",
                    "Reprovado", 
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }




        }

        private void lblMenornota_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Click(object sender, EventArgs e)
        {

            

        }

        private void txtN1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 novo = new Form2();
            novo.ShowDialog();
        }
    }
}
