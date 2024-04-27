public class Solution
{
    public IList<string> RemoveAnagrams(string[] words)
    {
        var prev = string.Empty;
        var result = new List<string>();

        foreach (var word in words)
            if (prev != (prev = Key(word)))
                result.Add(word);

        return result;

        string Key(string word) => string.Concat(word.Order());
/*
        string Key(string word)
        {
            var buf = word.ToCharArray();
            Array.Sort(buf);
            return new string(buf);
        }
*/
    }
}