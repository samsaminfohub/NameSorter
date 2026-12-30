# Name Sorter

A .NET console app that sorts a list of names by last name, then by given names.

## Requirements

- .NET SDK 10.0 or later

## Open in Visual Studio

Open `NameSorter.sln` (Visual Studio 2022 or later). Visual Studio 2026 can also
open it.

1. In Solution Explorer, right-click `NameSorter` (in `src`) and select
   **Set as Startup Project**.
2. Press **F5** (or Ctrl+F5). The launch profile `NameSorter (sample list)`
runs the app on `unsorted-names-list.txt` from the repository root.

The working directory is the repository root. The output file
`sorted-names-list.txt` is written there. The console shows its full path.

## Usage from the command line

```bash
dotnet run --project src/NameSorter -- ./unsorted-names-list.txt
```

The input path is relative to the working directory. The app prints the sorted
names to the screen and writes them to `sorted-names-list.txt` in the same
working directory. The app then prints the full path of the file. An existing
`sorted-names-list.txt` is overwritten.

After `dotnet build`, you can also run the compiled `name-sorter` executable:

```bash
name-sorter ./unsorted-names-list.txt
```

### Input rules

- The input file has one name per line. Blank lines are ignored.
- A name has 1 to 3 given names, then one last name (`PersonNameParser`).
- An invalid line stops the app with an error that names the file and line number.
  The exit code is 1.

## Run the tests

```bash
dotnet test
```

## Project structure

```
src/NameSorter/
  Abstractions/
    INameParser.cs            Contract: text line -> PersonName.
    INameReader.cs            Contract: load names.
    INameSorter.cs            Contract: sort names.
    INameWriter.cs            Contract: write names.
  Models/
    PersonName.cs             Value object: given names + last name.
  Services/
    PersonNameParser.cs       Parses and validates a name line.
    PersonNameComparer.cs     Sorting rule: last name first, then given names.
    PersonNameSorter.cs       Sorts names with PersonNameComparer.
    FileNameReader.cs         Reads names from a text file.
    FileNameWriter.cs         Writes names to a text file, UTF-8.
    ConsoleNameWriter.cs      Prints names to the screen.
    NameSorterApplication.cs  Use case: read, sort, write to file and screen.
  Program.cs                  Wires the parts together and handles command-line errors.
  Properties/launchSettings.json  Launch profile for F5 in Visual Studio.
tests/NameSorter.Tests/ Unit tests (xUnit) for every part.
unsorted-names-list.txt The sample input from the assessment, at the repository root.
NameSorter.sln          Solution file for Visual Studio.
```

## Design notes

- **Single responsibility**: each class has one job: parse a name, compare names,
  sort, read, write, or start the app.
- **Open/closed and dependency inversion**: `Program` depends on the interfaces
  `INameReader`, `INameWriter` and `INameSorter`. You can replace the file
  storage or the sorting rule without changing the app.
- **Tests**: each part is tested on its own, including the sample list from the assessment.
