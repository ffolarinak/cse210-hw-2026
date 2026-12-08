
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        string filename = "eternal_quest.txt";

        // Creativity: Added a leveling system. Users level up
        // for every 500 points earned in their Eternal Quest.

        bool running = true;

        Console.WriteLine("================================");
        Console.WriteLine("       ETERNAL QUEST");
        Console.WriteLine("================================");
        Console.WriteLine("Welcome! Keep working towards your goals.");

        while (running)
        {
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Display Score and Level");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");

            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.DisplayGoals();
                    break;

                case "3":
                    manager.DisplayGoals();
                    Console.Write("Which goal did you accomplish? ");
                    if (int.TryParse(Console.ReadLine(), out int number))
                    {
                        manager.RecordGoal(number);
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid number.");
                    }
                    break;

                case "4":
                    int score = manager.GetScore();
                    int level = (score / 500) + 1;

                    Console.WriteLine($"\nYour total score: {score}");
                    Console.WriteLine($"Your current level: {level}");
                    Console.WriteLine($"Points until next level: {500 - (score % 500)}");
                    break;

                case "5":
                    manager.SaveGoals(filename);
                    break;

                case "6":
                    manager.LoadGoals(filename);
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nChoose the type of goal:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Enter your choice: ");
        string type = Console.ReadLine();

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine();

        Console.Write("Enter points for this goal: ");
        if (!int.TryParse(Console.ReadLine(), out int points) || points <= 0)
        {
            Console.WriteLine("Please enter a positive number of points.");
            return;
        }

        Goal goal;

        switch (type)
        {
            case "1":
                goal = new SimpleGoal(name, description, points);
                break;

            case "2":
                goal = new EternalGoal(name, description, points);
                break;

            case "3":
                Console.Write("How many times must you complete this goal? ");
                if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
                {
                    Console.WriteLine("Please enter a positive target.");
                    return;
                }

                Console.Write("Enter the completion bonus: ");
                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Please enter a valid bonus.");
                    return;
                }

                goal = new ChecklistGoal(name, description, points, target, bonus);
                break;

            default:
                Console.WriteLine("Invalid goal type.");
                return;
        }

        manager.AddGoal(goal);
        Console.WriteLine("Your new goal has been created!");
    }
}
