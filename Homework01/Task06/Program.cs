using System.Globalization;

Console.Write("Введите X, для дробной части используйте точку: ");
double x = double.Parse(
    Console.ReadLine()!,
    CultureInfo.InvariantCulture);

Console.Write("Введите Y, для дробной части используйте точку: ");
double y = double.Parse(
    Console.ReadLine()!,
    CultureInfo.InvariantCulture);

if (!double.IsFinite(x) || !double.IsFinite(y))
{
    Console.WriteLine("Координаты должны быть конечными числами.");
}
else if (x == 0 || y == 0)
{
    Console.WriteLine("Точка находится на оси. По условию X и Y не должны быть равны нулю.");
}
else if (x > 0 && y > 0)
{
    Console.WriteLine("Первая четверть.");
}
else if (x < 0 && y > 0)
{
    Console.WriteLine("Вторая четверть.");
}
else if (x < 0 && y < 0)
{
    Console.WriteLine("Третья четверть.");
}
else
{
    Console.WriteLine("Четвёртая четверть.");
}