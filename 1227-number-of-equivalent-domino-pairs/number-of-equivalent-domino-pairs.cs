public class Solution
{
    public int NumEquivDominoPairs(int[][] dominoes) => dominoes
        .GroupBy(d => 1 << d[0] | 1 << d[1])
        .Sum(g => g.Count() * (g.Count() - 1) / 2);
}