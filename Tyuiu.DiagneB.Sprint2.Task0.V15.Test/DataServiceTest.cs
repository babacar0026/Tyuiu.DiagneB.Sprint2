using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task0.V15.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task0.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            bool[] r1 = ds.GetCompareOperations(3105, 275);
            CollectionAssert.AreEqual(new bool[] { false, false, true, true, false, false }, r1);
        }
    }
}
