public static class BookStats
{
    public static int GetWordCount(string text)
    {
        return text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static Dictionary<char, int> GetBookCharacterCount(string text)
    {
        Dictionary<char, int> count = new Dictionary<char, int>();
        foreach (char s in text.ToLowerInvariant())
        {
            if (count.ContainsKey(s))
                count[s]++;
            else
                count[s] = 1;
        }
        return count;
    }

    public static List<KeyValuePair<char, int>> GetSortedCharacterCount(Dictionary<char, int> characterCount)
    {
        List<KeyValuePair<char, int>> sortedLetters = characterCount
        .Where(pair => char.IsLetter(pair.Key))
        .OrderByDescending(pair => pair.Value)
        .ToList();

        return sortedLetters;
    }

}

