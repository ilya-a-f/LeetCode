public class Solution
{
    public int[] ProductQueries(int n, int[][] queries)
    {
        var list = new List<int>();

        for (var i = 0; i < sizeof(int) * 8; i++)
        {
            if ((n & 1 << i) != 0)
                list.Add(1 << i);
        }

        var powers = list.ToArray();
        var result = new int[queries.Length];

        for (var i = 0; i < queries.Length; i++)
        {
            var left  = queries[i][0];
            var right = queries[i][1];
            var answer = 1L;

            for (var j = left; j <= right; j++)
            {
                answer *= powers[j];
                answer %= 1_000_000_007;
            }

            result[i] = (int)answer;
        }

        return result;
    }
}