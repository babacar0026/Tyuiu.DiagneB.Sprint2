using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.DiagneB.Sprint2.Task4.V17.Lib
{
    public class DataService : ISprint2Task4V17
    {
        public double Calculate(double x, double y)
        {
            double z = x - 22 > Math.Sqrt(y) ? Math.Pow(6 + 2 / (x * x), y) : y + 12 / (x * x);
            return Math.Round(z, 3);
        }
    }
}
