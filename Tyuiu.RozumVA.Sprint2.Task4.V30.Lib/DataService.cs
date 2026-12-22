using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.RozumVA.Sprint2.Task4.V30.Lib
{
    public class DataService : ISprint2Task4V30
    {
        public double Calculate(double x, double y)
        {
            double z = (x * x * 2 > y)
                ? Math.Pow(6 + 4.0 / (x * x), y)
                : y + (2.0 / (x * x));

            return Math.Round(z, 3);
        }
    }
}