public class Solution
{
    public IList<string> FindAndReplacePattern(
        string[] words, string pattern)
    {
        var result = new List<string>();
        pattern = Normalize(pattern);

        foreach (var word in words)
        {
            if (Normalize(word) == pattern)
                result.Add(word);
        }

        return result;

        string Normalize(string s)
        {
            var map = new Dictionary<char, char>();
            var buffer = new char[s.Length];
            var index = 0;

            foreach (var c in s)
            {
                if (!map.TryGetValue(c, out var t))
                    map[c] = (char)('a' + map.Count);
                
                buffer[index++] = map[c];
            }

            return new string(buffer);
        }
    }
}