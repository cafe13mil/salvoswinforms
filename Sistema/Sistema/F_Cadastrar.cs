using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Sistema
{
    public partial class F_Cadastrar : Form
    {
        private int contadorCadastro = 0;
        private const int LIMITE_CADASTRO = 5;

        
        public static List<(string nome, string login, string senha)> listaUsuarios = new List<(string, string, string)>();

        public F_Cadastrar()
        {
            InitializeComponent();
        }

        private void btnCadastra_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNome.Text) &&
                !string.IsNullOrWhiteSpace(txtLogin.Text) &&
                !string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                if (contadorCadastro >= LIMITE_CADASTRO)
                {
                    MessageBox.Show("Limite de 5 cadastros atingido!");
                    btnCadastra.Enabled = false;
                    return;
                }

                contadorCadastro++;

             
                listaUsuarios.Add((txtNome.Text.Trim(), txtLogin.Text.Trim(), txtSenha.Text.Trim()));

                MessageBox.Show($"Cadastro {contadorCadastro} realizado com sucesso!");

                txtNome.Text = "";
                txtLogin.Text = "";
                txtSenha.Text = "";
            }
            else
            {
                MessageBox.Show("Preencha todos os campos para cadastrar.");
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
          
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
