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

        public string nome
        {
            get
            {
                return nome;
            }
            set
            {
                nome = value;
            }
        }

        public int Idade; 
        public int idade
        {
            get
            {
                return idade;
            }
            set
            {
                if (idade >= 0)
                {
                    idade = value;
                }
            }
        }

        public string CPF;

        public string cpF
        {
            get
            {
                return cpF;
            }
            set
            {
                cpF = value;
            }
        }

        public bool Preferencial;
        public string Sintoma;

        public string sintoma {
            get
            {
                return sintoma;
            }
            set
            {
                sintoma = value;
            }
        }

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
            Console.WriteLine("Sintoma "+ Sintoma);
            }
        
    }

}