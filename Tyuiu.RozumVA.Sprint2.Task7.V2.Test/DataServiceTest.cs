using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint2.Task7.V2.Lib;

namespace Tyuiu.RozumVA.Sprint2.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();

            Assert.IsTrue(ds.CheckDotInShadedArea(0, -0.5));
            Assert.IsTrue(ds.CheckDotInShadedArea(0.5, 0));
            Assert.IsTrue(ds.CheckDotInShadedArea(-0.5, -0.5));

            Assert.IsFalse(ds.CheckDotInShadedArea(0.5, 0.5));
            Assert.IsFalse(ds.CheckDotInShadedArea(1, 1));
            Assert.IsFalse(ds.CheckDotInShadedArea(-1, 1));
        }
    }
}