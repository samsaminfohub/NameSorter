using NameSorter.Services;

const string OutputFileName = "sorted-names-list.txt";

if (args.Length != 1 || string.IsNullOrWhiteSpace(args[0]))
{
    Console.Error.WriteLine("Usage: name-sorter <path-to-unsorted-names-list.txt>");
    return 1;
}

try
{
    // Read the input and write the result in the working directory.
    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), OutputFileName);

    var application = new NameSorterApplication(
        new FileNameReader(new PersonNameParser()),
        new PersonNameSorter(new PersonNameComparer()),
        new ConsoleNameWriter(Console.Out),
        new FileNameWriter(outputPath));

    application.Run(args[0]);

    Console.WriteLine();
    Console.WriteLine($"Sorted names saved to: {outputPath}");

    return 0;
}
catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}
