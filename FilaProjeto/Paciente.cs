using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilaProjeto
{
    class Paciente 
    
    {
        public string Nome;
        public int Idade;
        public string CPF;
        public bool Preferencial;
        public string Sintoma;

        public Paciente(string nome, int idade, string cpf , string sintoma, bool preferencial)
        {
            Nome = nome;
            Idade = idade;
            CPF = cpf;
            Sintoma = sintoma;
            Preferencial = preferencial;
        }
         public void mostrarInformacoes(){
            Console.WriteLine("Nome: " + Nome);
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("CPF: " + CPF);
            Console.WriteLine("Preferencial: " + Preferencial);
            }
        
    }

}