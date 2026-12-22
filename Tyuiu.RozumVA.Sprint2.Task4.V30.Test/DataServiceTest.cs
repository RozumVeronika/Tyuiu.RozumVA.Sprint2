using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint2.Task4.V30.Lib;

namespace Tyuiu.RozumVA.Sprint2.Task4.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            Assert.AreEqual(Math.Round(Math.Pow(6 + 4.0 / (2 * 2), 1), 3), ds.Calculate(2, 1));
            Assert.AreEqual(Math.Round(10 + 2.0 / (1 * 1), 3), ds.Calculate(1, 10));
        }
    }
}