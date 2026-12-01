public class Solution
{
    public IList<string> FindAndReplacePattern(
        string[] words, string pattern)
    {
        const int Size = 'z' - 'a' + 1;
        var result = new List<string>();
        var freqP = new Dictionary<char, int>(Size);
        var freqW = new Dictionary<char, int>(Size);

        foreach (var word in words)
        {
            freqP.Clear();
            freqW.Clear();

            for (var i = 0; i < word.Length; i++)
            {
                if (!freqP.TryGetValue(pattern[i], out var p))
                    freqP[pattern[i]] = p = freqP.Count;

                if (!freqW.TryGetValue(word[i], out var w))
                    freqW[word[i]] = w = freqW.Count;

                if (p != w)
                    break;

                if (i + 1 == word.Length)
                    result.Add(word);
            }
        }

        return result;
    }
}