using NameSorter.Abstractions;
using NameSorter.Models;

namespace NameSorter.Services;

/// <summary>
/// Parses a full name from a line of text.
/// The last word is the last name. The words before it are the given names.
/// </summary>
public sealed class PersonNameParser : INameParser
{
    public PersonName Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("A name cannot be empty.");

        string[] parts = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        int givenNameCount = parts.Length - 1;

        if (givenNameCount < PersonName.MinGivenNames || givenNameCount > PersonName.MaxGivenNames)
            throw new ArgumentException(
                $"\"{text.Trim()}\" must have {PersonName.MinGivenNames} to {PersonName.MaxGivenNames} given names, followed by a last name.");

        return new PersonName(parts[..^1], parts[^1]);
    }
}
