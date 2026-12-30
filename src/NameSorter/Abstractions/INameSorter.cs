using NameSorter.Models;

namespace NameSorter.Abstractions;

/// <summary>Puts a set of names into a defined order.</summary>
public interface INameSorter
{
    /// <summary>Returns the names in their sorted order.</summary>
    IReadOnlyList<PersonName> Sort(IEnumerable<PersonName> names);
}
