using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Task 1");
        Console.Write("Enter base number: ");
        int baseNumber = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter exponent: ");
        int exponent = Convert.ToInt32(Console.ReadLine());

        int result = 1;
        for (int i = 0; i < exponent; ++i)
            result *= baseNumber;
        Console.WriteLine($"{baseNumber}^{exponent} = {result}");

        Console.WriteLine("\nTask 2");
        Console.Write("Enter x (>=100): ");
        int inputNumber = Convert.ToInt32(Console.ReadLine());

        int tempNumber = inputNumber;
        int digitCount = 0;
        while (tempNumber > 0)
        {
            tempNumber /= 10;
            ++digitCount;
        }

        int secondDigit = (inputNumber / (int)Math.Pow(10, digitCount - 2)) % 10;
        int firstDigit = inputNumber / (int)Math.Pow(10, digitCount - 1);
        int remainingDigits = inputNumber % (int)Math.Pow(10, digitCount - 2);
        int numberWithoutSecondDigit = firstDigit * (int)Math.Pow(10, digitCount - 2) + remainingDigits;
        int finalResult = numberWithoutSecondDigit * 10 + secondDigit;

        Console.WriteLine($"x = {inputNumber}");
        Console.WriteLine($"Result n = {finalResult}");
    }
}