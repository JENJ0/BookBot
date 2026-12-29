using static BookStats;
Console.OutputEncoding = System.Text.Encoding.UTF8;

if (args.Length < 1) {
    Console.Error.WriteLine("Usage: dotnet run <pathToBook>");
    return 1;
}
string path = args[0];

string GetBookTextFile(string filePath)
{
    return File.ReadAllText(filePath); 
}

try {
    string text = GetBookTextFile(path);
    int words = GetWordCount(text);
    Dictionary<char, int> letterCount = GetBookCharacterCount(text);
    List<KeyValuePair<char, int>> orderedCount = GetSortedCharacterCount(letterCount);
    
    PrintReport(path, words, orderedCount);
}
catch (DirectoryNotFoundException ex)
{
    Console.Error.WriteLine("Directory not found: " + ex.Message);
    return 1;
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine("File not found: " + ex.Message);
    return 1;
}
catch (IOException ex)
{
    Console.Error.WriteLine("IO Error: " + ex.Message);
    return 1;
}
catch (UnauthorizedAccessException ex)
{
    Console.Error.WriteLine("UnauthorizedAccess: " + ex.Message);
    return 1;
}
return 0;

static void PrintReport(string path, int words, List<KeyValuePair<char, int>> orderedCount)
{
    Console.WriteLine("\n============ BOOKBOT ============");
    Console.WriteLine($"Analyzing book found at {path}");
    Console.WriteLine($"----------- Word Count ----------\nFound {words} total words");
    Console.WriteLine("--------- Character Count -------");
    foreach (KeyValuePair<char, int> letter in orderedCount) {
        Console.WriteLine($"{letter.Key}: {letter.Value}");
    }
    Console.WriteLine("============= END ===============");
}