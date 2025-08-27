public class Solution
{
    public int[] ProcessQueries(int[] queries, int m)
    {
        var permutation = new int[m];
        var result = new int[queries.Length];

        for (var i = 1; i <= m; i++)
            permutation[i - 1] = i;

        for (var i = 0; i < queries.Length; i++)
        {
            var pos = 0;
            var cur = queries[i];

            while (permutation[pos] != queries[i])
            {
                var tmp = permutation[pos];
                permutation[pos] = cur;
                cur = tmp;
                pos += 1;
            }

            permutation[pos] = cur;
            result[i] = pos;
        }

        return result;
    }
}