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

            Assert.AreEqual("07.09.2024", ds.FindDateOfPreviousDay(2024, 9, 8));
            Assert.AreEqual("29.02.2024", ds.FindDateOfPreviousDay(2024, 3, 1));
            Assert.AreEqual("31.12.2023", ds.FindDateOfPreviousDay(2024, 1, 1));
        }
    }
}