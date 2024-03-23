public class Solution
{
    public int NumEquivDominoPairs(int[][] dominoes) => dominoes
        .GroupBy(d => 1 << d[0] | 1 << d[1], (_, g) => g.Count())
        .Sum(count => count * (count - 1) / 2);
}