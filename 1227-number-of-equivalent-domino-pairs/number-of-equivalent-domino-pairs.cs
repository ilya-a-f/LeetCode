public class Solution
{
    public int NumEquivDominoPairs(int[][] dominoes)
    {
        var result = 0;
        var dict = new Dictionary<int, int>();

        foreach (var domino in dominoes)
        {
            var d = 1 << domino[0] | 1 << domino[1];
            result += dict.GetValueOrDefault(d);
            dict.TryAdd(d, 0);
            dict[d] += 1;
        }

        return result;
    }
}