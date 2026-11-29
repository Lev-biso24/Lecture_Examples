using Xunit;
using LogHub.Core;
using LogHub.Models;
using LogHub.Parsers;
using LogHub.Sinks;
using LogHub.Formatters;

namespace LogHubTests;

public class LogHubTests
{
    [Fact]
    public void Parser_ValidJson_ReturnsRecord()
    {
        var parser = new JsonLinesParser();
        var json = "{\"timestamp\":\"2026-11-29T10:00:00Z\",\"level\":\"Error\",\"message\":\"Test error\"}";
        
        var record = parser.Parse(json);
        
        Assert.NotNull(record);
        Assert.Equal("Error", record.Level);
        Assert.Equal("Test error", record.Message);
    }

    [Fact]
    public void Parser_InvalidJson_ReturnsNull()
    {
        var parser = new JsonLinesParser();
        var record = parser.Parse("Это не JSON");
        Assert.Null(record);
    }

    [Fact]
    public void Parser_NestedFields_StoresProperties()
    {
        var parser = new JsonLinesParser();
        var json = "{\"timestamp\":\"2026-11-29T10:00:00Z\",\"level\":\"Info\",\"message\":\"m\",\"properties\":{\"user\":\"admin\"}}";
        
        var record = parser.Parse(json);
        
        Assert.NotNull(record);
        Assert.Equal("admin", record.Properties["user"]);
    }

    [Fact]
    public void MemorySink_StoresLogs()
    {
        var sink = new MemorySink();
        sink.Write("test log");
        Assert.Single(sink.Logs);
    }

    [Fact]
    public void App_FiltersByLevel_SkipsLowLevels()
    {
        var source = new MockSource(new[] { 
            "{\"timestamp\":\"2026-11-29T10:00:00Z\",\"level\":\"Debug\",\"message\":\"skip\"}",
            "{\"timestamp\":\"2026-11-29T10:00:00Z\",\"level\":\"Error\",\"message\":\"keep\"}"
        });
        var sink = new MemorySink();
        var app = new LogHubApp(source, new JsonLinesParser(), new PlainFormatter(), new[] { sink }, minLevel: 2);

        app.Run();

        Assert.Single(sink.Logs);
        Assert.Contains("keep", sink.Logs[0]);
    }

    [Fact]
    public void App_HandlesBadLines_IncrementsSkipped()
    {
        var source = new MockSource(new[] { "bad json", "{\"timestamp\":\"2026-11-29T10:00:00Z\",\"level\":\"Info\",\"message\":\"ok\"}" });
        var sink = new MemorySink();
        var app = new LogHubApp(source, new JsonLinesParser(), new PlainFormatter(), new[] { sink });

        app.Run();

        Assert.Equal(1, app.SkippedCount);
        Assert.Equal(1, app.WrittenCount);
    }
}

public class MockSource : ILogSource
{
    private readonly string[] _lines;
    public MockSource(string[] lines) => _lines = lines;
    public IEnumerable<string> ReadLines() => _lines;
}