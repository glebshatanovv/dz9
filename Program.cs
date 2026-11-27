
using System;
using System.Collections.Generic;

public interface IGame
{
    void Play(Team team);
}

public class Team
{
    public string Country { get; set; }
    public int Members { get; set; }

    public Team(string country)
    {
        Country = country;
        Members = 15;
    }
}

public class Beach : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + 
            " участвует в игре Пляж");
    }
}

public class Mousetrap : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + 
            " участвует в игре Мышеловка");
    }
}

public class Sea : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + 
            " участвует в игре Море");
    }
}

public class Fishing : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + 
            " участвует в игре Рыбалка");
    }
}

public class Postmen : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + 
            " участвует в игре Почтальоны");
    }
}

public class Slide : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + 
            " участвует в игре Горка");
    }
}

// Дополнительная игра
public class Basketball : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + 
            " участвует в игре Баскетбол");
    }
}

public class BigRaces
{
    private List<IGame> games = new List<IGame>();

    public void AddGame(IGame game)
    {
        games.Add(game);
    }

    public void Start(Team team)
    {
        Console.WriteLine("\nКоманда: " + team.Country);
        Console.WriteLine("Количество участников: " + team.Members);

        foreach (IGame game in games)
        {
            game.Play(team);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Team russia = new Team("Россия");
        Team france = new Team("Франция");
        Team china = new Team("Китай");
        Team kazakhstan = new Team("Казахстан");

        BigRaces races = new BigRaces();
        
        races.AddGame(new Beach());
        races.AddGame(new Mousetrap());
        races.AddGame(new Sea());
        races.AddGame(new Fishing());
        races.AddGame(new Postmen());
        races.AddGame(new Slide());
        races.AddGame(new Basketball());

        races.Start(russia);
        races.Start(france);
        races.Start(china);
        races.Start(kazakhstan);
    }
}
