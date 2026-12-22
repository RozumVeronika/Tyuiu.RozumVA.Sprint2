using Tyuiu.RozumVA.Sprint2.Task6.V12.Lib;

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #2                                                               *");
Console.WriteLine("* Тема: Получение результата из switch                                     *");
Console.WriteLine("* Задание #6                                                              *");
Console.WriteLine("* Вариант #12                                                             *");
Console.WriteLine("* Выполнил: Розум В. А.                                                   *");
Console.WriteLine("***************************************************************************");

Console.Write("Введите год (g): ");
int g = Convert.ToInt32(Console.ReadLine());

Console.Write("Введите месяц (m): ");
int m = Convert.ToInt32(Console.ReadLine());

Console.Write("Введите число (n): ");
int n = Convert.ToInt32(Console.ReadLine());

DataService ds = new DataService();
string res = ds.FindDateOfPreviousDay(g, m, n);

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine(res);