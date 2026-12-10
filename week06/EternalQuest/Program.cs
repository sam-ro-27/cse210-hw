using System;
// Creativity: This program exceeds the core requirements by automatically loading
// goals and score from goals.txt at startup, saving the score as the first line
// in the file, adding the checklist bonus only when the goal is complete,
// and showing the score and progress together when listing goals.

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();

        // Load goals from file if it exists
        string filePath = "goals.txt";
        goalManager.LoadGoals(filePath);

        while (true)
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Exit");
            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateNewGoal(goalManager);
                    break;
                case "2":
                    goalManager.DisplayGoals();
                    break;
                case "3":
                    RecordEvent(goalManager);
                    break;
                case "4":
                    goalManager.SaveGoals(filePath);
                    Console.WriteLine("Goals saved.");
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
    static void CreateNewGoal(GoalManager goalManager)
    {
        Console.WriteLine("What kind of goal?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        string type = Console.ReadLine();

        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Description: ");
        string description = Console.ReadLine();
        Console.Write("Points: ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            goalManager.AddGoal(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            goalManager.AddGoal(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            Console.Write("Target count: ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("Bonus: ");
            int bonus = int.Parse(Console.ReadLine());
            goalManager.AddGoal(new ChecklistGoal(name, description, points, target, bonus));
        }
    }

    static void RecordEvent(GoalManager goalManager)
    {
        goalManager.DisplayGoals();
        Console.Write("Which goal did you accomplish? ");
        int goalNumber = int.Parse(Console.ReadLine());
        goalManager.RecordEvent(goalNumber - 1);
    }
}