public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var result = 0;
        var indices = BuildIndicesArr(s);

        for (var inner = 0; inner < indices.Length; inner++)
        for (var outer = 0; outer < indices.Length; outer++)
        {
            if (indices[inner].Length == 0 ||
                indices[outer].Length < 2)
                continue;

            var first = indices[outer][0];
            var last = indices[outer][^1];

            var idx = indices[inner].BinarySearch(first);
            var upperBound = Math.Abs(idx + 1);

            if (indices[inner].Length > upperBound &&
                indices[inner][upperBound] < last)
                result += 1;
        }

        return result;
    }

    // 'a'..'z' -> [0..s.Length - 1]
    int[][] BuildIndicesArr(string s)
    {
        var freq = new int['z' - 'a' + 1];

        for (var i = 0; i < s.Length; i++)
            freq[s[i] - 'a'] += 1;

        var indices = new int['z' - 'a' + 1][];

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