
Console.Write("Введите значение a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите значение b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите значение c: ");
double c = Convert.ToDouble(Console.ReadLine());

double t;
t = Math.Pow(b, 2) - 4 * a * c;
double z = Math.Round(t, 2);

if (z >= 0)
{
    Console.WriteLine($"Уравнение имеет корни.");
}
else if (z < 0)
{
    Console.WriteLine($"Уравнение не имеет корней.");
}