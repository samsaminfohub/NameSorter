using NameSorter.Abstractions;
using NameSorter.Models;

namespace NameSorter.Services;

/// <summary>Writes names to a text writer, by default the console screen.</summary>
public sealed class ConsoleNameWriter : INameWriter
{
    private readonly TextWriter _output;

    public ConsoleNameWriter(TextWriter output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void WriteNames(IEnumerable<PersonName> names)
    {
        ArgumentNullException.ThrowIfNull(names);

        foreach (PersonName name in names)
        {
            _output.WriteLine(name);
        }
    }
}
