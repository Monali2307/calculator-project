using System;

class Calculator
{
    static void Main()
    {
        int a, b;
        int sum, sub, mul, div;

        Console.WriteLine("Simple Calculator");
        
        Console.Write("Enter first number: ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        b = Convert.ToInt32(Console.ReadLine());

        sum = a + b;
        sub = a - b;
        mul = a * b;
        div = a / b;

        Console.WriteLine("Addition = " + sum);
        Console.WriteLine("Subtraction = " + sub);
        Console.WriteLine("Multiplication = " + mul);
        Console.WriteLine("Division = " + div);

        Console.ReadLine();
    }
}