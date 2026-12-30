using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public sealed class FileNameReaderTests : IDisposable
{
    private readonly string _tempDirectory = Directory.CreateTempSubdirectory("name-sorter-tests-").FullName;

    private string WriteTempFile(string content)
    {
        string path = Path.Combine(_tempDirectory, "names.txt");
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void Read_ParsesEachLine_AndSkipsBlankLines()
    {
        string path = WriteTempFile("Janet Parsons\n\n   \nAdonis Julius Archer\n");
        var reader = new FileNameReader(new PersonNameParser());

        IReadOnlyList<PersonName> names = reader.Read(path);

        Assert.Equal(
            [new PersonName(["Janet"], "Parsons"), new PersonName(["Adonis", "Julius"], "Archer")],
            names);
    }

    [Fact]
    public void Read_WithInvalidName_ReportsTheLineNumber()
    {
        string path = WriteTempFile("Janet Parsons\nParsons\n");
        var reader = new FileNameReader(new PersonNameParser());

        var exception = Assert.Throws<ArgumentException>(() => reader.Read(path));

        Assert.Contains("line 2", exception.Message);
    }

    [Fact]
    public void Read_WithMissingFile_ThrowsFileNotFound()
    {
        string path = Path.Combine(_tempDirectory, "missing.txt");
        var reader = new FileNameReader(new PersonNameParser());

        Assert.Throws<FileNotFoundException>(() => reader.Read(path));
    }

    public void Dispose() => Directory.Delete(_tempDirectory, recursive: true);
}
