using System.Text.Json;
using GameHub.App.Providers;
using Photino.NET;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var window = new PhotinoWindow()
            .SetTitle("GameHub")
            .SetSize(1280, 800)
            .Center()
            .Load("http://localhost:5173");

        window.RegisterWebMessageReceivedHandler(async (sender, message) =>
        {
            var win = (PhotinoWindow)sender!;
            var msg = JsonDocument.Parse(message).RootElement;
            var type = msg.GetProperty("type").GetString();

            if (type == "ping")
            {
                var steam = new SteamProvider();
                var reply = JsonSerializer.Serialize(new { id = 1, type = "pong", payload = await steam.ScanInstalledGamesAsync() });
                win.SendWebMessage(reply);
            }
        });
        
        window.WaitForClose();
    }
}