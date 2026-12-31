using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task1.V26.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task1.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            CollectionAssert.AreEqual(new bool[] { true, true, true, false, true, false }, ds.GetLogicOperations(654, 671, 874, 137));
        }
    }
}
