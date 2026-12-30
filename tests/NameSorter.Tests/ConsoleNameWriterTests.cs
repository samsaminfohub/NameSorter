using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public class ConsoleNameWriterTests
{
    [Fact]
    public void Write_PrintsOneNamePerLine()
    {
        var output = new StringWriter();
        PersonName[] names =
        [
            new PersonName(["Marin"], "Alvarez"),
            new PersonName(["Leo"], "Gardner"),
        ];

        new ConsoleNameWriter(output).WriteNames(names);

        Assert.Equal(
            "Marin Alvarez" + Environment.NewLine + "Leo Gardner" + Environment.NewLine,
            output.ToString());
    }
}
