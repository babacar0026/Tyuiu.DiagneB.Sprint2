using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task5.V3.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task5.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            Assert.AreEqual("понедельник", ds.FindDayName(1));
            Assert.AreEqual("пятница", ds.FindDayName(5));
            Assert.AreEqual("воскресенье", ds.FindDayName(7));
            Assert.ThrowsException<ArgumentException>(() => ds.FindDayName(8));
        }
    }
}
