using Agent.Core.Models;

namespace Agent.Core.Interfaces;

public interface IEventStore
{
    void SaveKeyLog(KeyLoggerEntry entry);
    void SaveScreenshoot(ScreenshotEntry entry);
}