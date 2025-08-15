using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public class LibraryItem
{
    public string Type { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public decimal PerDayFee { get; set; }
    public int AmnestyDays { get; set; }
    public decimal MaxFee { get; set; }

    public LibraryItem(string type, DateTime dueDate, DateTime returnDate)
    {
        Type = type;
        DueDate = dueDate;
        ReturnDate = returnDate;

        // Set fee rules based on item type
        switch (Type.ToLower())
        {
            case "book":
                PerDayFee = 0.10m;
                AmnestyDays = 2;
                MaxFee = 5.00m;
                break;
            case "dvd":
                PerDayFee = 0.20m;
                AmnestyDays = 1;
                MaxFee = 10.00m;
                break;
            case "mag":
            case "magazine":
                PerDayFee = 0.05m;
                AmnestyDays = 3;
                MaxFee = 2.50m;
                break;
            default:
                throw new ArgumentException("Invalid item type.");
        }
    }

    public int LateDays()
    {
        TimeSpan difference = ReturnDate - DueDate;
        int lateDays = difference.Days;

        return Math.Max(0, lateDays - AmnestyDays);
    }

    public decimal Fee()
    {
        decimal fee = LateDays() * PerDayFee;
        return Math.Min(fee, MaxFee);
    }
}

public class LibraryLateFeeSimulator
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Library Late Fee Simulator!");

        // Get the number of borrowed items from the user
        Console.Write("Enter the number of borrowed items: ");
        int numberOfItems = int.Parse(Console.ReadLine());

        List<LibraryItem> items = new List<LibraryItem>();

        // Collect data for each item
        for (int i = 0; i < numberOfItems; i++)
        {
            Console.WriteLine($"\nItem #{i + 1}:");

            // Get item type
            Console.Write("Enter item type (book, DVD, mag): ");
            string type = Console.ReadLine();

            // Get due date
            DateTime dueDate = GetValidDate("Enter due date (yyyy-MM-dd): ");

            // Get return date
            DateTime returnDate = GetValidDate("Enter return date (yyyy-MM-dd): ");

            try
            {
                // Create a LibraryItem object and add it to the list
                LibraryItem item = new LibraryItem(type, dueDate, returnDate);
                items.Add(item);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Error: {e.Message}");
                i--; // Decrement i to re-enter the current item
            }
        }

        // Calculate and summarize fees
        decimal totalFees = 0;
        LibraryItem highestOffender = null;
        decimal highestFee = 0;

        Console.WriteLine("\n--- Fee Calculation ---");
        foreach (var item in items)
        {
            decimal fee = item.Fee();
            totalFees += fee;
            Console.WriteLine($"Item Type: {item.Type}, Due Date: {item.DueDate.ToString("yyyy-MM-dd")}, Return Date: {item.ReturnDate.ToString("yyyy-MM-dd")}, Late Fee: ${fee:F2}");

            if (fee > highestFee)
            {
                highestFee = fee;
                highestOffender = item;
            }
        }

        Console.WriteLine($"\nTotal Late Fees: ${totalFees:F2}");

        if (highestOffender != null)
        {
            Console.WriteLine($"Highest Offender: Item Type: {highestOffender.Type}, Fee: ${highestFee:F2}");
        }
        else
        {
            Console.WriteLine("No late fees incurred.");
        }

        Console.WriteLine("\nThank you for using the Library Late Fee Simulator!");
    }

    // Helper method to get a valid date from the user
    static DateTime GetValidDate(string prompt)
    {
        DateTime date;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date;
            }
            Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.");
        }
    }
}
