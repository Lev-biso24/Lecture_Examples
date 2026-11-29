using System.Collections.Generic;
using LogHub.Models;

namespace LogHub.Core;

public interface ILogSource
{
    IEnumerable<string> ReadLines();
}

public interface ILogParser
{
    LogRecord? Parse(string line);
}

public interface ILogFormatter
{
    string Format(LogRecord record);
}

public interface ILogSink
{
    void Write(string text);
    void Flush();
}