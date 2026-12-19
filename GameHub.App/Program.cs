using System.Text.Json;
using System.Diagnostics;
using GameHub.App.Models;
using GameHub.App.Providers;
using GameHub.App.Services;
using Photino.NET;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var db = new DatabaseService();
        db.Initialize();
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

            if (type == "getGames")
            {
                win.SendWebMessage(JsonSerializer.Serialize(new {type = "games", payload = db.GetGames()}, new JsonSerializerOptions {PropertyNamingPolicy = JsonNamingPolicy.CamelCase}));
                ILibraryProvider[] providers = [new SteamProvider(), new EpicProvider()];
                var results = await Task.WhenAll(providers.Select(p => p.ScanInstalledGamesAsync()));
                var games = results.SelectMany(p => p).ToList();
                db.SaveGames(games);
                var reply = JsonSerializer.Serialize(new { type = "games", payload = db.GetGames() }, new  JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                win.SendWebMessage(reply);
            }
            else if (type == "launchGame")
            {
                string launchUri = msg.GetProperty("launchUri").GetString();
                if(ValidateUri(launchUri))
                    Process.Start(new ProcessStartInfo(launchUri) { UseShellExecute = true });
            }
            else if (type == "getDeals")
            {
                List<Deal> deals = await new CheapSharkService().GetDealsAsync();
                win.SendWebMessage(JsonSerializer.Serialize(new {type = "deals", payload = deals }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            }
            else if (type == "toggleFavorite")
            {
                string id = msg.GetProperty("id").GetString();
                db.ToggleFavorite(id);
                win.SendWebMessage(JsonSerializer.Serialize(new {type = "games", payload = db.GetGames()}, new JsonSerializerOptions() {PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            }
        });
        
        window.WaitForClose();
    }

    static bool ValidateUri(string uri)
    {
        if (string.IsNullOrEmpty(uri))
            return false;
        if (uri.StartsWith("steam://") || uri.StartsWith("com.epicgames.launcher://") || uri.StartsWith("https://www.cheapshark.com/"))
            return true;
        return false;
    }
}