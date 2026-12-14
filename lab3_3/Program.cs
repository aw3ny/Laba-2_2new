try
{
    Console.Write("Введите x: ");
    double x = double.Parse(Console.ReadLine()!);
    Console.Write("Введите количество членов ряда n: ");
    int n = int.Parse(Console.ReadLine()!);
    double sum = 0;
    double factorial = 1;
    for (int i = 0; i < n; i++)
    {
        int numerator;
        if (i == 0)
            numerator = 1;
        else if (i == 1)
            numerator = 3;
        else if (i == 2)
            numerator = 5;
        else if (i == 3)
            numerator = 10;
        else
            numerator = 0;
        if (i == 0)
        {
            sum += 1;
        }
        else
        {
            factorial *= (2 * i - 1) * (2 * i);
            double term = numerator * Math.Pow(x, 2 * i) / factorial;
            if (i % 2 == 1)
                sum -= term;
            else
                sum += term;
        }
    }
    Console.WriteLine($"Сумма ряда = {sum:f2}");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}
