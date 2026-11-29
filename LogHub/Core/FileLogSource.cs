using System.Collections.Generic;
using System.IO;

namespace LogHub.Core;

public class FileLogSource : ILogSource
{
    private readonly string _path;

    public FileLogSource(string path) => _path = path;

    public IEnumerable<string> ReadLines()
    {
        return File.ReadLines(_path);
    }
}