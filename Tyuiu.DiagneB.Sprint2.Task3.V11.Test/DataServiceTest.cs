using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task3.V11.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task3.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = 3.422;
            Assert.AreEqual(wait0, ds.Calculate(3), 0.000001);
            double wait1 = 0.75;
            Assert.AreEqual(wait1, ds.Calculate(0), 0.000001);
            double wait2 = 0.931;
            Assert.AreEqual(wait2, ds.Calculate(-14), 0.000001);
            double wait3 = -219.95;
            Assert.AreEqual(wait3, ds.Calculate(-20), 0.000001);
        }
    }
}
