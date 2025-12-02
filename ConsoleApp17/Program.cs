using System;

class WebinarParticipant
{
    private static int seats = 10;
    public string Name { get; private set; }
    public bool Registered { get; private set; }

    public WebinarParticipant(string name)
    {
        if (seats > 0)
        {
            Name = name;
            seats--;
            Registered = true;
            Console.WriteLine($"Участник {name} зарегистрирован. Осталось мест: {seats}");
        }
        else
        {
            Registered = false;
            Console.WriteLine("Свободных мест нет. Регистрация невозможна.");
        }
    }
}

class Item
{
    public string Name { get; set; }
    public int Level { get; set; }
    public int Price { get; set; }
    public double Weight { get; set; }

    public Item(string name, int level, int price, double weight)
    {
        Name = name;
        Level = level;
        Price = price;
        Weight = weight;
    }
}

class Player
{
    public string Name { get; set; }
    public Item[] Inventory { get; private set; }
    int count;

    public Player(string name)
    {
        Name = name;
        Inventory = new Item[30];
        count = 0;
    }

    public void AddItem(Item item)
    {
        if (count == Inventory.Length)
        {
            Item[] n = new Item[Inventory.Length + 10];
            for (int i = 0; i < Inventory.Length; i++) n[i] = Inventory[i];
            Inventory = n;
        }
        Inventory[count++] = item;
    }

    public void RemoveItem(Item item)
    {
        for (int i = 0; i < count; i++)
        {
            if (Inventory[i] == item)
            {
                for (int j = i; j < count - 1; j++)
                    Inventory[j] = Inventory[j + 1];
                count--;
                return;
            }
        }
    }

    public double TotalWeight()
    {
        double sum = 0;
        for (int i = 0; i < count; i++) sum += Inventory[i].Weight;
        return sum;
    }

    public int TotalPrice()
    {
        int sum = 0;
        for (int i = 0; i < count; i++) sum += Inventory[i].Price;
        return sum;
    }

    public Item[] FindByLevel(int lvl)
    {
        Item[] res = new Item[count];
        int k = 0;
        for (int i = 0; i < count; i++)
            if (Inventory[i].Level == lvl)
                res[k++] = Inventory[i];
        Item[] r = new Item[k];
        for (int i = 0; i < k; i++) r[i] = res[i];
        return r;
    }

    public Item[] FindByPrice(int price)
    {
        Item[] res = new Item[count];
        int k = 0;
        for (int i = 0; i < count; i++)
            if (Inventory[i].Price == price)
                res[k++] = Inventory[i];
        Item[] r = new Item[k];
        for (int i = 0; i < k; i++) r[i] = res[i];
        return r;
    }
}

class Bus
{
    public int Route { get; set; }
    public int Passengers { get; set; }

    public Bus(int route, int passengers)
    {
        Route = route;
        Passengers = passengers;
    }
}

class Autopark
{
    public Bus[] Buses { get; private set; }
    int count;
    public int TotalPassengers
    {
        get
        {
            int sum = 0;
            for (int i = 0; i < count; i++) sum += Buses[i].Passengers;
            return sum;
        }
    }

    public Autopark()
    {
        Buses = new Bus[20];
        count = 0;
    }

    public void AddBus(Bus b)
    {
        Buses[count++] = b;
    }

    public Bus[] FindRoute(int r)
    {
        Bus[] temp = new Bus[count];
        int k = 0;
        for (int i = 0; i < count; i++)
            if (Buses[i].Route == r)
                temp[k++] = Buses[i];
        Bus[] result = new Bus[k];
        for (int i = 0; i < k; i++) result[i] = temp[i];
        for (int i = 0; i < k - 1; i++)
            for (int j = i + 1; j < k; j++)
                if (result[i].Route > result[j].Route)
                {
                    var t = result[i];
                    result[i] = result[j];
                    result[j] = t;
                }
        return result;
    }
}

class GradeBook
{
    public int[] Scores { get; }
    public int MinScore { get; }
    public int MaxScore { get; }
    public double AverageScore { get; }
    public double MedianScore { get; }
    public int? ModeScore { get; }

