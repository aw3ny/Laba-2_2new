Console.Write("Введите x: ");
int x = int.Parse(Console.ReadLine()!);
Console.Write("Введите y: ");
int y = int.Parse(Console.ReadLine()!);
Delenie delenie = new Delenie(x,y);
delenie.Print();
class Delenie
{
    private int x;
    public int X
    {
        private get { return x; }
        set { x = value; }
    }
    private int y;
    public int Y
    {
        private get { return y; }
        set { if (value == 0) Console.WriteLine("Делить на ноль нельзя"); else y = value; }
    }
    public Delenie (int _x, int _y)
    {
        X = _x;
        Y = _y;
    }
    private int Result()
    {
        return x / y;
    }
    public void Print()
    {
        Console.WriteLine($"Целая часть от деления: {Result()}");
    }
}
