using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task2.V28.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task2.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            Assert.AreEqual(true, ds.CheckDotInShadedArea(2, 4));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(7, 7));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(3, 3));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(1, 1));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(15, 15));
        }
    }
}