    public GradeBook(int[] scores)
    {
        Scores = scores;
        if (scores.Length == 0)
        {
            MinScore = 0;
            MaxScore = 0;
            AverageScore = 0;
            MedianScore = 0;
            ModeScore = null;
            return;
        }

        int min = scores[0], max = scores[0], sum = 0;
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] < min) min = scores[i];
            if (scores[i] > max) max = scores[i];
            sum += scores[i];
        }
        MinScore = min;
        MaxScore = max;
        AverageScore = (double)sum / scores.Length;

        int[] sorted = new int[scores.Length];
        for (int i = 0; i < scores.Length; i++) sorted[i] = scores[i];
        for (int i = 0; i < sorted.Length - 1; i++)
            for (int j = i + 1; j < sorted.Length; j++)
                if (sorted[i] > sorted[j])
                {
                    int t = sorted[i];
                    sorted[i] = sorted[j];
                    sorted[j] = t;
                }

        if (sorted.Length % 2 == 1)
            MedianScore = sorted[sorted.Length / 2];
        else
            MedianScore = (sorted[sorted.Length / 2 - 1] + sorted[sorted.Length / 2]) / 2.0;

        int bestCount = 0;
        int? mode = null;
        for (int i = 0; i < sorted.Length; i++)
        {
            int c = 1;
            for (int j = i + 1; j < sorted.Length; j++)
                if (sorted[j] == sorted[i]) c++;
            if (c > bestCount)
            {
                bestCount = c;
                mode = sorted[i];
            }
        }
        ModeScore = mode;
    }
}

enum Suit { Пика, Трефа, Бубна, Черва }
enum Rank { Шесть, Семь, Восемь, Девять, Десять, Валет, Дама, Король, Туз }

class Card
{
    public Suit Suit { get; set; }
    public Rank Rank { get; set; }
    public Card(Suit s, Rank r)
    {
        Suit = s;
        Rank = r;
    }
    public override string ToString() => $"{Suit}:{Rank}";
}

class Deck
{
    public Card[] Cards { get; private set; }
    int count;

    public Deck()
    {
        Cards = new Card[36];
        count = 0;
    }

    public void Create()
    {
        count = 0;
        foreach (Suit s in Enum.GetValues(typeof(Suit)))
            foreach (Rank r in Enum.GetValues(typeof(Rank)))
                Cards[count++] = new Card(s, r);
    }

    public void Shuffle()
    {
        Random rnd = new Random();
        for (int i = 0; i < count; i++)
        {
            int j = rnd.Next(count);
            var t = Cards[i];
            Cards[i] = Cards[j];
            Cards[j] = t;
        }
    }

    public void Print()
    {
        for (int i = 0; i < count; i++)
            Console.WriteLine(Cards[i]);
    }

    public Card[] GiveCards(int playerCards)
    {
        if (playerCards >= 6) return new Card[0];
        int need = 6 - playerCards;
        Card[] taken = new Card[need];
        for (int i = 0; i < need; i++)
            taken[i] = Cards[i];
        for (int i = need; i < count; i++)
            Cards[i - need] = Cards[i];
        count -= need;
        return taken;
    }
}

class Program
{
    static void Main()
    {
        new WebinarParticipant("Иван");
        new WebinarParticipant("Аня");

        Player p = new Player("Hero");
        p.AddItem(new Item("Sword", 1, 200, 3.5));
        p.AddItem(new Item("Shield", 1, 150, 5));
        Console.WriteLine(p.TotalWeight());
        Console.WriteLine(p.TotalPrice());

        Autopark park = new Autopark();
        park.AddBus(new Bus(83, 30));
        park.AddBus(new Bus(50, 20));
        park.AddBus(new Bus(83, 15));
        Bus[] r83 = park.FindRoute(83);
        for (int i = 0; i < r83.Length; i++) Console.WriteLine(r83[i].Route + " " + r83[i].Passengers);
        Console.WriteLine(park.TotalPassengers);

        GradeBook gb = new GradeBook(new int[] { 5, 4, 5, 3, 2, 5 });
        Console.WriteLine(gb.MinScore);
        Console.WriteLine(gb.MaxScore);
        Console.WriteLine(gb.AverageScore);
        Console.WriteLine(gb.MedianScore);
        Console.WriteLine(gb.ModeScore);

        Deck d = new Deck();
        d.Create();
        d.Shuffle();
        d.Print();
        Card[] take = d.GiveCards(4);
        for (int i = 0; i < take.Length; i++) Console.WriteLine("Получил: " + take[i]);
    }
}
