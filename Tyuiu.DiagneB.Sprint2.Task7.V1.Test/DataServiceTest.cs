using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task7.V1.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task7.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation_InsideSector()
        {
            DataService ds = new DataService();

            // Point at top center (0, 1) - on circle boundary, y >= |x|
            bool res1 = ds.Calculate(0, 1);
            Assert.IsTrue(res1);

            // Point at origin (0, 0)
            bool res2 = ds.Calculate(0, 0);
            Assert.IsTrue(res2);

            // Point at (0.5, 0.5) - on line y=x, inside circle
            bool res3 = ds.Calculate(0.5, 0.5);
            Assert.IsTrue(res3);

            // Point at (-0.5, 0.5) - on line y=-x, inside circle
            bool res4 = ds.Calculate(-0.5, 0.5);
            Assert.IsTrue(res4);

            // Point outside circle (0.8, 0.8)
            bool res5 = ds.Calculate(0.8, 0.8);
            Assert.IsFalse(res5);

            // Point below x-axis (0.5, -0.5)
            bool res6 = ds.Calculate(0.5, -0.5);
            Assert.IsFalse(res6);
        }
    }
}
