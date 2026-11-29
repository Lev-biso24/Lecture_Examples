using LogHub.Core;
using LogHub.Models;

namespace LogHub.Formatters;

public class PlainFormatter : ILogFormatter
{
    public string Format(LogRecord record)
    {
        return $"{record.Timestamp:yyyy-MM-dd HH:mm:ss} [{record.Level}] {record.Message}";
    }
}