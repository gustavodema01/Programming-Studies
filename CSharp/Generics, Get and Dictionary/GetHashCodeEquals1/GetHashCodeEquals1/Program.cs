using System;
using GetHashCodeEquals1.Entities;

namespace GetHashCodeEquals1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Client client1 = new Client("José", 1234, "jose@gmail.com");
            Client client2 = new Client("Maria", 3456, "maria@gmail.com");

            Console.WriteLine($"Same ID:{client1.Equals(client2)}"); //are the IDs the same?

            Console.WriteLine(client1.GetHashCode());
            Console.WriteLine(client2.GetHashCode()); 

        }
    }
}