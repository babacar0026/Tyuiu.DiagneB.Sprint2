using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.DiagneB.Sprint2.Task1.V26.Lib
{
    public class DataService : ISprint2Task1V26
    {
        public bool[] Calculate(int a, int b, int c, int d)
        {
            bool[] res = new bool[6];

            res[0] = a < b;     // True: 654 < 671
            res[1] = a != b;    // True: 654 != 671
            res[2] = c > d;     // True: 874 > 137
            res[3] = c <= d;    // False: 874 <= 137
            res[4] = b >= a;    // True: 671 >= 654
            res[5] = a == b;    // False: 654 == 671

            return res;
        }
    }
}
