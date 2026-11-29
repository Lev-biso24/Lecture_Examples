using System;
using System.Collections.Generic;
using LogHub.Core;
using LogHub.Formatters;
using LogHub.Parsers;
using LogHub.Sinks;

namespace LogHub;

class Program
{
    static void Main(string[] args)
    {
        string logPath = "logs.json";
        
        if (!System.IO.File.Exists(logPath))
        {
            System.IO.File.WriteAllText(logPath, 
                "{\"timestamp\":\"2026-11-29T10:00:00Z\",\"level\":\"Error\",\"message\":\"Ошибка подключения\",\"properties\":{\"code\":500}}\n" +
                "{\"timestamp\":\"2026-11-29T10:05:00Z\",\"level\":\"Info\",\"message\":\"Пользователь вошел\",\"properties\":{\"user\":\"admin\"}}\n");
        }

        var source = new FileLogSource(logPath);
        var parser = new JsonLinesParser();
        var formatter = new PlainFormatter();
        var sinks = new List<ILogSink>
        {
            new MemorySink(),
            new FileSink("output.txt") 
        };

        var app = new LogHubApp(source, parser, formatter, sinks);
        app.Run();

        Console.WriteLine($"Записано: {app.WrittenCount}, Пропущено: {app.SkippedCount}");
    }
}
