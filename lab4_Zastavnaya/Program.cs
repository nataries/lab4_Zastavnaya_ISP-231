using System.Globalization;
using System.Runtime.InteropServices;

namespace lab4_Zastavnaya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Шаг б (через фор)
            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            //int result = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] > 0)
            //    {
            //        result++;
            //    }
            //}
            //Console.WriteLine(result);

            //через while
            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            //int count = numbers.Length;
            //int i = 0;
            //int result = 0;
            //while(count > 0)
            //{
            //    if (numbers[i] > 0)
            //    {
            //        result++;
            //    }
            //    i++;
            //    count--;
            //}
            //Console.WriteLine(result);

            //задание с инверсией
            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            //int n = numbers.Length;
            //int k = n / 2;
            //int temp;
            //for (int i = 0; i < k; i++)
            //{
            //    temp = numbers[i];
            //    numbers[i] = numbers[n - i - 1];
            //    numbers[n - i - 1] = temp;
            //}
            //foreach(int num in numbers)
            //{
            //    Console.Write($"{num} \t");
            //}

            //Шаг 6 - сортировка
            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            //int temp;
            //for (int i = 0; i < numbers.Length - 1;i++)
            //{
            //    for (int j = i + 1; j < numbers.Length; j++)
            //    {
            //        if (numbers[i] > numbers[j])
            //        {
            //            temp = numbers[i];
            //            numbers[i] = numbers[j];
            //            numbers[j] = temp;
            //        }
            //    }
            //}
            //foreach(int num in numbers)
            //{
            //    Console.WriteLine(num);
            //}


        }
    }
}
