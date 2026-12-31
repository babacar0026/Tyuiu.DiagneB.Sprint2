using System;
using Tyuiu.DiagneB.Sprint2.Task1.V26.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task1.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Логические операции                                                               *");
            Console.WriteLine("* Задание #1 | Вариант #26");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Логические операции: вернуть логическую последовательность при a=654, b=671, c=874, d=137.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int a = 654;
            int b = 671;
            int c = 874;
            int d = 137;
            Console.WriteLine("a = " + a + ", b = " + b + ", c = " + c + ", d = " + d);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(string.Join(", ", ds.GetLogicOperations(a, b, c, d)));
            Console.ReadLine();
        }
    }
}
