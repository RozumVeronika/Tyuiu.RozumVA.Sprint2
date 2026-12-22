using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.RozumVA.Sprint2.Task7.V2.Lib
{
    public class DataService : ISprint2Task7V2
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            bool inCircle = (x * x + y * y) <= 1.0;
            bool belowLine = y <= (x / 2.0);
            bool inAllowedX = x >= -1.0 && x <= 1.0;
            bool inAllowedY = y >= -1.0 && y <= 1.0;

            return inCircle && belowLine && inAllowedX && inAllowedY;
        }
    }
}