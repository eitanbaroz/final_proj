using System.Text;
using System.Text.Json;

public class Game
{
    public const int GRID_WIDTH = 6;
    public const int GRID_HEIGHT = 3;
    public const int START_HEALTH = 5;
    public const int START_GOLD = 5;

    public Player player;
    public Player enemy;

    public Game()
    {
        List<Card> PlayerDeck = [CardDatabase.GetCard(1), CardDatabase.GetCard(2), CardDatabase.GetCard(3), CardDatabase.GetCard(4), CardDatabase.GetCard(5), CardDatabase.GetCard(6), CardDatabase.GetCard(7), CardDatabase.GetCard(8), CardDatabase.GetCard(9)];
        List<Card> EnemyDeck = [CardDatabase.GetCard(1), CardDatabase.GetCard(2), CardDatabase.GetCard(3), CardDatabase.GetCard(4), CardDatabase.GetCard(5), CardDatabase.GetCard(6), CardDatabase.GetCard(7), CardDatabase.GetCard(8), CardDatabase.GetCard(9)];

        // creates shop for player and enemy as they are console players
        player = new ConsolePlayer(START_HEALTH, PlayerDeck, GRID_WIDTH, GRID_HEIGHT, START_GOLD);
        enemy = new ConsolePlayer(START_HEALTH, EnemyDeck, GRID_WIDTH, GRID_HEIGHT, START_GOLD);
    }

    public Game(OnlinePlayer player)
    {
        this.player = player;

        List<Card> EnemyDeck = [CardDatabase.GetCard(1), CardDatabase.GetCard(2), CardDatabase.GetCard(3), CardDatabase.GetCard(4), CardDatabase.GetCard(5), CardDatabase.GetCard(6), CardDatabase.GetCard(7), CardDatabase.GetCard(8), CardDatabase.GetCard(9)];
        this.enemy = new ConsolePlayer(START_HEALTH, EnemyDeck, GRID_WIDTH, GRID_HEIGHT, START_GOLD); ;
    }

    public void DisplayBoard(GameUnit?[,] board)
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
                if (board[row, col] == null || board[row, col]!.health <= 0)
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

    public void Run()
    {
        //timer
        for (int i = 0; i < 2; i++)
        {
            player.Play();
            enemy.Play();
        }

        GameUnit?[,] tempBoard = new GameUnit[GRID_HEIGHT * 2, GRID_WIDTH];

        // Copy units from player & enemy to the temp board 
        foreach (GameUnit? u in player.board)
        {
            if (u == null) continue;
            tempBoard[u.startY, u.startX] = u.Clone();
        }
        foreach (GameUnit? u in enemy.board)
        {
            if (u == null) continue;
            tempBoard[u.startY + GRID_HEIGHT, u.startX] = u.Clone();
            u.startY += GRID_HEIGHT;
        }

        CancellationTokenSource source = new();

        foreach (GameUnit g in tempBoard)
        {
            if (g != null) Task.Run(() => g.Attack(tempBoard, source.Token));
        }

        Action sendToOnlinePlayers = async () =>
        {
            List<InCombatUnitData> units = new();

            foreach (GameUnit g in tempBoard)
            {
                if (g != null && g.health > 0)
                {
                    units.Add(new InCombatUnitData()
                    {
                        id = -1, // TODO :CARD AND UNIT SHOULD HAVE THE SA,E ID
                        x = g.gameX,
                        y = g.gameY,
                        currhealth = g.health,
                        maxhealth = 100, // TODO : ADD MAX HEALTH
                    });
                }
            }

            ServerResponse res = new ServerResponse()
            {
                type = "ongoing",
                data = units,
            };

            byte[] responseBytes;

            if (player is OnlinePlayer)
            {
                OnlinePlayer op = (OnlinePlayer)player;

                responseBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(res));
                await op.stream.WriteAsync(responseBytes, 0, responseBytes.Length);
            }

            if (enemy is OnlinePlayer)
            {
                OnlinePlayer op = (OnlinePlayer)player;

                responseBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(res));
                await op.stream.WriteAsync(responseBytes, 0, responseBytes.Length);
            }

            await Task.Delay(16); // ~ 60 fps 
        };

        Task gameStatusUpdate = new Task(async () =>
        {
            while (!source.IsCancellationRequested)
            {
                await Task.Run(sendToOnlinePlayers);
            }
            await Task.Run(sendToOnlinePlayers);
        });

        // wait for player loss 
        while (GameUtils.BothHaveUnits(tempBoard, player, enemy))
        {
            System.Console.WriteLine(GameUtils.GetLiveUnitCount(tempBoard, player) + " ," + GameUtils.GetLiveUnitCount(tempBoard, enemy));
        }
        source.Cancel();

        DisplayBoard(tempBoard);

        // _ _ _ _ _ _    } 
        // _ _ _ _ _ _    }  Player
        // _ _ _ _ _ _    }
        // _ _ _ _ _ _  }
        // _ _ _ _ _ _  } Enemy 
        // _ _ _ _ _ _  }
    }
}