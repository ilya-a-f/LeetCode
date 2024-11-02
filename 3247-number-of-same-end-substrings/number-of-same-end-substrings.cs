public class Solution
{
    public int[] SameEndSubstringCount(string s, int[][] queries)
    {
        var dict = Enumerable
            .Range(0, s.Length)
            .GroupBy(i => s[i])
            .ToDictionary(g => g.Key, g => g.ToList());

        return Array.ConvertAll(queries, q =>
        {
            var count = 0;

            foreach (var indices in dict.Values)
            {
                var beg = indices.BinarySearch(q[0]);
                var lowerBound = beg < 0 ? ~beg : beg;

                var end = indices.BinarySearch(q[1]);
                var upperBound = Math.Abs(end + 1);

                var n = upperBound - lowerBound;
                count += n * (n + 1) / 2;
            }

            return count;
        });
    }
}