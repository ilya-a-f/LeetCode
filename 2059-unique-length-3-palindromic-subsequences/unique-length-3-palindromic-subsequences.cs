public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var result = 0;
        var indices = BuildIndicesDict(s);

        foreach (var (inner, innerList) in indices)
        foreach (var (outer, outerList) in indices)
        {
            if (outerList.Count < 2)
                continue;

            var first = outerList[0];
            var last = outerList[^1];

            var idx = innerList.BinarySearch(first);
            var upperBound = Math.Abs(idx + 1);

            if (innerList.Count > upperBound &&
                innerList[upperBound] < last)
                result += 1;
        }

        return result;
    }

    // 'a'..'z' -> [0..s.Length - 1]
    Dictionary<char, List<int>> BuildIndicesDict(string s)
    {
        var indices = new Dictionary<char, List<int>>();

        for (var i = 0; i < s.Length; i++)
        {
            if (!indices.TryGetValue(s[i], out var list))
                indices[s[i]] = list = new();

            list.Add(i);
        }

        return indices;
    }
}