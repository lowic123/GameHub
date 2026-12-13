using GameHub.App.Models;

namespace GameHub.App.Providers;

public interface ILibraryProvider
{
    string Name { get; }
    Task<List<Game>> ScanInstalledGamesAsync();
}