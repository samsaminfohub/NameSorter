namespace NameSorter.Models;

/// <summary>
/// A person's full name: between one and three given names, followed by a last name.
/// </summary>
public sealed class PersonName : IEquatable<PersonName>
{
    public const int MinGivenNames = 1;
    public const int MaxGivenNames = 3;

    private readonly string[] _givenNames;

    /// <exception cref="ArgumentException">
    /// There are not 1 to 3 given names, a name part is empty, or the last name is empty.
    /// </exception>
    public PersonName(IReadOnlyList<string> givenNames, string lastName)
    {
        ArgumentNullException.ThrowIfNull(givenNames);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        if (givenNames.Count < MinGivenNames || givenNames.Count > MaxGivenNames)
            throw new ArgumentException(
                $"A name must have {MinGivenNames} to {MaxGivenNames} given names, but it has {givenNames.Count}.",
                nameof(givenNames));

        if (givenNames.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("A given name cannot be empty.", nameof(givenNames));

        _givenNames = givenNames.ToArray();
        LastName = lastName;
    }

    /// <summary>The given names, in the order they were written.</summary>
    public IReadOnlyList<string> GivenNames => _givenNames;

    /// <summary>The last (family) name. It is always the last word of the full name.</summary>
    public string LastName { get; }

    /// <summary>Returns the name in "Given Last" form, the same way it was written.</summary>
    public override string ToString() => string.Join(' ', _givenNames.Append(LastName));

    public bool Equals(PersonName? other) =>
        other is not null
        && LastName == other.LastName
        && _givenNames.SequenceEqual(other._givenNames);

    public override bool Equals(object? obj) => Equals(obj as PersonName);

    public override int GetHashCode() => HashCode.Combine(LastName, string.Join(' ', _givenNames));
}
