

using System.CommandLine;
using System.CommandLine.Invocation;
using System.IO;
using System.Linq;

var bundleOption = new Option<FileInfo>("--output", "File path and name")
{
    IsRequired = false
};

var languageOption = new Option<string[]>("--language", "List of programming languages")
{
    IsRequired = true
};

var noteOption = new Option<bool>("--note", "Include source code comments");
// Use constructor overload to avoid accessing protected Argument property
var sortOption = new Option<string>("--sort", () => "name", "Sort order (name or type)");
var removeEmptyLinesOption = new Option<bool>("--remove-empty-lines", "Remove empty lines");
var authorOption = new Option<string>("--author", "Author name");

var bundleCommand = new Command("bundle", "Bundle code files to a single file");
bundleCommand.AddOption(bundleOption);
bundleCommand.AddOption(languageOption);
bundleCommand.AddOption(noteOption);
bundleCommand.AddOption(sortOption);
bundleCommand.AddOption(removeEmptyLinesOption);
bundleCommand.AddOption(authorOption);

bundleCommand.SetHandler((output, languages, note, sort, removeEmptyLines, author) =>
{
    try
    {
        var files = Directory.GetFiles("D:\\שנה א - לימודים\\פרויקט משחק", "*.*", SearchOption.AllDirectories)
            .Where(file => languages.Contains(Path.GetExtension(file).TrimStart('.')) || languages[0] == "all")
            .Where(file => !file.Contains("bin") && !file.Contains("debug"));

        using var bundledFile = new StreamWriter(output.FullName);

        if (author != null)
        {
            bundledFile.WriteLine($"// Author: {author}");
        }
        // replace the inner file-processing loop with this
     

        foreach (var file in files)
        {
            var fileContent = File.ReadAllText(file);
            if (removeEmptyLines)
            {
                fileContent = string.Join("\n", fileContent.Split('\n').Where(line => !string.IsNullOrWhiteSpace(line)));
            }

            if (note)
            {
                bundledFile.WriteLine($"// File: {file}");
            }

            bundledFile.WriteLine(fileContent);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    Console.WriteLine("Bundling completed.");
}, bundleOption, languageOption, noteOption, sortOption, removeEmptyLinesOption, authorOption);

var createRspCommand = new Command("create-rsp", "Create a response file for bundling code files");

createRspCommand.SetHandler(async () =>
{
    Console.WriteLine("Please enter the output file path:");
    string? output = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(output))
    {
        Console.WriteLine("Output path is required. Aborting.");
        return;
    }

    Console.WriteLine("Please enter programming languages (comma-separated) or 'all':");
    string? languagesInput = Console.ReadLine();
    var languages = (languagesInput ?? "all").Split(',').Select(lang => lang.Trim()).ToArray();

    Console.WriteLine("Include source code comments? (true/false):");
    string? noteInput = Console.ReadLine();
    bool note = bool.TryParse(noteInput, out var parsedNote) && parsedNote;

    Console.WriteLine("Sort order (name or type):");
    string sort = Console.ReadLine() ?? "name";

    Console.WriteLine("Remove empty lines? (true/false):");
    string? removeEmptyLinesInput = Console.ReadLine();
    bool removeEmptyLines = bool.TryParse(removeEmptyLinesInput, out var parsedRemove) && parsedRemove;

    Console.WriteLine("Please enter author name (optional):");
    string? author = Console.ReadLine();

    // Compose the command line
    var commandLine = $"bundle --output \"{output}\" --language {string.Join(",", languages)} " +
                      (note ? "--note " : "") +
                      (!string.IsNullOrWhiteSpace(sort) ? $"--sort {sort} " : "") +
                      (removeEmptyLines ? "--remove-empty-lines " : "") +
                      (!string.IsNullOrWhiteSpace(author) ? $"--author \"{author}\"" : "");

    // Save to response file
    await File.WriteAllTextAsync("response.rsp", commandLine);


    // בדוק אם הקובץ נוצר
    if (File.Exists("response.rsp"))
    {
        Console.WriteLine("Response file created successfully: response.rsp");
    }
    else
    {
        Console.WriteLine("Failed to create response file.");
    }


    Console.WriteLine("Response file created successfully: response.rsp");
});

var rootCommand = new RootCommand("CLI tool for bundling code files");
rootCommand.AddCommand(bundleCommand);
rootCommand.AddCommand(createRspCommand);

await rootCommand.InvokeAsync(args);