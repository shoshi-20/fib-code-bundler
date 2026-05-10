# fib

fib is a simple .NET command-line tool that bundles source files into one text file. It is designed for quick sharing, review, and code collection across a project folder.

## Demo

Watch the demo here: https://drive.google.com/file/d/1Wg4MbpO395HvQpexyztF5_v6aPUgYcNj/view?usp=drive_link

## What it does

- Bundles code files into a single output file
- Supports C#, Java, and Python files
- Lets you sort files alphabetically or by file type
- Can include the source folder path and author name in the output
- Can remove empty lines while bundling
- Includes an interactive command to generate a response file

## Requirements

- .NET 7 SDK

## Commands

Bundle code files:

```bash
dotnet run --project fib -- bundle -l C# -o my-bundle -n -s alphabetic -r -a "Your Name"
```

Bundle multiple languages:

```bash
dotnet run --project fib -- bundle -l C# Java Python -o project-bundle
```

Generate a response file:

```bash
dotnet run --project fib -- create-rsp
```

## Options

- `-l, --language` selects the languages to include. Use `all` to include every supported code file.
- `-o, --output` sets the output file name.
- `-n, --note` adds the source path to the bundled file.
- `-s, --sort` sorts files by `alphabetic` or `type`.
- `-r, --remove-empty-lines` skips blank lines while copying file contents.
- `-a, --author` adds an author line to the bundle.

## Notes

- The tool skips common build and dependency folders such as `bin`, `obj`, `node_modules`, and `dist`.
- If no output name is provided, the bundle is written as a text file in the current working directory.
