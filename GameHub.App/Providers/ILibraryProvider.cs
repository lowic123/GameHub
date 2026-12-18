using GameHub.App.Models;

namespace GameHub.App.Providers;

public interface ILibraryProvider
{
    Task<List<Game>> ScanInstalledGamesAsync();
}