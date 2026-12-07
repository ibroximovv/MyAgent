using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Agent.Core.Interfaces;
using Agent.Core.Models;

namespace Agent.Screenshot;

public class ScreenshotCapturer: IAgentModule, IDisposable
{
    private readonly IEventStore _store;
    private readonly string _folder;
    private readonly int _intervalSeconds;
    private System.Threading.Timer? _timer;

    public string Name => "Screenshot";

    public ScreenshotCapturer(IEventStore store, string folder, int intervalSeconds = 60)
    {
        _store = store;
        _folder = folder;
        _intervalSeconds = intervalSeconds;
    }

    public void Start()
    {
        Directory.CreateDirectory(_folder);
        _timer = new System.Threading.Timer(_ => Capture(), null, 0, _intervalSeconds * 1000);
    }

    public void Stop() => Dispose();

    private void Capture()
    {
        try
        {
            var bounds = Screen.PrimaryScreen!.Bounds;
            using var bmp = new Bitmap(bounds.Width, bounds.Height);
            using (var g = Graphics.FromImage(bmp))
                g.CopyFromScreen(0, 0, 0, 0, bmp.Size);
            
            string fileName = $"shot_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
            string path = Path.Combine(_folder, fileName);
            bmp.Save(path, ImageFormat.Jpeg);

            _store.SaveScreenshoot(new ScreenshotEntry
            {
                Timestamps = DateTime.UtcNow,
                WindowTitle = GetActiveWindowTitle(),
                FilePath = path
            });
        }
        catch
        {
            
        }
    }

    public void Dispose() => _timer?.Dispose();

    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
    private static string GetActiveWindowTitle()
    {
        var sb = new StringBuilder(256);
        GetWindowText(GetForegroundWindow(), sb, sb.Capacity);
        return sb.ToString();
    }
}