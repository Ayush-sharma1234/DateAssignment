using System;
using System.Collections.Generic;
using System.Linq;

namespace DateFriday
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int yearsToLookAhead = 5;
            List<DateTime> all13th = GetAll13thDates(yearsToLookAhead);

            while (true)
            {
                Console.WriteLine("1 - Show all 13th dates (next 5 years)");
                Console.WriteLine("2 - Show only Friday the 13th (next 5 years)");
                Console.WriteLine("3 - Exit");
                Console.Write("Choose an option (1-3): ");

                string choice = Console.ReadLine()?.Trim();

                if (choice == "1")
                {
                    Console.WriteLine("\nAll 13th dates for the next 5 years:\n");
                    ShowDates(all13th);
                }
                else if (choice == "2")
                {
                    var friday13th = all13th.Where(d => d.DayOfWeek == DayOfWeek.Friday);
                    Console.WriteLine("\nFriday the 13th dates for the next 5 years:\n");
                    ShowDates(friday13th);
                }
                else if (choice == "3")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Enter 1, 2, or 3.");
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
            }
        }

        static List<DateTime> GetAll13thDates(int numberOfYears)
        {
            var dates = new List<DateTime>();
            DateTime today = DateTime.Today;
            int totalMonths = numberOfYears * 12;

            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            for (int i = 0; i < totalMonths; i++)
            {
                DateTime thisMonthStart = monthStart.AddMonths(i);
                DateTime the13th = thisMonthStart.AddDays(12);

                if (the13th < today)
                    continue;

                dates.Add(the13th);
            }

            return dates;
        }

        static void ShowDates(IEnumerable<DateTime> dates)
        {
            foreach (var d in dates)
            {
                Console.WriteLine(d.ToString("dd MMMM yyyy (dddd)"));
            }
        }
    }
}
