using System;
using Tyuiu.DiagneB.Sprint2.Task7.V1.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task7.V1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Условные операторы                                                                 *");
            Console.WriteLine("* Задание #7 | Вариант #1");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Вычислить, находится ли точка с координатами X, Y в заштрихованной области.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            double x = 0;
            double y = 0.5;
            Console.WriteLine("x = " + x + ", y = " + y);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.CheckDotInShadedArea(x, y));
            Console.ReadLine();
        }
    }
}
