namespace MyMonkeyApp;

public static class AsciiArt
{
    private static readonly Random _random = new();
    
    private static readonly string[] _monkeyArt = 
    {
        @"
      .-""-.
     /     \
    | () () |
     \  ^  /
      |||||
      |||||",
        
        @"
    .=""""""=.
   /         \
  |  (o)   (o) |
  |     <     |
  |  \  -  /  |
   \  '---'  /
    '======='",
    
        @"
       .-""""""-.
      /  o   o  \
     |     ^     |
     |  \  v  /  |
      \ '-----' /
       \  ___  /
        '-----'",
    
        @"
     __   __
    (  '-'  )
     ) ___ (
    (  ___  )
     ) --- (
    '-------'",
    
        @"
      /|   /|  
     ( :-v-: )
      |  _  |
      | (_) |
       \___/"
    };
    
    public static void DisplayRandomMonkeyArt()
    {
        var art = _monkeyArt[_random.Next(_monkeyArt.Length)];
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(art);
        Console.ResetColor();
    }
    
    public static void DisplayWelcomeBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
 ╔══════════════════════════════════════╗
 ║          🐵 MONKEY EXPLORER 🐵       ║
 ║     Discover Amazing Primates!       ║
 ╚══════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }
}