using System;

internal class Program
{
    private static void Main(string[] args)
    {
        int number1, number2, total;
        Console.WriteLine("Give me the first value: ");
        number1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Give me the second value: ");
        number2 = Convert.ToInt32(Console.ReadLine());
        total = number1 + number2;
        Console.WriteLine("The correct sum is: " + total);
        Console.ReadLine();
    }
}

