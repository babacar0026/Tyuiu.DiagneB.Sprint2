using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task3.V11.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task3.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation_PositiveX()
        {
            DataService ds = new DataService();
            double x = 5;
            double res = ds.Calculate(x);
            double expected = Math.Round(5 + Math.Pow((5 - 15) / (5 - 19), 5), 3);
            Assert.AreEqual(expected, Math.Round(res, 3));
        }

        [TestMethod]
        public void ValidCalculation_ZeroX()
        {
            DataService ds = new DataService();
            double x = 0;
            double res = ds.Calculate(x);
            double expected = Math.Round((0 - Math.Cos(0) + 10) / (0 - Math.Sin(0) + 12), 3);
            Assert.AreEqual(expected, Math.Round(res, 3));
        }

        [TestMethod]
        public void ValidCalculation_NegativeX_BetweenMinus15AndZero()
        {
            DataService ds = new DataService();
            double x = -5;
            double res = ds.Calculate(x);
            double expected = Math.Round(Math.Pow(1 + 1 / Math.Pow(-5, 2), -5), 3);
            Assert.AreEqual(expected, Math.Round(res, 3));
        }

        [TestMethod]
        public void ValidCalculation_XLessThanMinus15()
        {
            DataService ds = new DataService();
            double x = -20;
            double res = ds.Calculate(x);
            double expected = Math.Round(-20 + 10 * (-20) - (1 / -20), 3);
            Assert.AreEqual(expected, Math.Round(res, 3));
        }
    }
}
