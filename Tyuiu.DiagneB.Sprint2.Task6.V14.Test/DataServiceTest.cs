using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task6.V14.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task6.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            Assert.AreEqual("Понедельник", ds.FindDayName(1, 1));
            Assert.AreEqual("Воскресенье", ds.FindDayName(7, 1));
            Assert.AreEqual("Понедельник", ds.FindDayName(2, 7));
            Assert.AreEqual("Понедельник", ds.FindDayName(8, 1));
            Assert.AreEqual("Пятница", ds.FindDayName(20, 7));
            Assert.ThrowsException<ArgumentException>(() => ds.FindDayName(0, 1));
            Assert.ThrowsException<ArgumentException>(() => ds.FindDayName(1, 8));
        }
    }
}
