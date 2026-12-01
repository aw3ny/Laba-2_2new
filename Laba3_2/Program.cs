try
{
    Console.Write("Введите количество значений x: ");
    int n = int.Parse(Console.ReadLine()!);

    for (int i = 1; i <= n; i++)
    {
        Console.Write($"Введите x ({i}): ");
        double x = double.Parse(Console.ReadLine()!);

        double r;

        if (x > 0 && x < 3.14)
        {
            r = Math.Sin(x);
        }
        else if (x >= -3.14 && x < 0)
        {
            r = Math.Pow(x, 3);
        }
        else if (x < -2 * 3.14 || x > 2 * 3.14)
        {
            r = Math.Pow(x, 2);
        }
        else
        {
            r = 0;
        }

        Console.WriteLine($"При x = {x} значение r = {r}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}