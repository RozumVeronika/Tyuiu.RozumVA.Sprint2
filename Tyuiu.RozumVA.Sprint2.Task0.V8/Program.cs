using System;
using Tyuiu.RozumVA.Sprint2.Task0.V8.Lib;

namespace Tyuiu.RozumVA.Sprint2.Task0.V8
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнила: Розум В. А. | ИСПб-26-1";

            Console.WriteLine("****************************************************************");
            Console.WriteLine("* Спринт #2                                                    *");
            Console.WriteLine("* Тема: Операции сравнения                                     *");
            Console.WriteLine("* Задание #0                                                   *");
            Console.WriteLine("* Вариант #8                                                   *");
            Console.WriteLine("* Выполнила: Розум Вероника Андреевна | ИСПб-26-1              *");
            Console.WriteLine("****************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                     *");
            Console.WriteLine("* Выполнить операции сравнения и арифметические выражения.     *");
            Console.WriteLine("* Получить заданную логическую последовательность.             *");
            Console.WriteLine("****************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                             *");
            Console.WriteLine("****************************************************************");

            int x = 185;
            int y = 251;

            Console.WriteLine("X = " + x);
            Console.WriteLine("Y = " + y);

            Console.WriteLine("****************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                   *");
            Console.WriteLine("****************************************************************");

            bool[] result = ds.GetCompareOperations(x, y);

            Console.WriteLine("(" + string.Join(", ", result) + ")");

            Console.ReadKey();
        }
    }
}