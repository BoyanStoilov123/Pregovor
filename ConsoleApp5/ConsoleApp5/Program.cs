string data = Console.ReadLine();
double num = double.Parse(data);

data = Console.ReadLine();
double num2 = double.Parse(data);

Console.WriteLine("Sum: " + (num + num2));
Console.WriteLine("Diff: " + (num - num2));
Console.WriteLine("Product: " + (num * num2));

if (num2 == 0)
{
    Console.WriteLine("Connot divide by zero");
}
else
{
    Console.WriteLine("Modulo: " + (num % num2));
    Console.WriteLine("Division: " + (num / num2));
}
    
Console.WriteLine("Concatenation: " + num + num2);

