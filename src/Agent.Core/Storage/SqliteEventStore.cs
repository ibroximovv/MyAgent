using Agent.Core.Interfaces;
using Agent.Core.Models;
using SQLite;

namespace Agent.Core.Storage;

public class SqliteEventStore : IEventStore
{
    private readonly SQLiteConnection _db;

    public SqliteEventStore(string databasePath)
    {
        _db = new SQLiteConnection(databasePath);
        _db.CreateTable<KeyLoggerEntry>();
        _db.CreateTable<ScreenshotEntry>();
    }
    public void SaveKeyLog(KeyLoggerEntry entry) => _db.Insert(entry);

    public void SaveScreenshoot(ScreenshotEntry entry) => _db.Insert(entry);
}