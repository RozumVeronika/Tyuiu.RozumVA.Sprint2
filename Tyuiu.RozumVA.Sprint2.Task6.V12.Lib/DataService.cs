using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.RozumVA.Sprint2.Task6.V12.Lib
{
    public class DataService : ISprint2Task6V12
    {
        public string FindDateOfPreviousDay(int g, int m, int n)
        {
            if (n > 1)
            {
                return $"{n - 1:D2}.{m:D2}.{g}";
            }

            int prevMonth = m == 1 ? 12 : m - 1;
            int prevYear = m == 1 ? g - 1 : g;

            int daysInPrevMonth = prevMonth switch
            {
                1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
                4 or 6 or 9 or 11 => 30,
                2 => 29,
                _ => throw new ArgumentException($"Некорректный месяц: {m}")
            };

            return $"{daysInPrevMonth:D2}.{prevMonth:D2}.{prevYear}";
        }
    }
}