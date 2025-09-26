using MyMonkeyApp;

// Display welcome banner
AsciiArt.DisplayWelcomeBanner();

bool running = true;

while (running)
{
    try
    {
        DisplayMenu();
        var choice = GetUserChoice();
        
        Console.WriteLine();
        
        switch (choice)
        {
            case "1":
                ListAllMonkeys();
                break;
            case "2":
                GetMonkeyByName();
                break;
            case "3":
                GetRandomMonkey();
                break;
            case "4":
                Console.WriteLine("Thanks for exploring monkeys! 🐵 Goodbye!");
                running = false;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Invalid choice. Please select 1-4.");
                Console.ResetColor();
                break;
        }
        
        if (running)
        {
            Console.WriteLine("\nPress any key to continue...");
            try
            {
                Console.ReadKey();
            }
            catch (InvalidOperationException)
            {
                // Handle piped input - just continue
                Console.ReadLine();
            }
            Console.Clear();
            AsciiArt.DisplayWelcomeBanner();
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ An error occurred: {ex.Message}");
        Console.ResetColor();
        Console.WriteLine("\nPress any key to continue...");
        try
        {
            Console.ReadKey();
        }
        catch (InvalidOperationException)
        {
            // Handle piped input - just continue
            Console.ReadLine();
        }
    }
}

static void DisplayMenu()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Please choose an option:");
    Console.ResetColor();
    Console.WriteLine("1. 📋 List all monkeys");
    Console.WriteLine("2. 🔍 Get details for a specific monkey by name");
    Console.WriteLine("3. 🎲 Get a random monkey");
    Console.WriteLine("4. 🚪 Exit app");
    Console.Write("\nEnter your choice (1-4): ");
}

static string GetUserChoice()
{
    var input = Console.ReadLine();
    return input?.Trim() ?? string.Empty;
}

static void ListAllMonkeys()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("📋 All Available Monkeys:");
    Console.WriteLine(new string('=', 50));
    Console.ResetColor();
    
    var monkeys = MonkeyHelper.GetAllMonkeys();
    
    if (monkeys.Count == 0)
    {
        Console.WriteLine("No monkeys found.");
        return;
    }
    
    for (int i = 0; i < monkeys.Count; i++)
    {
        var monkey = monkeys[i];
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"{i + 1:D2}. {monkey}");
        Console.ResetColor();
    }
    
    Console.WriteLine($"\nTotal: {monkeys.Count} monkey species");
}

static void GetMonkeyByName()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("🔍 Find Monkey by Name:");
    Console.WriteLine(new string('=', 30));
    Console.ResetColor();
    
    Console.Write("Enter monkey name: ");
    var name = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("❌ Please enter a valid monkey name.");
        Console.ResetColor();
        return;
    }
    
    var monkey = MonkeyHelper.FindMonkeyByName(name);
    
    if (monkey == null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ No monkey found with name '{name}'.");
        Console.WriteLine("\n💡 Try one of these names:");
        Console.ResetColor();
        
        var allMonkeys = MonkeyHelper.GetAllMonkeys();
        foreach (var m in allMonkeys.Take(5))
        {
            Console.WriteLine($"   • {m.Name}");
        }
        return;
    }
    
    DisplayMonkeyDetails(monkey);
}

static void GetRandomMonkey()
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("🎲 Random Monkey Selection:");
    Console.WriteLine(new string('=', 35));
    Console.ResetColor();
    
    // Display fun ASCII art
    AsciiArt.DisplayRandomMonkeyArt();
    
    var monkey = MonkeyHelper.GetRandomMonkey();
    var accessCount = MonkeyHelper.GetRandomAccessCount();
    
    Console.WriteLine($"🎯 You got: {monkey.Name}!");
    Console.WriteLine($"📊 Random selections made: {accessCount}");
    Console.WriteLine();
    
    DisplayMonkeyDetails(monkey);
}

static void DisplayMonkeyDetails(Monkey monkey)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"🐵 {monkey.Name}");
    Console.WriteLine(new string('-', monkey.Name.Length + 3));
    Console.ResetColor();
    
    Console.WriteLine($"📍 Location: {monkey.Location}");
    Console.WriteLine($"👥 Population: {monkey.Population:N0}");
    Console.WriteLine($"📝 Details: {monkey.Details}");
    
    if (!string.IsNullOrEmpty(monkey.ImageUrl))
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"🖼️  Image URL: {monkey.ImageUrl}");
        Console.ResetColor();
    }
}
