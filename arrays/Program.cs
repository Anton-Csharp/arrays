using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arrays
{
    internal class Program
    {     
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] array = new int[5];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rnd.Next(1, 10);

            }
            int[] n = new int[4];
            SredneeNum(n);

            //for (int i = 0; i < array.Length; i++)
            //{
            //    sum += array[i];
            //}


        }
        static void SredneeNum(int[] ar)
        {
           Random rnd = new Random();

           for (int i = 0; i < ar.Length; i++)
           {
             ar[i] = rnd.Next(1, 10);
             Console.WriteLine(ar[i]);
           }
            int sum = 0;
            for (int i = 0; i < ar.Length; i++)
            {
                sum += ar[i];
            }
            Console.WriteLine(sum / ar.Length);
        }
        static void Sort(int[] ar)
        {
                Random rnd = new Random();

                for (int i = 0; i < ar.Length; i++)
                {
                    ar[i] = rnd.Next(1, 10);
                    Console.WriteLine(ar[i]);

                }
                Array.Sort(ar);
                for (int i = 0; i < ar.Length; i++)
                {
                    Console.Write(ar[i] + " ");
                }
        
            Array.Sort(ar);
            for (int i = 0; i < ar.Length; i++)
            {
                Console.Write(ar[i] + " ");
            }
        }
        static void MaxArr(int[] ar)
        {
            Random rnd = new Random();

            for (int i = 0; i < ar.Length; i++)
            {
                ar[i] = rnd.Next(1, 10);
                Console.WriteLine(ar[i]);

            }
            Console.WriteLine(ar.Max());
        }
        static void minusArr(int[] ar)
        {
            Random rnd = new Random();

            for (int i = 0; i < ar.Length; i++)
            {
                ar[i] = rnd.Next(1, 7);
                Console.WriteLine(ar[i]);
                if (ar[i] < 0)
                {
                    Console.WriteLine("есть отрицательные числа");
                }
                else
                {
                    Console.WriteLine("нету отрицательных чисес");
                }
            }
        } 
    }
}
