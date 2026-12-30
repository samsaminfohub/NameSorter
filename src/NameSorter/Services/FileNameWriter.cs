using System.Text;
using NameSorter.Abstractions;
using NameSorter.Models;

namespace NameSorter.Services;

/// <summary>Writes names to a UTF-8 text file with one name per line.</summary>
public sealed class FileNameWriter : INameWriter
{
    private static readonly UTF8Encoding Utf8WithoutBom = new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _path;

    public FileNameWriter(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _path = path;
    }

    /// <summary>Writes the names to the file. An existing file is overwritten.</summary>
    public void WriteNames(IEnumerable<PersonName> names)
    {
        ArgumentNullException.ThrowIfNull(names);

        IEnumerable<string> lines = names.Select(name => name.ToString());
        File.WriteAllLines(_path, lines, Utf8WithoutBom);
    }
}
