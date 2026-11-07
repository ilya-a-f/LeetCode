public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var result = 0;
        var indices = InitIndicesArr(s);

        for (var mid = 0; mid < indices.Length; mid++)
        for (var end = 0; end < indices.Length; end++)
        {
            if (indices[mid].Length == 0 ||
                indices[end].Length < 2)
                continue;

            var first = indices[end][0];
            var last = indices[end][^1];

            foreach (var idx in indices[mid])
            {
                if (first < idx && idx < last)
                {
                    result += 1;
                    break;
                }
            }
        }

        return result;
    }

    int[][] InitIndicesArr(string s)
    {
        var freq = new int['z' - 'a' + 1];
        var indices = new int['z' - 'a' + 1][];

        for (var i = 0; i < s.Length; i++)
            freq[s[i] - 'a'] += 1;

        for (var j = 0; j < indices.Length; j++)
            indices[j] = new int[freq[j]];

        Array.Clear(freq);

        for (var i = 0; i < s.Length; i++)
        {
            var idx = freq[s[i] - 'a']++;
            indices[s[i] - 'a'][idx] = i;
        }

        return indices;
    }
}