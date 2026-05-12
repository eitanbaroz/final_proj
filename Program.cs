// var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddOpenApi();

// var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

// app.UseHttpsRedirection();

// app.MapGet("/", () =>
// {

// })
// .WithName("");

// app.Run();

public class Program
{
    public static void Main()
    {
        // TcpServer server = new TcpServer("127.0.0.1", 5000);
        // server.StartAsync();

        Game game = new Game();
        game.Run();
    }
}



