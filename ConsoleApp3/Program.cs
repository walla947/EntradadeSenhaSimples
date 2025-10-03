using System;

namespace MyApp {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Digite a senha para entrar.");

            int senha = int.Parse(Console.ReadLine());
            if (senha == 2002)
                Console.WriteLine("Acesso Permitido.");
            else {
                Console.WriteLine("Acesso negado. Tente novamente.");
                return;
            }
        }
    }
}