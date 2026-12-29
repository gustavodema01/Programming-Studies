using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics1
{
    class PrintService
    {
        //Write a program that reads a set of N integers (N from 1 to 10) and then prints these numbers
        //in an organized way, as shown in the example. Then, display the first value that was entered.

        private int[] values = new int[10];
        private int count = 0;

        public void AddValue(int value)
        {
            values[count] = value;
            count++;
        }

        public int First()
        {
            return values[0];
        }

        public void Print()
        {
            Console.Write("\n[");
            for (int i = 0; i < count; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write(values[i]);
            }
            Console.WriteLine("]");
        }

    }
}
