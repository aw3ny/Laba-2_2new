try
{
    double start = 1.1;
    double end = 2.9;
    double step = 0.2;
    Console.WriteLine("Таблица значений функции:");
    Console.WriteLine("--------------------------------");
    Console.WriteLine("|    x    |       y        |");
    Console.WriteLine("--------------------------------");
    int count = (int)Math.Round((end - start) / step);
    for (int i = 0; i <= count; i++)
    {
        double x = start + i * step;
        double y = 0.25 * Math.Pow(x, 3) - 2.8 * x - 2;

        Console.WriteLine($"| {x,6:F1}  | {y,12:F5} |");
    }
    Console.WriteLine("--------------------------------");
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}   