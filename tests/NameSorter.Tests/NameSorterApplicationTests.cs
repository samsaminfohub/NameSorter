using NameSorter.Abstractions;
using NameSorter.Models;
using NameSorter.Services;

namespace NameSorter.Tests;

public class NameSorterApplicationTests
{
    private sealed class FakeReader : INameReader
    {
        public string? RequestedPath { get; private set; }

        public IReadOnlyList<PersonName> Read(string path)
        {
            RequestedPath = path;
            return
            [
                new PersonName(["Janet"], "Parsons"),
                new PersonName(["Marin"], "Alvarez"),
            ];
        }
    }

    private sealed class RecordingWriter : INameWriter
    {
        public List<string> WrittenNames { get; } = [];

        public void WriteNames(IEnumerable<PersonName> names) =>
            WrittenNames.AddRange(names.Select(name => name.ToString()));
    }

    [Fact]
    public void Run_ReadsSortsAndWritesToBothDestinations()
    {
        var reader = new FakeReader();
        var screenWriter = new RecordingWriter();
        var fileWriter = new RecordingWriter();
        var application = new NameSorterApplication(
            reader,
            new PersonNameSorter(new PersonNameComparer()),
            screenWriter,
            fileWriter);

        IReadOnlyList<PersonName> result = application.Run("input.txt");

        string[] expected = ["Marin Alvarez", "Janet Parsons"];
        Assert.Equal("input.txt", reader.RequestedPath);
        Assert.Equal(expected, result.Select(name => name.ToString()));
        Assert.Equal(expected, fileWriter.WrittenNames);
        Assert.Equal(expected, screenWriter.WrittenNames);
    }
}
