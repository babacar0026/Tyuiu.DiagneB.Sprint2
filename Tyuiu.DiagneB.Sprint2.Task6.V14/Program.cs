using System;
using Tyuiu.DiagneB.Sprint2.Task6.V14.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task6.V14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Оператор switch                                                                      *");
            Console.WriteLine("* Задание #6 | Вариант #14");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Определить, каким днем недели является k-й день года, если 1 января - d-й день недели (switch).");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int k = 1;
            int d = 1;
            Console.WriteLine("k = " + k + ", d = " + d);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.FindDayName(k, d));
            Console.ReadLine();
        }
    }
}
