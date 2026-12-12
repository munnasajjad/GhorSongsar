using GhorSongsar.Models;

namespace GhorSongsar.Models;

public class BackupData
{
    public string App { get; set; } = "GhorSongsar";
    public int Version { get; set; } = 1;
    public DateTime ExportedAtUtc { get; set; } = DateTime.UtcNow;
    public Account? Account { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
}
