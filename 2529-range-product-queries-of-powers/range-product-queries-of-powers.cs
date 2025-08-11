public class Solution
{
    public int[] ProductQueries(int n, int[][] queries)
    {
        var powers = new List<int>();

        for (var i = 0; i < sizeof(int) * 8; i++)
        {
            if ((n & 1 << i) != 0)
                powers.Add(1 << i);
        }

        return Array.ConvertAll(queries, q => 
        {
            var left  = q[0];
            var right = q[1];
            var answer = 1L;

            for (var i = left; i <= right; i++)
            {
                answer *= powers[i];
                answer %= 1_000_000_007;
            }

            return (int)answer;
        });
    }
}