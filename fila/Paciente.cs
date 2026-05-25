using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fila
{
    class Paciente : Pessoa
    {
        public string Queixa;
        public int Preferencial; // 1 = sim, 0 = não
        public int Senha;
        private static int contador = 1;

        public Paciente(string nome, int idade, string cpf, string queixa, int pref)
            : base(nome, idade, cpf)
        {
            Queixa = queixa;
            Preferencial = pref;
            Senha = contador++;
        }

        public override void Mostrar()
        {
            string tipo = Preferencial == 1 ? "[PREF]" : "[NOR]";
            Console.WriteLine("Senha: " + Senha + " " + tipo);
            base.Mostrar();
            Console.WriteLine("Queixa: " + Queixa);
        }
    }

}

