using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FilaProjeto
{
    class Filatendimento
    {
                Paciente[] PacFila = new Paciente[100];
                int NPacientes = 0;
        public void Cadastro(){
                if(NPacientes >= 100)
                {
                    Console.WriteLine("Fila de atendimento cheia!");
                    return;
                }

            Console.WriteLine("Digite o nome do paciente:");
            string Nome = Console.ReadLine()!;
            Console.WriteLine("Digite a idade do paciente:");
            int Idade = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Digite o CPF do paciente:");
            string CPF = Console.ReadLine()!;
            Console.WriteLine("Digite o sintoma do paciente:");
            string Sintoma = Console.ReadLine()!;

            Paciente paciente = new Paciente(Nome, Idade, CPF, Sintoma, preferencial: false);

            if (Idade >= 60 || Idade < 12)
            {
                for(int i = NPacientes; i > 0; i--){
                    PacFila[i] = PacFila[i-1];
                }
                PacFila[0] = paciente;
            }
                else
                {
                    PacFila[NPacientes] = paciente;
                }
           NPacientes++;

            Console.WriteLine("Paciente cadastrado!");
        }
            public void Listar(){
                for(int i = 0; i < NPacientes; i++)
                    {
                        Console.WriteLine("Paciente " + (i + 1));
                        PacFila[i].mostrarInformacoes();
                    }
                                }     

            public void Atender()
        {
            if(NPacientes == 0)
            {
               Console.WriteLine("Sem Pacientes na fila");
            }

            Console.WriteLine("Atendendo paciente: " + PacFila[0].Nome);
            for (int i = 0; i < NPacientes - 1; i++)
            {
                PacFila[i] = PacFila[i + 1];
            }
            NPacientes--;
            Console.WriteLine("Paciente atendido");

        }  
            public void AlterarDados()
        {
            
        }
        }
    }
    
