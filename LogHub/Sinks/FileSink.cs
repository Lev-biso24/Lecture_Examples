using System.IO;
using LogHub.Core;

namespace LogHub.Sinks;

public class FileSink : ILogSink
{
    private readonly StreamWriter _writer;
    
    public FileSink(string path) => _writer = new StreamWriter(path, append: true);
    
    public void Write(string text) => _writer.WriteLine(text);
    
    public void Flush() => _writer.Flush();
}