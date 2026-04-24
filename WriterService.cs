using System.Text.Json;

namespace ReproApp;

public class WriterService
{
    private readonly string _dbPath;
    private readonly Action<int, int, DateTime> _onCycleCompleted;
    private readonly CancellationToken _ct;

    private static readonly string SampleJson = JsonSerializer.Serialize(new SamplePayload
    {
        Id = 1,
        Name = "SyncPayload",
        Description = "A sample payload used to simulate JSON deserialization work during background sync operations.",
        Timestamp = DateTime.UtcNow,
        Items = Enumerable.Range(1, 20).Select(i => new SampleItem
        {
            Key = $"item_{i}",
            Value = $"value_{i}_{Guid.NewGuid():N}",
            Score = i * 1.5,
            Metadata = new Dictionary<string, string>
            {
                ["source"] = "sync",
                ["priority"] = (i % 3 == 0 ? "high" : "normal"),
                ["region"] = $"region-{i % 5}"
            }
        }).ToList()
    });

    public WriterService(string dbPath, Action<int, int, DateTime> onCycleCompleted, CancellationToken ct)
    {
        _dbPath = dbPath;
        _onCycleCompleted = onCycleCompleted;
        _ct = ct;
    }

    public async Task RunAsync()
    {
        int cycleCount = 0;

        while (!_ct.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(5), _ct);

                Utils.Log("Writer: starting JSON deserialization...");
                for (int i = 0; i < 10; i++)
                {
                    _ = JsonSerializer.Deserialize<SamplePayload>(SampleJson);
                }
                Utils.Log("Writer: JSON deserialization complete.");

                using var db = new AppDbContext(_dbPath);
                var now = DateTime.UtcNow.ToString("O");

                for (int i = 0; i < 1000; i++)
                {
                    db.Data.Add(new DataRecord { Text = $"sync_{now}_{i}" });
                }

                await db.SaveChangesAsync(_ct);

                cycleCount++;
                Utils.Log($"Writer: cycle {cycleCount} complete — wrote 1000 rows.");
                _onCycleCompleted(cycleCount, 1000, DateTime.Now);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                Utils.Log($"WriterService error: {ex}");
            }
        }
    }
}
