using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.DiagneB.Sprint2.Task1.V26.Lib
{
    public class DataService : ISprint2Task1V26
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] res = new bool[6];
            res[0] = (b > a) | (c < d);
            res[1] = (a < b) & (c > d);
            res[2] = (a + 17 == b) || (c - 5 > d);
            res[3] = (b - 17 >= a) && (d == c);
            res[4] = !res[3];
            res[5] = (a == c) ^ (d > b);
            return res;
        }
    }
}
