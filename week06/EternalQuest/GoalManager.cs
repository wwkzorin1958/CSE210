using System.Globalization;
using System.Text;

public class GoalManager
{
    private const string DefaultSaveFile = "goals.txt";
    private readonly List<Goal> _goals = new();
    private int _score;

    public void Start()
    {
        Console.WriteLine("Welcome to Eternal Quest!");

        bool running = true;
        while (running)
        {
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu:");
            Console.WriteLine("  1. Create a new goal");
            Console.WriteLine("  2. List goals");
            Console.WriteLine("  3. Record an event");
            Console.WriteLine("  4. Save goals");
            Console.WriteLine("  5. Load goals");
            Console.WriteLine("  6. Quit");

            switch (ReadChoice("Select an option: ", 1, 6))
            {
                case 1:
                    CreateGoal();
                    break;
                case 2:
                    ListGoals();
                    break;
                case 3:
                    RecordEvent();
                    break;
                case 4:
                    SaveGoals(ReadSaveFilePath("save"));
                    break;
                case 5:
                    LoadGoals(ReadSaveFilePath("load"));
                    break;
                case 6:
                    running = false;
                    break;
            }
        }

        Console.WriteLine("Keep going on your quest!");
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    public void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("Goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void ListGoalNames()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("Goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].ShortName}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("Goal details:");
        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"  {goal.GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("Goal type:");
        Console.WriteLine("  1. Simple goal");
        Console.WriteLine("  2. Eternal goal");
        Console.WriteLine("  3. Checklist goal");
        int type = ReadChoice("Choose a type: ", 1, 3);

        string name = ReadRequiredText("Goal name: ");
        string description = ReadRequiredText("Goal description: ");
        int points = ReadPositiveInt("Points for each event: ");

        Goal goal;
        switch (type)
        {
            case 1:
                goal = new SimpleGoal(name, description, points);
                break;
            case 2:
                goal = new EternalGoal(name, description, points);
                break;
            default:
                int target = ReadPositiveInt("How many times must it be completed? ");
                int bonus = ReadNonNegativeInt("Bonus points for reaching the target: ");
                goal = new ChecklistGoal(name, description, points, target, bonus);
                break;
        }

        _goals.Add(goal);
        Console.WriteLine("Goal created.");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        Console.WriteLine("Goal details:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }

        int selection = ReadChoice("Which goal did you accomplish? ", 1, _goals.Count);
        Goal goal = _goals[selection - 1];
        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        int pointsEarned = goal.RecordEvent();
        _score = checked(_score + pointsEarned);
        Console.WriteLine($"Recorded! You earned {pointsEarned} points.");
        PlayEventSound(goal.IsComplete());
    }

    private static void PlayEventSound(bool completed)
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                if (!GoalSound.PlayWindows(completed))
                {
                    Console.WriteLine("Could not play the sound. Check your audio device and volume.");
                }
            }
            else
            {
                Console.Beep();
                if (completed)
                {
                    Thread.Sleep(150);
                    Console.Beep();
                }
            }
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not play the sound: {exception.Message}");
        }
        catch (DllNotFoundException exception)
        {
            Console.WriteLine($"Could not play the sound: {exception.Message}");
        }
        catch (EntryPointNotFoundException exception)
        {
            Console.WriteLine($"Could not play the sound: {exception.Message}");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Could not play the sound: {exception.Message}");
        }
    }

    public void SaveGoals() => SaveGoals(DefaultSaveFile);

    public void SaveGoals(string path)
    {
        try
        {
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(false)))
            {
                writer.WriteLine($"Score|{_score.ToString(CultureInfo.InvariantCulture)}");
                foreach (Goal goal in _goals)
                {
                    writer.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine($"Goals saved to '{path}'.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not save goals to '{path}': {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not save goals to '{path}': {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Could not save goals to '{path}': {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"Could not save goals to '{path}': {exception.Message}");
        }
    }

    public void LoadGoals() => LoadGoals(DefaultSaveFile);

    public void LoadGoals(string path)
    {
        try
        {
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
            {
                throw new FormatException("The save file is empty.");
            }

            string[] scoreFields = lines[0].Split('|');
            if (scoreFields.Length != 2 || scoreFields[0] != "Score")
            {
                throw new FormatException("The save file does not start with a valid score.");
            }

            int loadedScore = int.Parse(scoreFields[1], CultureInfo.InvariantCulture);
            if (loadedScore < 0)
            {
                throw new FormatException("The saved score cannot be negative.");
            }

            var loadedGoals = new List<Goal>();
            for (int i = 1; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    loadedGoals.Add(Goal.FromStringRepresentation(lines[i]));
                }
            }

            _goals.Clear();
            _goals.AddRange(loadedGoals);
            _score = loadedScore;
            Console.WriteLine($"Loaded {_goals.Count} goal(s) from '{path}'.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not load goals from '{path}': {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not load goals from '{path}': {exception.Message}");
        }
        catch (FormatException exception)
        {
            Console.WriteLine($"The save file '{path}' is invalid: {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"The save file '{path}' contains invalid goal data: {exception.Message}");
        }
        catch (OverflowException exception)
        {
            Console.WriteLine($"The save file '{path}' contains a number outside the supported range: {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"Could not load goals from '{path}': {exception.Message}");
        }
    }

    private static string ReadSaveFilePath(string action)
    {
        Console.Write($"File to {action} (press Enter for {DefaultSaveFile}): ");
        string? input = Console.ReadLine();
        if (input is null)
        {
            throw new InvalidOperationException("Input ended before the application could continue.");
        }

        return string.IsNullOrWhiteSpace(input) ? DefaultSaveFile : input.Trim();
    }

    private static int ReadChoice(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            int choice = ReadInt(prompt);
            if (choice >= minimum && choice <= maximum)
            {
                return choice;
            }

            Console.WriteLine($"Enter a number from {minimum} to {maximum}.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a number greater than zero.");
        }
    }

    private static int ReadNonNegativeInt(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value >= 0)
            {
                return value;
            }

            Console.WriteLine("Enter zero or a positive number.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                throw new InvalidOperationException("Input ended before the application could continue.");
            }

            if (int.TryParse(input, out int value))
            {
                return value;
            }

            Console.WriteLine("Enter a whole number.");
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                throw new InvalidOperationException("Input ended before the application could continue.");
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("This value cannot be empty.");
        }
    }
}
