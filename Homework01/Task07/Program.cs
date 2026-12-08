Console.Write("Введите целое число от 10 до 99: ");
int number = Convert.ToInt32(Console.ReadLine());

if (number < 10 || number > 99)
{
    Console.WriteLine("Ошибка: число должно быть в диапазоне от 10 до 99.");
    return;
}

int tens = number / 10;
int units = number % 10;

int maxDigit = tens;

if (units > maxDigit)
{
    maxDigit = units;
}

Console.WriteLine($"Наибольшая цифра: {maxDigit}");