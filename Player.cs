using System.Net.Sockets;

/// <summary>
/// docs : https://ai.google.dev/gemini-api/docs/quickstart#c
/// </summary>
public class AiPlayer : Player
{
    const string API_KEY = "AIzaSyCFY38K89bowWben40lOkvur3lWA5Hm7HM";


    public AiPlayer(int health, List<Card> deck, int gridWidth, int gridHeight, int gold)
        : base(health, gridWidth, gridHeight, deck, gold)
    {
    }

    public override void Play()
    {

    }
}

public class ConsolePlayer : Player
{
    public ConsolePlayer(int health, List<Card> deck, int gridWidth, int gridHeight, int gold)
        : base(health, gridWidth, gridHeight, deck, gold)
    {
        this.shop = new Shop(this);
        shop.BuildShop();
    }

    public override void Play()
    {
        DisplayShop(shop!);
        DisplayBoard();
    }


    public void DisplayShop(Shop shop)
    {
        Console.WriteLine("current gold:" + gold);
        Console.WriteLine("---SHOP---");
        for (int i = 0; i < shop.currentRotation.Count(); i++)
        {
            Console.WriteLine($"{i + 1}: {shop.currentRotation[i].name} - Cost: {shop.currentRotation[i].cost}");
        }
        Console.WriteLine("the card do you want to buy?");
        int choice = int.Parse(Console.ReadLine()!);
        shop.Buy(choice - 1);
    }

    public void DisplayBoard()
    {
        Console.Write("   ");
        for (int col = 0; col < board.GetLength(1); col++)
        {
            Console.Write(col + " ");
        }
        Console.WriteLine();

        for (int row = 0; row < board.GetLength(0); row++)
        {
            Console.Write(row + "  ");

            for (int col = 0; col < board.GetLength(1); col++)
            {
                if (board[row, col] == null)
                {
                    Console.Write(". ");
                }
                else
                {
                    Console.Write(board[row, col]!.name + " ");
                }
            }

            Console.WriteLine();
        }

    }
}


public class OnlinePlayer : Player
{
    public NetworkStream stream;

    public OnlinePlayer(int health, List<Card> deck, int gridWidth, int gridHeight, int gold, NetworkStream stream)
        : base(health, gridWidth, gridHeight, deck, gold)
    {
        this.stream = stream;
        this.shop = new Shop(this);
        shop.BuildShop();
    }

    public ShopOffer[] GetShopRotation()
    {
        return this.shop!.currentRotation.Select((e) =>
        {
            return new ShopOffer() { id = e.id, };
        }).ToArray();
    }

    public void UpdateBoard(PreCombatUnitData[] units)
    {
        foreach (var u in units)
        {
            this.board[u.y, u.x] = CardDatabase.GetCard(u.id).unit.Clone();
        }
    }

    public override void Play()
    {
        // nothing to do, handle on the phone
    }
}

public abstract class Player
{
    public int health;

    public List<Card> deck;

    public GameUnit?[,] board;
    public int gold;
    public Shop? shop;

    public Player(int health, int gridWidth, int gridHeight, List<Card> deck, int gold)
    {
        this.health = health;
        this.board = new GameUnit?[gridHeight, gridWidth];
        this.deck = deck;
        this.gold = gold;
    }

    public abstract void Play();

    public bool HasUnits()
    {
        for (int i = 0; i < board.GetLength(0); i++)
        {
            for (int j = 0; j < board.GetLength(1); j++)
            {
                if (board[i, j] != null) return true;
            }
        }
        return false;
    }
}