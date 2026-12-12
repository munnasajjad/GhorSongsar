using GhorSongsar.Models;

namespace GhorSongsar.Services;

public class BackupService
{
    private readonly DatabaseService _database;

    public BackupService(DatabaseService database)
    {
        _database = database;
    }

    public async Task<string> ExportAsync()
    {
        var backup = new BackupData
        {
            ExportedAtUtc = DateTime.UtcNow,
            Account = await _database.GetAccountAsync(),
            Transactions = await _database.GetAllTransactionsAsync()
        };

        var json = System.Text.Json.JsonSerializer.Serialize(backup, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        var name = $"ghorsongsar-backup-{DateTime.Now:yyyyMMdd-HHmmss}.json";
        var path = Path.Combine(FileSystem.CacheDirectory, name);
        await File.WriteAllTextAsync(path, json);
        return path;
    }

    public async Task<BackupData?> ReadAsync(string path)
    {
        await using var stream = File.OpenRead(path);
        var data = await System.Text.Json.JsonSerializer.DeserializeAsync<BackupData>(stream);
        if (data is null || data.Account is null)
            return null;
        return data;
    }

    public Task RestoreAsync(BackupData data) => _database.RestoreAsync(data);
}
