using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("Lab 2.1 (Level 1), Variant 9");
        Console.WriteLine("Integral: ∫[a..b] x / (3*(2+3x)^3) dx");
        Console.WriteLine("Default a=3, b=5, h=0.2\n");

        double a = ReadDouble("Enter a: ", 3.0);
        double b = ReadDouble("Enter b: ", 5.0);
        double h = ReadDouble("Enter h: ", 0.2);

        if (h <= 0)
        {
            Console.WriteLine("h must be > 0");
            return;
        }

        if (b < a)
        {
            double tmp = a;
            a = b;
            b = tmp;
        }

        int n = (int)Math.Round((b - a) / h);

        if (n <= 0)
        {
            Console.WriteLine("Invalid n. Check a, b, h.");
            return;
        }

        double adjustedB = a + n * h;

        Console.WriteLine("\nComputed n = " + n + " subintervals");
        Console.WriteLine("Adjusted b = " + adjustedB.ToString("0.########") + " (to fit step)\n");

        double rect = RectangleMidpoint(a, adjustedB, n);
        double trap = Trapezoid(a, adjustedB, n);


        double simp;
        if (n % 2 == 1)
        {
            int n2 = n + 1;
            double b2 = a + n2 * h;
            Console.WriteLine("Simpson requires even n -> using n = " + n2 + ", b = " + b2.ToString("0.########"));
            simp = Simpson(a, b2, n2);
        }
        else
        {
            simp = Simpson(a, adjustedB, n);
        }

        Console.WriteLine("\nResults (approx.):");
        Console.WriteLine("Rectangles (midpoint): " + rect.ToString("0.############"));
        Console.WriteLine("Trapezoids:           " + trap.ToString("0.############"));
        Console.WriteLine("Simpson:              " + simp.ToString("0.############"));
    }

    static double F(double x)
    {
        // f(x) = x / (3*(2+3x)^3)
        double denom = 3.0 * Math.Pow(2.0 + 3.0 * x, 3.0);
        return x / denom;
    }

    static double RectangleMidpoint(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = 0.0;

        for (int i = 0; i < n; i++)
        {
            double xLeft = a + i * h;
            double xMid = xLeft + h / 2.0;
            sum += F(xMid);
        }

        return sum * h;
    }

    static double Trapezoid(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = 0.5 * (F(a) + F(b));

        for (int i = 1; i < n; i++)
        {
            double x = a + i * h;
            sum += F(x);
        }

        return sum * h;
    }

    static double Simpson(double a, double b, int n)
    {

        double h = (b - a) / n;

        double sum = F(a) + F(b);

        for (int i = 1; i < n; i++)
        {
            double x = a + i * h;
            sum += (i % 2 == 0) ? 2.0 * F(x) : 4.0 * F(x);
        }

        return sum * (h / 3.0);
    }

    static double ReadDouble(string prompt, double defaultValue)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;

        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            return value;

        Console.WriteLine("Invalid number, using default: " + defaultValue);
        return defaultValue;
    }
}