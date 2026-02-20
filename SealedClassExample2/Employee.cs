using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassExample2
{
    internal class Employee
    {
        protected int eid, eage;
        public virtual void getemdata()
        {
            Console.WriteLine("enter empid: " + eid);
            eid = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter empage: " + eage);
            eage = Convert.ToInt32(Console.ReadLine());
        }
        public virtual void displayempdata()
        {
            Console.WriteLine(" empid is: " + eid);
            Console.WriteLine(" eage is: " + eage);
        }
    }
}