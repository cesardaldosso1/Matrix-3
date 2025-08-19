using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = int.Parse(Console.ReadLine());
            int[,] Matriz = new int[N, N];
            for (int i = 0; i < N; i++)
            {
                string[] s = Console.ReadLine().Split(' ');
                for (int j = 0; j < N; j++)
                {
                    Matriz[i, j] = int.Parse(s[j]);
                }
            }

            for (int i = 0; i < N; i++)
            {
                int Maior = Matriz[i, 0];
                for (int j = 0; j < N; j++)
                {
                    if (Matriz[i, j] > Maior)
                    {
                        Maior = Matriz[i, j];
                    }
                }
                Console.WriteLine(Maior.ToString());
            }
        }   
    }
}