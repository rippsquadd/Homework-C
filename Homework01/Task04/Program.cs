Console.Write("Введите целое число N: ");
int n = Convert.ToInt32(Console.ReadLine());

if (n < 2)
{
    Console.WriteLine("В указанном диапазоне нет чётных чисел.");
}
else
{
    Console.Write("Чётные числа: ");

    for (long number = 2; number <= n; number += 2)
    {
        if (number > 2)
        {
            Console.Write(", ");
        }

        Console.Write(number);
    }

    Console.WriteLine();
}