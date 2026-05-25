
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FilaProjeto
{
    class Program
    {
        static void Main(string[] args)
        {
            Filatendimento fila = new Filatendimento();
            int opção = -1;
                Console.WriteLine("Bem-vindo ao sistema de fila de atendimento!");  
                while (opção != 0)
            {
                    Console.WriteLine("\nSelecione uma opção:");
                    Console.WriteLine("1. Cadastro de paciente");
                    Console.WriteLine("2. Listar pacientes");
                    Console.WriteLine("3. Atender Paciente");
                    Console.WriteLine("4. Alterar Dados do Paciente");
                    Console.WriteLine("0. Sair do sistema");
                opção = int.Parse(Console.ReadLine()!);
                switch (opção)
            {
                case 1:
                    Console.WriteLine("1. Cadastro de paciente");
                        fila.CadastroPac();
                        break;
                 case 2:
                    Console.WriteLine("2. Listar pacientes");
                        fila.ListarPac();     
                    break;
                 case 3:
                    Console.WriteLine("3. Atender Paciente");
                        fila.AtenderPac();
                        break;
                 case 4:
                    Console.WriteLine("4. Alterar Dados do Paciente");
                        fila.alterarDados();
                        break;
                case 0:
                     Console.WriteLine("0. Sair do sistema");
                        Console.WriteLine("Obrigado por usar meu sistema");
                       break;
                    default:
                        Console.WriteLine("Opção inválida");
                        break;
            }
            
            }
        }
    }
    
}
