using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class TcpServer
{
    private TcpListener server;

    public TcpServer(string ip, int port)
    {
        server = new TcpListener(IPAddress.Parse(ip), port);
    }

    public async Task StartAsync()
    {
        server.Start();
        Console.WriteLine("Async server started...");

        while (true)
        {
            // NON-BLOCKING accept
            TcpClient client = await server.AcceptTcpClientAsync();
            Console.WriteLine("Client connected!");

            // Handle client without blocking
            _ = HandleClientAsync(client);
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        const int health = 100;
        // TODO : get deck from user
        List<Card> PlayerDeck = [CardDatabase.GetCard(1), CardDatabase.GetCard(2), CardDatabase.GetCard(3), CardDatabase.GetCard(4), CardDatabase.GetCard(5), CardDatabase.GetCard(6), CardDatabase.GetCard(7), CardDatabase.GetCard(8), CardDatabase.GetCard(9)];
        const int width = 6;
        const int height = 3;
        const int gold = 10;

        OnlinePlayer player = new OnlinePlayer(health, PlayerDeck, width, height, gold, stream);

        byte[] responseBytes;

        // send the first shop to the user
        responseBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new ServerResponse()
        {
            type = "shop",
            data = player.GetShopRotation()
        }));

        await stream.WriteAsync(responseBytes, 0, responseBytes.Length);

        try
        {
            while (true)
            {
                // await get data from the client
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead); // UTF8- a form of encryption....TD
                Console.WriteLine($"Received: {message}");

                // process the user request
                ClientRequest? req = JsonSerializer.Deserialize<ClientRequest>(message);

                if (req == null) continue;
                else if (req.type == "buy")
                {
                    int unitId = ((JsonElement)req.data).GetInt32();

                    Console.WriteLine($"Buying unit id: {unitId}");

                    // send the next shop 
                    ServerResponse res = new ServerResponse()
                    {
                        type = "shop",
                        data = player.GetShopRotation()
                    };

                    responseBytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(res));
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                }

                else if (req.type == "final_board")
                {
                    PreCombatUnitData[]? units = ((JsonElement)req.data).Deserialize<PreCombatUnitData[]>();

                    if (units == null) continue;

                    foreach (PreCombatUnitData unit in units)
                    {
                        Console.WriteLine($"Unit {unit.id} at {unit.x}, {unit.y}");
                    }

                    player.UpdateBoard(units);

                    // run game and update
                    Game game = new Game(player);
                    game.Run();
                }

                else continue;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Client disconnected.");
            client.Close();
        }
    }
}

public class ClientRequest
{
    /// buy, final_board (start)
    public string type { get; set; }

    /// final_board -> PreCombatUnitData[]?
    /// buy -> int
    public object data { get; set; }
}

public class PreCombatUnitData
{
    public int id { get; set; }
    public int x { get; set; }
    public int y { get; set; }
}

public class ServerResponse
{
    public string type { get; set; } // shop, ongoing, end

    // shop -> ShopOffer[]?
    // ongoing -> InCombatUnitData[]?
    // end -> InCombatUnitData[]?
    public object data { get; set; }
}

public class ShopOffer
{
    public int id { get; set; }
}

public class InCombatUnitData
{
    public int id { get; set; }
    public double x { get; set; }
    public double y { get; set; }
    public int currhealth { get; set; }
    public int maxhealth { get; set; }
}