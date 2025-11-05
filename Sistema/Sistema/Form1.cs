namespace Sistema
{
    public partial class Form1 : Form
    {
        public class Usuario
        {

            public string Login { get; set; }
            public string Senha { get; set; }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            F_Cadastrar f1 = new F_Cadastrar();
            f1.ShowDialog();

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            F_Sitema fs = new F_Sitema();
            fs.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void Exibir_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !chkExibir.Checked;
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
      
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listaUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listaUsuarios_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}