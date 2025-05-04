public class Solution
{
    public int NumEquivDominoPairs(int[][] dominoes)
    {
        var dict = new Dictionary<int, int>();

        foreach (var domino in dominoes)
        {
            var d = 1 << domino[0] | 1 << domino[1];
            dict.TryAdd(d, 0);
            dict[d] += 1;
        }

        return dict.Values.Sum(count => count * (count - 1) / 2);
    }
}