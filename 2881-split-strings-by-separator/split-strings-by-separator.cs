using static System.StringSplitOptions;

public class Solution
{
    public IList<string> SplitWordsBySeparator(IList<string> words, char separator) =>
        words.SelectMany(word => word.Split(separator, RemoveEmptyEntries)).ToList();
}