public class Solution
{
    public IList<string> FindAndReplacePattern(string[] words, string pattern)
    {
        var result = new List<string>();
        var counterP = 0;
        var counterW = 0;

        foreach (var curWord in words)
        {
            const int Size = 'z' - 'a' + 1;
            Span<int> freqP = stackalloc int[Size];
            Span<int> freqW = stackalloc int[Size];

            for (var i = 0; i < curWord.Length; i++)
            {
                ref var p = ref freqP[pattern[i] - 'a'];
                ref var w = ref freqW[curWord[i] - 'a'];

                if (p != w)
                    break;

                if (p == 0)
                    p = ++counterP;

                if (w == 0)
                    w = ++counterW;

                if (i + 1 == curWord.Length)
                    result.Add(curWord);
            }
        }

        return result;
    }
}