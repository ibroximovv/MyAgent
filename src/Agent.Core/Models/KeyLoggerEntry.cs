using SQLite;

namespace Agent.Core.Models;

public class KeyLoggerEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id {get; set;}
    public DateTime Timestamps { get; set;}
    public string WindowTitle {get; set;} = string.Empty;
    public string Text { get; set;}  = string.Empty;
}