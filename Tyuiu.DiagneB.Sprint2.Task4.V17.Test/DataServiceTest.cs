using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task4.V17.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task4.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = 6.002;
            Assert.AreEqual(wait0, ds.Calculate(30, 1), 0.000001);
            double wait1 = 1.0;
            Assert.AreEqual(wait1, ds.Calculate(30, 0), 0.000001);
            double wait2 = 7.0;
            Assert.AreEqual(wait2, ds.Calculate(2, 4), 0.000001);
            double wait3 = 6.003;
            Assert.AreEqual(wait3, ds.Calculate(24, 1), 0.000001);
            double wait4 = 16.0;
            Assert.AreEqual(wait4, ds.Calculate(1, 4), 0.000001);
        }
    }
}
