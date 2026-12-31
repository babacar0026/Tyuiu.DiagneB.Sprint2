using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task7.V1.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task7.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            Assert.AreEqual(true, ds.CheckDotInShadedArea(0, 0.5));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(0.5, 0.5));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(-0.5, 0.5));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(0, 1));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(0, 0));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(0, -0.5));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(0.8, 0.5));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(0, 1.1));
        }
    }
}
