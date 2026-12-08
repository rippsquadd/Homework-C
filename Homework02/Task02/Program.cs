int[] numbers = { 3, 8, -2, 11, 0, 17, 24, 9, 6, 15 };

int count = 0;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
    {
        count++;
    }
}

Console.WriteLine($"Массив: [{string.Join(", ", numbers)}]");
Console.WriteLine($"Количество чётных чисел: {count}");