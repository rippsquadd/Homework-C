Console.Write("Введите натуральное число: ");
int number = Convert.ToInt32(Console.ReadLine());

if (number <= 0)
{
    Console.WriteLine("Ошибка: число должно быть положительным.");
    return;
}

string digits = number.ToString();

Console.Write("Цифры числа: ");

for (int i = 0; i < digits.Length; i++)
{
    if (i > 0)
    {
        Console.Write(", ");
    }

    Console.Write(digits[i]);
}

Console.WriteLine();