using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task1.V26.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task1.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();
            int a = 654;
            int b = 671;
            int c = 874;
            int d = 137;

            bool[] res = ds.Calculate(a, b, c, d);
            bool[] expected = new bool[] { true, true, true, false, true, false };

            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(expected[i], res[i]);
            }
        }
    }
}
