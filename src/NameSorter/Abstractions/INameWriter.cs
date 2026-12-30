using NameSorter.Models;

namespace NameSorter.Abstractions;

/// <summary>Writes a list of names to a destination (a file, the screen, ...).</summary>
public interface INameWriter
{
    /// <summary>Writes the names, one name per line.</summary>
    void WriteNames(IEnumerable<PersonName> names);
}
