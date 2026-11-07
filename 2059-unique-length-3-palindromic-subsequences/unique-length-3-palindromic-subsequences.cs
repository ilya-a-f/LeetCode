public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var indices = new List<int>['z' - 'a' + 1];

        for (var i = 0; i < s.Length; i++)
        {
            indices[s[i] - 'a'] ??= new();
            indices[s[i] - 'a'].Add(i);
        }

        var result = 0;

        for (var mid = 0; mid < indices.Length; mid++)
        for (var end = 0; end < indices.Length; end++)
        {
            if (indices[mid] == null ||
                indices[end] == null)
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
}