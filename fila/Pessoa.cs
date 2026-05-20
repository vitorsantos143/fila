using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fila
{
    class Pessoa
    {
        public string Nome;
        public int Idade;
        public string Cpf;

        public Pessoa(string nome = "", int idade = 0, string cpf = "")
        {
            Nome = nome;
            Idade = idade;
            Cpf = cpf;
        }
        public virtual void Mostrar()
        {
            Console.WriteLine("Nome: " + Nome);
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("CPF: " + Cpf);
        }
    }
}

