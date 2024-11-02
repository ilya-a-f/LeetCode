public class Solution
{
    public int[] SameEndSubstringCount(string s, int[][] queries)
    {
        var dict = new Dictionary<char, List<int>>();

        for (var i = 0; i < s.Length; i++)
        {
            if (!dict.TryGetValue(s[i], out var indices))
                dict[s[i]] = indices = new();

            indices.Add(i);
        }

        return Array.ConvertAll(queries, q =>
        {
            var count = 0;

            foreach (var indices in dict.Values)
            {
                var start = indices.BinarySearch(q[0]);
                var end = indices.BinarySearch(q[1]);
                start = start < 0 ? ~start : start;
                end = Math.Abs(end + 1);
                var n = end - start;
                count += n * (n + 1) / 2;
            }

            return count;
        });
    }
}