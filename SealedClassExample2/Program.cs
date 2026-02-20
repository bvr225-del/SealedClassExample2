using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager m1=new Manager();
            m1.getemdata();
            m1.displayempdata();
            Console.ReadLine();
        }
    }
}
