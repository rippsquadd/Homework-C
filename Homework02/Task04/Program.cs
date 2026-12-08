Console.Write("Введите натуральное число от 1 до 100000: ");
int number = Convert.ToInt32(Console.ReadLine());

if (number < 1 || number > 100000)
{
    Console.WriteLine("Ошибка: число должно быть в диапазоне от 1 до 100000.");
    return;
}

int temp = number;
int digitCount = 0;

while (temp > 0)
{
    digitCount++;
    temp /= 10;
}

int[] digits = new int[digitCount];

temp = number;

for (int i = digits.Length - 1; i >= 0; i--)
{
    digits[i] = temp % 10;
    temp /= 10;
}

Console.WriteLine($"Массив цифр: [{string.Join(", ", digits)}]");