long Factorial(int n)
{
    long f = 1;

    for (int i = 1; i <= n; i++)
        f *= i;

    return f;
}
double Calculate()
{
    double a = 2 * Factorial(5) + 3 * Factorial(8);
    double b = Factorial(6) + Factorial(4);

    return a / b;
}
void Print(double x)
{
    Console.WriteLine("Значение выражения = " + x);
}
void Main()
{
    double x = Calculate();
    Print(x);
}
Console.WriteLine("5! = " + Factorial(5));
double x = Calculate();
Print(x);