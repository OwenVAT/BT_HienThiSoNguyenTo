using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HienThiSoNguyenTo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Danh sach cac so nguyen to nho hon 100:");
            Console.WriteLine("2");
            for (int number = 3; number < 100; number++) 
            {
                bool checkPrime=true;
                for (int i = 2; i <= Math.Sqrt(number); i++) 
                {
                    if (number % i == 0) { checkPrime = false; break; }
                }
                if (checkPrime) { Console.WriteLine(number); }
            }
        }
    }
}
