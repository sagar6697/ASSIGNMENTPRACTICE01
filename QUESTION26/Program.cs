using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUESTION26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 1;

            for (int i = 0; i < 4; i++)
            {
                x *= 2;
            }

            Console.WriteLine(x);

            //output  16
        }
    }
}
