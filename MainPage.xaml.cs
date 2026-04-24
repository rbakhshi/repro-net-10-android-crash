namespace ReproApp;

public partial class MainPage : ContentPage
{
    private readonly CancellationTokenSource _cts = new();

    public MainPage()
    {
        InitializeComponent();
        StartBackgroundWork();
    }

    private void StartBackgroundWork()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "repro.db");

        using (var db = new AppDbContext(dbPath))
        {
            db.Database.EnsureCreated();
        }

        var writer = new WriterService(dbPath, OnWriterCycleCompleted, _cts.Token);
        var reader = new ReaderService(dbPath, OnReaderCycleCompleted, _cts.Token);

        Task.Run(writer.RunAsync);
        Task.Run(reader.RunAsync);

        MainThread.BeginInvokeOnMainThread(() =>
            StatusLabel.Text = "Running — writer every 5 sec, reader every 20 sec");
    }

    private void OnWriterCycleCompleted(int cycleCount, int rowsWritten, DateTime lastCycle)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            WriterCycleCountLabel.Text = $"Write cycles: {cycleCount}";
            WriterRowsLabel.Text = $"Rows written last cycle: {rowsWritten}";
            WriterLastCycleLabel.Text = $"Last write: {lastCycle:HH:mm:ss}";
        });
    }

    private void OnReaderCycleCompleted(int cycleCount, DateTime lastCycle)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ReaderCycleCountLabel.Text = $"Read cycles: {cycleCount}";
            ReaderLastCycleLabel.Text = $"Last read: {lastCycle:HH:mm:ss}";
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _cts.Cancel();
    }
}
