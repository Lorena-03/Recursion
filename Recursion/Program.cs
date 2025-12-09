using System;

class Program
{
    // --- 1. Factorial ---
    static int Factorial(int n)
    {
        if (n == 1) // Base case
            return 1;
        return n * Factorial(n - 1); // Recursive step
    }

    // --- 2. Sum from 1 to n ---
    static int Sum(int n)
    {
        if (n == 1) // Base case
            return 1;
        return n + Sum(n - 1); // Recursive step
    }

    // --- 3. Fibonacci ---
    static int Fibonacci(int n)
    {
        if (n == 0 || n == 1) // Base case
            return n;
        return Fibonacci(n - 1) + Fibonacci(n - 2); // Recursive step
    }

    // --- 4. Power (base^exponent) ---
    static int Power(int b, int exp)
    {
        if (exp == 0) // Base case
            return 1;
        return b * Power(b, exp - 1); // Recursive step
    }

    // --- 5. Countdown ---
    static void Countdown(int n)
    {
        if (n == 0) // Base case
        {
            Console.WriteLine("End of countdown!");
            return;
        }

        Console.WriteLine(n);
        Countdown(n - 1);
    }

    // --- 6. Reverse a string ---
    static string ReverseString(string text)
    {
        if (text.Length <= 1) // Base case
            return text;

        return ReverseString(text.Substring(1)) + text[0]; // Recursive step
    }

    // --- 7. Sum of digits ---
    static int SumOfDigits(int n)
    {
        if (n < 10) // Base case
            return n;

        return (n % 10) + SumOfDigits(n / 10); // Recursive step
    }

    // ---------------------------
    //          MENU  
    // ---------------------------
    static void Main()
    {
        int option;

        do
        {
            Console.Clear();
            Console.WriteLine("====== RECURSION PROGRAMS ======");
            Console.WriteLine("1. Factorial");
            Console.WriteLine("2. Sum from 1 to n");
            Console.WriteLine("3. Fibonacci");
            Console.WriteLine("4. Power (base^exponent)");
            Console.WriteLine("5. Countdown");
            Console.WriteLine("6. Reverse a string");
            Console.WriteLine("7. Sum of digits of a number");
            Console.WriteLine("8. Exit");
            Console.Write("Choose an option: ");

            option = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (option)
            {
                case 1:
                    Console.Write("Enter a number: ");
                    int f = int.Parse(Console.ReadLine());
                    Console.WriteLine("Factorial: " + Factorial(f));
                    break;

                case 2:
                    Console.Write("Enter a number: ");
                    int s = int.Parse(Console.ReadLine());
                    Console.WriteLine("Total sum: " + Sum(s));
                    break;

                case 3:
                    Console.Write("Enter a number: ");
                    int fib = int.Parse(Console.ReadLine());
                    Console.WriteLine("Fibonacci: " + Fibonacci(fib));
                    break;

                case 4:
                    Console.Write("Base: ");
                    int b = int.Parse(Console.ReadLine());
                    Console.Write("Exponent: ");
                    int e = int.Parse(Console.ReadLine());
                    Console.WriteLine("Result: " + Power(b, e));
                    break;

                case 5:
                    Console.Write("Enter a number to count down from: ");
                    int c = int.Parse(Console.ReadLine());
                    Countdown(c);
                    break;

                case 6:
                    Console.Write("Enter a text: ");
                    string text = Console.ReadLine();
                    Console.WriteLine("Reversed: " + ReverseString(text));
                    break;

                case 7:
                    Console.Write("Enter a number: ");
                    int num = int.Parse(Console.ReadLine());
                    Console.WriteLine("Sum of digits: " + SumOfDigits(num));
                    break;

                case 8:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (option != 8)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }

        } while (option != 8);
    }
}
