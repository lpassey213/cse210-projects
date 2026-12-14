using System;
using System.Collections.Generic;

// Creativity addition: The program counts completed activities this session.

class Program
{
    static void Main(string[] args)
    {
        int completedActivities = 0;
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.Write("Select a choice: ");
            choice = Console.ReadLine();

            Activity activity = null;

            if (choice == "1") activity = new BreathingActivity();
            else if (choice == "2") activity = new ReflectionActivity();
            else if (choice == "3") activity = new ListingActivity();
            else if (choice == "4") break;
            else
            {
                Console.WriteLine("Invalid choice.");
                Activity.Pause(1500);
            }

            if (activity != null)
            {
                activity.Run();
                completedActivities++;
                Console.WriteLine("Activities completed this session: " + completedActivities);
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
    }
}