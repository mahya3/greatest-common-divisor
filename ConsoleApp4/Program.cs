using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static int mag(int a, int b)
        {
            if (b == 0)
                return a;
            return mag(b, a % b);
        }
        static void Main(string[] args)
        {
            Console.Write("عدد اول را وارد کنید: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("عدد دوم را وارد کنید: ");
            int num2 = int.Parse(Console.ReadLine());

            int result = mag(num1, num2);

            Console.WriteLine($"بزرگ‌ترین مقسوم‌الیه مشترک {num1} و {num2} برابر است با: {result}");
            Console.ReadKey();
        }
    
    }
}
