using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ReproApp;

public class ReaderService
{
    private readonly string _dbPath;
    private readonly Action<int, DateTime> _onCycleCompleted;
    private readonly CancellationToken _ct;

    public ReaderService(string dbPath, Action<int, DateTime> onCycleCompleted, CancellationToken ct)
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
                await Task.Delay(TimeSpan.FromSeconds(20), _ct);

                using var db = new AppDbContext(_dbPath);
                var data = await db.Data.ToArrayAsync(_ct);
                foreach (var dataRecord in data)
                {
                    _ = JsonSerializer.Deserialize<SamplePayload>(dataRecord.Text);
                }

                cycleCount++;
                Utils.Log($"Reader: cycle {cycleCount} — {data.Length} rows in table.");
                _onCycleCompleted(cycleCount, DateTime.Now);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                Utils.Log($"ReaderService error: {ex}");
            }
        }
    }
}
