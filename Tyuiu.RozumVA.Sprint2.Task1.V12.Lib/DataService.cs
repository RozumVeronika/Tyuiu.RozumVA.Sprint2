using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.RozumVA.Sprint2.Task1.V12.Lib
{
    public class DataService : ISprint2Task1V12
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] result = new bool[]
            {
                (a + b == 268) | false,
                (a - b != 0) & true,
                (a < b + c) || false,
                (a > d) && true,
                !(a <= b),
                (c >= a + b + c) ^ false
            };

            return result;
        }
    }
}