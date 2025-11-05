using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    internal class Usuarios
    {
        public class Usuario
        {
            private string[] Nome;
            private string[] Login;
            private string[] Senha;
            private int contador;

            public Usuario(int qtd)
            {
                Nome = new string[qtd];
                Login = new string[qtd];
                Senha = new string[qtd];
                contador = 0;
            }

            public void Adicionar(string nome, string login, string senha)
            {
                if (contador >= Nome.Length)
                {
                    MessageBox.Show("Capacidade máxima atingida!");
                    return;
                }

                Nome[contador] = nome;
                Login[contador] = login;
                Senha[contador] = senha;
                contador++;

                MessageBox.Show($"Cadastro realizado com sucesso! Total cadastrados: {contador}");
            }

            public void ListarCadastros()
            {
                if (contador == 0)
                {
                    MessageBox.Show("sem cadastros");
                    return;
                }

                string listaCadastrados = "";

                for (int i = 0; i < contador; i++)
                {
                    listaCadastrados += $"Nome: {Nome[i]}, Login: {Login[i]}, Senha: {Senha[i]}\n";
                }

                MessageBox.Show(listaCadastrados, "Lista de Usuários Cadastrados");
            }

            public void ValidarLogin(string login, string senha)
            {
                bool encontrado = false;

                for (int i = 0; i < contador; i++)
                {
                    if (Login[i] == login && Senha[i] == senha)
                    {
                        encontrado = true;
                        break;
                    }
                }

                if (encontrado)
                {
                    MessageBox.Show("Login realizado com sucesso!", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Login ou Senha inválido!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

}
