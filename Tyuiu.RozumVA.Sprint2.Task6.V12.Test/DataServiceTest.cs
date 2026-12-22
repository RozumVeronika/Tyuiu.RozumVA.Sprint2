using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint2.Task6.V12.Lib;

namespace Tyuiu.RozumVA.Sprint2.Task6.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfPreviousDay()
        {
            DataService ds = new DataService();

            Assert.AreEqual("2024.3.9", ds.FindDateOfPreviousDay(2024, 3, 10));
            Assert.AreEqual("2024.2.29", ds.FindDateOfPreviousDay(2024, 3, 1));
            Assert.AreEqual("2023.12.31", ds.FindDateOfPreviousDay(2024, 1, 1));
        }
    }
}