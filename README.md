# BookBot

A small C# command-line tool that analyzes a text file, such as a book, and prints a report.
It is a port of a Python program of mine, written to learn C# and .NET.

## Features

- Counts the total number of words
- Counts how often each letter appears (case-insensitive)
- Sorts letters from most to least frequent
- Prints a clear error message if the file cannot be read

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Usage

```bash
git clone https://github.com/YOUR_USERNAME/BookBot.git
cd BookBot/BookBot
dotnet run -- books/frankenstein.txt
```

To analyze another file, replace the path after `--`.

Example output (shortened):

```text
============ BOOKBOT ============
Analyzing book found at books/frankenstein.txt
----------- Word Count ----------
Found 75767 total words
--------- Character Count -------
e: 44538
t: 29493
...
============= END ===============
```

The exit code is `0` on success and `1` on error.

## Project structure

- `BookBot/Program.cs`: reads the arguments, loads the file, handles errors and prints the report
- `BookBot/BookStats.cs`: word counting, letter counting and sorting
- `BookBot/books/`: sample books

## Sample books

The books come from [Project Gutenberg](https://www.gutenberg.org) and include its license text.
