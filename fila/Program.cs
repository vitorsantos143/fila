using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fila
{
    class Program
    {
        static void Main()
        {
            Fila fila = new Fila(20);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1-Cadastrar 2-Listar 3-Atender 4-Alterar 0-Sair");
                Console.Write("Opção: ");
                string op = Console.ReadLine();

                if (op == "1")
                {
                    if (fila.Cheia())
                    {
                        Console.WriteLine("Fila cheia.");
                    }
                    else
                    {
                        Console.Write("Nome: ");
                        string nome = Console.ReadLine();
                        Console.Write("Idade: ");
                        int idade = int.Parse(Console.ReadLine());
                        Console.Write("CPF: ");
                        string cpf = Console.ReadLine();
                        Console.Write("Queixa: ");
                        string queixa = Console.ReadLine();
                        Console.Write("Preferencial? (s para sim): ");
                        string p = Console.ReadLine();
                        int pref = 0;
                        if (p == "s" || p == "S") pref = 1;
                        Paciente paciente = new Paciente(nome, idade, cpf, queixa, pref);
                        fila.Enfileirar(paciente);
                        Console.WriteLine("Cadastrado. Senha: " + paciente.Senha);
                    }
                }
                else
                {
                    if (op == "2")
                    {
                        fila.Listar();
                    }
                    else
                    {
                        if (op == "3")
                        {
                            fila.Atender();
                        }
                        else
                        {
                            if (op == "4")
                            {
                                Console.Write("Senha do paciente: ");
                                int s = int.Parse(Console.ReadLine());
                                int idx = fila.BuscarPorSenha(s);
                                if (idx == -1)
                                {
                                    Console.WriteLine("Paciente não encontrado.");
                                }
                                else
                                {
                                    Console.Write("Novo nome: ");
                                    string nome = Console.ReadLine();
                                    Console.Write("Nova idade: ");
                                    int idade = int.Parse(Console.ReadLine());
                                    Console.Write("Novo CPF: ");
                                    string cpf = Console.ReadLine();
                                    Console.Write("Nova queixa: ");
                                    string queixa = Console.ReadLine();
                                    Console.Write("Preferencial? (s para sim): ");
                                    string p = Console.ReadLine();
                                    int pref = 0;
                                    if (p == "s" || p == "S") pref = 1;
                                    fila.Alterar(idx, nome, idade, cpf, queixa, pref);
                                }
                            }
                            else
                            {
                                if (op == "0")
                                {
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Opção inválida.");
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}



