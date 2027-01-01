using System;
using Generics2.Entities;
using Generics2.Services;

namespace Generics2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //A consulting company wants to evaluate the performance of products and employees, among other things.
            //One of the calculations it needs is finding the largest item in a set of elements.
            //Write a program that reads a set of N products, as shown in the example, and then displays the most expensive one.

            Console.Write("Enter N Products:");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Writing name and price");
            Console.Write("EXP: Name, Price");
            for(int i = 0; i<N; i++)
            {
                string[] vect = Console.ReadLine().Split();

                double price = double.Parse(vect[1]);

                Products products = new Products(vect[0],price);
            }
        }
    }
}
