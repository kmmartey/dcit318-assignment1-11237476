using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nChoose an application to run:");
            Console.WriteLine("1. Grade Calculator");
            Console.WriteLine("2. Ticket Price Calculator");
            Console.WriteLine("3. Triangle Type Identifier");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice (1-4): ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    GradeCalculator.Run();
                    break;
                case "2":
                    TicketPriceCalculator.Run();
                    break;
                case "3":
                    TriangleTypeIdentifier.Run();
                    break;
                case "4":
                    Console.WriteLine("Exiting program. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please select 1-4.");
                    break;
            }
        }
    }
}

class GradeCalculator
{
    public static void Run()
    {
        while (true)
        {
            try
            {
                Console.Write("\nEnter a numerical grade (0-100), or type 'back' to return to menu: ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input) && input.Trim().Equals("back", StringComparison.OrdinalIgnoreCase))
                    return;

                if (string.IsNullOrWhiteSpace(input))
                    throw new ArgumentException("Input cannot be empty or whitespace.");

                if (input.Contains(' '))
                    throw new ArgumentException("Input cannot contain spaces.");

                if (!int.TryParse(input, out int grade))
                    throw new FormatException("Input must be a valid number.");

                if (grade < 0 || grade > 100)
                    throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 0 and 100.");

                string letterGrade;

                if (grade >= 90)
                    letterGrade = "A";
                else if (grade >= 80)
                    letterGrade = "B";
                else if (grade >= 70)
                    letterGrade = "C";
                else if (grade >= 60)
                    letterGrade = "D";
                else
                    letterGrade = "F";

                Console.WriteLine($"Letter grade: {letterGrade}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message} Try again or type 'back' to return.");
            }
        }
    }
}

class TicketPriceCalculator
{
    public static void Run()
    {
        while (true)
        {
            try
            {
                Console.Write("\nEnter your age (or type 'back' to return to menu): ");
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input) && input.Trim().Equals("back", StringComparison.OrdinalIgnoreCase))
                    return;

                if (string.IsNullOrWhiteSpace(input))
                    throw new ArgumentException("Input cannot be empty or whitespace.");

                if (input.Contains(' '))
                    throw new ArgumentException("Input cannot contain spaces.");

                if (!int.TryParse(input, out int age))
                    throw new FormatException("Input must be a valid integer.");

                if (age < 0)
                    throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative.");

                double price = (age <= 12 || age >= 65) ? 7.0 : 10.0;

                Console.WriteLine($"Your ticket price is GHC{price}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message} Try again or type 'back' to return.");
            }
        }
    }
}

class TriangleTypeIdentifier
{
    public static void Run()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\nEnter the lengths of the three sides of the triangle (or type 'back' to return to menu):");

                Console.Write("Side 1: ");
                string? input1 = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input1) && input1.Trim().Equals("back", StringComparison.OrdinalIgnoreCase))
                    return;

                Console.Write("Side 2: ");
                string? input2 = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input2) && input2.Trim().Equals("back", StringComparison.OrdinalIgnoreCase))
                    return;

                Console.Write("Side 3: ");
                string? input3 = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input3) && input3.Trim().Equals("back", StringComparison.OrdinalIgnoreCase))
                    return;

                // Validate no spaces in any input
                if (input1?.Contains(' ') == true || input2?.Contains(' ') == true || input3?.Contains(' ') == true)
                    throw new ArgumentException("Inputs cannot contain spaces.");

                if (!double.TryParse(input1, out double side1) ||
                    !double.TryParse(input2, out double side2) ||
                    !double.TryParse(input3, out double side3))
                {
                    throw new FormatException("All sides must be valid numbers.");
                }

                if (side1 <= 0 || side2 <= 0 || side3 <= 0)
                    throw new ArgumentOutOfRangeException("Sides must be positive numbers.");

                if ((side1 + side2 <= side3) || (side1 + side3 <= side2) || (side2 + side3 <= side1))
                {
                    Console.WriteLine("The sides do not form a valid triangle.");
                    return;
                }

                if (side1 == side2 && side2 == side3)
                    Console.WriteLine("Equilateral triangle");
                else if (side1 == side2 || side1 == side3 || side2 == side3)
                    Console.WriteLine("Isosceles triangle");
                else
                    Console.WriteLine("Scalene triangle");

                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message} Try again or type 'back' to return.");
            }
        }
    }
}
