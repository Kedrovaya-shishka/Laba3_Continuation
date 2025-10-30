//Лабораторная 3.4
//Средний уровень
Console.WriteLine("-----------------------------");
Console.WriteLine("|      x      |      y      |");
Console.WriteLine("-----------------------------");
for (double x = -1.5; x <= 1.5; x += 0.2)
{
    double y;
    if (x > 1)
        y = x + Math.Sqrt(1 + Math.Abs(Math.Cos(x)));
    else if (x >= -0.5 && x <= 1)
        y = x;
    else
        y = Math.Pow(x, 2) - 2;
Console.WriteLine($"{x,10:F2} | {y,10:F2}");
}
Console.WriteLine("----------------------------");