public class Solution
{
    public IList<string> RemoveAnagrams(string[] words)
    {
        var result = new List<string>();
        var lastKey = string.Empty;

        foreach (var word in words)
        {
            if (lastKey != (lastKey = string.Concat(word.Order())))
                result.Add(word);
        }

        return result;
    }
}