public class Solution
{
    public int NumEquivDominoPairs(int[][] dominoes) => dominoes
        .GroupBy(domino => 1 << domino[0] | 1 << domino[1])
        .Sum(g => g.Count() * (g.Count() - 1) / 2);
}