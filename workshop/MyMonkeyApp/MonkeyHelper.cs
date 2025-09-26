namespace MyMonkeyApp;

public static class MonkeyHelper
{
    private static int _randomAccessCount = 0;
    private static readonly Random _random = new();
    
    private static readonly List<Monkey> _monkeys = new()
    {
        new Monkey 
        { 
            Name = "Baboon", 
            Location = "Africa & Arabia", 
            Population = 10000, 
            Details = "Baboons are African and Arabian Old World monkeys belonging to the genus Papio, part of the subfamily Cercopithecinae.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/baboon.jpg"
        },
        new Monkey 
        { 
            Name = "Capuchin Monkey", 
            Location = "Central & South America", 
            Population = 23000, 
            Details = "The capuchin monkeys are New World monkeys of the subfamily Cebinae. Prior to 2011, the subfamily contained only a single genus, Cebus.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/capuchin.jpg"
        },
        new Monkey 
        { 
            Name = "Blue Monkey", 
            Location = "Central and East Africa", 
            Population = 200000, 
            Details = "The blue monkey or diademed monkey is a species of Old World monkey native to Central and East Africa, ranging from the upper Congo River basin east to the East African Rift and south to northern Angola and Zambia",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/bluemonkey.jpg"
        },
        new Monkey 
        { 
            Name = "Squirrel Monkey", 
            Location = "Central & South America", 
            Population = 300000, 
            Details = "Squirrel monkeys are New World monkeys of the genus Saimiri. They are the only genus in the subfamily Saimirinae.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/squirrelmonkey.jpg"
        },
        new Monkey 
        { 
            Name = "Golden Lion Tamarin", 
            Location = "Brazil", 
            Population = 3000, 
            Details = "The golden lion tamarin also known as the golden marmoset, is a small New World monkey of the family Callitrichidae.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/goldenlion.jpg"
        },
        new Monkey 
        { 
            Name = "Howler Monkey", 
            Location = "South America", 
            Population = 15000, 
            Details = "Howler monkeys are among the largest of the New World monkeys. Fifteen species are currently recognised. Previously classified in the family Cebidae, they are now placed in the family Atelidae.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/howler.jpg"
        },
        new Monkey 
        { 
            Name = "Japanese Macaque", 
            Location = "Japan", 
            Population = 114000, 
            Details = "The Japanese macaque, is a terrestrial Old World monkey species that is native to Japan. They are also sometimes known as the snow monkey because they live in areas where snow covers the ground for months each year",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/japanesemacaque.jpg"
        },
        new Monkey 
        { 
            Name = "Mandrill", 
            Location = "Southern Cameroon, Equatorial Guinea, Gabon, and the Republic of the Congo", 
            Population = 7000, 
            Details = "The mandrill is a primate of the Old World monkey family, closely related to the baboons and even more closely to the drill. It is found in southern Cameroon, Equatorial Guinea, Gabon, and the Republic of the Congo.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/mandrill.jpg"
        },
        new Monkey 
        { 
            Name = "Proboscis Monkey", 
            Location = "Borneo", 
            Population = 7000, 
            Details = "The proboscis monkey or long-nosed monkey, known as the bekantan in Malay, is a reddish-brown arboreal Old World monkey that is endemic to the southeast Asian island of Borneo.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/proboscismonkey.jpg"
        },
        new Monkey 
        { 
            Name = "Red-shanked Douc", 
            Location = "Vietnam, Laos", 
            Population = 1000, 
            Details = "The red-shanked douc is a species of Old World monkey, among the most colourful of all primates. This monkey is sometimes called the costumed ape for its extravagant appearance. From its knees to its ankles it sports maroon-red stockings, and it appears to wear white forearm warmers.",
            ImageUrl = "https://raw.githubusercontent.com/jamesmontemagno/app-monkeys/master/douc.jpg"
        }
    };

    public static List<Monkey> GetAllMonkeys()
    {
        return _monkeys.ToList();
    }

    public static Monkey? FindMonkeyByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;
            
        return _monkeys.FirstOrDefault(m => 
            string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public static Monkey GetRandomMonkey()
    {
        _randomAccessCount++;
        var randomIndex = _random.Next(_monkeys.Count);
        return _monkeys[randomIndex];
    }

    public static int GetRandomAccessCount()
    {
        return _randomAccessCount;
    }
}