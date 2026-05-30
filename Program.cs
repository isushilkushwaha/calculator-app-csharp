using System;

class Program
{
    // Function for Addition
    static double Add(double a, double b)
    {
        return a + b;
    }

    // Function for Subtraction
    static double Subtract(double a, double b)
    {
        return a - b;
    }

    // Function for Multiplication
    static double Multiply(double a, double b)
    {
        return a * b;
    }

    // Function for Division
    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Cannot divide by zero.");
            return 0;
        }

        return a / b;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("===== SIMPLE CALCULATOR =====");

        // Taking First Number Input
        Console.Write("Enter First Number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        // Taking Second Number Input
        Console.Write("Enter Second Number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        // Display Menu
        Console.WriteLine("\nChoose Operation:");
        Console.WriteLine("1. Add");
        Console.WriteLine("2. Subtract");
        Console.WriteLine("3. Multiply");
        Console.WriteLine("4. Divide");

        // Taking User Choice
        Console.Write("Enter Choice (1-4): ");
        int choice = Convert.ToInt32(Console.ReadLine());

        double result = 0;

        // Switch Case
        switch (choice)
        {
            case 1:
                result = Add(num1, num2);
                Console.WriteLine($"\nResult = {result}");
                break;

            case 2:
                result = Subtract(num1, num2);
                Console.WriteLine($"\nResult = {result}");
                break;

            case 3:
                result = Multiply(num1, num2);
                Console.WriteLine($"\nResult = {result}");
                break;

            case 4:
                result = Divide(num1, num2);
                Console.WriteLine($"\nResult = {result}");
                break;

            default:
                Console.WriteLine("Invalid Choice.");
                break;
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}