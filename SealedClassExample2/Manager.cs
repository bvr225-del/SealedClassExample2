using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample2
{
    internal sealed class Manager:Employee
    {
        double bonous, ca;
        public override void getemdata()
        {
            Console.WriteLine("enter eid details");
            eid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter bonous details");
            bonous = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("enter CA details");
            ca = Convert.ToDouble(Console.ReadLine());
        }
        public override void displayempdata()
        {
            Console.WriteLine(" empid is: " + eid);
            Console.WriteLine(" manager bonous is: " + bonous);
            Console.WriteLine(" ca is: " + ca);
        }
    }
}
