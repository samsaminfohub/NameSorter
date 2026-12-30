using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public class PersonNameSorterTests
{
    private static readonly string[] UnsortedNames =
    [
        "Janet Parsons",
        "Vaughn Lewis",
        "Adonis Julius Archer",
        "Shelby Nathan Yoder",
        "Marin Alvarez",
        "London Lindsey",
        "Beau Tristan Bentley",
        "Leo Gardner",
        "Hunter Uriah Mathew Clarke",
        "Mikayla Lopez",
        "Frankie Conner Ritter",
    ];

    private static readonly string[] ExpectedSortedNames =
    [
        "Marin Alvarez",
        "Adonis Julius Archer",
        "Beau Tristan Bentley",
        "Hunter Uriah Mathew Clarke",
        "Leo Gardner",
        "Vaughn Lewis",
        "London Lindsey",
        "Mikayla Lopez",
        "Janet Parsons",
        "Frankie Conner Ritter",
        "Shelby Nathan Yoder",
    ];

    private readonly PersonNameSorter _sorter = new(new PersonNameComparer());

    [Fact]
    public void Sort_WithExampleList_ReturnsTheExpectedOrder()
    {
        var parser = new PersonNameParser();
        IEnumerable<PersonName> names = UnsortedNames.Select(parser.Parse);

        IReadOnlyList<PersonName> sorted = _sorter.Sort(names);

        Assert.Equal(ExpectedSortedNames, sorted.Select(name => name.ToString()));
    }

    [Fact]
    public void Sort_WithEmptyList_ReturnsEmptyList()
    {
        Assert.Empty(_sorter.Sort([]));
    }

    [Fact]
    public void Sort_WithNull_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _sorter.Sort(null!));
    }
}
