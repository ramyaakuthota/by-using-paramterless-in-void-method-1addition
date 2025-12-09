using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace by_using_paramterless_in_void_method_1addition
{
    class Addition
    {
        public void Addnumbers()
        {
            int a = 10;
            int b = 20;
            int sum = a + b;
            Console.WriteLine("The sum = " + sum);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Addition obj = new Addition();
            obj.Addnumbers();
        }
    }
}
