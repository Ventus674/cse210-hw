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

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();

            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");

            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    SaveGoals();
                    break;

                case "4":
                    LoadGoals();
                    break;

                case "5":
                    RecordEvent();
                    break;

                case "6":
                    Console.WriteLine(
                        "Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid menu choice.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        int progress = _score % 1000;
        int filledBars = progress / 100;

        string progressBar = new string('#', filledBars);
        progressBar += new string('-', 10 - filledBars);

        Console.WriteLine("==============================");
        Console.WriteLine("        ETERNAL QUEST");
        Console.WriteLine("==============================");
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level: {level}");
        Console.WriteLine($"Rank: {GetRank()}");
        Console.WriteLine(
            $"Progress: [{progressBar}] {progress}/1000 XP");
        Console.WriteLine("==============================");
    }

    private int GetLevel()
    {
        return (_score / 1000) + 1;
    }

    private string GetRank()
    {
        int level = GetLevel();

        if (level >= 50)
        {
            return "Legend";
        }
        else if (level >= 25)
        {
            return "Master";
        }
        else if (level >= 15)
        {
            return "Champion";
        }
        else if (level >= 10)
        {
            return "Knight";
        }
        else if (level >= 5)
        {
            return "Adventurer";
        }
        else
        {
            return "Beginner";
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        Console.Write(
            "Which type of goal would you like to create? ");

        string goalType = Console.ReadLine() ?? "";

        if (goalType != "1" &&
            goalType != "2" &&
            goalType != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadText(
            "What is the name of your goal? ");

        string description = ReadText(
            "What is a short description of it? ");

        int points = ReadNumber(
            "What is the amount of points associated with this goal? ",
            1);

        if (goalType == "1")
        {
            SimpleGoal goal = new SimpleGoal(
                name, description, points);

            _goals.Add(goal);
        }
        else if (goalType == "2")
        {
            EternalGoal goal = new EternalGoal(
                name, description, points);

            _goals.Add(goal);
        }
        else if (goalType == "3")
        {
            int target = ReadNumber(
                "How many times must this goal be accomplished? ",
                1);

            int bonus = ReadNumber(
                "What is the bonus for completing this goal? ",
                0);

            ChecklistGoal goal = new ChecklistGoal(
                name, description, points, target, bonus);

            _goals.Add(goal);
        }

        Console.WriteLine("Your goal has been created!");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
            return;
        }

        Console.WriteLine("Your goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
            return;
        }

        ListGoalNames();

        int choice = ReadNumber(
            "Which goal did you accomplish? ", 1);

        int index = choice - 1;

        if (index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal selectedGoal = _goals[index];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine(
                "You have already completed this goal.");

            return;
        }

        int previousLevel = GetLevel();
        string previousRank = GetRank();

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine(
            $"Congratulations! You earned {earnedPoints} points!");

        Console.WriteLine(
            $"You now have {_score} points.");

        int newLevel = GetLevel();
        string newRank = GetRank();

        if (newLevel > previousLevel)
        {
            Console.WriteLine();
            Console.WriteLine("******************************");
            Console.WriteLine("          LEVEL UP!");
            Console.WriteLine(
                $"You have reached Level {newLevel}!");
            Console.WriteLine("******************************");
        }

        if (newRank != previousRank)
        {
            Console.WriteLine();
            Console.WriteLine("******************************");
            Console.WriteLine("          NEW RANK!");
            Console.WriteLine(
                $"You are now a {newRank}!");
            Console.WriteLine("******************************");
        }
    }

    public void SaveGoals()
    {
        Console.Write(
            "What is the filename for the goal file? ");

        string filename = Console.ReadLine() ?? "";

        try
        {
            using (StreamWriter outputFile =
                new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(
                        goal.GetStringRepresentation());
                }
            }

            Console.WriteLine(
                "Your goals and score have been saved.");
        }
        catch (Exception)
        {
            Console.WriteLine("Unable to save the file.");
        }
    }

    public void LoadGoals()
    {
        Console.Write(
            "What is the filename for the goal file? ");

        string filename = Console.ReadLine() ?? "";

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                throw new FormatException();
            }

            int loadedScore = int.Parse(lines[0]);

            if (loadedScore < 0)
            {
                throw new FormatException();
            }

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts.Length < 4)
                {
                    throw new FormatException();
                }

                string goalType = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (points < 1)
                {
                    throw new FormatException();
                }

                if (goalType == "SimpleGoal")
                {
                    if (parts.Length != 5)
                    {
                        throw new FormatException();
                    }

                    bool isComplete = bool.Parse(parts[4]);

                    SimpleGoal goal = new SimpleGoal(
                        name, description, points, isComplete);

                    loadedGoals.Add(goal);
                }
                else if (goalType == "EternalGoal")
                {
                    if (parts.Length != 4)
                    {
                        throw new FormatException();
                    }

                    EternalGoal goal = new EternalGoal(
                        name, description, points);

                    loadedGoals.Add(goal);
                }
                else if (goalType == "ChecklistGoal")
                {
                    if (parts.Length != 7)
                    {
                        throw new FormatException();
                    }

                    int target = int.Parse(parts[4]);
                    int bonus = int.Parse(parts[5]);
                    int amountCompleted = int.Parse(parts[6]);

                    if (target < 1 ||
                        bonus < 0 ||
                        amountCompleted < 0 ||
                        amountCompleted > target)
                    {
                        throw new FormatException();
                    }

                    ChecklistGoal goal = new ChecklistGoal(
                        name, description, points,
                        target, bonus, amountCompleted);

                    loadedGoals.Add(goal);
                }
                else
                {
                    throw new FormatException();
                }
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine(
                "Your goals and score have been loaded.");
        }
        catch (Exception)
        {
            Console.WriteLine(
                "Unable to load the file. Check the file format.");
        }
    }

    private int ReadNumber(string prompt, int minimum)
    {
        int number;

        while (true)
        {
            Console.Write(prompt);

            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out number) &&
                number >= minimum)
            {
                return number;
            }

            Console.WriteLine(
                $"Please enter a number of at least {minimum}.");
        }
    }

    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim().Replace("|", "/");
            }

            Console.WriteLine("Please enter a valid response.");
        }
    }
}
