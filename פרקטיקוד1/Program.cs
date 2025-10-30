// fib bundle --output D:\folder\bundleFile.txt
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

// ------------------- 1️⃣ הגדרת האפשרויות לפקודת bundle -------------------
var bundleOption1 = new Option<FileInfo>("--output", "File path and name");
bundleOption1.AddAlias("-o");

var bundleOption2 = new Option<List<string>>("--language", "Code language(s), use 'all' for all files");
bundleOption2.AddAlias("-l");
bundleOption2.IsRequired = true;

var bundleOption3 = new Option<string>("--note", "Notes");
bundleOption3.AddAlias("-n");

var bundleOption4 = new Option<string>("--remove-empty-lines", "Remove empty lines");
bundleOption4.AddAlias("-r");

var bundleOption5 = new Option<string>("--author", "Author name");
bundleOption5.AddAlias("-a");

// ------------------- 2️⃣ פקודת bundle -------------------
var bundleCommand = new Command("bundle", "Bundle code files to a single file")
{
    bundleOption1,
    bundleOption2,
    bundleOption3,
    bundleOption4,
    bundleOption5,
};

bundleCommand.SetHandler((FileInfo output, List<string> language, string note, string removeEmptyLines, string author) =>
{
    try
    {
        var directory = Path.GetDirectoryName(output.FullName);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Console.WriteLine("❌ Error: Output folder does not exist.");
            return;
        }

        var allFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.*", SearchOption.AllDirectories)
                                 .Where(f => !new[] { ".obj", ".bin", ".dll", ".exe" }.Contains(Path.GetExtension(f).ToLower()))
                                 .ToList();

        string[] extensions;
        if (language.Contains("all", StringComparer.OrdinalIgnoreCase))
        {
            extensions = new[] { ".cs", ".js", ".java", ".cpp", ".py" };
        }
        else
        {
            extensions = language.Select(l => "." + l.ToLower()).ToArray();
        }

        var codeFiles = allFiles.Where(f => extensions.Contains(Path.GetExtension(f).ToLower())).ToList();

        if (!codeFiles.Any())
        {
            Console.WriteLine("⚠ No code files found to bundle.");
            return;
        }

        using (var writer = new StreamWriter(output.FullName, false))
        {
            if (!string.IsNullOrWhiteSpace(author))
            {
                writer.WriteLine($"// Author: {author}");
                writer.WriteLine($"// Date: {DateTime.Now}");
                writer.WriteLine(new string('-', 50));
                writer.WriteLine();
            }

            foreach (var file in codeFiles)
            {
                if (!string.IsNullOrWhiteSpace(note))
                {
                    string relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), file);
                    writer.WriteLine($"// NOTE: {note} | Source: {relativePath}");
                }

                var lines = File.ReadAllLines(file).ToList();

                if (!string.IsNullOrWhiteSpace(removeEmptyLines))
                    lines = lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();

                foreach (var line in lines)
                    writer.WriteLine(line);

                writer.WriteLine();
                writer.WriteLine(new string('/', 50));
                writer.WriteLine();
            }
        }

        Console.WriteLine($"✅ Bundle created successfully at {output.FullName}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error: {ex.Message}");
    }
}, bundleOption1, bundleOption2, bundleOption3, bundleOption4, bundleOption5);

// ------------------- 3️⃣ פקודת create-rsp -------------------
var createRspCommand = new Command("create-rsp", "Create a response file for the bundle command");

createRspCommand.SetHandler(() =>
{
    try
    {
        Console.WriteLine("📦 Creating Response File for bundle command...");
        Console.WriteLine("----------------------------------------------");

        Console.Write("Languages to include (e.g., all or cs,js,py): ");
        string languages = Console.ReadLine()?.Trim() ?? "all";

        Console.Write("Output file name (e.g., bundle.txt): ");
        string output = Console.ReadLine()?.Trim() ?? "bundle.txt";

        Console.Write("Add note for each file? (y/n): ");
        string note = Console.ReadLine()?.Trim().ToLower() == "y" ? "--note \"true\"" : "";

        Console.Write("Remove empty lines? (y/n): ");
        string remove = Console.ReadLine()?.Trim().ToLower() == "y" ? "--remove-empty-lines \"true\"" : "";

        Console.Write("Author name: ");
        string author = Console.ReadLine()?.Trim();
        string authorOption = !string.IsNullOrWhiteSpace(author) ? $"--author \"{author}\"" : "";

        string command = $"bundle -l {languages} -o \"{output}\" {note} {remove} {authorOption}".Trim();

        File.WriteAllText("bundle.rsp", command);

        Console.WriteLine($"\n✅ Response file created successfully: bundle.rsp");
        Console.WriteLine($"To run it, type:\n fib @{Path.Combine(Directory.GetCurrentDirectory(), "bundle.rsp")}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error creating response file: {ex.Message}");
    }
});

// ------------------- 4️⃣ Root Command -------------------
var rootCommand = new RootCommand("Root command for File Bundler CLI");
rootCommand.AddCommand(bundleCommand);
rootCommand.AddCommand(createRspCommand);

await rootCommand.InvokeAsync(args);
