using SQLite;

namespace Agent.Core.Models;

public class ScreenshotEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id {get; set;}
    public DateTime Timestamps { get; set;}
    public string WindowTitle { get; set;} = string.Empty;
    public string FilePath {get; set;} = string.Empty;
}