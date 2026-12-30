using NameSorter.Abstractions;
using NameSorter.Models;

namespace NameSorter.Services;

/// <summary>Reads names from a text file with one name per line.</summary>
public sealed class FileNameReader : INameReader
{
    private readonly INameParser _parser;

    public FileNameReader(INameParser parser)
    {
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
    }

    public IReadOnlyList<PersonName> Read(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var names = new List<PersonName>();
        int lineNumber = 0;

        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            try
            {
                names.Add(_parser.Parse(line));
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException($"{path} (line {lineNumber}): {ex.Message}", ex);
            }
        }

        return names;
    }
}
