using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    // =====================================
    // START THE PROGRAM
    // =====================================

    public void Start()
    {
        bool running = true;

        while (running)
        {
            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            int choice = ReadInteger("Select a choice: ", 1, 6);

            switch (choice)
            {
                case 1:
                    CreateGoal();
                    break;

                case 2:
                    ListGoalDetails();
                    break;

                case 3:
                    SaveGoals();
                    break;

                case 4:
                    LoadGoals();
                    break;

                case 5:
                    RecordEvent();
                    break;

                case 6:
                    running = false;
                    Console.WriteLine("Thank you for using Eternal Quest!");
                    break;
            }
        }
    }


    // =====================================
    // DISPLAY PLAYER INFORMATION
    // =====================================

    public void DisplayPlayerInfo()
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("         ETERNAL QUEST");
        Console.WriteLine("================================");

        Console.WriteLine($"Your current score: {_score}");

        // Creative feature: Quest Level System
        int level = (_score / 500) + 1;

        string rank;

        if (level == 1)
        {
            rank = "Beginner";
        }
        else if (level == 2)
        {
            rank = "Adventurer";
        }
        else if (level == 3)
        {
            rank = "Champion";
        }
        else
        {
            rank = "Legend";
        }

        Console.WriteLine($"Quest Level: {level} - {rank}");
        Console.WriteLine("================================");
    }


    // =====================================
    // LIST GOAL NAMES
    // =====================================

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }


    // =====================================
    // LIST GOAL DETAILS
    // =====================================

    public void ListGoalDetails()
    {
        Console.WriteLine("\nYour Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }


    // =====================================
    // CREATE NEW GOAL
    // =====================================

    public void CreateGoal()
    {
        Console.WriteLine("\nWhat type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        int choice = ReadInteger("Select a goal type: ", 1, 3);

        Console.Write("Enter the goal name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter the goal description: ");
        string description = Console.ReadLine() ?? "";

        int points = ReadInteger("Enter the points for this goal: ", 1, 1000000);

        Goal newGoal;

        if (choice == 1)
        {
            newGoal = new SimpleGoal(name, description, points);
        }
        else if (choice == 2)
        {
            newGoal = new EternalGoal(name, description, points);
        }
        else
        {
            int target = ReadInteger("Enter the number of times to complete this goal: ", 1, 1000000);

            int bonus = ReadInteger("Enter the completion bonus: ", 0, 1000000);

            newGoal = new ChecklistGoal(name, description, points, target, bonus);
        }

        _goals.Add(newGoal);

        Console.WriteLine("\nGoal created successfully!");
    }


    // =====================================
    // RECORD GOAL EVENT
    // =====================================

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        Console.WriteLine("\nWhich goal did you accomplish?:");

        ListGoalNames();

        int choice = ReadInteger("Enter the goal number: ", 1, _goals.Count);

        Goal selectedGoal = _goals[choice - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal has already been completed.");
            return;
        }

        selectedGoal.RecordEvent();

        int earnedPoints = selectedGoal.GetPointsForEvent();

        _score += earnedPoints;

        Console.WriteLine($"\nCongratulations! You earned {earnedPoints} points.");

        Console.WriteLine($"Your new score is {_score}.");

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("You have completed this goal!");
        }
    }


    // =====================================
    // SAVE GOALS
    // =====================================

    public void SaveGoals()
    {
        Console.Write("Enter the filename to save your goals: ");

        string fileName = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = "goals.txt";
        }

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully!");
    }


    // =====================================
    // LOAD GOALS
    // =====================================

    public void LoadGoals()
    {
        Console.Write("Enter the filename to load: ");

        string fileName = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(fileName))
        {
            fileName = "goals.txt";
        }

        if (!File.Exists(fileName))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);

        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        int loadedScore;

        if (!int.TryParse(lines[0], out loadedScore))
        {
            Console.WriteLine("The saved score is invalid.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            try
            {
                Goal goal = CreateGoalFromString(lines[i]);
                loadedGoals.Add(goal);
            }
            catch (Exception)
            {
                Console.WriteLine($"Could not load saved goal on line {i + 1}.");
            }
        }

        _goals = loadedGoals;
        _score = loadedScore;

        Console.WriteLine("Goals loaded successfully!");
    }


    // =====================================
    // RECREATE GOAL FROM SAVED INFORMATION
    // =====================================

    private Goal CreateGoalFromString(string line)
    {
        string[] parts = line.Split('|');

        if (parts[0] == "SimpleGoal")
        {
            return new SimpleGoal(
                parts[1],
                parts[2],
                int.Parse(parts[3]),
                bool.Parse(parts[4])
            );
        }

        else if (parts[0] == "EternalGoal")
        {
            return new EternalGoal(
                parts[1],
                parts[2],
                int.Parse(parts[3])
            );
        }

        else if (parts[0] == "ChecklistGoal")
        {
            return new ChecklistGoal(
                parts[1],
                parts[2],
                int.Parse(parts[3]),
                int.Parse(parts[4]),
                int.Parse(parts[5]),
                int.Parse(parts[6])
            );
        }

        throw new FormatException("Unknown goal type.");
    }


    // =====================================
    // HELPER METHOD FOR INTEGER INPUT
    // =====================================

    private int ReadInteger(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = Console.ReadLine() ?? "";

            int number;

            if (int.TryParse(input, out number))
            {
                if (number >= minimum && number <= maximum)
                {
                    return number;
                }
            }

            Console.WriteLine($"Please enter a number between {minimum} and {maximum}.");
        }
    }
}