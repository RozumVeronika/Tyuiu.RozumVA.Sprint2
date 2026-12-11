using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.RozumVA.Sprint2.Task0.V8.Lib
{
    public class DataService : ISprint2Task0V8
    {
        public bool[] GetCompareOperations(int x, int y)
        {
            bool[] result = new bool[]
            {
                x + y == 436,
                x * 2 != y + 119,
                x < y,
                x > y,
                x <= y,
                x >= y
            };

            return result;
        }
    }
}