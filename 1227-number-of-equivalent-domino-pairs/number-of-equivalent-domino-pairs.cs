public class Solution
{
    public int NumEquivDominoPairs(int[][] dominoes)
    {
        var result = 0;
        var dict = new Dictionary<(int, int), int>();

        foreach (var d in dominoes)
        {
            var domino = (Math.Min(d[0], d[1]), Math.Max(d[0], d[1]));
            result += dict.GetValueOrDefault(domino);
            dict[domino] = dict.GetValueOrDefault(domino) + 1;            
        }

        return result;
    }
}