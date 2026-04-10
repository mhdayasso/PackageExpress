using System;

namespace PackageExpress
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Display the welcome message for the shipping quote program
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // Ask the user to enter the package weight
            Console.WriteLine("Please enter the package weight:");
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            // Check if the package is too heavy to be shipped
            if (weight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                Console.ReadLine();
                return;
            }

            // Ask the user to enter the package width
            Console.WriteLine("Please enter the package width:");
            decimal width = Convert.ToDecimal(Console.ReadLine());

            // Ask the user to enter the package height
            Console.WriteLine("Please enter the package height:");
            decimal height = Convert.ToDecimal(Console.ReadLine());

            // Ask the user to enter the package length
            Console.WriteLine("Please enter the package length:");
            decimal length = Convert.ToDecimal(Console.ReadLine());

            // Add the dimensions together to check if the package is too large
            decimal dimensionTotal = width + height + length;

            // Check if the total dimensions are greater than the allowed limit
            if (dimensionTotal > 50)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                Console.ReadLine();
                return;
            }

            // Calculate the shipping quote using the required formula
            decimal quote = (width * height * length * weight) / 100;

            // Display the final shipping quote as a dollar amount
            Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("0.00"));

            // Thank the user after the quote is displayed
            Console.WriteLine("Thank you!");

            // Keep the console window open until the user presses Enter
            Console.ReadLine();
        }
    }
}