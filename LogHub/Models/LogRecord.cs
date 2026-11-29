using System;
using System.Collections.Generic;

namespace LogHub.Models;

public class LogRecord
{
    public DateTime Timestamp { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string> Properties { get; set; } = new();
}