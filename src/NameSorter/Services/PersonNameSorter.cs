using NameSorter.Abstractions;
using NameSorter.Models;

namespace NameSorter.Services;

/// <summary>
/// Sorts names with an <see cref="IComparer{T}"/>.
/// The comparison rule lives in <see cref="PersonNameComparer"/>, so this class only does the sorting.
/// </summary>
public sealed class PersonNameSorter : INameSorter
{
    private readonly IComparer<PersonName> _comparer;

    public PersonNameSorter(IComparer<PersonName> comparer)
    {
        _comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
    }

    public IReadOnlyList<PersonName> Sort(IEnumerable<PersonName> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        return names.OrderBy(name => name, _comparer).ToList();
    }
}
