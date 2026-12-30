using NameSorter.Models;

namespace NameSorter.Services;

/// <summary>
/// Orders names first by last name, then by given names.
/// Comparison ignores case and does not depend on the machine's culture.
/// </summary>
public sealed class PersonNameComparer : IComparer<PersonName>
{
    private static readonly StringComparer TextComparer = StringComparer.OrdinalIgnoreCase;

    public int Compare(PersonName? x, PersonName? y)
    {
        if (ReferenceEquals(x, y))
            return 0;
        if (x is null)
            return -1;
        if (y is null)
            return 1;

        int byLastName = TextComparer.Compare(x.LastName, y.LastName);
        if (byLastName != 0)
            return byLastName;

        int sharedGivenNames = Math.Min(x.GivenNames.Count, y.GivenNames.Count);
        for (int i = 0; i < sharedGivenNames; i++)
        {
            int byGivenName = TextComparer.Compare(x.GivenNames[i], y.GivenNames[i]);
            if (byGivenName != 0)
                return byGivenName;
        }

        // All shared given names are equal. Fewer given names come first.
        return x.GivenNames.Count.CompareTo(y.GivenNames.Count);
    }
}
