using NameSorter.Models;

namespace NameSorter.Tests;

public class PersonNameTests
{
    [Fact]
    public void GivenNames_AreKeptInOrder()
    {
        var name = new PersonName(["Hunter", "Uriah", "Mathew"], "Clarke");

        Assert.Equal(["Hunter", "Uriah", "Mathew"], name.GivenNames);
        Assert.Equal("Clarke", name.LastName);
    }

    [Fact]
    public void ToString_ReturnsTheNameAsWritten()
    {
        var name = new PersonName(["Hunter", "Uriah", "Mathew"], "Clarke");

        Assert.Equal("Hunter Uriah Mathew Clarke", name.ToString());
    }

    [Fact]
    public void Equals_ComparesGivenNamesAndLastName()
    {
        var name = new PersonName(["Leo"], "Gardner");
        var same = new PersonName(["Leo"], "Gardner");
        var other = new PersonName(["Leo"], "Smith");

        Assert.Equal(name, same);
        Assert.NotEqual(name, other);
    }

    [Fact]
    public void Constructor_WithNoGivenName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new PersonName([], "Gardner"));
    }

    [Fact]
    public void Constructor_WithFourGivenNames_Throws()
    {
        Assert.Throws<ArgumentException>(() => new PersonName(["A", "B", "C", "D"], "Gardner"));
    }

    [Fact]
    public void Constructor_WithEmptyLastName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new PersonName(["Leo"], " "));
    }
}
