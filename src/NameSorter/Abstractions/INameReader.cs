using NameSorter.Models;

namespace NameSorter.Abstractions;

/// <summary>Loads a list of names.</summary>
public interface INameReader
{
    /// <summary>Reads the names at <paramref name="path"/>. Blank lines are ignored.</summary>
    IReadOnlyList<PersonName> Read(string path);
}
