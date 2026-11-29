using System;
using System.Text.Json;
using LogHub.Core;
using LogHub.Models;

namespace LogHub.Parsers;

public class JsonLinesParser : ILogParser
{
    public LogRecord? Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return null;
        
        try
        {
            using var doc = JsonDocument.Parse(line);
            var root = doc.RootElement;
            
            var record = new LogRecord
            {
                Timestamp = root.GetProperty("timestamp").GetDateTime(),
                Level = root.GetProperty("level").GetString() ?? "Info",
                Message = root.GetProperty("message").GetString() ?? ""
            };
            
            if (root.TryGetProperty("properties", out var props))
            {
                foreach (var prop in props.EnumerateObject())
                {
                    record.Properties[prop.Name] = prop.Value.ToString();
                }
            }
            return record;
        }
        catch (Exception)
        {
            return null; 
        }
    }
}