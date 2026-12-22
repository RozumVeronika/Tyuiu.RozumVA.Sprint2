using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint2.Task2.V12.Lib;

namespace Tyuiu.RozumVA.Sprint2.Task2.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();

            Assert.IsTrue(ds.CheckDotInShadedArea(3, 5));
            Assert.IsTrue(ds.CheckDotInShadedArea(6, 8));
            Assert.IsTrue(ds.CheckDotInShadedArea(9, 5));
            Assert.IsTrue(ds.CheckDotInShadedArea(12, 8));

            Assert.IsFalse(ds.CheckDotInShadedArea(1, 1));
            Assert.IsFalse(ds.CheckDotInShadedArea(7, 3));
            Assert.IsFalse(ds.CheckDotInShadedArea(14, 14));
        }
    }
}