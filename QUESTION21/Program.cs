using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace QUESTION21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            int y = 10;

            x = x + y;
            y = x - y;
            x = x - y;

            Console.WriteLine(x + "," + y);

            //output 10,5
        }
    }
}
