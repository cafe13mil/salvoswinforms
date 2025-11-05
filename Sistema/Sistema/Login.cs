using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    internal class Login
    {
        internal static class UsuariosEstaticos
        {
            public static string[] Nome = new string[10];
            public static string[] Login = new string[10];
            public static string[] Senha = new string[10];
            public static int Contador = 0;

            public static void Cadastrar(string nome, string login, string senha)
            {
                if (Contador < Nome.Length)
                {
                    Nome[Contador] = nome;
                    Login[Contador] = login;
                    Senha[Contador] = senha;
                    Contador++;
                }
            }

            public static bool ValidarLogin(string login, string senha)
            {
                for (int i = 0; i < Contador; i++)
                {
                    if (Login[i] == login && Senha[i] == senha)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
    }
}

