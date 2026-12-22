using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.DiagneB.Sprint2.Task7.V1.Lib
{
    public class DataService : ISprint2Task7V1
    {
        public bool Calculate(double x, double y)
        {
            return Math.Pow(x, 2) + Math.Pow(y, 2) <= 1
                && y >= 0
                && y >= Math.Abs(x);
        }
    }
}
