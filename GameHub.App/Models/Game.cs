namespace GameHub.App.Models;

public record Game(
    string Id,
    string Title,
    string Launcher,
    string InstallPath,
    string CoverImageUrl,
    string LaunchUri,
    bool IsFavorite = false
);
