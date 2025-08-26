using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace resta_GIF
{
    class Program
    {
        static void Main(string[] args)
        {
            int al, u, cr;
            Console.Write("Ingrese 2 números: ");
            al = int.Parse(Console.ReadLine());
            u = int.Parse(Console.ReadLine());
            cr = al - u;
            Console.WriteLine("El resultado de la resta es: "+ cr);
        }
    }
}
