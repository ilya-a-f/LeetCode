public class Solution
{
    public IList<string> RemoveAnagrams(string[] words)
    {
        var prev = string.Empty;
        var result = new List<string>();

        foreach (var word in words)
            if (prev != (prev = string.Concat(word.Order())))
                result.Add(word);

        return result;
    }
}