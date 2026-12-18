using System.Text.Json;
using GameHub.App.Models;

namespace GameHub.App.Providers;

public class EpicProvider : ILibraryProvider
{
    private string LibraryPath;
    private Dictionary<string, Game> gamesDict;

    public EpicProvider()
    {
        LibraryPath = @$"{Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}\com.epicgames.eglv2";
        gamesDict = new Dictionary<string, Game>();
    }
    public async Task<List<Game>> ScanInstalledGamesAsync()
    {
        List<Game> games = new List<Game>();
        foreach (string line in await File.ReadAllLinesAsync(Path.Combine(LibraryPath, "installations.jsonl")))
        {
            var root = JsonDocument.Parse(line).RootElement;
            if (!root.TryGetProperty("installationId", out var idProp))
                continue;
            if (!root.TryGetProperty("complete", out var compProp) || compProp.GetBoolean())
                continue;

            string? ns = root.GetProperty("namespace").GetString();
            if (ns == "ue" || root.TryGetProperty("parentInstallationId", out _))
                continue;
            string? dir = root.GetProperty("dir").GetString();
            if (!Directory.Exists(dir))
                return games;
            string? installationId = root.GetProperty("installationId").GetString();
            string? itemId = root.GetProperty("itemId").GetString();
            string? artifactId = root.GetProperty("artifactId").GetString();
            var game = new Game(installationId, Path.GetFileName(dir), "Epic Games", dir, "", $"com.epicgames.launcher://apps/{ns}%3A{itemId}%3A{artifactId}?action=launch&silent=true");
            gamesDict[installationId] = game;
        }
        return  gamesDict.Values.ToList();
    }
}