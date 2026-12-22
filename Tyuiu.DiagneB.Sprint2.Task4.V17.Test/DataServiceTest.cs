using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task4.V17.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task4.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation_FirstBranch()
        {
            DataService ds = new DataService();
            double x = 30;
            double y = 4;
            double res = ds.Calculate(x, y);
            double expected = Math.Round(Math.Pow(6 + 2 / x, y), 3);
            Assert.AreEqual(expected, Math.Round(res, 3));
        }

        [TestMethod]
        public void ValidCalculation_SecondBranch()
        {
            DataService ds = new DataService();
            double x = 10;
            double y = 5;
            double res = ds.Calculate(x, y);
            double expected = Math.Round(y + 12 / x, 3);
            Assert.AreEqual(expected, Math.Round(res, 3));
        }
    }
}
