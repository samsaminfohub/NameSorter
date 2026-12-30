using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public class PersonNameComparerTests
{
    private readonly PersonNameComparer _comparer = new();

    private static PersonName Name(string text) => new PersonNameParser().Parse(text);

    [Fact]
    public void Compare_SortsByLastNameFirst()
    {
        Assert.True(_comparer.Compare(Name("Marin Alvarez"), Name("Janet Parsons")) < 0);
        Assert.True(_comparer.Compare(Name("Janet Parsons"), Name("Marin Alvarez")) > 0);
    }

    [Fact]
    public void Compare_WithSameLastName_SortsByGivenNames()
    {
        Assert.True(_comparer.Compare(Name("Beau Smith"), Name("Adam Smith")) > 0);
        Assert.True(_comparer.Compare(Name("Adam Smith"), Name("Beau Smith")) < 0);
    }

    [Fact]
    public void Compare_WithSameLastNameAndSameFirstGivenName_ComparesNextGivenName()
    {
        Assert.True(_comparer.Compare(Name("Leo Aaron Smith"), Name("Leo Zach Smith")) < 0);
    }

    [Fact]
    public void Compare_WithSameLastAndSameSharedGivenNames_PutsFewerGivenNamesFirst()
    {
        Assert.True(_comparer.Compare(Name("Ann Smith"), Name("Ann Marie Smith")) < 0);
    }

    [Fact]
    public void Compare_IgnoresCase()
    {
        Assert.True(_comparer.Compare(Name("adam Smith"), Name("Beau Smith")) < 0);
        Assert.Equal(0, _comparer.Compare(Name("Leo Gardner"), Name("leo gardner")));
    }

    [Fact]
    public void Compare_WithSameName_ReturnsZero()
    {
        PersonName name = Name("Leo Gardner");

        Assert.Equal(0, _comparer.Compare(name, name));
    }
}
