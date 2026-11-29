using System;
using System.Collections.Generic;
using LogHub.Models;

namespace LogHub.Core;

public class LogHubApp
{
    private readonly ILogSource _source;
    private readonly ILogParser _parser;
    private readonly ILogFormatter _formatter;
    private readonly IEnumerable<ILogSink> _sinks;
    private readonly int _minLevel;

    public int WrittenCount { get; private set; }
    public int SkippedCount { get; private set; }

    public LogHubApp(
        ILogSource source, 
        ILogParser parser, 
        ILogFormatter formatter, 
        IEnumerable<ILogSink> sinks, 
        int minLevel = 0)
    {
        _source = source;
        _parser = parser;
        _formatter = formatter;
        _sinks = sinks;
        _minLevel = minLevel;
    }

    public void Run()
    {
        foreach (var line in _source.ReadLines())
        {
            var record = _parser.Parse(line);
            
            if (record == null)
            {
                SkippedCount++;
                continue;
            }

            if (GetLevelValue(record.Level) < _minLevel)
            {
                SkippedCount++;
                continue;
            }

            var formatted = _formatter.Format(record);
            
            foreach (var sink in _sinks)
            {
                sink.Write(formatted);
                sink.Flush();
            }
            
            WrittenCount++;
        }
    }

    private static int GetLevelValue(string level) => level.ToLowerInvariant() switch
    {
        "debug" => 0,
        "info" => 1,
        "warning" => 2,
        "error" => 3,
        "critical" => 4,
        _ => 1
    };
}