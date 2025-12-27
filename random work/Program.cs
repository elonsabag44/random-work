using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace random_work
{
    internal class Program
    {
        static void Main(string[] args)
        {
            targil7();

        }
        static void targil1()
        {
            Console.WriteLine("insert2 numbers");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int sum = Math.Max(a, b);
            Console.WriteLine("the max number is " + sum);
            int sum2 = Math.Min(a, b);
            Console.WriteLine("the min number is " + sum2);

        }
        static void targil2()
        {
            Console.WriteLine("insert 3 numbers");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            int max = Math.Max(a, Math.Max(b, c));
            int min = Math.Min(a, Math.Min(b, c));
            int mid = a + b + c - max - min;
            Console.WriteLine("the numbers in order are: " + min + ", " + mid + ", " + max);
        }
        static void targil3()
        {
            Console.WriteLine("insert4 numbers");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            int d = int.Parse(Console.ReadLine());
            int max = Math.Max(Math.Max(a, b), Math.Max(c, d));
            int min = Math.Min(Math.Min(a, b), Math.Min(c, d));
            Console.WriteLine("the max number is " + max);
            Console.WriteLine("the min number is " + min);

        }
        static void targil4()
        {
            Console.WriteLine("insert 3 digit number");
            int num = int.Parse(Console.ReadLine());
            int hundreds = num / 100;
            int tens = (num / 10) % 10;
            int units = num % 10;
            int sum = hundreds + tens + units;
            Console.WriteLine("the sum of the digits is " + sum);
        }
        static void targil5()
        {
            Console.WriteLine("insert 2 numbers");
            double a = int.Parse(Console.ReadLine());
            double b = int.Parse(Console.ReadLine());
            double max = Math.Max(a, b);
            if (b > a)
            {
                double sum = Math.Pow(b, a);
                Console.WriteLine(sum);
            }
            else if (a > b)
            {
                double sum2 = Math.Pow(a, b);
                Console.WriteLine(sum2);
            }


        }
        static void targil6()
        {
            Console.WriteLine("insert a");
            double a = int.Parse(Console.ReadLine());
            Console.WriteLine("insert b");
            double b = int.Parse(Console.ReadLine());
            Console.WriteLine("insert c");
            double c = int.Parse(Console.ReadLine());
            double discriminant = b * b - 4 * a * c;
            double sum1 = Math.Pow(discriminant, 0.5);
            double sum2 = (-b + sum1) / (2 * a);
            double sum3 = (-b - sum1) / (2 * a);
            Console.WriteLine(sum3);
            Console.WriteLine(sum2);

        }
        static void targil7()
        {
           Random rnd= new Random();
            int meot = rnd.Next(1,10);
            int asarot= rnd.Next(1,10);
            int achat= rnd.Next(1,10);
            int sum= meot*100 + asarot*10 + achat;
            Console.WriteLine("the random number is " + sum);
        }
        static void targil8()
        {
            Random rnd = new Random();
            int years = rnd.Next(0, 2027);
            Console.WriteLine("the random year is " + years);
            int months = rnd.Next(1, 13);
            Console.WriteLine("the random month is " + months);
            int days = rnd.Next(1, 32);
            Console.WriteLine("the random day is " + days);
            Console.WriteLine("the random date is " + days + "/" + months + "/" + years);
        }
        static void targil9()
        {
            Console.WriteLine("insert 2 numbers" );
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            Random rnd = new Random();
            int sum= rnd.Next(a, b + 1);
            Console.WriteLine("the random number between the 2 numbers is " + sum);

        }
    }
}


