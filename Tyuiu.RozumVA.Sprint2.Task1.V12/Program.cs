using System;
using Tyuiu.RozumVA.Sprint2.Task1.V12.Lib;

namespace Tyuiu.RozumVA.Sprint2.Task1.V12
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнила: Розум В. А. | ИСПб-26-1";

            Console.WriteLine("****************************************************************");
            Console.WriteLine("* Спринт #2                                                    *");
            Console.WriteLine("* Тема: Логические операции                                    *");
            Console.WriteLine("* Задание #1                                                   *");
            Console.WriteLine("* Вариант #12                                                  *");
            Console.WriteLine("* Выполнила: Розум Вероника Андреевна | ИСПб-26-1              *");
            Console.WriteLine("****************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                     *");
            Console.WriteLine("* Выполнить операции сравнения и логические операции.          *");
            Console.WriteLine("* Получить заданную логическую последовательность.             *");
            Console.WriteLine("****************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                             *");
            Console.WriteLine("****************************************************************");

            int a = 152;
            int b = 116;
            int c = 887;
            int d = 556;

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("c = " + c);
            Console.WriteLine("d = " + d);

            Console.WriteLine("****************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                   *");
            Console.WriteLine("****************************************************************");

            bool[] result = ds.GetLogicOperations(a, b, c, d);

            Console.WriteLine("(" + string.Join(", ", result) + ")");

            Console.ReadKey();
        }
    }
}