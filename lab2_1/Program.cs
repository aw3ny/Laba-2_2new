try
{
    Console.Write("Введите целое число: ");
    int A = int.Parse(Console.ReadLine());
    if (A % 2 == 0 && A % 3 == 0) Console.WriteLine("True");
    else Console.WriteLine("False");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}