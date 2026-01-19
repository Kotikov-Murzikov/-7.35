
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());


        double h1 = 0, h2 = 0;


        for (int i = 1; i <= n; i++)
        {
            Console.Write($"1 {i}");
            h1 += double.Parse(Console.ReadLine());
        }
        for (int i = 1; i <= n; i++)
        {
            Console.Write($"2 {i}");
            h2 += double.Parse(Console.ReadLine());
        }


        double e1 = h1 / n;
        double e2 = h2 / n;
        Console.WriteLine($"1 = {e1:F1}, 2 = {e2:F1}");
    }
}