/*
 * I added an Activity History Tracker. It records how many times each mindfulness activity has been completed and displays the activity history whenever the user returns to the main menu.
 */


using System;
using System.Collections.Generic;
using System.Threading;


class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        // Store the number of times each activity is completed.
        Dictionary<string, int> activityHistory = new Dictionary<string, int>()
        {
            {"Breathing Activity", 0},
            {"Reflection Activity", 0},
            {"Listing Activity", 0}
        };

        while (running)
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine();

            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflection Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. View Activity History");
            Console.WriteLine("5. Quit");

            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":

                    BreathingActivity breathing = new BreathingActivity();

                    breathing.Run();

                    activityHistory["Breathing Activity"]++;

                    break;

                case "2":

                    ReflectionActivity reflection = new ReflectionActivity();

                    reflection.Run();

                    activityHistory["Reflection Activity"]++;

                    break;

                case "3":

                    ListingActivity listing = new ListingActivity();

                    listing.Run();

                    activityHistory["Listing Activity"]++;

                    break;

                case "4":

                    Console.Clear();

                    Console.WriteLine("ACTIVITY HISTORY");
                    Console.WriteLine();

                    int total = 0;

                    foreach (var activity in activityHistory)
                    {
                        Console.WriteLine($"{activity.Key}: {activity.Value} times");

                        total += activity.Value;
                    }

                    Console.WriteLine();

                    Console.WriteLine($"Total Activities Completed: {total}");

                    Console.WriteLine();

                    Console.WriteLine("Press Enter to return to the menu.");

                    Console.ReadLine();

                    break;

                case "5":

                    running = false;

                    Console.WriteLine("Thank you for using the Mindfulness Program!");

                    break;

                default:

                    Console.WriteLine("Invalid choice. Please try again.");

                    Thread.Sleep(1500);

                    break;
            }
        }
    }
}