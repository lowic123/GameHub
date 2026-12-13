using System.Text.RegularExpressions;
using GameHub.App.Models;

namespace GameHub.App.Providers;


public class SteamProvider : ILibraryProvider
{
    private string LibraryPath { get; }
    public string Name { get; }

    public SteamProvider()
    {
        Name = "Steam";
        LibraryPath = @"C:\Program Files (x86)\Steam\steamapps";
    }
    public async Task<List<Game>> ScanInstalledGamesAsync()
    {
        List<Game> games = new List<Game>();
        foreach (string filePath in Directory.GetFiles(LibraryPath, "appmanifest_*.acf"))
        {
            string content = await File.ReadAllTextAsync(filePath);
            string id = Regex.Match(content, @"""appid""\s*""([^\""]*)""").Groups[1].Value;
            string title = Regex.Match(content, @"""name""\s*""([^""]]*)""").Groups[1].Value;
            string installPath = Regex.Match(content, @"""installdir""\s*""([^\""]*)""").Groups[1].Value;
            string coverImageUrl = $"https://cdn.cloudflare.steamstatic.com/steam/apps/{id}/library_600x900.jpg";
            string launchUri = $"steam://rungameid/{id}";
            games.Add(new Game(id, title, Name, installPath, coverImageUrl, launchUri));
        }
        return games;
    }
}