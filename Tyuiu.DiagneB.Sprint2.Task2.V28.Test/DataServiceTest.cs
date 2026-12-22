using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint2.Task2.V28.Lib;

namespace Tyuiu.DiagneB.Sprint2.Task2.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculation()
        {
            DataService ds = new DataService();

            // TODO: Ajouter des tests cohérents avec la zone hachurée une fois la condition connue
            bool res = ds.Calculate(0, 0);
            Assert.IsFalse(res);
        }
    }
}
