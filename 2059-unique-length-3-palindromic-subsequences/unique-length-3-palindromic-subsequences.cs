public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var result = 0;
        var indices = BuildIndicesDict(s);

        foreach (var innerIndices in indices.Values)
        foreach (var outerIndices in indices.Values)
        {
            var first = outerIndices[0];
            var last = outerIndices[^1];

            var idx = innerIndices.BinarySearch(first);
            var upperBound = Math.Abs(idx + 1);

            if (innerIndices.Count > upperBound &&
                innerIndices[upperBound] < last)
                result += 1;
        }

        return result;
    }

    // 'a'..'z' -> [0..s.Length - 1]
    Dictionary<char, List<int>> BuildIndicesDict(string s)
    {
        var hint = 'z' - 'a' + 1;
        var indices = new Dictionary<char, List<int>>(hint);

        for (var i = 0; i < s.Length; i++)
        {
            if (!indices.TryGetValue(s[i], out var list))
                indices[s[i]] = list = new();

            list.Add(i);
        }

        return indices;
    }
}