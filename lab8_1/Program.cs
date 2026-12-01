Console.Write("Введите первое время (чч:мм): ");
TimeOnly t1 = TimeOnly.Parse(Console.ReadLine()!);
Console.Write("Введите второе время (чч:мм): ");
TimeOnly t2 = TimeOnly.Parse(Console.ReadLine()!);
int minutes = (int)(t2 - t1).TotalMinutes;
if (minutes < 0)
    minutes += 24 * 60;
Console.WriteLine("Количество минут: " + minutes);
Console.Write("Введите день праздника: ");
int day = int.Parse(Console.ReadLine()!);
Console.Write("Введите месяц праздника: ");
int month = int.Parse(Console.ReadLine()!);
int year = DateTime.Today.Year;
DateTime date = new DateTime(year, month, day);
int weekday;
if (date.DayOfWeek == DayOfWeek.Sunday)
    weekday = 7;
else
    weekday = (int)date.DayOfWeek;
string[] names =
{
    "Понедельник", "Вторник", "Среда",
    "Четверг", "Пятница", "Суббота",
    "Воскресенье"
};
Console.WriteLine(
    $"{date:dd.MM.yyyy} — {names[weekday - 1]}");
if (weekday == 6 || weekday == 7)
{
    DateTime monday;
    if (weekday == 6)
        monday = date.AddDays(2);
    else
        monday = date.AddDays(1);
    Console.WriteLine(
        "Следующий понедельник: " + monday.ToString("dd.MM.yyyy"));
}