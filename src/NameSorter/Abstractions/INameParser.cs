using NameSorter.Models;

namespace NameSorter.Abstractions;

/// <summary>Turns a line of text into a <see cref="PersonName"/>.</summary>
public interface INameParser
{
    /// <summary>Parses a full name such as "Adonis Julius Archer".</summary>
    /// <exception cref="ArgumentException">The text is not a valid name.</exception>
    PersonName Parse(string text);
}
