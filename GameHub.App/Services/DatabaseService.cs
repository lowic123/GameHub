using GameHub.App.Models;
using Microsoft.Data.Sqlite;

namespace GameHub.App.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GameHub");
        Directory.CreateDirectory(dir);
        _connectionString = $"Data Source={Path.Combine(dir, "gamehub.db")}";
    }

    public void Initialize()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          CREATE TABLE IF NOT EXISTS games (
                              id TEXT PRIMARY KEY,
                              title TEXT NOT NULL,
                              launcher TEXT NOT NULL,
                              install_path TEXT NOT NULL,
                              cover_image_url TEXT NOT NULL,
                              launch_uri TEXT NOT NULL,
                              is_favorite INTEGER NOT NULL DEFAULT 0
                                                           );
                          """;
        cmd.ExecuteNonQuery();
    }

    public void ToggleFavorite(string id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE games SET is_favorite = 1 - is_favorite WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void SaveGames(List<Game> games)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var tx = conn.BeginTransaction();
        foreach (Game game in games)
        {
            if(string.IsNullOrEmpty(game.Id))
                continue;
            using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                              INSERT INTO games (id, title, launcher, install_path, cover_image_url, launch_uri)
                              VALUES ($id, $title, $launcher, $install_path, $cover_image_url, $launch_uri)
                              ON CONFLICT (id) DO UPDATE SET 
                                title = excluded.title,
                                launcher = excluded.launcher,
                                install_path = excluded.install_path,
                                cover_image_url = excluded.cover_image_url,
                                launch_uri = excluded.launch_uri
                              """;
            cmd.Parameters.AddWithValue("$id", game.Id ?? "");
            cmd.Parameters.AddWithValue("$title", game.Title ?? "");
            cmd.Parameters.AddWithValue("$launcher", game.Launcher ?? "");
            cmd.Parameters.AddWithValue("$install_path", game.InstallPath ?? "");
            cmd.Parameters.AddWithValue("$cover_image_url", game.CoverImageUrl ?? "");
            cmd.Parameters.AddWithValue("$launch_uri", game.LaunchUri ?? "");
            cmd.Transaction = tx;
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }

    public List<Game> GetGames()
    {
        List<Game> games = new List<Game>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          SELECT id, title, launcher, install_path, cover_image_url, launch_uri, is_favorite
                          FROM games
                          ORDER BY is_favorite DESC, title ASC
                          """;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            games.Add(new Game(
                Id: reader.GetString(0),
                Title: reader.GetString(1),
                Launcher: reader.GetString(2),
                InstallPath: reader.GetString(3),
                CoverImageUrl: reader.GetString(4),
                LaunchUri: reader.GetString(5),
                IsFavorite: reader.GetInt32(6) == 1
            ));
        }

        return games;
    }
}