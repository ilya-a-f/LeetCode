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

        var first = dict.First(kv => kv.Value.Count == 1);
        var result = new int[n];
        result[0] = first.Key;
        result[1] = first.Value[0];

        for (var i = 2; i < n; i++)
        {
            var adjacent = dict[result[i - 1]];
            result[i] = adjacent[0] == result[i - 2] ?
                adjacent[1] : adjacent[0];
        }

        return result.ToArray();
    }
}