using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public sealed class FileNameWriterTests : IDisposable
{
    private readonly string _tempDirectory = Directory.CreateTempSubdirectory("name-sorter-tests-").FullName;

    [Fact]
    public void Write_CreatesAFileWithOneNamePerLine()
    {
        string path = Path.Combine(_tempDirectory, "sorted-names-list.txt");
        PersonName[] names =
        [
            new PersonName(["Marin"], "Alvarez"),
            new PersonName(["Adonis", "Julius"], "Archer"),
        ];

        new FileNameWriter(path).WriteNames(names);

        Assert.Equal(["Marin Alvarez", "Adonis Julius Archer"], File.ReadAllLines(path));
    }

    [Fact]
    public void Write_WhenFileExists_OverwritesIt()
    {
        string path = Path.Combine(_tempDirectory, "sorted-names-list.txt");
        File.WriteAllText(path, "Old Name\nAnother Old Name\n");
        PersonName[] names = [new PersonName(["Leo"], "Gardner")];

        new FileNameWriter(path).WriteNames(names);

        Assert.Equal(["Leo Gardner"], File.ReadAllLines(path));
    }

    public void Dispose() => Directory.Delete(_tempDirectory, recursive: true);
}
