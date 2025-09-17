using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arrays
{
    internal class Program
    {     //одномерные массивы
        static void Main(string[] args)
        {
            int[,] s = new int[5, 5];
            SumELement(s);
            
            // номер1
            //Random rnd = new Random();
            //int[] array = new int[5];
            //for (int i = 0; i < array.Length; i++)
            //{
            //    array[i] = rnd.Next(1, 10);
            //}
            //for (int i = 0; i < array.Length; i++)
            //{
            //    sum += array[i];
            //}


        }
        // номер 6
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
        // номер 4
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
        // номер 2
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
        // номер 3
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
        //двумерные массивы
        // n1
        static void sumDioganal(int[,] ar)
        {
            int sum = 0;
            Random rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    ar[i, j] = rnd.Next(1, 5);

                }
            }
            for (int i = 0; i < 5; i++)
            {
                sum += ar[i, i];
            }
            Console.WriteLine(sum);
        }
        //n3
        static void squareMAtrix(int[,] ar)
        {
            Random rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    ar[i, j] = rnd.Next(1, 5);

                }
            }
            int numRows = ar.GetLength(0);
            int numCols = ar.GetLength(1);
            if (numCols==numRows)
            {
                Console.WriteLine("да,матрица квадратная");
            }

        }
        //n10
        static void OneAndZero(int[,] ar)
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    ar[i, j] = 0;

                }
            }
            for (int i = 0; i < 5; i++)
            {
                ar[i, i] = 1;
            }
        }
        //n17
        static void Zero(int[,] ar)
        {
            Random rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    ar[i, j] = rnd.Next(0, 5);

                }
            }
            for (int i = 0; i < 5; i++)
            {
                if (ar[0,i]==0&& ar[1, i] == 0 && ar[2, i] == 0 && ar[3, i] == 0 && ar[4, i] == 0)
                {
                    Console.WriteLine("строка из нулей есть");
                }
                if (ar[i,0]==0&& ar[i, 1] == 0 && ar[i, 2] == 0 && ar[i, 3] == 0 && ar[i, 4] == 0 )
                {
                    Console.WriteLine("строка из нулей есть");
                }
            }
        }
        //n16
        static void SumELement(int[,] ar)
        {
            
            Random rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    ar[i, j] = rnd.Next(0, 5);

                }
            }
            int sum = 0;
            for (int a = 0; a <ar.GetLength(0);  a++)
            {
                sum = 0;
                for (int i = 0; i < ar.GetLength(1); i++)
                {
                    sum += ar[a, i];
                }
                Console.WriteLine($"Сумма элементов строки{a}:{sum}");
            }

        }





    }
}
