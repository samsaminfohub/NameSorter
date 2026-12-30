using NameSorter.Abstractions;
using NameSorter.Models;

namespace NameSorter.Services;

/// <summary>
/// The name sorter use case: read names, sort them, then write the result
/// to the file and to the screen.
/// </summary>
public sealed class NameSorterApplication
{
    private readonly INameReader _reader;
    private readonly INameSorter _sorter;
    private readonly INameWriter _screenWriter;
    private readonly INameWriter _fileWriter;

    public NameSorterApplication(
        INameReader reader,
        INameSorter sorter,
        INameWriter screenWriter,
        INameWriter fileWriter)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        _sorter = sorter ?? throw new ArgumentNullException(nameof(sorter));
        _screenWriter = screenWriter ?? throw new ArgumentNullException(nameof(screenWriter));
        _fileWriter = fileWriter ?? throw new ArgumentNullException(nameof(fileWriter));
    }

    /// <summary>Reads the names at <paramref name="inputPath"/>, sorts them, and writes them.</summary>
    public IReadOnlyList<PersonName> Run(string inputPath)
    {
        IReadOnlyList<PersonName> sortedNames = _sorter.Sort(_reader.Read(inputPath));

        _fileWriter.WriteNames(sortedNames);
        _screenWriter.WriteNames(sortedNames);

        return sortedNames;
    }
}
