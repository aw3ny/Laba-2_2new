Console.Write("Введите строку: ");
string text = Console.ReadLine() ?? "";
string result = "";
int depth = 0;
foreach (char c in text)
{
    if (c == '(')
    {
        depth++;
    }
    else if (c == ')')
    {
        if (depth > 0)
            depth--;
    }
    else if (depth == 0)
    {
        result += c;
    }
}
Console.WriteLine($"Результат: {result}");