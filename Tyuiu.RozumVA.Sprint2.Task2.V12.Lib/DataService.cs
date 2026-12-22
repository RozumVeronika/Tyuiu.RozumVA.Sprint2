using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.RozumVA.Sprint2.Task2.V12.Lib
{
    public class DataService : ISprint2Task2V12
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool leftVertical = (x >= 2 && x <= 4) && (y >= 3 && y <= 9);
            bool leftHorizontal = (x >= 5 && x <= 7) && (y >= 7 && y <= 9);

            bool rightHorizontal = (x >= 8 && x <= 10) && (y >= 4 && y <= 6);
            bool rightVertical = (x >= 11 && x <= 13) && (y >= 4 && y <= 10);

            return leftVertical || leftHorizontal || rightHorizontal || rightVertical;
        }
    }
}