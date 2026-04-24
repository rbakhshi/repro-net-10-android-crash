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
        {
            StatusLabel.Text = "Running — writer every 5 sec, reader every 20 sec";
            InitializeWebView();
        });
    }

    private void InitializeWebView()
    {
        var html = @"
<!DOCTYPE html>
<html>
<head>
    <style>
        body { font-family: sans-serif; padding: 20px; background: #f5f5f5; }
        h2 { color: #333; }
        .section { background: white; padding: 15px; margin: 10px 0; border-radius: 8px; }
        .label { font-weight: bold; color: #666; }
    </style>
</head>
<body>
    <h2>WebView Stats</h2>
    <div class='section'>
        <div class='label'>Writer</div>
        <div id='writer'>Waiting...</div>
    </div>
    <div class='section'>
        <div class='label'>Reader</div>
        <div id='reader'>Waiting...</div>
    </div>
</body>
</html>";
        StatsWebView.Source = new HtmlWebViewSource { Html = html };
    }

    private void OnWriterCycleCompleted(int cycleCount, int rowsWritten, DateTime lastCycle)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            WriterCycleCountLabel.Text = $"Write cycles: {cycleCount}";
            WriterRowsLabel.Text = $"Rows written last cycle: {rowsWritten}";
            WriterLastCycleLabel.Text = $"Last write: {lastCycle:HH:mm:ss}";

            UpdateWebView("writer", $"Cycle: {cycleCount}<br>Rows: {rowsWritten}<br>Last: {lastCycle:HH:mm:ss}");
        });
    }

    private void OnReaderCycleCompleted(int cycleCount, DateTime lastCycle)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ReaderCycleCountLabel.Text = $"Read cycles: {cycleCount}";
            ReaderLastCycleLabel.Text = $"Last read: {lastCycle:HH:mm:ss}";

            UpdateWebView("reader", $"Cycle: {cycleCount}<br>Last: {lastCycle:HH:mm:ss}");
        });
    }

    private void UpdateWebView(string elementId, string content)
    {
        var js = $"document.getElementById('{elementId}').innerHTML = '{content}';";
        StatsWebView.Eval(js);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _cts.Cancel();
    }
}
