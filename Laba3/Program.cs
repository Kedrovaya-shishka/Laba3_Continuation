//Лабораторная 3.3
Console.WriteLine("Введите количество членов ряда n:");
int n = int.Parse(Console.ReadLine());
Console.WriteLine("Введите значение x:");
double x = double.Parse(Console.ReadLine());
double s = 0;
for (int i = 1; i <= n; i++)
{
    s += Math.Pow(-1, i + 1) * Math.Pow(x, 2 * i - 1) / (2 * i - 1);
}
Console.WriteLine($"Сумма ряда = {s:F2}");