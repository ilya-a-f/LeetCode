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

        foreach (var curWord in words)
        {
            freqP.Clear();
            freqW.Clear();

            for (var i = 0; i < curWord.Length; i++)
            {
                ref var p = ref GetValueRefOrAddDefault(freqP, pattern[i], out _);
                ref var w = ref GetValueRefOrAddDefault(freqW, curWord[i], out _);

                if (p == 0)
                    p = freqP.Count;

                if (w == 0)
                    w = freqW.Count;

                if (p != w)
                    break;

                if (i + 1 == curWord.Length)
                    result.Add(curWord);
            }
        }

        return result;
    }
}