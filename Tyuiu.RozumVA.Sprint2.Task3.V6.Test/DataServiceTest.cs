using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint2.Task3.V6.Lib;

namespace Tyuiu.RozumVA.Sprint2.Task3.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            Assert.AreEqual(Math.Round((0 - Math.Cos(0) + 10) / (0 - Math.Sin(0) + 12), 3), ds.Calculate(0));
            Assert.AreEqual(Math.Round(-20 + 10 * (-20) - (1.0 / -20), 3), ds.Calculate(-20));
            Assert.AreEqual(Math.Round(Math.Pow(Math.Pow(-2, 4) + 1.0 / Math.Pow(-2, 2), -2), 3), ds.Calculate(-2));
        }
    }
}