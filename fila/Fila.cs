using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fila
{
    class Fila
    {
        private Paciente[] vet;
        private int n;

        public Fila(int tam)
        {
            vet = new Paciente[tam];
            n = 0;
        }

        public bool Vazia()
        {
            if (n == 0) return true;
            return false;
        }

        public bool Cheia()
        {
            if (n == vet.Length) return true;
            return false;
        }

        // insere preferencial antes dos normais
        public void Enfileirar(Paciente p)
        {
            if (Cheia())
            {
                Console.WriteLine("Fila cheia. Não foi possível cadastrar.");
            }
            else
            {
                if (p.Preferencial == 1)
                {
                    int pos = 0;
                    while (pos < n && vet[pos].Preferencial == 1)
                    {
                        pos = pos + 1;
                    }
                    for (int i = n; i > pos; i = i - 1)
                    {
                        vet[i] = vet[i - 1];
                    }
                    vet[pos] = p;
                    n = n + 1;
                }
                else
                {
                    vet[n] = p;
                    n = n + 1;
                }
            }
        }

        // atende e mostra o primeiro
        public void Atender()
        {
            if (Vazia())
            {
                Console.WriteLine("Nenhum paciente na fila.");
            }
            else
            {
                Paciente p = vet[0];
                Console.WriteLine("Atendendo:");
                p.Mostrar();
                // desloca para esquerda
                for (int i = 1; i < n; i = i + 1)
                {
                    vet[i - 1] = vet[i];
                }
                n = n - 1;
            }
        }

        public void Listar()
        {
            if (Vazia())
            {
                Console.WriteLine("Fila vazia.");
            }
            else
            {
                for (int i = 0; i < n; i = i + 1)
                {
                    Console.WriteLine("Pos " + (i + 1));
                    vet[i].Mostrar();
                    Console.WriteLine();
                }
            }
        }

        public int BuscarPorSenha(int s)
        {
            for (int i = 0; i < n; i = i + 1)
            {
                if (vet[i].Senha == s) return i;
            }
            return -1;
        }
        public void Alterar(int idx, string nome, int idade, string cpf, string queixa, int pref)
        {
            if (idx < 0 || idx >= n)
            {
                Console.WriteLine("Índice inválido.");
            }
            else
            {
                Paciente p = vet[idx];
                p.Nome = nome;
                p.Idade = idade;
                p.Cpf = cpf;
                p.Queixa = queixa;
                if (p.Preferencial != pref)
                {
                    // remove da posição idx
                    for (int i = idx + 1; i < n; i = i + 1)
                    {
                        vet[i - 1] = vet[i];
                    }
                    n = n - 1;
                    p.Preferencial = pref;
                    Enfileirar(p);
                }
                else
                {
                    p.Preferencial = pref;
                }
                Console.WriteLine("Dados alterados.");
            }
        }
    }      
}
