public class Solution
{
    public int[] RestoreArray(int[][] adjacentPairs)
    {
        var n = adjacentPairs.Length + 1;
        var dict = new Dictionary<int, List<int>>(n);

        foreach (var pair in adjacentPairs)
        {
            if (!dict.TryGetValue(pair[0], out var adjacent0))
                dict[pair[0]] = adjacent0 = new();

            if (!dict.TryGetValue(pair[1], out var adjacent1))
                dict[pair[1]] = adjacent1 = new();

            adjacent0.Add(pair[1]);
            adjacent1.Add(pair[0]);
        }

        var result = new int[n];
        var first = dict.First(kv => kv.Value.Count == 1);
        result[0] = first.Key;

        for (var i = 1; i < n; i++)
        {
            var adjacent = dict[result[i - 1]];
            result[i] = adjacent.Count == 1 ||
                adjacent[1] == result[i - 2] ?
                adjacent[0] : adjacent[1];
        }

        return result;
    }
}