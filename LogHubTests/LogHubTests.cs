using Xunit;
using LogHub.Core;
using LogHub.Models;
using LogHub.Parsers;
using LogHub.Sinks;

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
    }

    [Fact]
    public void Parser_InvalidJson_ReturnsNull()
    {
        var parser = new JsonLinesParser();
        Assert.Null(parser.Parse("Not a JSON"));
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
}