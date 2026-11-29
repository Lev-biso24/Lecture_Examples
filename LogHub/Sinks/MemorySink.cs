using System.Collections.Generic;
using LogHub.Core;

namespace LogHub.Sinks;

public class MemorySink : ILogSink
{
    public List<string> Logs { get; } = new();
    
    public void Write(string text) => Logs.Add(text);
    
    public void Flush() {}
}