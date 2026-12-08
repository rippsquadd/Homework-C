int[] numbers = { 10, 20, 90, 91, 100, 45, 19, 80, 60, 1 };

int count = 0;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] >= 20 && numbers[i] <= 90)
    {
        count++;
    }
}

Console.WriteLine($"Массив: [{string.Join(", ", numbers)}]");
Console.WriteLine($"Количество элементов в отрезке [20, 90]: {count}");