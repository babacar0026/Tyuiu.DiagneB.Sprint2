using System;
using Tyuiu.DiagneB.Sprint2.Task0.V15.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task0.V15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Операции сравнения                                                                 *");
            Console.WriteLine("* Задание #0 | Вариант #15");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Операции сравнения: вернуть логическую последовательность при x = 3105, y = 275.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int x = 3105;
            int y = 275;
            Console.WriteLine("x = " + x + ", y = " + y);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(string.Join(", ", ds.GetCompareOperations(x, y)));
            Console.ReadLine();
        }
    }
}
