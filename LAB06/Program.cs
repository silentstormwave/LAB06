using LAB06;

Complex c1 = new Complex(3, 4);
Complex c2 = new Complex(5, -2);
Complex c3 = new Complex(7);

Console.WriteLine($"c1 = {c1}");
Console.WriteLine($"c2 = {c2}");
Console.WriteLine($"c3 = {c3}");

c3.Real = 2;
c3.Imag = -3;
Console.WriteLine($"c3 (после изменения свойств) = {c3}");
Console.WriteLine($"Real = {c3.Real}, Imag = {c3.Imag}");

Console.WriteLine($"c1 + c2 = {c1 + c2}");
Console.WriteLine($"c1 - c2 = {c1 - c2}");
Console.WriteLine($"c1 * c2 = {c1 * c2}");
Console.WriteLine($"c1 / c2 = {c1 / c2}");

try
{
    Complex zero = new Complex(0, 0);
    Complex bad = c1 / zero;
    Console.WriteLine(bad);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}
