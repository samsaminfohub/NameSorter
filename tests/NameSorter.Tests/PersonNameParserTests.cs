using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public class PersonNameParserTests
{
    private readonly PersonNameParser _parser = new();

    [Fact]
    public void Parse_WithOneGivenName_SplitsGivenAndLastName()
    {
        PersonName name = _parser.Parse("Janet Parsons");

        Assert.Equal(["Janet"], name.GivenNames);
        Assert.Equal("Parsons", name.LastName);
    }

    [Fact]
    public void Parse_WithThreeGivenNames_KeepsThemInOrder()
    {
        PersonName name = _parser.Parse("Hunter Uriah Mathew Clarke");

        Assert.Equal(["Hunter", "Uriah", "Mathew"], name.GivenNames);
        Assert.Equal("Clarke", name.LastName);
    }

    [Fact]
    public void Parse_WithExtraWhitespace_IgnoresIt()
    {
        PersonName name = _parser.Parse("  Adonis   Julius Archer  ");

        Assert.Equal(["Adonis", "Julius"], name.GivenNames);
        Assert.Equal("Archer", name.LastName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Parse_WithEmptyText_Throws(string? text)
    {
        Assert.Throws<ArgumentException>(() => _parser.Parse(text!));
    }

    [Fact]
    public void Parse_WithOnlyALastName_Throws()
    {
        Assert.Throws<ArgumentException>(() => _parser.Parse("Parsons"));
    }

    [Fact]
    public void Parse_WithFourGivenNames_Throws()
    {
        Assert.Throws<ArgumentException>(() => _parser.Parse("One Two Three Four Five"));
    }
}
