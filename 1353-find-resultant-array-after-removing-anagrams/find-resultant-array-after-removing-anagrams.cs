public class Solution
{
    public IList<string> RemoveAnagrams(string[] words)
    {
        var result = new List<string>();
        var lastKey = string.Empty;

        foreach (var word in words)
        {
            var key = string.Concat(word.Order());

            if (lastKey != (lastKey = key))
                result.Add(word);
        }

        return result;
    }
}