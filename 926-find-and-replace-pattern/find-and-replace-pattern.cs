using static System.Runtime.InteropServices.CollectionsMarshal;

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
                ref var p = ref GetValueRefOrAddDefault(freqP, pattern[i], out _);
                ref var w = ref GetValueRefOrAddDefault(freqW, word[i], out _);

                p = p == 0 ? freqP.Count : p;
                w = w == 0 ? freqW.Count : w;

                if (p != w)
                    break;

                if (i + 1 == word.Length)
                    result.Add(word);
            }
        }

        return result;
    }
}