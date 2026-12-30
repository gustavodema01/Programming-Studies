using System;
using System.Net.NetworkInformation;

namespace Generics1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Write a program that reads a set of N integers (N from 1 to 10) and then prints these numbers
            //in an organized way, as shown in the example. Then, display the first value that was entered.

            Console.Write("How many values?: ");
            int n = int.Parse(Console.ReadLine());

            PrintService<int> printService = new PrintService<int>();

            for (int i = 0; i< n; i++)
            {
                Console.Write($"{i+1}º value: ");       
                int value = int.Parse(Console.ReadLine());
                printService.AddValue(value);
            }

            Console.Write("\nFirst value entered: ");
            Console.WriteLine(printService.First()); 

            printService.Print();
        }
    }
}
