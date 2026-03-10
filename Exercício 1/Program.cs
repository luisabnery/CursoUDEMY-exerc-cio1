using System;
using System.Globalization;

namespace Exercicio01 
{
    class Program
    {
        static void Main(string[] args) 
        {

            string nome, ultimonome;
            int quartos, idade;
            double preco, altura;

            Console.Write("Entre com seu nome completo: ");
            nome = Console.ReadLine();

            Console.Write("Quantos quartos tem na sua casa? ");
            quartos = int.Parse(Console.ReadLine());

            Console.Write("Entre com o preço de um produto: ");
            preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Entre com seu último nome, idade e altura: ");
            string[] vet = Console.ReadLine().Split(' ');

            ultimonome = vet[0];
            idade = int.Parse(vet[1]);
            altura = double.Parse(vet[2], CultureInfo.InvariantCulture);

            Console.WriteLine(nome);
            Console.WriteLine(quartos);
            Console.WriteLine(preco.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine(ultimonome);
            Console.WriteLine(idade);
            Console.WriteLine(altura.ToString("F2", CultureInfo.InvariantCulture));
        }
    }
}