double[] numbers = { 1.5, -3.5, 7.25, 10.5, 2.75 };

double min = numbers[0];
double max = numbers[0];

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] < min)
    {
        min = numbers[i];
    }

    if (numbers[i] > max)
    {
        max = numbers[i];
    }
}

double difference = max - min;

Console.WriteLine($"Массив: [{string.Join("; ", numbers)}]");
Console.WriteLine($"Минимальный элемент: {min}");
Console.WriteLine($"Максимальный элемент: {max}");
Console.WriteLine($"Разница: {difference}");