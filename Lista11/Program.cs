using System;
using MinhaBiblioteca;
class Program
{
    static void Main()
    {
        int n;
        Console.Write("Entre com o tamanho do vetor: ");
        string _input = Console.ReadLine() ?? "0";
        n = int.Parse(_input);
        int[] meuVetor = new int[n];
        Biblioteca.lerVetor(meuVetor);
        Biblioteca.mostrarVetor(meuVetor);

        Console.WriteLine();
        Exercicio11.Run();

    }
   
}
