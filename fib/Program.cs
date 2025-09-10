using System.CommandLine;
using System.CommandLine.Invocation;
using System.Numerics;
using System.Security.Cryptography;
using System.Xml.Linq;

namespace fib
{
    class Program
    {
        public enum sortOptions { alphabetic, type }
        static void Main(string[] args)
        {
            Dictionary<string, string[]> languageExtensions = new Dictionary<string, string[]>
             {
            { "C#", new string[] { ".cs" } },
            { "Java", new string[] { ".java" } },
            { "Python", new string[] { ".py" } },
             };
            string[] ignoredFolders = { "bin", "obj", "debug", "release", "packages", "node_modules", "vendor", "dist", "tmp", "temp", ".vs", "Properties" };

            var outputOption = new Option<FileInfo>(new[] { "--output", "-o" }, "file path and name");

            var languageOption = new Option<string[]>(new[] { "--language", "-l" },
                "include only code files in the chosen languages. you can write more than one or 'all'. this is reqired.")
            { IsRequired = true, AllowMultipleArgumentsPerToken = true };

            var noteOption = new Option<bool>(new[] { "--note", "-n" }, "write the code source");

            var sortOption = new Option<sortOptions>(new[] { "--sort", "-s" }, "sort the files before bundling");

            var removeEmptyLinesOption = new Option<bool>(new[] { "--remove-empty-lines", "-r" }, "remove empty lines from code files");

            var authorOption = new Option<string>(new[] { "--author", "-a" }, "add the author name to the bundle file");

            var bundleCommand = new Command("bundle", "Bundle code files to single file")
            {
                languageOption,
                outputOption,
                noteOption,
                sortOption,
                removeEmptyLinesOption,
                authorOption
            };

            bundleCommand.SetHandler(async (languages, output, note, sort, removeEmptyLines, author) =>
            {
                try
                {
                    if (output != null && File.Exists(output.FullName))
                    {
                        throw new ArgumentException("output error");
                    }
                    string projectPath = Directory.GetCurrentDirectory();
                    var codeFiles = Directory.GetFiles(projectPath, "*.*", SearchOption.AllDirectories)
                    .Where(file => !ignoredFolders.Any(folder => file.Contains($"\\{folder}\\")))
                    .OrderBy(file => sort == sortOptions.alphabetic ? Path.GetFileName(file) : sort == sortOptions.type ? Path.GetExtension(file) : "")
                    .ToArray();
                    string[]? filteredFiles;
                    if (languages[0] == "all")
                        filteredFiles = codeFiles;
                    else
                    {
                        foreach (string lang in languages)
                        {
                            if (!languageExtensions.ContainsKey(lang))
                            {
                                throw new ArgumentException("language error");
                            }
                        }
                        filteredFiles = (string[])codeFiles.Where(file =>
                     {
                         string extension = Path.GetExtension(file);
                         return languages.Any(lang =>
                             languageExtensions.ContainsKey(lang) && languageExtensions[lang].Contains(extension)
                         );
                     }).ToArray();
                    }
                    string bundleFileName;
                    if (output != null) bundleFileName = output.FullName;
                    else bundleFileName = "new bundle file";
                    using (StreamWriter writer = new StreamWriter($"{bundleFileName}.txt"))
                    {
                        if (note)
                            writer.WriteLine($"//code source: {projectPath}");
                        if (!string.IsNullOrWhiteSpace(author))
                            writer.WriteLine($"//author: {author}");
                        foreach (string filePath in filteredFiles)
                        {
                            int lastIndex = filePath.LastIndexOf("\\");
                            string fileName = filePath.Substring(lastIndex + 1);
                            writer.WriteLine($"-------------------{Path.GetFileName(fileName)}-----------------------");
                            using (StreamReader reader = new StreamReader(filePath))
                            {
                                string line;
                                while ((line = reader.ReadLine()) != null)
                                {
                                    if ((removeEmptyLines && !string.IsNullOrWhiteSpace(line)) || (!removeEmptyLines))
                                    {
                                        writer.WriteLine(line);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (DirectoryNotFoundException)
                {
                    Console.WriteLine("Err: file path is invalid");
                }
                catch (ArgumentException e)
                {
                    if (e.Message == "output error")
                        Console.WriteLine("Err: File name already exists in this folder. Please specify a different output file name.");
                    if (e.Message == "language error")
                        Console.WriteLine("Err: language does not exist");
                }
            }, languageOption, outputOption, noteOption, sortOption, removeEmptyLinesOption, authorOption);

            var createRspCommand = new Command("create-rsp", "create response file with file bundler options you want to save");

            createRspCommand.SetHandler(() =>
            {
                Console.Write("Enter code languages you want to include or 'all' to include all languages ");
                string languages = "-l " + Console.ReadLine();
                Console.Write("Enter output file path and name: ");
                string output = "-o " + Console.ReadLine();
                Console.Write("do you want to include the code source? y/n ");
                string note = "";
                if (Console.ReadLine() == "y")
                    note = "-n";
                Console.Write("do you want to sort the files? choose 'alphabetic' or 'type' ");
                string sort = "-s " + Console.ReadLine();
                Console.Write("do you want to remove empty lines? y/n ");
                string removeEmptyLines = "";
                if (Console.ReadLine() == "y")
                    removeEmptyLines = "-r";
                Console.Write("enter the author name ");
                string author = "-a " + Console.ReadLine();

                using (StreamWriter writer = new StreamWriter("response_file.rsp"))
                {
                    writer.WriteLine(languages);
                    writer.WriteLine(output);
                    if (!string.IsNullOrWhiteSpace(note))
                        writer.WriteLine(note);
                    writer.WriteLine(sort);
                    if (!string.IsNullOrWhiteSpace(removeEmptyLines))
                        writer.WriteLine(removeEmptyLines);
                    writer.WriteLine(author);
                }

                Console.WriteLine("Response file 'response_file.rsp' generated.");
            });

            var rootCommand = new RootCommand("Root command for File Bundler CLI")
            {
            bundleCommand,
            createRspCommand
            };
            rootCommand.InvokeAsync(args);
        }
    }
}

