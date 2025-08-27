public class Solution
{
    public int[] ProcessQueries(int[] queries, int m)
    {
        var result = new int[queries.Length];
        int[] permutation = [..Enumerable.Range(1, m)];

        for (var i = 0; i < queries.Length; i++)
        {
            var pos = 0;
            var cur = queries[i];

            do
            {
                var tmp = permutation[pos];
                permutation[pos] = cur;
                cur = tmp;
                pos += 1;
            }
            while (cur != queries[i]);

            result[i] = pos - 1;
        }

        return result;
    }
}