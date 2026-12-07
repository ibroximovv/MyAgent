namespace Agent.Core.Interfaces;

public interface IAgentModule
{
    string Name { get;}
    void Start();
    void Stop();
}